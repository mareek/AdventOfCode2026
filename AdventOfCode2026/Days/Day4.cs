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
            for (int i = 0; i < line.Length; i++)
            {
                char lineChar = line[i];
                if (lineChar == '?')
                    continue;

                var sequenceIndex = i % sequence.Length;
                if (lineChar != sequence[sequenceIndex])
                    return false;
            }
            var strSequence = new string(sequence);
            return true;
        }
    }

    public override string ExecuteSecond()
    {
        var barcode = string.Concat(Lines);
        for (int length = 1; length < barcode.Length; length++)
        {
            bool isOk = true;
            var chunks = barcode.Chunk(length).ToArray();
            for (int i = 0; i < length; i++)
            {
                var diffCount = chunks.Select(c => c.ElementAtOrDefault(i))
                                      .Where(c => c != '?' && c != default)
                                      .Distinct()
                                      .Count();
                if (diffCount>1)
                {
                    isOk = false;
                    break;
                }
            }

            if (isOk)
                return length.ToString();
        }
        
        throw new Exception("unreachable code");
    }

    public string ExecuteSecondBis()
    {
        var barcode = string.Concat(Lines);

        int depth = 3;
        int? result;
        do
        {
            result = Recurse("", depth++);
        } while (!result.HasValue);

        return $"{result}";

        int? Recurse(string sequence, int maxDepth)
        {
            int count = sequence.Length == 0 ? 1 : CountRepeatingSequence(sequence);
            if (count == int.MaxValue)
                return sequence.Length;

            if (count == 0 || maxDepth < 0)
                return null;

            foreach (var color in colors)
            {
                var result = Recurse(new([.. sequence, color]), maxDepth - 1);
                if (result.HasValue)
                    return result;
            }

            return null;
        }

        int CountRepeatingSequence(string sequence)
        {
            for (int i = 0; i < barcode.Length; i++)
            {
                char lineChar = barcode[i];
                if (lineChar == '?')
                    continue;

                var sequenceIndex = i % sequence.Length;
                if (lineChar != sequence[sequenceIndex])
                    return i / sequence.Length;
            }

            return int.MaxValue;
        }
    }
}
