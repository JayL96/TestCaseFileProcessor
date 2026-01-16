# TestCaseFileProcessor

A small C# .NET console application that reads test cases from a file, processes them and writes results to an output file.

## What it does
- Reads `Input/testcases.txt` (format: `TestId,Value`)
- Marks each case as Pass if `Value > 0`, otherwise Fail
- Writes results to `Output/results.txt`

## Tech
- C#
- .NET 10

## Run
1. Open the solution in Visual Studio
2. Run the project (F5)

## Possible improvements
- Support JSON input
- Better reporting (counts, timings)
- Logging instead of console output
