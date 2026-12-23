# Math Adventure (Matematik Macerası)

A Windows desktop maths game for primary school children, written in C# with Windows Forms. The interface is in Turkish.

![Main menu](MathAdventure/Images/GameDesign/Main%20Menu%20Design.png)

## Features

- 6 levels with 20 questions each, growing from simple addition to all four operations
- A countdown for every level, from 90 to 240 seconds; the time left is added to the score
- Skip a question and answer it at the end of the level
- Up to 3 stars per level; at least 11 correct answers are needed to move on
- Level progress is saved, and the top 10 scores are kept in a JSON file
- The player can choose which operations appear in the questions

## Built with

C#, .NET Framework 4.8, Windows Forms, Newtonsoft.Json

## Run it

1. Clone the repository on Windows.
2. Open the `.sln` file inside the `MathAdventure` folder with Visual Studio.
3. Restore the NuGet packages, then press `F5`.

## Code overview

| File | What it does |
| --- | --- |
| `Form1.cs` | Game loop: questions, timer, scoring and levels |
| `Soru.cs` | A single question and its answer |
| `AyarlarYoneticisi.cs` | Selected operations |
| `SkorEntry.cs`, `SkorForm.cs` | Score data and the scoreboard |
| `FormResizer.cs` | Scales the interface with the window |

The interface graphics are in `MathAdventure/Images`.

See also [Peaceful Mathematics](https://github.com/furkanturkarslan/peaceful-mathematics), a second version of the game with a different theme.
