namespace AOC2026
{
        public class Day02A
        {
                public void Solve(List<string> data)
                {
                        Dictionary<char, int> indices = new();
                        indices['r'] = 0;
                        indices['o'] = 1;
                        indices['y'] = 2;
                        indices['g'] = 3;
                        indices['b'] = 4;
                        indices['v'] = 5;

                        int curr = 0;
                        int total = 0;
                        foreach (char c in data[0])
                        {
                                int index = indices[c];

                                if (index <= curr) total += 6;

                                curr = index;
                        }

                        total += curr;

                        Console.WriteLine(total);
                }
        }
}