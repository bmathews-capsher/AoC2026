namespace AOC2026
{
        public class Day02B
        {
                public void Solve(List<string> data)
                {
                        Dictionary<char, int> counts = new();
                        counts['r'] = 0;
                        counts['o'] = 0;
                        counts['y'] = 0;
                        counts['g'] = 0;
                        counts['b'] = 0;
                        counts['v'] = 0;

                        foreach (char c in data[0])
                        {
                                counts[c]++;
                        }

                        int total = 0;
                        total += counts['r'] * 6;
                        total += counts['o'] * 6;
                        total += counts['y'] * 6;
                        total += counts['g'] * 6;
                        total += counts['b'] * 6;
                        total += counts['v'] * 6;

                        if (counts['o'] > 0) total -= 5;
                        else if (counts['y'] > 0) total -= 4;
                        else if (counts['g'] > 0) total -= 3;
                        else if (counts['b'] > 0) total -= 2;
                        else if (counts['v'] > 0) total -= 1;

                        Console.WriteLine(total);
                }
        }
}