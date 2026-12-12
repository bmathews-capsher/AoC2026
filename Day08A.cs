namespace AOC2026
{
        //13461 - low
        public class Day08A
        {
                public void Solve(List<string> data)
                {
                        string seed = data[0].Split(" ")[1];
                        int start = int.Parse(data[1].Split(" ")[2]);
                        int length = int.Parse(data[2].Split(" ")[2]);

                        string generated = seed;
                        for (int i = 0; generated.Length < start + length; i++)
                        {
                                string suffix = generated.Substring(i, i + 1);

                                generated += new String(suffix.Reverse().ToArray());
                        }

                        string answer = generated.Substring(start - 1, length);
                        Console.WriteLine(answer);
                }
        }
}