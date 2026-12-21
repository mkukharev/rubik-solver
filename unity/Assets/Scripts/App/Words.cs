using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Cubewise.Cube;
using UnityEngine;

namespace Cubewise
{
    /* Every line the app says, from Resources/Text. English is en.txt; another language is another file there with the
       same names (de.txt, es.txt), and the phone's own language picks it. English lies underneath, so a line a
       translation lacks is said in English and not left out. */
    public static class Words
    {
        static Dictionary<string, string> lines;
        static string language = "en";
        /* the file in use: "en" */
        public static string Language { get { if (lines == null) Load(); return language; } }
        /* A development build with a file called long in its folder says every line half as long again, with letters
           English doesn't have: how a page will look in a language with longer words, before there's a translation. */
        public static bool Stretch;

        /* The languages there may be a file for. The app's font writes Latin and Cyrillic letters; Chinese, Japanese and
           Korean are written with the phone's own (Letters). Greek, Arabic, Hebrew, Hindi and Thai can't be written yet. */
        static readonly Dictionary<SystemLanguage, string> files = new Dictionary<SystemLanguage, string>
        {
            { SystemLanguage.English, "en" }, { SystemLanguage.Spanish, "es" }, { SystemLanguage.German, "de" }, { SystemLanguage.French, "fr" },
            { SystemLanguage.Portuguese, "pt" }, { SystemLanguage.Italian, "it" }, { SystemLanguage.Dutch, "nl" }, { SystemLanguage.Polish, "pl" },
            { SystemLanguage.Russian, "ru" }, { SystemLanguage.Ukrainian, "uk" }, { SystemLanguage.Turkish, "tr" }, { SystemLanguage.Vietnamese, "vi" },
            { SystemLanguage.Swedish, "sv" }, { SystemLanguage.Danish, "da" }, { SystemLanguage.Norwegian, "nb" }, { SystemLanguage.Finnish, "fi" },
            { SystemLanguage.Czech, "cs" }, { SystemLanguage.Hungarian, "hu" }, { SystemLanguage.Romanian, "ro" }, { SystemLanguage.Indonesian, "id" },
            { SystemLanguage.Chinese, "zh-Hans" }, { SystemLanguage.ChineseSimplified, "zh-Hans" }, { SystemLanguage.ChineseTraditional, "zh-Hant" },
            { SystemLanguage.Japanese, "ja" }, { SystemLanguage.Korean, "ko" }
        };

        static void Load()
        {
            lines = new Dictionary<string, string>();
            Read("en");
            /* a language the app has no letters for is not begun: better English than empty keys */
            if (files.TryGetValue(Application.systemLanguage, out var own) && own != "en" && (!Alphabet.EastAsian(own) || Letters.Can(own)) && Read(own)) language = own;
        }

        static bool Read(string language)
        {
            var file = Resources.Load<TextAsset>("Text/" + language);
            if (!file) return false;
            foreach (var line in file.text.Split('\n'))
            {
                int equals = line.IndexOf(" = ", StringComparison.Ordinal);
                if (equals > 0 && line[0] != '#') lines[line.Substring(0, equals)] = line.Substring(equals + 3).Trim();
            }
            return true;
        }

        static bool Has(string name)
        {
            if (lines == null) Load();
            return lines.ContainsKey(name);
        }

        public static string Say(string name, params object[] gaps)
        {
            if (lines == null) Load();
            if (!lines.TryGetValue(name, out var line)) { Debug.LogError("[Cubewise] no line " + name); return name; }
            if (gaps.Length > 0) line = string.Format(line, gaps);
            return Phrases(Stretch ? line + " " + "ñöü éàç ßøå ìêï ůžš ãõł ğşı čřě ąęć äëÿ".Substring(0, Mathf.Min(39, Mathf.CeilToInt(line.Length * 0.5f))) : line);
        }

        /* Japanese for a child is written with a space between its phrases, as a first reader has it, and a line is
           broken at one, never inside a word. Only short runs are kept whole: a grown-up's line has no spaces, and breaks
           anywhere, as Japanese does. */
        static string Phrases(string line)
        {
            if (language != "ja" || line.IndexOf(' ') < 0) return line;
            return string.Join(" ", line.Split(' ').Select(run => run.Length == 0 || run.Contains("<nobr>") || Regex.Replace(run, "<[^>]+>", "").Length > 12 ? run : "<nobr>" + run + "</nobr>"));
        }

        /* the day as the language writes it: its own names for the months, and its own order */
        public static string Day(DateTime day) => Say("date", day.Day, Say("month." + day.Month), day.Year);

        /* A colour to fill a line's gap with. A language whose words change with their place in the sentence writes the
           gap as {0:form} and adds a line colour.green.form with the word as it's said there; a plain {0} is the
           colour's plain name. */
        sealed class Named : IFormattable
        {
            public Colour Colour;
            public string ToString(string form, IFormatProvider provider) => Of(Colour, form);
            public override string ToString() => Of(Colour);
        }

        public static object Name(Colour colour) => new Named { Colour = colour };

        /* a colour's name in its colour, dark enough to read on a white card, or light enough on a dark one */
        public static string Of(Colour colour, string form = null)
        {
            string shade = (Ui.Night ? new[] { "ffd60a", "ff9a3d", "3fd983", "e3eaee", "ff6b78", "6ea8ff" } : new[] { "b38600", "e06000", "00843e", "6f8089", "cf1027", "1259c3" })[(int)colour];
            string name = "colour." + colour.ToString().ToLowerInvariant();
            return $"<color=#{shade}><b>{Say(!string.IsNullOrEmpty(form) && Has(name + "." + form) ? name + "." + form : name)}</b></color>";
        }

        public static string Of(Step step) => Say("step." + step.Say, step.Colours.Select(Name).ToArray());
    }
}
