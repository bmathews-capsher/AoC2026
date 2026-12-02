namespace AOC2026
{
        public class Day01B
        {
                public void Solve(List<string> data)
                {
                        Dictionary<string, int> counts = new();

                        foreach (string id in data)
                        {
                                if (!counts.TryAdd(id, 1)) counts[id]++;
                        }


                        (string id, int count) first = ("", int.MaxValue);
                        (string id, int count) second = ("", int.MaxValue);
                        (string id, int count) third = ("", int.MaxValue);
                        foreach (KeyValuePair<string, int> count in counts)
                        {
                                if (count.Value < first.count)
                                {
                                        third.id = second.id;
                                        third.count = second.count;
                                        second.id = first.id;
                                        second.count = first.count;
                                        first.id = count.Key;
                                        first.count = count.Value;
                                }
                                else if (count.Value < second.count)
                                {
                                        third.id = second.id;
                                        third.count = second.count;
                                        second.id = count.Key;
                                        second.count = count.Value;
                                }
                                else if (count.Value < third.count)
                                {
                                        third.id = count.Key;
                                        third.count = count.Value;
                                }
                        }

                        Console.WriteLine(int.Parse(first.id) * int.Parse(second.id) * int.Parse(third.id));
                }
        }
}