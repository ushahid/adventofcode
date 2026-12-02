#!/usr/bin/env bash
set -euo pipefail

if [[ $# -ne 1 || ! "$1" =~ ^[0-9]+$ ]]; then
    echo "Usage: $0 <day>" >&2
    exit 1
fi

day=$((10#$1))
if (( day < 1 || day > 12 )); then
    echo "Day must be between 1 and 12." >&2
    exit 1
fi

root_dir="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")" && pwd)"
padded=$(printf "%02d" "$day")
solver_file="${root_dir}/src/Days/Day${padded}.cs"
input_file="${root_dir}/inputs/day${padded}.txt"

if [[ -e "$solver_file" ]]; then
    echo "Solver already exists: $solver_file" >&2
    exit 1
fi

if [[ -e "$input_file" ]]; then
    echo "Input file already exists: $input_file" >&2
    exit 1
fi

cat > "$solver_file" <<EOF
namespace AdventOfCode.Days;

[Day(${day})]
public sealed class Day${padded} : ISolver
{
    public string PartOne(string input)
    {
        throw new NotImplementedException();
    }

    public string PartTwo(string input)
    {
        throw new NotImplementedException();
    }
}
EOF

: > "$input_file"

echo "Created $solver_file"
echo "Created $input_file"