namespace AOC2026
{
        public class Day03B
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
                        if (!IsTree(topLeft, data)) return 0;

                        int count = 0;
                        for (int x = topLeft.x + 1; x < data.Count; x++)
                        {
                                for (int y = topLeft.y; y < data.Count; y++)
                                {
                                        (int x, int y) topRight = (x, y);
                                        if (!IsTree(topRight, data)) continue;

                                        int offsetX = topRight.x - topLeft.x;
                                        int offsetY = topRight.y - topLeft.y;

                                        (int x, int y) bottomRight = (topRight.x - offsetY, topRight.y + offsetX);
                                        if (!IsInBounds(bottomRight, data.Count)) continue;
                                        if (!IsTree(bottomRight, data)) continue;

                                        (int x, int y) bottomLeft = (bottomRight.x - offsetX, bottomRight.y - offsetY);
                                        if (!IsInBounds(bottomLeft, data.Count)) continue;
                                        if (!IsTree(bottomLeft, data)) continue;

                                        count++;
                                }
                        }

                        return count;
                }

                private bool IsTree((int x, int y) position, List<string> data)
                {
                        return data[position.y][position.x] == '#';
                }

                private bool IsInBounds((int x, int y) position, int max)
                {
                        return position.x >= 0 &&
                                position.x < max &&
                                position.y >= 0 &&
                                position.y < max;
                }
        }
}