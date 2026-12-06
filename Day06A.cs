namespace AOC2026
{
        //13461 - low
        public class Day06A
        {
                Dictionary<string, Node> NodeLookup = new();
                List<Node> Nodes = new();
                private class Node
                {
                        public string id;

                        public HashSet<string> connections = new();

                        public Node(string id)
                        {
                                this.id = id;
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

                        while (Nodes.Count > 1)
                        {
                                List<Node> nodesToRemove = new();
                                foreach (Node node in Nodes)
                                {
                                        if (node.connections.Count < 4) nodesToRemove.Add(node);
                                }

                                foreach (Node node in nodesToRemove)
                                {
                                        RemoveNode(node.id);
                                }
                        }

                        Console.WriteLine(Nodes[0].id);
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
        }
}