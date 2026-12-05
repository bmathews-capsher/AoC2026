namespace AOC2026
{
        public class Day03A
        {
                public void Solve(List<string> data)
                {
                        int count = 0;
                        for (int y = 0; y < data.Count; y++)
                        {
                                string row = data[y];
                                for (int x = 0; x < row.Length; x++)
                                {
                                        count += CountSquares((x, y), data);
                                }
                        }

                        Console.WriteLine(count);
                }

                private int CountSquares((int x, int y) topLeft, List<string> data)
                {
                        if (data[topLeft.y][topLeft.x] != '#') return 0;

                        int count = 0;
                        for (int size = 1; size < data.Count - topLeft.y && size < data.Count - topLeft.x; size++)
                        {
                                if (CheckSquare(size, topLeft, data)) count++;
                        }

                        return count;
                }

                private bool CheckSquare(int size, (int x, int y) topLeft, List<string> data)
                {
                        return data[topLeft.y + size][topLeft.x] == '#' &&
                                data[topLeft.y][topLeft.x + size] == '#' &&
                                data[topLeft.y + size][topLeft.x + size] == '#';
                }
        }
}