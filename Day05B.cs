namespace AOC2026
{
        //13461 - low
        public class Day05B
        {
                public void Solve(List<string> data)
                {
                        HashSet<long> result = new();
                        result.Add(0);

                        HashSet<long> output = new();
                        output.UnionWith(result);

                        while (true)
                        {
                                output = ComputeAll(output);

                                output.ExceptWith(result);

                                if (output.Count == 0) break;

                                result.UnionWith(output);
                        }

                        Console.WriteLine(result.Sum());
                }

                private HashSet<long> ComputeAll(HashSet<long> input)
                {
                        HashSet<long> result = new();
                        foreach (long val in input)
                        {
                                //[*6]
                                result.Add(TooBig(val * 6));

                                //[1->9]
                                result.Add(TooBig(ReplaceDigit(val, 1, 9)));

                                //[9]
                                result.Add(TooBig((val * 10) + 9));

                                //[3]
                                result.Add(TooBig((val * 10) + 3));

                                //[0->4]
                                result.Add(TooBig(ReplaceDigit(val, 0, 4)));

                                //[oct]
                                result.Add(TooBig(Oct(val)));

                                //[bksp]
                                result.Add(TooBig(val / 10));

                                //[/3]
                                result.Add(TooBig(val / 3));

                                //[*5]
                                result.Add(TooBig(val * 5));
                        }

                        return result;
                }

                private HashSet<long> TestComputeAll(HashSet<long> input)
                {
                        HashSet<long> result = new();
                        foreach (long val in input)
                        {

                                //[9]
                                result.Add(TooBig((val * 10) + 9));

                                //[*9]
                                result.Add(TooBig(val * 9));

                                //[/2]
                                result.Add(TooBig(val / 2));

                                //[1->9]
                                result.Add(TooBig(ReplaceDigit(val, 1, 9)));

                                //[oct]
                                result.Add(TooBig(Oct(val)));

                                //[bksp]
                                result.Add(TooBig(val / 10));
                        }

                        return result;
                }

                private long TooBig(long val)
                {
                        //hack - we know 0 is in the output every time, so this will exclude it
                        if ((val % 10000) != val) return 0;
                        return val;
                }

                private long ReplaceDigit(long val, long from, long to)
                {
                        if (val == 0 && from == 0) return to;

                        long result = 0;
                        int place = 1;

                        while (val > 0)
                        {
                                long digit = val % 10;
                                if (digit == from) digit = to;
                                result = result + (digit * place);
                                place *= 10;
                                val = val / 10;
                        }

                        return result;
                }

                private long Oct(long val)
                {
                        long result = 0;
                        int place = 1;

                        while (val > 0)
                        {
                                long digit = val % 8;
                                result = result + (digit * place);
                                place *= 10;
                                val = val / 8;
                        }

                        return result;
                }
        }
}