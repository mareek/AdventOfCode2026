using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode2026.Helpers;

internal static class ListHelper
{
    public static IEnumerable<T[]> EnumerateAllCombinations<T>(T[] values, int length)
    {
        T[] combination = new T[length];
        var totalCombinations = (long)Math.Pow(values.Length, length);
        for (long combinationIndex = 0; combinationIndex < totalCombinations; combinationIndex++)
        {
            for (int i = 0; i < length; i++)
            {
                var positionSelector = (long)Math.Pow(values.Length, i);
                var valueIndex = (combinationIndex / positionSelector) % values.Length;
                combination[i] = values[valueIndex];
            }

            yield return combination;
        }
    }
}
