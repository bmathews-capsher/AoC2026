namespace AOC2026
{
        public class Day07A
        {
                private class Node
                {
                        public enum TYPE { AT, FROM, BETWEEN }

                        public TYPE type;
                        public string name;
                        public (int x, int y) vector;
                        public string otherA;
                        public string otherB;

                        public Node(string name, (int x, int y) vector)
                        {
                                this.name = name;
                                this.type = TYPE.AT;
                                this.vector = vector;
                        }

                        public Node(string name, (int x, int y) vector, string other)
                        {
                                this.name = name;
                                this.type = TYPE.FROM;
                                this.vector = vector;
                                this.otherA = other;
                        }

                        public Node(string name, string otherA, string otherB)
                        {
                                this.name = name;
                                this.type = TYPE.BETWEEN;
                                this.otherA = otherA;
                                this.otherB = otherB;
                        }
                }

                Dictionary<string, Node> lookupNodes = new();
                List<Node> nodes = new();

                public void Solve(List<string> data)
                {
                        foreach (string line in data)
                        {
                                string[] parts = line.Split(' ');

                                if (parts[2] == "at")
                                {
                                        if (lookupNodes.ContainsKey(parts[0])) continue;

                                        string[] positions = parts[3].Split(',');

                                        Node node = new(parts[0], (int.Parse(positions[0]), int.Parse(positions[1])));
                                        lookupNodes.Add(node.name, node);
                                        nodes.Add(node);
                                }
                                else if (parts[2] == "between")
                                {
                                        if (lookupNodes.ContainsKey(parts[0])) continue;

                                        Node node = new(parts[0], parts[3], parts[5]);
                                        lookupNodes.Add(node.name, node);
                                        nodes.Add(node);
                                }
                                else
                                {
                                        if (lookupNodes.ContainsKey(parts[0])) continue;

                                        string[] positions = parts[2].Split(',');

                                        Node node = new(parts[0], (int.Parse(positions[0]), int.Parse(positions[1])), parts[4]);
                                        lookupNodes.Add(node.name, node);
                                        nodes.Add(node);
                                }
                        }

                        Console.WriteLine(PrintPosition(DeterminePosition("SHOVEL")));
                }

                private (int x, int y) DeterminePosition(string name)
                {
                        Node node = lookupNodes[name];

                        switch (node.type)
                        {
                                case Node.TYPE.AT:
                                        return node.vector;
                                case Node.TYPE.FROM:
                                        (int x, int y) otherPos = DeterminePosition(node.otherA);
                                        return (otherPos.x + node.vector.x, otherPos.y + node.vector.y);
                                case Node.TYPE.BETWEEN:
                                        (int x, int y) otherAPos = DeterminePosition(node.otherA);
                                        (int x, int y) otherBPos = DeterminePosition(node.otherB);

                                        return ((otherAPos.x + otherBPos.x) / 2, (otherAPos.y + otherBPos.y) / 2);
                        }

                        throw new Exception();
                }

                public string PrintPosition((int x, int y) position)
                {
                        return "(" + position.x + ", " + position.y + ")";
                }
        }
}