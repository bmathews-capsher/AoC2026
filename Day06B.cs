namespace AOC2026
{
        //13461 - low
        public class Day06B
        {
                Dictionary<string, Node> NodeLookup = new();
                List<Node> Nodes = new();
                private class Node
                {
                        public string id;

                        public (int x, int y)? location = null;

                        public HashSet<string> connections = new();

                        public Node(string id)
                        {
                                this.id = id;
                        }

                        public bool IsSet()
                        {
                                return location != null;
                        }

                        public bool IsAnchored(Dictionary<string, Node> NodeLookup)
                        {
                                int setCount = 0;
                                foreach (string conn in connections)
                                {
                                        Node node = NodeLookup[conn];
                                        if (node.IsSet()) setCount++;
                                }

                                return setCount > 1;
                        }

                        public string PrintLocation()
                        {
                                return "(" + location.Value.x + ", " + location.Value.y + ")";
                        }
                }

                public void Solve(List<string> data)
                {
                        foreach (string line in data)
                        {
                                string[] parts = line.Split('-');
                                string[] connections = parts[1].Split(',');

                                foreach (string connection in connections)
                                {
                                        CreateConneciton(parts[0], connection);
                                }
                        }

                        //assign coordinates 
                        // - start with a random node with only two connections as 0,0
                        // - pick a random direction and mark all nodes as row 0
                        // - move to the next row and mark all nodes as row 1 if they are connected to the previous row
                        // - repeat until all nodes are marked

                        Node start = null;
                        foreach (Node node in Nodes)
                        {
                                if (node.connections.Count == 2)
                                {
                                        start = node;
                                        start.location = (0, 0);
                                        break;
                                }
                        }
                        SetCoordinates(start);

                        //print locations
                        //do transform manually on paper
                        Console.WriteLine(NodeLookup["1"].PrintLocation());
                        Console.WriteLine(NodeLookup["2"].PrintLocation());
                        Console.WriteLine(NodeLookup["3"].PrintLocation());
                        Console.WriteLine(NodeLookup["2026"].PrintLocation());
                }

                private void CreateNode(string id)
                {
                        Node node = new(id);
                        if (!NodeLookup.TryAdd(id, node)) return;
                        Nodes.Add(node);
                }

                private void CreateConneciton(string id1, string id2)
                {
                        CreateNode(id1);
                        CreateNode(id2);
                        NodeLookup[id1].connections.Add(id2);
                        NodeLookup[id2].connections.Add(id1);
                }

                private void RemoveNode(string id)
                {
                        Node node = NodeLookup[id];
                        foreach (string otherId in node.connections)
                        {
                                Node otherNode = NodeLookup[otherId];
                                otherNode.connections.Remove(id);
                        }

                        NodeLookup.Remove(id);
                        Nodes.Remove(node);
                }

                private void SetCoordinates(Node start)
                {
                        SetFirstRow(start);

                        Node nextNode = GetNextRowHeader(start);
                        int row = 1;
                        while (nextNode != null)
                        {
                                nextNode.location = (0, row);
                                SetRow(nextNode, row);

                                row++;
                                nextNode = GetNextRowHeader(nextNode);
                        }
                }

                private void SetFirstRow(Node start)
                {
                        //pick next node at random
                        Node currNode = NodeLookup[start.connections.ElementAt(0)];
                        currNode.location = (1, 0);

                        while (currNode.connections.Count > 2)
                        {
                                Node nextNode = null;
                                foreach (string id in currNode.connections)
                                {
                                        nextNode = NodeLookup[id];
                                        if (nextNode.connections.Count < 4 && nextNode.location == null) break;
                                }

                                nextNode.location = (currNode.location.Value.x + 1, currNode.location.Value.y);

                                currNode = nextNode;
                        }
                }

                private void SetRow(Node start, int row)
                {
                        Node prevNode = start;
                        Node currNode = GetAnchoredNextInRow(start);

                        while (currNode != null)
                        {
                                currNode.location = (prevNode.location.Value.x + 1, row);

                                prevNode = currNode;
                                currNode = GetAnchoredNextInRow(currNode);
                        }
                }

                private Node GetAnchoredNextInRow(Node curr)
                {
                        foreach (string connection in curr.connections)
                        {
                                Node nextNode = NodeLookup[connection];

                                if (!nextNode.IsSet() && nextNode.IsAnchored(NodeLookup)) return nextNode;
                        }

                        return null;
                }

                private Node GetNextRowHeader(Node curr)
                {
                        foreach (string connection in curr.connections)
                        {
                                Node nextNode = NodeLookup[connection];

                                if (!nextNode.IsSet()) return nextNode;
                        }

                        return null;
                }
        }
}