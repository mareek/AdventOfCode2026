using System;
using System.Collections.Generic;
using System.Text;
using AdventOfCode2026.Helpers;

namespace AdventOfCode2026.Days;

internal class Day4 : Day
{
    private static readonly char[] colors = "roygbv".ToCharArray();
    public override int DayDate => 4;

    public override string ExecuteFirst()
    {
        return Lines.Select(FindShortestRepeatingSequence)
                    .Sum()
                    .ToString();
    }

    private int FindShortestRepeatingSequence(string line)
    {
        for (int length = 1; length < line.Length; length++)
        {
            if (ListHelper.EnumerateAllCombinations(colors, length).Any(IsRepeatingSequence))
                return length;
        }

        return line.Length;

        bool IsRepeatingSequence(char[] sequence)
        {
            //int startingPoint = -1;
            //for (int i = 0; i < sequence.Length; i++)
            //{
            //    if (line[0] == sequence[i])
            //    {
            //        startingPoint = i;
            //        break;
            //    }
            //}

            //if (startingPoint == -1)
            //    return false;

            for (int startingPoint = 0; startingPoint < sequence.Length; startingPoint++)
            {
                for (int i = 0; i < line.Length; i++)
                {
                    char lineChar = line[i];
                    if (lineChar == '?')
                        continue;

                    var sequenceIndex = (startingPoint + i) % sequence.Length;
                    if (lineChar != sequence[sequenceIndex])
                        return false;
                }
                var strSequence = new string(sequence);
                return true;
            }

            return false;
        }
    }

    public override string ExecuteSecond()
    {
        return "gave up";

        var barcode = string.Concat(Lines);

        for (int length = 1; length < barcode.Length; length++)
        {
            if (ListHelper.EnumerateAllCombinations(colors, length).Any(IsRepeatingSequence))
                return length.ToString();
        }

        return barcode.Length.ToString();

        bool IsRepeatingSequence(char[] sequence)
        {
            int startingPoint = -1;
            for (int i = 0; i < sequence.Length; i++)
            {
                if (barcode[0] == sequence[i])
                {
                    startingPoint = i;
                    break;
                }
            }

            if (startingPoint == -1)
                return false;

            for (int i = 0; i < barcode.Length; i++)
            {
                char lineChar = barcode[i];
                if (lineChar == '?')
                    continue;

                var sequenceIndex = (startingPoint + i) % sequence.Length;
                if (lineChar != sequence[sequenceIndex])
                    return false;
            }
            var strSequence = new string(sequence);
            return true;

            return false;
        }
    }
}
