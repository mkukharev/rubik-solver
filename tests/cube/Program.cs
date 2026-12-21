using System;
using System.Diagnostics;
using System.Linq;
using System.Reflection;

namespace Cubewise.Tests
{
    /* Runs every public method of every class ending in Tests; a word after the command picks those that hold it. */
    static class Program
    {
        static int Main(string[] words)
        {
            int passed = 0, failed = 0;
            foreach (var type in Assembly.GetExecutingAssembly().GetTypes().Where(type => type.Name.EndsWith("Tests")))
                foreach (var test in type.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly))
                {
                    if (words.Length > 0 && !(type.Name + "." + test.Name).Contains(words[0])) continue;
                    var watch = Stopwatch.StartNew();
                    try { test.Invoke(null, null); passed++; Console.WriteLine($"ok    {type.Name}.{test.Name} ({watch.ElapsedMilliseconds} ms)"); }
                    catch (TargetInvocationException error) { failed++; Console.WriteLine($"FAIL  {type.Name}.{test.Name}: {error.InnerException}"); }
                }
            Console.WriteLine($"{passed} passed, {failed} failed");
            return failed == 0 ? 0 : 1;
        }
    }

    static class Check
    {
        public static void True(bool so, string otherwise) { if (!so) throw new Exception(otherwise); }
        public static void Same<T>(T wanted, T got, string what) { if (!Equals(wanted, got)) throw new Exception($"{what}: wanted {wanted}, got {got}"); }
    }
}
