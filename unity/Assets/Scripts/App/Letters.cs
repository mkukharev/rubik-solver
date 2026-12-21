using System;
using System.Collections.Generic;
using Cubewise.Cube;
using TMPro;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace Cubewise
{
    /* Chinese, Japanese and Korean are written with a font of their own that comes with the app (Alphabet), put behind
       the app's font: that one still writes the turn letters and the numbers. Only the language spoken is loaded.
       The phone's own font isn't used: an iPhone keeps its Chinese one in a form only Apple's programs can draw, and
       could do the same with the others. */
    public static class Letters
    {
        static string Name(string language, bool heavy) => $"CubewiseSans-{language}-{(heavy ? "Bold" : "Medium")}";
        static Font File(string language, bool heavy) => Resources.Load<Font>("Fonts/" + Name(language, heavy));

        /* has the app this language's font? Where it hasn't, it speaks English (Words asks) */
        public static bool Can(string language) => File(language, false) && File(language, true);

        /* the app's font, with the language's own behind it for the letters it lacks */
        public static TMP_FontAsset Lend(TMP_FontAsset font, bool heavy)
        {
            if (!font || !Alphabet.EastAsian(Words.Language)) return font;
            try
            {
                /* drawn as they're needed, a page's letters at a time */
                var behind = TMP_FontAsset.CreateFontAsset(File(Words.Language, heavy), 64, 6, GlyphRenderMode.SDFAA, 2048, 2048);
                behind.name = Name(Words.Language, heavy);
                /* the font asks for more room above and below a line than its letters fill, which would push the
                   lines of a page apart: it's given what the letters take, a square on the line */
                var face = behind.faceInfo;
                face.ascentLine = 0.88f * face.pointSize; face.descentLine = -0.12f * face.pointSize; face.lineHeight = face.pointSize;
                behind.faceInfo = face;
                font.fallbackFontAssetTable = new List<TMP_FontAsset> { behind };
                Debug.Log("[Cubewise] font " + behind.name);
            }
            catch (Exception error) { Debug.LogWarning("[Cubewise] no font: " + error.Message); }
            return font;
        }
    }
}
