namespace AOC2026
{
        public class Day08B
        {
                const double EPSILON = 0.0000001;

                public void Solve(List<string> data)
                {
                        string seed = data[0].Split(" ")[1];
                        long start = int.Parse(data[1].Split(" ")[2]) + 100000000000000L;
                        int length = int.Parse(data[2].Split(" ")[2]);

                        string result = "";
                        for (long i = start - 1; i < start + length - 1; i++)
                        {
                                int index = ComputeLandingPositions(i, seed.Length);

                                result += seed[index];
                        }

                        Console.WriteLine(result);
                }

                private int ComputeLandingPositions(long index, int startLength)
                {
                        while (index >= startLength)
                        {
                                //compute index for the triangular number
                                long triIndex = index - startLength + 1;

                                //compute the triangular number we came from
                                double fromTri = Math.Round(Math.Sqrt(triIndex * 2));
                                long niceFromTri = (long)(fromTri + EPSILON);

                                //compute max using triangular number formula
                                long triMaxIndex = (((niceFromTri + 1) * niceFromTri) / 2);

                                //compute offset within tri region
                                long offset = triMaxIndex - triIndex;

                                //convert back to index
                                index = niceFromTri + offset - 1;
                        }
                        return (int)index;
                }
        }
}