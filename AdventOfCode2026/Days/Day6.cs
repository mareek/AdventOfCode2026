namespace AdventOfCode2026.Days;

internal class Day6 : Day
{
    public override int DayDate => 6;

    public override string ExecuteFirst()
    {
        var nodes = Lines.Select(Node.ParseLine).ToDictionary(c => c.Id);
        Node.Normalize(nodes);
        var grid = BuildGrid(nodes);

        return grid[grid.Length / 2][grid.Length / 2].ToString();
    }

    private static string AnalyzeInput(Dictionary<int, Node> nodes)
    {
        var truc = nodes.Values.GroupBy(c => c.ConnectedIds.Count)
                               .OrderBy(g => g.Key)
                               .Select(g => $"{g.Key} : {g.Count()}")
                               .Append($"Min : {nodes.Keys.Min()}")
                               .Append($"Max : {nodes.Keys.Max()}")
                               .Append($"Total : {nodes.Count}");
        return string.Join(" | ", truc);
    }

    public override string ExecuteSecond()
    {
        int[] seeked = [1, 2, 3, 2026];
        var nodes = Lines.Select(Node.ParseLine).ToDictionary(c => c.Id);
        Node.Normalize(nodes);

        int offsetRow = 20; // found by hand
        int offsetCol = 26; // found by hand

        List<string> hypothesis = [""];
        int[][] grid;
        for (int offsetCorner = 0; offsetCorner < 4; offsetCorner++)
        {
            for (int offsetNeigbor = 0; offsetNeigbor < 2; offsetNeigbor++)
            {
                grid = BuildGrid(nodes, offsetCorner, offsetNeigbor);
                hypothesis.Add(string.Join(" | ", seeked.Select(formatCoordinates)));
            }
        }

        return string.Join("\r\n", hypothesis);

        string formatCoordinates(int value)
        {
            var (row, col) = GetCoordinates(grid, value);
            return $"{value} : ({row + offsetRow},{col + offsetCol})";
        }
    }

    private (int row, int col) GetCoordinates(int[][] grid, int value)
    {
        for (int row = 0; row < grid.Length; row++)
        {
            for (int col = 0; col < grid[0].Length; col++)
            {
                if (grid[row][col] == value)
                    return (row, col);
            }
        }

        throw new FileNotFoundException();
    }

    private static int[][] BuildGrid(Dictionary<int, Node> nodes, int offsetCorner = 0, int offsetNeighbor = 0)
    {
        // we know from examining the data that the grid is square
        int gridWidth = (int)Math.Sqrt(nodes.Count);
        int[][] grid = new int[gridWidth][];
        for (int i = 0; i < grid.Length; i++)
            grid[i] = new int[gridWidth];

        // we choose a top left corner arbitrarely
        var topLeft = nodes.Values.Where(c => c.ConnectedIds.Count == 2)
                                  .OrderBy(c => c.Id)
                                  .ElementAt(offsetCorner);
        grid[0][0] = topLeft.Id;

        // first row
        grid[0][1] = topLeft.GetConnectedNodes(nodes)
                            .OrderBy(n => n.Id)
                            .ElementAt(offsetNeighbor)
                            .Id;
        for (int col = 2; col < gridWidth; col++)
        {
            var previousNode = nodes[grid[0][col - 1]];
            var currentNode = previousNode.GetConnectedNodes(nodes)
                                          .Where(n => n.Id != grid[0][col - 2])
                                          .Single(n => n.ConnectedIds.Count <= 3);
            grid[0][col] = currentNode.Id;
        }

        // other rows
        for (int row = 1; row < (gridWidth - 1); row++)
        {
            var previousRowStart = nodes[grid[row - 1][0]];
            var rowStart = previousRowStart.GetConnectedNodes(nodes)
                                           .Where(n => n.Id != grid[row - 1][1])
                                           .First(n => row == 1 || n.Id != grid[row - 2][0]);
            grid[row][0] = rowStart.Id;
            for (int col = 1; col < gridWidth; col++)
            {
                var leftNode = nodes[grid[row][col - 1]];
                var upNode = nodes[grid[row - 1][col]];
                int currentId = upNode.ConnectedIds.Intersect(leftNode.ConnectedIds)
                                                   .Single(id => id != grid[row - 1][col - 1]);
                grid[row][col] = currentId;
            }
        }

        return grid;
    }


    private record Node(int Id, HashSet<int> ConnectedIds)
    {
        public IEnumerable<Node> GetConnectedNodes(Dictionary<int, Node> nodes)
            => ConnectedIds.Select(id => nodes[id]);

        public static Node ParseLine(string line)
        {
            var splitedLine = line.Split('-');
            var id = int.Parse(splitedLine[0]);
            var connecteds = splitedLine[1].Split(',').Select(int.Parse).ToHashSet();
            return new(id, connecteds);
        }

        public static void Normalize(Dictionary<int, Node> connections)
        {
            var values = connections.Values.ToArray();
            foreach (var connection in values)
            {
                foreach (var connectedId in connection.ConnectedIds)
                {
                    if (connections.TryGetValue(connectedId, out var connectedConnection))
                        connectedConnection.ConnectedIds.Add(connection.Id);
                    else
                        connections[connectedId] = new(connectedId, [connection.Id]);
                }
            }
        }
    }
}
