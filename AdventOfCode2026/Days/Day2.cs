namespace AdventOfCode2026.Days;

internal class Day2(bool real) : Day(real)
{
    public override int DayDate => 2;

    public override string ExecuteFirst()
    {
        var program = Lines.SelectMany(c => c).ToArray();

        return ComputeProgramDistance(program).ToString();
    }

    private long ComputeProgramDistance(char[] program)
    {
        long pointer = 0;

        var waypoints = GenerateWaypoints();

        long distance = 0;

        foreach (var waypoint in waypoints.Skip(1))
        {
            if (program.Length <= pointer)
                break;

            distance += 1;

            if (waypoint == program[pointer])
                pointer += 1;
        }

        return distance;
    }

    public override string ExecuteSecond()
    {
        var program = Lines.SelectMany(c => c).ToArray();
        var reorderedProgram = program.OrderByDescending(MapWaypointToOrder).ToArray();
        return ComputeProgramDistance(reorderedProgram).ToString();
    }

    private IEnumerable<char> GenerateWaypoints()
    {
        while (true)
        {
            yield return 'r';
            yield return 'o';
            yield return 'y';
            yield return 'g';
            yield return 'b';
            yield return 'v';
        }
    }

    private int MapWaypointToOrder(char waypoint)
        => waypoint switch
        {
            'o' => 1,
            'y' => 2,
            'g' => 3,
            'b' => 4,
            'v' => 5,
            'r' => 6,
            _=> throw new NotImplementedException(),
        };
}
