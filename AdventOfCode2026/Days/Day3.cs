namespace AdventOfCode2026.Days;

internal class Day3 : Day
{
    public override int DayDate => 3;

    public override string ExecuteFirst()
    {
        var matrix = GetCharMatrix();
        long squareCount = 0;

        for (int row = 0; row < matrix.Length; row++)
        {
            for (int col = 0; col < matrix[row].Length; col++)
            {
                if (!IsTree(row, col))
                    continue;

                for (int length = 1; length < matrix.Length; length++)
                {
                    if (IsSquare(row, col, length))
                        squareCount += 1;
                }
            }
        }

        return squareCount.ToString();

        bool IsSquare(int top, int left, int length)
        {
            int bottom = top + length;
            int right = left + length;
            if (bottom >= matrix.Length || right >= matrix[top].Length)
                return false;

            return IsTree(top, right) && IsTree(bottom, left) && IsTree(bottom, right);
        }

        bool IsTree(int row, int col) => matrix[row][col] == '#';
    }

    public override string ExecuteSecond()
    {
        var matrix = GetCharMatrix();
        long squareCount = 0;

        for (int row = 0; row < matrix.Length; row++)
        {
            for (int col = 0; col < matrix[row].Length; col++)
            {
                for (int length = 1; length < matrix.Length; length++)
                {
                    for (int offset = 0; offset < length; offset++)
                    {
                        if (IsSquare(row, col, length, offset))
                            squareCount += 1;
                    }
                }
            }
        }

        return squareCount.ToString();

        bool IsSquare(int top, int left, int length, int offset)
        {
            int bottom = top + length;
            int right = left + length;
            if (bottom >= matrix.Length || right >= matrix[top].Length)
                return false;

            return IsTree(top, left + offset)
                && IsTree(top + offset, right)
                && IsTree(bottom, right - offset)
                && IsTree(bottom - offset, left);
        }

        bool IsTree(int row, int col) => matrix[row][col] == '#';
    }
}
