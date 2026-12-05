namespace AOC2026
{
        public class Day04A
        {
                public void Solve(List<string> data)
                {
                        int count = 0;
                        foreach (string line in data)
                        {
                                count += ComputeMinInst(line);
                        }

                        Console.WriteLine(count);
                }

                private int ComputeMinInst(string code)
                {
                        for (int len = 1; len <= code.Length; len++)
                        {
                                if (IsValid(len, code)) return len;
                        }

                        throw new Exception();
                }

                private bool IsValid(int length, string code)
                {
                        char[] locked = new char[length];

                        for (int i = 0; i < code.Length; i++)
                        {
                                if (code[i] == '?') continue;

                                int pos = i % length;

                                if (locked[pos] != 0 && locked[pos] != code[i]) return false;

                                locked[pos] = code[i];
                        }

                        return true;
                }
        }
}