namespace AOC2026
{
        //13461 - low
        public class Day05A
        {
                public void Solve(List<string> data)
                {
                        HashSet<int> result = new();
                        result.Add(0);

                        HashSet<int> output1 = ComputeAll(result);

                        output1.ExceptWith(result);
                        result.UnionWith(output1);

                        HashSet<int> output2 = ComputeAll(output1);

                        output2.ExceptWith(result);
                        result.UnionWith(output2);

                        HashSet<int> output3 = ComputeAll(output2);

                        result.UnionWith(output3);

                        Console.WriteLine(result.Sum());
                }

                private HashSet<int> ComputeAll(HashSet<int> input)
                {
                        HashSet<int> result = new();
                        foreach (int val in input)
                        {
                                //[*6]
                                result.Add(val * 6);

                                //[1->9]
                                result.Add(ReplaceDigit(val, 1, 9));

                                //[9]
                                result.Add((val * 10) + 9);

                                //[3]
                                result.Add((val * 10) + 3);

                                //[0->4]
                                result.Add(ReplaceDigit(val, 0, 4));

                                //[oct]
                                result.Add(Oct(val));

                                //[bksp]
                                result.Add(val / 10);

                                //[/3]
                                result.Add(val / 3);

                                //[*5]
                                result.Add(val * 5);
                        }

                        return result;
                }

                private HashSet<int> TestComputeAll(HashSet<int> input)
                {
                        HashSet<int> result = new();
                        foreach (int val in input)
                        {

                                //[9]
                                result.Add((val * 10) + 9);

                                //[*9]
                                result.Add(val * 9);

                                //[/2]
                                result.Add(val / 2);

                                //[1->9]
                                result.Add(ReplaceDigit(val, 1, 9));

                                //[oct]
                                result.Add(Oct(val));

                                //[bksp]
                                result.Add(val / 10);
                        }

                        return result;
                }

                private int ReplaceDigit(int val, int from, int to)
                {
                        if (val == 0 && from == 0) return to;

                        int result = 0;
                        int place = 1;

                        while (val > 0)
                        {
                                int digit = val % 10;
                                if (digit == from) digit = to;
                                result = result + (digit * place);
                                place *= 10;
                                val = val / 10;
                        }

                        return result;
                }

                private int Oct(int val)
                {
                        int result = 0;
                        int place = 1;

                        while (val > 0)
                        {
                                int digit = val % 8;
                                result = result + (digit * place);
                                place *= 10;
                                val = val / 8;
                        }

                        return result;
                }
        }
}