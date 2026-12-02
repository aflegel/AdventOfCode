# Advent of Code
This is my take on the [Advent of Code](https://adventofcode.com/). This is a monorepo for all the years' solutions.
## Language
This is all `C#` running on relatively recent dotnet. I try to keep it updated year on year.
## Project Breakdown
### Main
The main program is the CLI which is the main interface for all the different years. It runs in a loop with a command format of `YYYY MM DD
### Calendars
Each year has it's own class library and test project. Convention is `AdventOfCode.Y{YYYY}` located in the `./AdventOfCode` folder.
### Utilities
I maintain a handful of utilities in both `AdventOfCode.Core` and `AdventOfCode.Map` which hold tools for common serialization tasks and calculations.
### Puzzle Input
Input files for each year need to be a text file with the format `Day{DD}.txt` and be located in a folder with the format `Y{YYYY}` in that years' class library. The files are gitignored (per [AoC's terms of use](https://adventofcode.com/2026/about)). Files in these folders are automatically copied to the runtime bin during compilation.
## Contribution Guideline
Feel free to engage with me on how this is set up or various solutions I have already completed.
I am not at this time accepting solutions for years or days I have not completed.