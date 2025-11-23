<p align="center">
  <img src="Beacon.ico" alt="Pac-Man Game Icon" width="128" height="128">
</p>

# Pac-Man Game

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)
![Platform](https://img.shields.io/badge/Platform-Windows-0078D6?logo=windows&logoColor=white)
![NAudio](https://img.shields.io/badge/NAudio-2.2.1-blue)
![License](https://img.shields.io/badge/License-Educational-green)

A classic Pac-Man arcade game implementation built with C# Windows Forms, featuring custom graphics, sound effects, and smooth ghost AI.

# Gameplay

<p align="center">
  <img src="CG.gif" alt="Pac-Man Game Gameplay" width="640" height="480">
</p>

## Features

- **Classic Gameplay**: Navigate the maze, collect coins, and avoid ghosts
- **Smart Ghost AI**: Six intelligent ghost enemies with unique movement patterns
- **Audio Integration**: Background music, sound effects, and victory/defeat themes using NAudio
- **Bilingual Interface**: Arabic language support for UI elements
- **Custom Animations**: Rotating animations and directional character sprites
- **Score Tracking**: Real-time score display and win/lose conditions

## Technical Stack

- **Framework**: .NET 8.0 Windows Forms
- **Language**: C#
- **Audio**: NAudio 2.2.1
- **Graphics**: Custom bitmap rendering with GDI+

## Requirements

- Windows OS
- .NET 8.0 Runtime or SDK
- Visual Studio 2022 (recommended for development)

## Installation

1. Clone or download the repository
2. Open `CG Project.sln` in Visual Studio
3. Restore NuGet packages (NAudio)
4. Build and run the solution

## Controls

- **W** - Move Up
- **S** - Move Down
- **A** - Move Left
- **D** - Move Right

## Game Objective

Collect all 30 coins while avoiding the ghosts to win. Touching a ghost results in game over.

## Project Structure

```text
├── Form1.cs              # Main menu with music controls
├── Form2.cs              # Game engine and logic
├── taboot.cs             # Custom animation rendering
├── Resources/            # Game assets (sprites, sounds)
└── Properties/           # Application settings
```

## License

Educational project for Computer Graphics coursework.
