

// When filling in the board find a quick way to check for loops





namespace AOC2026
{
        public class Day09B
        {
                private enum CONNECTION
                {
                        AVAILABLE, CONNECTED, OBSTRUCTED
                }

                private enum DIRECTION
                {
                        UP, RIGHT, DOWN, LEFT
                }

                Dictionary<(CONNECTION, CONNECTION, CONNECTION, CONNECTION), List<char>> options = new();

                public void Solve(List<string> data)
                {
                        ComputeOptions();

                        char[,] board = new char[data.Count, data[0].Length];

                        for (int i = 0; i < data.Count; i++)
                        {
                                for (int j = 0; j < data[i].Length; j++)
                                {
                                        board[i, j] = data[i][j];
                                }
                        }
                        /*
                                                bool[,] visited = new bool[board.GetLength(0), board.GetLength(1)];
                                                visited[0, 0] = true;

                                                for (int y = 0; y < board.GetLength(0); y++)
                                                {
                                                        for (int x = 0; x < board.GetLength(1); x++)
                                                        {
                                                                if (board[y, x] == '#') visited[y, x] = true;
                                                        }
                                                }

                                                board[0, 0] = 'F';


                                                var thread = new Thread(() =>
                                                {
                                                        board = TrySolve(0, 1, 0, 0, board, visited);
                                                }, 32 * 1024 * 1024); // 32 MB stack

                                                thread.Start();
                                                thread.Join(); // Wait for completion
                        */

                        FillInBoard(board);
                        PrintBoard(board);


                        //Console.WriteLine(ComputeCost(board));
                }

                private bool FillInBoard(char[,] board)
                {
                        int countChanges;

                        do
                        {
                                countChanges = 0;

                                for (int i = 0; i < board.GetLength(0); i++)
                                {
                                        for (int j = 0; j < board.GetLength(1); j++)
                                        {
                                                (bool changed, bool isPossible) result = Update(i, j, board);
                                                if (!result.isPossible) return false;

                                                if (result.changed) countChanges++;
                                        }
                                }

                        } while (countChanges != 0);

                        return true;
                }

                private char[,] TrySolve(int y, int x, int fromY, int fromX, char[,] prevBoard, bool[,] visited)
                {
                        char[,] board = CopyBoard(prevBoard);

                        //off the board
                        if (!InBounds(y, x, board)) return null;

                        //already been here, check that the whold board has been visited for success
                        if (visited[y, x])
                        {
                                if (CheckSolved(visited)) return board;
                                return null;
                        }

                        if (!FillInBoard(board)) return null;

                        //position is already fixed
                        if (board[y, x] != '.')
                        {
                                char curr = board[y, x];
                                (int y, int x) newPos = GetNewPosition(y, x, fromY, fromX, curr);
                                visited[y, x] = true;

                                char[,] result = TrySolve(newPos.y, newPos.x, y, x, board, visited);
                                if (result != null) return result;

                                visited[y, x] = false;
                                return null;
                        }

                        //try all options

                        CONNECTION up = GetUpConn(y, x, board);
                        CONNECTION right = GetRightConn(y, x, board);
                        CONNECTION down = GetDownConn(y, x, board);
                        CONNECTION left = GetLeftConn(y, x, board);

                        List<char> currOptions = new(options[(up, right, down, left)]);

                        foreach (char curr in currOptions)
                        {
                                board[y, x] = curr;

                                (int y, int x) newPos = GetNewPosition(y, x, fromY, fromX, board[y, x]);
                                visited[y, x] = true;

                                char[,] result = TrySolve(newPos.y, newPos.x, y, x, board, visited);
                                if (result != null) return result;

                                board[y, x] = '.';
                                visited[y, x] = false;
                        }

                        //no options worked
                        return null;
                }

                private char[,] CopyBoard(char[,] board)
                {
                        char[,] newBoard = new char[board.GetLength(0), board.GetLength(1)];

                        for (int y = 0; y < board.GetLength(0); y++)
                        {
                                for (int x = 0; x < board.GetLength(1); x++)
                                {
                                        newBoard[y, x] = board[y, x];
                                }
                        }

                        return newBoard;
                }

                private (int y, int x) GetNewPosition(int y, int x, int fromY, int fromX, char curr)
                {
                        DIRECTION fromDir = DIRECTION.UP;
                        if (x < fromX) fromDir = DIRECTION.RIGHT;
                        if (y < fromY) fromDir = DIRECTION.DOWN;
                        if (x > fromX) fromDir = DIRECTION.LEFT;

                        DIRECTION newDir = GetNewDirection(fromDir, curr);

                        int newY = y;
                        int newX = x;
                        switch (newDir)
                        {
                                case DIRECTION.UP:
                                        newY--;
                                        break;
                                case DIRECTION.RIGHT:
                                        newX++;
                                        break;
                                case DIRECTION.DOWN:
                                        newY++;
                                        break;
                                case DIRECTION.LEFT:
                                        newX--;
                                        break;
                        }

                        return (newY, newX);
                }

                private bool InBounds(int y, int x, char[,] board)
                {
                        return y >= 0 && y < board.GetLength(0) && x >= 0 && x < board.GetLength(1);
                }

                private DIRECTION GetNewDirection(DIRECTION fromDir, char curr)
                {
                        if (fromDir == DIRECTION.UP)
                        {
                                if (curr == 'L') return DIRECTION.RIGHT;
                                if (curr == '|') return DIRECTION.DOWN;
                                if (curr == 'J') return DIRECTION.LEFT;
                        }
                        else if (fromDir == DIRECTION.RIGHT)
                        {
                                if (curr == 'L') return DIRECTION.UP;
                                if (curr == 'F') return DIRECTION.DOWN;
                                if (curr == '-') return DIRECTION.LEFT;
                        }
                        else if (fromDir == DIRECTION.DOWN)
                        {
                                if (curr == '|') return DIRECTION.UP;
                                if (curr == 'F') return DIRECTION.RIGHT;
                                if (curr == '7') return DIRECTION.LEFT;
                        }
                        else if (fromDir == DIRECTION.LEFT)
                        {
                                if (curr == 'J') return DIRECTION.UP;
                                if (curr == '-') return DIRECTION.RIGHT;
                                if (curr == '7') return DIRECTION.DOWN;
                        }

                        //fromDir doesn't match curr type
                        throw new Exception();
                }

                private bool CheckSolved(bool[,] visited)
                {
                        for (int y = 0; y < visited.GetLength(0); y++)
                        {
                                for (int x = 0; x < visited.GetLength(1); x++)
                                {
                                        if (!visited[y, x]) return false;
                                }
                        }

                        return true;
                }

                private void ComputeOptions()
                {
                        foreach (CONNECTION up in Enum.GetValues(typeof(CONNECTION)))
                        {
                                foreach (CONNECTION right in Enum.GetValues(typeof(CONNECTION)))
                                {
                                        foreach (CONNECTION down in Enum.GetValues(typeof(CONNECTION)))
                                        {
                                                foreach (CONNECTION left in Enum.GetValues(typeof(CONNECTION)))
                                                {
                                                        options.Add((up, right, down, left), ComputeOptions(up, right, down, left));
                                                }
                                        }
                                }
                        }
                }

                private List<char> ComputeOptions(CONNECTION up, CONNECTION right, CONNECTION down, CONNECTION left)
                {
                        int connCount = 0;
                        if (up == CONNECTION.CONNECTED) connCount++;
                        if (right == CONNECTION.CONNECTED) connCount++;
                        if (down == CONNECTION.CONNECTED) connCount++;
                        if (left == CONNECTION.CONNECTED) connCount++;

                        if (connCount > 2) return new();

                        if (connCount == 2)
                        {
                                return [GetRequiredConn(up, right, down, left)];
                        }

                        int possibleCount = 0;
                        if (IsPossible(up)) possibleCount++;
                        if (IsPossible(right)) possibleCount++;
                        if (IsPossible(down)) possibleCount++;
                        if (IsPossible(left)) possibleCount++;

                        if (possibleCount < 2) return new();

                        List<char> result = new();

                        if (connCount == 1)
                        {
                                if (up == CONNECTION.CONNECTED)
                                {
                                        if (right == CONNECTION.AVAILABLE) result.Add('L');
                                        if (down == CONNECTION.AVAILABLE) result.Add('|');
                                        if (left == CONNECTION.AVAILABLE) result.Add('J');
                                        return result;
                                }
                                if (right == CONNECTION.CONNECTED)
                                {
                                        if (up == CONNECTION.AVAILABLE) result.Add('L');
                                        if (down == CONNECTION.AVAILABLE) result.Add('F');
                                        if (left == CONNECTION.AVAILABLE) result.Add('-');
                                        return result;
                                }
                                if (down == CONNECTION.CONNECTED)
                                {
                                        if (up == CONNECTION.AVAILABLE) result.Add('|');
                                        if (right == CONNECTION.AVAILABLE) result.Add('F');
                                        if (left == CONNECTION.AVAILABLE) result.Add('7');
                                        return result;
                                }
                                if (left == CONNECTION.CONNECTED)
                                {
                                        if (up == CONNECTION.AVAILABLE) result.Add('J');
                                        if (right == CONNECTION.AVAILABLE) result.Add('-');
                                        if (down == CONNECTION.AVAILABLE) result.Add('7');
                                        return result;
                                }
                        }

                        //connCount == 0

                        if (up == CONNECTION.AVAILABLE && right == CONNECTION.AVAILABLE)
                        {
                                result.Add('L');
                        }
                        if (up == CONNECTION.AVAILABLE && down == CONNECTION.AVAILABLE)
                        {
                                result.Add('|');
                        }
                        if (up == CONNECTION.AVAILABLE && left == CONNECTION.AVAILABLE)
                        {
                                result.Add('J');
                        }
                        if (right == CONNECTION.AVAILABLE && down == CONNECTION.AVAILABLE)
                        {
                                result.Add('F');
                        }
                        if (right == CONNECTION.AVAILABLE && left == CONNECTION.AVAILABLE)
                        {
                                result.Add('-');
                        }
                        if (down == CONNECTION.AVAILABLE && left == CONNECTION.AVAILABLE)
                        {
                                result.Add('7');
                        }
                        return result;
                }

                private long ComputeCost(char[,] board)
                {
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

                        return cost;
                }

                private (bool updated, bool possible) Update(int y, int x, char[,] board)
                {
                        if (board[y, x] != '.') return (false, true);

                        CONNECTION up = GetUpConn(y, x, board);
                        CONNECTION right = GetRightConn(y, x, board);
                        CONNECTION down = GetDownConn(y, x, board);
                        CONNECTION left = GetLeftConn(y, x, board);

                        if (!IsPossible(up, right, down, left)) return (false, false);

                        if (TryConnection(up, right, down, left, y, x, board)) return (true, true);
                        if (TryPossibleConnection(up, right, down, left, y, x, board)) return (true, true);

                        return (false, true);
                }

                private bool IsPossible(CONNECTION up, CONNECTION right, CONNECTION down, CONNECTION left)
                {
                        int possibleCount = 0;
                        if (IsPossible(up)) possibleCount++;
                        if (IsPossible(right)) possibleCount++;
                        if (IsPossible(down)) possibleCount++;
                        if (IsPossible(left)) possibleCount++;

                        int connCount = 0;
                        if (up == CONNECTION.CONNECTED) connCount++;
                        if (right == CONNECTION.CONNECTED) connCount++;
                        if (down == CONNECTION.CONNECTED) connCount++;
                        if (left == CONNECTION.CONNECTED) connCount++;

                        return possibleCount > 1 && connCount <= 2;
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

                        board[y, x] = GetRequiredConn(up, right, down, left);

                        return true;
                }

                private char GetRequiredConn(CONNECTION up, CONNECTION right, CONNECTION down, CONNECTION left)
                {
                        if (up == CONNECTION.CONNECTED && right == CONNECTION.CONNECTED)
                        {
                                return 'L';
                        }
                        else if (up == CONNECTION.CONNECTED && down == CONNECTION.CONNECTED)
                        {
                                return '|';
                        }
                        else if (up == CONNECTION.CONNECTED && left == CONNECTION.CONNECTED)
                        {
                                return 'J';
                        }
                        else if (right == CONNECTION.CONNECTED && down == CONNECTION.CONNECTED)
                        {
                                return 'F';
                        }
                        else if (right == CONNECTION.CONNECTED && left == CONNECTION.CONNECTED)
                        {
                                return '-';
                        }
                        else if (down == CONNECTION.CONNECTED && left == CONNECTION.CONNECTED)
                        {
                                return '7';
                        }
                        else
                        {
                                //missed connection type
                                throw new Exception();
                        }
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