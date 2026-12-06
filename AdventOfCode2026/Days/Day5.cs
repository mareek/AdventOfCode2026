using System.Text.RegularExpressions;
using AdventOfCode2026.Helpers;

namespace AdventOfCode2026.Days;

internal partial class Day5 : Day
{
    public override int DayDate => 5;

    public override string ExecuteFirst()
    {
        var instructions = Instruction.Parse(Lines[0]);
        return Enumerable.Range(1, 3)
                         .SelectMany(l => ListHelper.EnumerateAllCombinations(instructions, l))
                         .Select(Instruction.ComputeAll)
                         .Distinct()
                         .Sum()
                         .ToString();
    }

    public override string ExecuteSecond()
    {
        var instructions = Instruction.Parse(Lines[0]);
        HashSet<int> possibleNumbers = [];
        Recurse(0, 10000);
        return possibleNumbers.Sum().ToString();

        void Recurse(int value, int maxDepth)
        {
            if (value > 9999 || maxDepth < 0 || possibleNumbers.Contains(value))
                return;

            possibleNumbers.Add(value);

            foreach (var instruction in instructions)
                Recurse(instruction.Compute(value), maxDepth - 1);
        }
    }

    private partial class Instruction
    {
        [GeneratedRegex(@"\[(?<instruction>[*/\->\w]*)\]", RegexOptions.Compiled)]
        private static partial Regex InstructionRegex { get; }

        public static Instruction[] Parse(string line)
            => InstructionRegex.Matches(line)
                               .Select(m => m.Groups["instruction"].Value)
                               .Select(v => new Instruction(v))
                               .ToArray();

        private readonly Operation _operation;
        private readonly int _operand;
        private readonly char _search;
        private readonly char _replace;

        public Instruction(string instruction)
        {
            _operation = ParseOperation(instruction);

            switch (_operation)
            {
                case Operation.Concat:
                    _operand = int.Parse(instruction);
                    break;
                case Operation.Multiply:
                case Operation.Divide:
                    _operand = int.Parse(instruction[1..]);
                    break;
                case Operation.Replace:
                    _search = instruction[0];
                    _replace = instruction[3];
                    break;
            }
        }

        public static int ComputeAll(Instruction[] instructions)
        {
            int value = 0;
            foreach (var instruction in instructions)
                value = instruction.Compute(value);

            return value;
        }

        public int Compute(int value)
        {
            return _operation switch
            {
                Operation.Remove => value / 10,
                Operation.Concat => value * 10 + _operand,
                Operation.Multiply => value * _operand,
                Operation.Divide => value / _operand,
                Operation.Replace => Repalce(value),
                Operation.Octal => Octalise(value),
                _ => throw new ArgumentException($"Unknown operation {_operation}")
            };
        }

        private int Repalce(int value)
        {
            var strValue = value.ToString();
            var newStrValue = strValue.Replace(_search, _replace);
            return int.Parse(newStrValue);
        }

        private int Octalise(int value)
        {
            var strOctal = Convert.ToString(value, 8);
            return int.Parse(strOctal);
        }

        private static Operation ParseOperation(string instruction)
        {
            if (instruction == "bksp")
                return Operation.Remove;

            if (instruction == "oct")
                return Operation.Octal;

            if (instruction[0] == '*')
                return Operation.Multiply;

            if (instruction[0] == '/')
                return Operation.Divide;

            if (instruction.Contains("->"))
                return Operation.Replace;

            return Operation.Concat;
        }

        private enum Operation
        {
            Concat,// [A]
            Multiply,// [*A]
            Divide,// [/A]
            Replace,// [A->B]
            Octal,// [oct]
            Remove,// [bksp]
        }
    }
}
