using System;

namespace Cubewise.Cube
{
    /* Which font writes what. Chinese, Japanese and Korean have thousands of letters, so each has a font of its own
       holding only the letters its text uses (scripts/fonts.py); everything else is written by the app's one font. */
    public static class Alphabet
    {
        public static readonly string[] EastAsianLanguages = { "zh-Hans", "zh-Hant", "ja", "ko" };

        /* is this language written with a font of its own? */
        public static bool EastAsian(string language) => Array.IndexOf(EastAsianLanguages, language) >= 0;
        /* is this letter one that font writes, not the app's? (Korean's parts, then everything from Chinese on) */
        public static bool EastAsian(char letter) => letter >= 0x1100 && letter <= 0x11ff || letter >= 0x2e80;
    }
}
