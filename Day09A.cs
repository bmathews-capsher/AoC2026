namespace AOC2026
{
        public class Day09A
        {
                private enum CONNECTION
                {
                        AVAILABLE, CONNECTED, OBSTRUCTED
                }

                public void Solve(List<string> data)
                {
                        char[,] board = new char[data.Count, data[0].Length];

                        for (int i = 0; i < data.Count; i++)
                        {
                                for (int j = 0; j < data[i].Length; j++)
                                {
                                        board[i, j] = data[i][j];
                                }
                        }

                        int countChanges = 0;

                        do
                        {
                                countChanges = 0;

                                for (int i = 0; i < board.GetLength(0); i++)
                                {
                                        for (int j = 0; j < board.GetLength(1); j++)
                                        {
                                                if (Update(i, j, board)) countChanges++;
                                        }
                                }

                        } while (countChanges != 0);


                        long cost = 0;

                        for (int y = 0; y < board.GetLength(0); y++)
                        {
                                for (int x = 0; x < board.GetLength(1); x++)
                                {
                                        long currCost = 0;
                                        switch (board[y, x])
                                        {
                                                case '|':
                                                        currCost = 2;
                                                        break;
                                                case '-':
                                                        currCost = 3;
                                                        break;
                                                case 'F':
                                                        currCost = 5;
                                                        break;
                                                case '7':
                                                        currCost = 7;
                                                        break;
                                                case 'L':
                                                        currCost = 11;
                                                        break;
                                                case 'J':
                                                        currCost = 13;
                                                        break;
                                        }

                                        cost += (1 + y + (x * 1000)) * currCost;
                                }
                        }

                        Console.WriteLine(cost);
                }

                private bool Update(int y, int x, char[,] board)
                {
                        if (board[y, x] != '.') return false;

                        CONNECTION up = GetUpConn(y, x, board);
                        CONNECTION right = GetRightConn(y, x, board);
                        CONNECTION down = GetDownConn(y, x, board);
                        CONNECTION left = GetLeftConn(y, x, board);

                        if (TryConnection(up, right, down, left, y, x, board)) return true;
                        if (TryPossibleConnection(up, right, down, left, y, x, board)) return true;

                        return false;
                }

                private bool TryConnection(CONNECTION up, CONNECTION right, CONNECTION down, CONNECTION left,
                                                int y, int x, char[,] board)
                {
                        int connCount = 0;
                        if (up == CONNECTION.CONNECTED) connCount++;
                        if (right == CONNECTION.CONNECTED) connCount++;
                        if (down == CONNECTION.CONNECTED) connCount++;
                        if (left == CONNECTION.CONNECTED) connCount++;

                        if (connCount != 2) return false;

                        if (up == CONNECTION.CONNECTED && right == CONNECTION.CONNECTED)
                        {
                                board[y, x] = 'L';
                        }
                        else if (up == CONNECTION.CONNECTED && down == CONNECTION.CONNECTED)
                        {
                                board[y, x] = '|';
                        }
                        else if (up == CONNECTION.CONNECTED && left == CONNECTION.CONNECTED)
                        {
                                board[y, x] = 'J';
                        }
                        else if (right == CONNECTION.CONNECTED && down == CONNECTION.CONNECTED)
                        {
                                board[y, x] = 'F';
                        }
                        else if (right == CONNECTION.CONNECTED && left == CONNECTION.CONNECTED)
                        {
                                board[y, x] = '-';
                        }
                        else if (down == CONNECTION.CONNECTED && left == CONNECTION.CONNECTED)
                        {
                                board[y, x] = '7';
                        }
                        else
                        {
                                //missed connection type
                                throw new Exception();
                        }

                        return true;
                }

                private bool TryPossibleConnection(CONNECTION up, CONNECTION right, CONNECTION down, CONNECTION left,
                                                int y, int x, char[,] board)
                {

                        int possibleCount = 0;
                        if (IsPossible(up)) possibleCount++;
                        if (IsPossible(right)) possibleCount++;
                        if (IsPossible(down)) possibleCount++;
                        if (IsPossible(left)) possibleCount++;

                        if (possibleCount != 2) return false;

                        if (IsPossible(up) && IsPossible(right))
                        {
                                board[y, x] = 'L';
                        }
                        else if (IsPossible(up) && IsPossible(down))
                        {
                                board[y, x] = '|';
                        }
                        else if (IsPossible(up) && IsPossible(left))
                        {
                                board[y, x] = 'J';
                        }
                        else if (IsPossible(right) && IsPossible(down))
                        {
                                board[y, x] = 'F';
                        }
                        else if (IsPossible(right) && IsPossible(left))
                        {
                                board[y, x] = '-';
                        }
                        else if (IsPossible(down) && IsPossible(left))
                        {
                                board[y, x] = '7';
                        }
                        else
                        {
                                //missed connection type
                                throw new Exception();
                        }

                        return true;
                }

                private bool IsPossible(CONNECTION conn)
                {
                        return conn != CONNECTION.OBSTRUCTED;
                }

                private CONNECTION GetUpConn(int y, int x, char[,] board)
                {
                        if (y <= 0) return CONNECTION.OBSTRUCTED;

                        switch (board[y - 1, x])
                        {
                                case '.':
                                        return CONNECTION.AVAILABLE;
                                case '|':
                                case 'F':
                                case '7':
                                        return CONNECTION.CONNECTED;
                                case '#':
                                case '-':
                                case 'L':
                                case 'J':
                                        return CONNECTION.OBSTRUCTED;

                        }

                        throw new Exception();
                }

                private CONNECTION GetRightConn(int y, int x, char[,] board)
                {
                        if (x >= board.GetLength(1) - 1) return CONNECTION.OBSTRUCTED;

                        switch (board[y, x + 1])
                        {
                                case '.':
                                        return CONNECTION.AVAILABLE;
                                case 'J':
                                case '7':
                                case '-':
                                        return CONNECTION.CONNECTED;
                                case '|':
                                case 'F':
                                case '#':
                                case 'L':
                                        return CONNECTION.OBSTRUCTED;

                        }

                        throw new Exception();
                }

                private CONNECTION GetDownConn(int y, int x, char[,] board)
                {
                        if (y >= board.GetLength(0) - 1) return CONNECTION.OBSTRUCTED;

                        switch (board[y + 1, x])
                        {
                                case '.':
                                        return CONNECTION.AVAILABLE;
                                case '|':
                                case 'L':
                                case 'J':
                                        return CONNECTION.CONNECTED;
                                case 'F':
                                case '7':
                                case '-':
                                case '#':
                                        return CONNECTION.OBSTRUCTED;

                        }

                        throw new Exception();
                }

                private CONNECTION GetLeftConn(int y, int x, char[,] board)
                {
                        if (x <= 0) return CONNECTION.OBSTRUCTED;

                        switch (board[y, x - 1])
                        {
                                case '.':
                                        return CONNECTION.AVAILABLE;
                                case '-':
                                case 'F':
                                case 'L':
                                        return CONNECTION.CONNECTED;
                                case 'J':
                                case '7':
                                case '|':
                                case '#':
                                        return CONNECTION.OBSTRUCTED;

                        }

                        throw new Exception();
                }

                private void PrintBoard(char[,] board)
                {
                        for (int y = 0; y < board.GetLength(0); y++)
                        {
                                for (int x = 0; x < board.GetLength(1); x++)
                                {
                                        Console.Write(board[y, x]);
                                }

                                Console.WriteLine();
                        }
                }
        }
}