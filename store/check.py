# Reads the shops' texts (store/text/<language>.txt), checks each against what the shops allow, and writes them out
# in the folders the upload tools read (fastlane's layout): store/apple/<locale>/*.txt and store/google/<locale>/*.txt.
#   python3 store/check.py            every language
#   python3 store/check.py de         one
import pathlib, sys

here = pathlib.Path(__file__).parent
# the most letters each may have: Apple's name, subtitle, promotional text and keywords; Google's title and short
# description; what's new (Google's limit, Apple allows 4000); and the long description both take
most = {"name": 30, "subtitle": 30, "title": 30, "promo": 170, "short": 80, "keywords": 100, "description": 4000, "notes": 500,
        # each cube's purchase as Apple's own sheet shows it: its name and what it does
        "three": 30, "three about": 45, "two": 30, "two about": 45}
apple = {"en": "en-US", "de": "de-DE", "es": "es-ES", "fr": "fr-FR", "it": "it", "pt": "pt-BR", "ru": "ru", "ja": "ja", "ko": "ko", "zh-Hans": "zh-Hans", "zh-Hant": "zh-Hant"}
# the app's pages on Redium's site (22 Dec 2026), the same in every language; Google takes its addresses and the
# support email in the Play Console, not from these folders
addresses = {"privacy_url": "https://redium.co.nz/daisycube/privacy/", "support_url": "https://redium.co.nz/daisycube/support/",
             "marketing_url": "https://redium.co.nz/daisycube/"}
google = {"en": "en-US", "de": "de-DE", "es": "es-ES", "fr": "fr-FR", "it": "it-IT", "pt": "pt-BR", "ru": "ru-RU", "ja": "ja-JP", "ko": "ko-KR", "zh-Hans": "zh-CN", "zh-Hant": "zh-TW"}

def read(language):
    parts, name = {}, None
    for line in (here / "text" / f"{language}.txt").read_text().split("\n"):
        if line.startswith("# "): name = line[2:].strip(); parts[name] = []
        elif name: parts[name].append(line)
    return {name: "\n".join(lines).strip() for name, lines in parts.items()}

def check(language):
    parts, wrong = read(language), []
    english = read("en")
    for name in english:
        if not parts.get(name): wrong.append(f"{name} is missing")
    for name, limit in most.items():
        if len(parts.get(name, "")) > limit: wrong.append(f"{name} has {len(parts[name])} letters, {limit} allowed")
    if len(parts.get("captions", "").split("\n")) != len(english["captions"].split("\n")): wrong.append("captions: not one for each picture")
    if "\n" in parts.get("name", "") + parts.get("subtitle", "") + parts.get("title", "") + parts.get("short", "") + parts.get("keywords", "") + "".join(parts.get(name, "") for name in ("three", "three about", "two", "two about")): wrong.append("a one-line text has more than one line")
    if "rubik" in " ".join(parts.values()).lower() or "рубик" in " ".join(parts.values()).lower() or "ルービック" in " ".join(parts.values()) or "루빅" in " ".join(parts.values()) or "鲁比克" in " ".join(parts.values()) or "魯比克" in " ".join(parts.values()): wrong.append("it names someone's trade mark")
    app = [line.split(" = ", 1)[1] for line in (here.parent / f"unity/Assets/Resources/Text/{language}.txt").read_text().split("\n") if line.startswith("app.name = ")][0]
    if parts.get("name") != app: wrong.append(f"name is {parts.get('name')!r}, the app says {app!r}")
    return parts, wrong

def write(language, parts):
    for folder, files in ((here / "apple" / apple[language], {"name": "name", "subtitle": "subtitle", "promotional_text": "promo", "keywords": "keywords", "description": "description", "release_notes": "notes"}),
                          (here / "google" / google[language], {"title": "title", "short_description": "short", "full_description": "description",
                              # what's new, for every version that has no file named after its own number
                              "changelogs/default": "notes"})):
        folder.mkdir(parents=True, exist_ok=True)
        for file, name in files.items():
            place = folder / f"{file}.txt"
            place.parent.mkdir(exist_ok=True)
            place.write_text(parts[name] + "\n")
    for file, address in addresses.items(): (here / "apple" / apple[language] / f"{file}.txt").write_text(address + "\n")

if __name__ == "__main__":
    failed = False
    for language in sys.argv[1:] or sorted(apple):
        if not (here / "text" / f"{language}.txt").exists(): print(f"{language}: no text yet"); failed = True; continue
        parts, wrong = check(language)
        print(f"{language}: " + ("fine: " + ", ".join(f"{name} {len(parts[name])}/{limit}" for name, limit in most.items() if name not in ("description", "notes")) + f", description {len(parts['description'])}" if not wrong else "; ".join(wrong)))
        if wrong: failed = True
        else: write(language, parts)
    sys.exit(1 if failed else 0)
