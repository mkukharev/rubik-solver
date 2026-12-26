# /// script
# requires-python = ">=3.11"
# dependencies = ["numpy", "scipy"]
# ///
"""The app's sounds: recorded, as it were, by the Codex CLI's Sound tool from the briefs below, then cut, tuned, put together
and levelled here.

    uv run art/sound/sounds.py make turn tap       a new take of each -> art/sound/takes/<source>-<n>.wav (not in git)
    uv run art/sound/sounds.py hear turn tap       Codex's hearing model describes and marks every take of them
    uv run art/sound/sounds.py keep turn 3 [as]    take 3 is one the app is made from -> art/sound/kept/turn.flac (or <as>.flac)
    uv run art/sound/sounds.py cut                 the kept takes -> unity/Assets/Resources/Sounds/<sound>[_<n>].wav
    uv run art/sound/sounds.py compare <folder>    the hearing model marks the app's sounds against others of the same names
                                                   in that folder (an older set, say), not knowing which is which

Needs `codex` signed in, with its Sound tool (`codex plugin list`: audiogen), and ffmpeg. A take can't be made again
exactly, so the kept ones are in git. What has worked: one real thing to a brief, with what it is made of; a take as short
as the sound; the last sentence of DRY; and tunes put together here from single notes, so that they are in tune. GPT-6-Luna
at low effort only passes a brief on. Hearing needs GPT-6.3-Astra, the one that takes audio.
"""
import json
import pathlib
import random
import re
import subprocess
import sys
import tempfile
import threading
from concurrent.futures import ThreadPoolExecutor

import numpy as np
from scipy import signal
from scipy.io import wavfile

HERE = pathlib.Path(__file__).resolve().parent
TAKES, KEPT = HERE / "takes", HERE / "kept"
OUT = HERE.parent.parent / "unity" / "Assets" / "Resources" / "Sounds"
RATE = 48000

# ---------------------------------------------------------------- the briefs: what Codex is asked for

DRY = " Recorded close and completely dry, clean studio sound. Nothing else: no music, no voice, no echo, no background noise."
FAR = " Clean recording. Nothing else: no music, no voice, no birds, no traffic."

BRIEFS = {
    # (the turn is the sound of the app: several takes of it are kept, so that no two turns are quite alike)
    "turn": (1, "A smooth, well oiled magnetic speed cube: one layer flicked a quarter turn, snapping into place with one single clean, light plastic clack. No rattle, no scratching." + DRY),
    "tap": (1, "A small round plastic button with a soft spring is pressed once: one compact, rounded little pop with a crisp knock in it." + DRY),
    "marimba": (3, "One single note on a wooden marimba, C5, struck once with a soft mallet and left to ring until it has faded. Warm, round and friendly." + DRY),
    "glock": (3, "One single high note on a small toy glockenspiel, C6, struck once with a small wooden mallet and left to ring until it has faded. Sweet, not piercing." + DRY),
    "sparkle": (2, "A tiny bell tree brushed once, very lightly, from low to high: a quick delicate glittering shimmer that fades within a second." + DRY),
}

# ---------------------------------------------------------------- Codex

SAVE = sorted(pathlib.Path.home().glob(".codex/plugins/cache/openai-curated-remote/audiogen/*/skills/generate-audio/scripts/save_track.py"))


def codex(model: str, request: str, folder: str) -> list[dict]:
    """one run, and the items it completed"""
    out = subprocess.run(["codex", "exec", "-m", model, "-c", "model_reasoning_effort=low", "--skip-git-repo-check", "--json",
                          "--sandbox", "read-only", "-C", folder, "--", request],
                         stdin=subprocess.DEVNULL, text=True, capture_output=True, timeout=400).stdout
    items = []
    for line in out.splitlines():
        if line.startswith("{"):
            e = json.loads(line)
            if e.get("type") == "item.completed":
                items.append(e["item"])
    return items


def takes(source: str) -> list[pathlib.Path]:
    return sorted((f for f in TAKES.glob(f"{source}-*.wav") if re.fullmatch(rf"{source}-\d+", f.stem)), key=lambda f: int(f.stem.rsplit("-", 1)[1]))


ONE_AT_A_TIME = threading.Lock()


def make(source: str) -> str:
    """one new take. A brief that fails or is refused isn't sent again: read what Codex says of it first"""
    seconds, ask = BRIEFS[source]
    args = {"seconds": seconds, "caption": ask if isinstance(ask, dict) else {"description": ask}, "seed": random.randrange(2**31)}
    with tempfile.TemporaryDirectory() as folder:
        items = codex("gpt-6-luna",
                      "Call the Sound app's tool generate_audio (sound_generate_audio) exactly once with exactly these arguments, unchanged. If its "
                      "answer says the task is pending, call get_audio_result with its ID until it is done. Then answer with the one word done. Read no "
                      "skill, run no command, save and download nothing, and never generate a second time.\n" + json.dumps(args), folder)
        for item in items:
            for link in (item.get("result") or {}).get("content", []) if item.get("type") == "mcp_tool_call" else []:
                if link.get("type") == "resource_link" and link.get("mimeType") == "audio/wav":
                    # (the link is private and short-lived: Codex's own helper takes it from its input, never from a command line)
                    got = subprocess.run(["/usr/bin/python3", "-I", str(SAVE[-1])], input=json.dumps(link) + "\n", text=True, capture_output=True, cwd=folder)
                    if got.returncode:
                        return f"{source}: made but not saved: {got.stderr.strip()[-200:]}"
                    TAKES.mkdir(exist_ok=True)
                    with ONE_AT_A_TIME:  # (the same source can be asked for more than once in a run)
                        have = takes(source)
                        to = TAKES / f"{source}-{int(have[-1].stem.rsplit('-', 1)[1]) + 1 if have else 1}.wav"
                        to.write_bytes((pathlib.Path(folder) / got.stdout.strip()).read_bytes())
                    return f"{source}: {to.name}"
    said = [i.get("text") or json.dumps(i.get("error") or i.get("result"))[:300] for i in items if i.get("type") in ("agent_message", "mcp_tool_call")]
    return f"{source}: nothing made: {said}"


def listen(files: dict[str, pathlib.Path], question: str) -> str:
    """what the hearing model answers about some sound files, under the names it is given for them"""
    with tempfile.TemporaryDirectory() as folder:
        for name, file in files.items():
            subprocess.run(["ffmpeg", "-v", "error", "-y", "-i", str(file), "-af", "adelay=150:all=1,apad=pad_dur=0.35", "-ar", "24000", "-ac", "1",
                            "-c:a", "pcm_s16le", f"{folder}/{name}.wav"], check=True)
        items = codex("gpt-6.3-astra",
                      "Listen to the recordings in this folder yourself with your audio input: read each file as base64 in the node REPL and call await "
                      "nodeRepl.emitAudio(\"data:audio/wav;base64,\" + data). Judge only by ear, not by analysing samples in code. If you can't hear "
                      f"one, say so instead of guessing. The files: {', '.join(n + '.wav' for n in files)}\n\n" + question, folder)
    said = [i["text"] for i in items if i.get("type") == "agent_message"]
    return said[-1] if said else "(no answer)"


def lines(answer: str) -> list[dict]:
    out = []
    for line in answer.splitlines():
        try:
            out.append(json.loads(line.strip().rstrip(",")))
        except json.JSONDecodeError:
            pass
    return [o for o in out if isinstance(o, dict) and "name" in o]


def hear(group: list[str]) -> str:
    files = {f.stem: f for source in group for f in takes(source)}
    briefs = "\n".join(f"- {s}: {BRIEFS[s][1]['description'] if isinstance(BRIEFS[s][1], dict) else BRIEFS[s][1]}" for s in group)
    return listen(files, "Each file is a take made from a brief; the number after the name is the take.\n" + briefs +
                  "\n\nAnswer only with JSON lines, one per recording: {\"name\": \"plug-1\", \"hear\": \"at most 25 words, concrete, flaws "
                  "included: hiss, clicks, a voice, a wrong instrument, more events than asked, harshness; for music the tempo, the key, how steady it is, "
                  "and whether it would wear thin\", \"score\": 1-10 for how well it does what the brief asks}. Be strict and use the whole scale.")


# ---------------------------------------------------------------- cutting

def read(file: pathlib.Path) -> np.ndarray:
    """a sound file as floats, samples by 2 channels, without the rumble under 40 Hz"""
    raw = subprocess.run(["ffmpeg", "-v", "error", "-i", str(file), "-f", "f32le", "-ac", "2", "-ar", str(RATE), "-"], capture_output=True, check=True).stdout
    x = np.frombuffer(raw, np.float32).reshape(-1, 2).astype(float)
    return signal.sosfilt(signal.butter(2, 40, "high", fs=RATE, output="sos"), x, axis=0)


def kept(source: str) -> np.ndarray:
    return read(KEPT / f"{source}.flac")


def weighted(x: np.ndarray) -> np.ndarray:
    """as loud as an ear has it: the two filters of ITU-R BS.1770, at 48 kHz"""
    x = signal.lfilter([1.53512485958697, -2.69169618940638, 1.19839281085285], [1, -1.69065929318241, 0.73248077421585], x, axis=0)
    return signal.lfilter([1, -2, 1], [1, -1.99004745483398, 0.99007225036621], x, axis=0)


def loudness(x: np.ndarray, whole=False) -> float:
    """in dB: its loudest tenth of a second (or, for music and rain, all of it)"""
    p = (weighted(np.pad(x, ((0, RATE // 10), (0, 0)))) ** 2).mean(axis=1)
    if not whole:
        n = RATE // 10
        p = np.convolve(p, np.ones(n) / n, "valid")
    return 10 * np.log10((p.mean() if whole else p.max()) + 1e-12)


def level(x: np.ndarray, loud: float, whole=False) -> np.ndarray:
    x = x * 10 ** ((loud - loudness(x, whole)) / 20)
    peak = np.abs(x).max()
    return np.tanh(x / peak * 1.5) / np.tanh(1.5) * 0.9 if peak > 0.9 else x  # a hard knock is rounded off, not clipped


def fade(x: np.ndarray, into=0.001, out=0.05) -> np.ndarray:
    x = x.copy()
    a, b = int(into * RATE), min(int(out * RATE), len(x))
    x[:a] *= np.linspace(0, 1, a)[:, None]
    x[-b:] *= np.cos(np.linspace(0, np.pi / 2, b))[:, None] ** 2
    return x


def shot(source: str, longest: float, out=0.08, edge=0.04, begin=None) -> np.ndarray:
    """one sound out of a take: from where it starts to be heard, no longer than that, and gone by its end"""
    x = kept(source)
    env = np.abs(x).max(axis=1)
    start = int(begin * RATE) if begin is not None else max(0, int(np.argmax(env > env.max() * edge)) - int(0.003 * RATE))
    return fade(x[start: start + int(longest * RATE)], out=out)


def pitch(x: np.ndarray, near: float) -> float:
    """a single note's pitch in Hz, by its strongest partial, brought into the octave asked for"""
    y = x.mean(axis=1)[int(0.04 * RATE): int(0.7 * RATE)]
    f = np.fft.rfftfreq(1 << 19, 1 / RATE)
    s = np.abs(np.fft.rfft(y * np.hanning(len(y)), 1 << 19))
    # (the partials that count are the note and its octaves)
    score = [s[(f > near * o * 0.9) & (f < near * o * 1.1)].max() for o in (0.5, 1, 2)]
    o = (0.5, 1, 2)[int(np.argmax(score))]
    ok = (f > near * o * 0.9) & (f < near * o * 1.1)
    return float(f[ok][s[ok].argmax()] / o)


def hz(note: str) -> float:
    name, octave = note[:-1], int(note[-1])
    return 440 * 2 ** (("C C# D D# E F F# G G# A A# B".split().index(name) - 9) / 12 + octave - 4)


def faster(x: np.ndarray, ratio: float) -> np.ndarray:
    """played at another speed, so higher or lower too"""
    if ratio > 1:
        x = signal.sosfiltfilt(signal.butter(8, 0.92 / ratio, output="sos"), x, axis=0)
    t = np.arange(0, len(x) - 1, ratio)
    return np.stack([np.interp(t, np.arange(len(x)), x[:, c]) for c in range(2)], axis=1)


class Instrument:
    """one note, played at any pitch by speeding it up or slowing it down"""
    def __init__(self, source: str, note: str):
        self.x = shot(source, 3, out=0.3)
        self.own = pitch(self.x, hz(note))
        print(f"  {source}: {self.own:.1f} Hz, asked for {hz(note):.1f}")

    def __call__(self, note: str, seconds: float, loud=1.0) -> np.ndarray:
        y = faster(self.x, hz(note) / self.own)[: int(seconds * RATE)]
        return fade(y / np.abs(y).max() * loud, out=min(0.25, seconds * 0.4))


def mix(*parts: tuple[float, np.ndarray]) -> np.ndarray:
    """sounds laid over each other, each from its time in seconds"""
    whole = np.zeros((max(int(at * RATE) + len(x) for at, x in parts), 2))
    for at, x in parts:
        s = int(at * RATE)
        whole[s: s + len(x)] += x
    return whole


def unit(x: np.ndarray, loud=1.0) -> np.ndarray:
    return x / np.abs(x).max() * loud


# each sound the app plays and how it is made; a list is variants, and the app takes one at random
def recipes() -> dict:
    marimba, glock = Instrument("marimba", "C4"), Instrument("glock", "C6")  # (C4: an octave below what its brief asks, which is how Codex played it)
    tune = lambda who, apart, notes, long, loud=1.0: [(i * apart, who(n, long, loud)) for i, n in enumerate(notes)]
    return {
        "tap": lambda: shot("tap", 0.12),
        "turn": lambda: [faster(shot("turn", 0.3, out=0.1), 1), faster(shot("turn-b", 0.3, out=0.1), 1.04), faster(shot("turn", 0.3, out=0.1), 0.93), faster(shot("turn", 0.3, out=0.1), 1.08)],
        # one family, of one five-note scale (C D E G A), so nothing jars: up is good; not that one is two low notes going gently down
        "right": lambda: mix(*tune(marimba, 0.1, ["E4", "A4"], 0.9), (0.1, glock("A5", 0.8, 0.25))),
        "wrong": lambda: mix(*tune(marimba, 0.14, ["E4", "C4"], 0.7)),
        "won": lambda: mix(*tune(marimba, 0.1, ["C4", "E4", "G4", "C5"], 1.0, 0.8), *tune(glock, 0.1, ["C5", "E5", "G5", "C6"], 0.9, 0.2),
                           *[(0.48, marimba(n, 1.6, 0.6)) for n in ("C4", "E4", "G4")], (0.48, marimba("E5", 1.4, 0.7)), (0.48, glock("E6", 1.6, 0.35)),
                           (0.5, unit(shot("sparkle", 1.3, out=0.6), 0.14))),
    }


# what each is for (the hearing model is told this), and its level: what the sound it took over from had
PURPOSE = {
    "tap": ("a button on the screen is tapped", -30.5),
    "turn": ("a layer of the cube on the screen turns, over and over", -24.4),
    "right": ("the child did the step right", -21.8),
    "wrong": ("a gentle 'not that one', never a buzzer or a scolding", -24.5),
    "won": ("the whole cube is solved: the longest and happiest sound in the app", -20.0),
}
CONTEXT = ("They're for a polished app that teaches children of 7 to 10 to solve the cube puzzle: big friendly shapes, a smooth plastic cube to turn on the "
           "screen. Its few sounds should be short, warm, tactile and pleasant to hear hundreds of times, all of one family.")


def cut():
    OUT.mkdir(parents=True, exist_ok=True)
    for name, make_it in recipes().items():
        made = make_it()
        made = made if isinstance(made, list) else [made]
        for old in OUT.glob(f"{name}*.wav"):
            old.unlink()
        for i, x in enumerate(made):
            x = level(x, PURPOSE[name][1])
            wavfile.write(OUT / (f"{name}.wav" if len(made) == 1 else f"{name}_{i}.wav"), RATE, (x.mean(axis=1) * 32767).round().astype(np.int16))
        print(f"{name}: " + ", ".join(f"{len(x) / RATE:.2f} s" for x in made))


def compare(other: pathlib.Path, names: list[str]):
    """each sound against the other folder's, under names that don't tell which is whose"""
    names = names or list(PURPOSE)
    chance = random.Random(17)

    def group(some: list[str]):
        files, whose, ask = {}, {}, []
        for name in some:
            two = [("new", f) for f in sorted(OUT.glob(f"{name}.wav")) + sorted(OUT.glob(f"{name}_*.wav"))[:1]] + [("other", f) for f in sorted(other.glob(f"{name}*.wav")) if re.fullmatch(rf"{name}([_-]\w+)?", f.stem)]
            chance.shuffle(two)
            for letter, (who, f) in zip("abcdef", two):
                files[f"{name}-{letter}"], whose[f"{name}-{letter}"] = f, who + ("" if f.stem == name else " " + f.stem)
            ask.append(f"- {name} ({', '.join(f'{name}-{l}' for l, _ in zip('abcdef', two))}): {PURPOSE[name][0]}")
        answer = listen(files, CONTEXT + " For every purpose there are candidates in random order:\n" + "\n".join(ask) +
                        "\n\nAnswer only with JSON lines, one per recording: {\"name\": \"place-a\", \"hear\": \"at most 14 words, concrete, flaws included\", "
                        "\"score\": 1-10 for this purpose}. Be strict and use the whole scale.")
        return [(l["name"].replace(".wav", ""), whose.get(l["name"].replace(".wav", ""), "?"), l.get("score"), l.get("hear")) for l in lines(answer)]
    with ThreadPoolExecutor(4) as pool:
        for some in pool.map(group, [names[i::4] for i in range(min(4, len(names)))]):
            for name, who, score, said in sorted(some, key=lambda r: (r[0].rsplit("-", 1)[0], r[1])):
                print(f"{name.rsplit('-', 1)[0]:9} {who:14} {score:>2}  {said}", flush=True)


if __name__ == "__main__":
    what, args = (sys.argv + [""])[1], sys.argv[2:]
    if what in ("make", "hear"):
        unknown = [a for a in args if a not in BRIEFS]
        if unknown or not args:
            sys.exit(f"which of: {', '.join(BRIEFS)}?")
    if what == "make":
        with ThreadPoolExecutor(6) as pool:
            for line in pool.map(make, args):
                print(line, flush=True)
    elif what == "hear":
        groups = [args[i::4] for i in range(min(4, len(args)))]
        with ThreadPoolExecutor(4) as pool:
            for answer in pool.map(hear, groups):
                for l in lines(answer) or [{"name": "?", "score": 0, "hear": answer}]:
                    print(f"{l['name']:12} {l.get('score'):>2}  {l.get('hear')}", flush=True)
    elif what == "keep":
        source, take, as_ = (args + args[:1])[:3]
        KEPT.mkdir(exist_ok=True)
        subprocess.run(["ffmpeg", "-v", "error", "-y", "-i", str(TAKES / f"{source}-{take}.wav"), "-c:a", "flac", "-compression_level", "12", str(KEPT / f"{as_}.flac")], check=True)
    elif what == "cut":
        cut()
    elif what == "compare":
        compare(pathlib.Path(args[0]), args[1:])
    else:
        sys.exit(__doc__)
