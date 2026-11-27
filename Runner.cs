using System.Diagnostics;
using System.Reflection;

namespace AOC2026
{
        public class Runner
        {
                public static void Run(string day, bool firstPart, string testFile = "")
                {
                        if (string.IsNullOrEmpty(testFile))
                        {
                                if (firstPart) testFile = "A";
                                else testFile = "B";
                        }

                        Assembly assembly = Assembly.GetExecutingAssembly();
                        string part = firstPart ? "A" : "B";
                        string typeName = "AOC2026.Day" + day + part;
#pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
                        object dayInstance = assembly.CreateInstance(typeName);
#pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.


#pragma warning disable CS8602 // Dereference of a possibly null reference.
#pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
                        MethodInfo m = assembly.GetType(typeName).GetMethod("Solve");
#pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                        Stopwatch stopwatch = new();
                        stopwatch.Start();
                        List<string> data = new(File.ReadAllLines("Input\\Day" + day + testFile + ".txt"));
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        m.Invoke(dayInstance, [data]);
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                        stopwatch.Stop();

                        Console.WriteLine("Elapsed Time: " + stopwatch.Elapsed);
                }
        }
}