# CSE 210 Homework – Programming with Classes (C#)

[![CI](https://github.com/MarkTaylorTsai/cse210-hw/actions/workflows/ci.yml/badge.svg)](https://github.com/MarkTaylorTsai/cse210-hw/actions/workflows/ci.yml)

My coursework for BYU-Idaho **CSE 210: Programming with Classes**, written in C#.
Each assignment is a small console program that practises one object-oriented
idea (abstraction, encapsulation, inheritance, polymorphism). Every program
builds on .NET 8, handles bad input without crashing, and has unit tests for its
logic.

Author: Mark Tsai

## Assignments

| Week | Project | Topic | What it does |
| ---- | ------- | ----- | ------------ |
| 01 | [Exercise1](week01/Exercise1) | C# basics | Prints a name as "Bond, James Bond". |
| 01 | [Exercise2](week01/Exercise2) | `if` / `else` | Turns a percentage into a letter grade with `+`/`-` (stretch). |
| 01 | [Exercise3](week01/Exercise3) | Loops | Guess-the-magic-number game with guess count and replay. |
| 01 | [Exercise4](week01/Exercise4) | Lists | Sum, average, largest, smallest positive and sorted list. |
| 01 | [Exercise5](week01/Exercise5) | Functions | Welcome, prompts and squares a favourite number. |
| 02 | [Resumes](week02/Resumes) | Classes | `Job` and `Resume` classes. |
| 02 | [Journal](week02/Journal) | Classes | Journal with random prompts, saved to and loaded from a file. |
| 03 | [Fractions](week03/Fractions) | Encapsulation | `Fraction` with constructors, getters and setters. |
| 03 | [ScriptureMemorizer](week03/ScriptureMemorizer) | Encapsulation | Hides a few words at a time until the passage is memorised. |
| 04 | [YouTubeVideos](week04/YouTubeVideos) | Abstraction | Videos with their comments. |
| 04 | [OnlineOrdering](week04/OnlineOrdering) | Encapsulation | Orders with packing/shipping labels and shipping cost. |
| 05 | [Homework](week05/Homework) | Inheritance | `Assignment`, `MathAssignment`, `WritingAssignment`. |
| 05 | [Mindfulness](week05/Mindfulness) | Inheritance | Breathing, reflecting and listing activities with animations. |
| 06 | [Shapes](week06/Shapes) | Polymorphism | `Square`, `Rectangle`, `Circle` areas through one `Shape` list. |
| 06 | [EternalQuest](week06/EternalQuest) | Polymorphism | Simple, eternal and checklist goals with points, save and load. |
| 07 | [ExerciseTracking](week07/ExerciseTracking) | Polymorphism | Running, cycling and swimming distance, speed and pace. |
| –  | [Sandbox](sandbox/Sandbox) | – | Scratch project for trying things out. |

Screenshots of program output are kept next to the code where the assignment
asked for one (week04 and week07).

## Tech stack

- C# 12 on **.NET 8 (LTS)**, nullable reference types on, warnings treated as errors
- **xUnit** for tests, `dotnet format` + `.editorconfig` for style
- GitHub Actions for CI

## Quick start

Install the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0), then:

```bash
git clone https://github.com/MarkTaylorTsai/cse210-hw.git
cd cse210-hw
dotnet build cse210-ww-student-template.sln
dotnet run --project week06/EternalQuest
```

In VS Code, every assignment also has a launch configuration (Run and Debug panel).

## Scripts

| Command | What it does |
| ------- | ------------ |
| `dotnet build cse210-ww-student-template.sln` | Builds every assignment and the tests |
| `dotnet test cse210-ww-student-template.sln` | Runs the unit tests |
| `dotnet format cse210-ww-student-template.sln` | Formats the code (`--verify-no-changes` to check only) |
| `dotnet run --project weekNN/<Name>` | Runs one assignment |

There are no environment variables or secrets.

## Project structure

```
.
├── Directory.Build.props      # .NET 8, nullable, warnings as errors for every project
├── Directory.Build.targets    # links shared/ConsoleInput.cs into each console program
├── shared/ConsoleInput.cs     # safe number/text input, used by all programs
├── sandbox/Sandbox/
├── week01/ … week07/          # one folder per assignment, namespace Cse210.WeekNN.<Name>
├── tests/Cse210.Tests/        # xUnit tests, one file per week
└── cse210-ww-student-template.sln
```

## Testing

```bash
dotnet test cse210-ww-student-template.sln
```

The tests cover the logic of each assignment: grade letters, number statistics,
journal save/load (including text that contains `|`), word hiding, order totals
and shipping, inheritance output, goal scoring and checklist bonuses, goal
save/load, and exercise distance/speed/pace.

## Deployment

These are console programs; there is nothing to deploy. CI builds, checks
formatting and runs the tests on every push and pull request.
