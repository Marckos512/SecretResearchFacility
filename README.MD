Secret Research Facility
Project Overview
COMP2400 – Object-Oriented Programming Capstone Project.

Secret Research Facility is a C# text-based adventure game in which a special operations agent must recover an experimental prototype from an abandoned research facility following a containment breach.

Requirements
.NET 8 SDK or a compatible newer SDK with the required .NET 8 runtime.
Git.
Internet access for NuGet package restoration.
Installation and Execution
Clone the repository:

git clone https://github.com/Marckos512/SecretResearchFacility.git
cd SecretResearchFacility
Restore, build, test and run the project:

dotnet restore
dotnet build
dotnet test
dotnet run --project Game
Available Commands
Command

Purpose

GO NORTH/SOUTH/EAST/WEST

Move between rooms

LOOK

Observe the current room

TAKE name

Collect an item

DROP name

Drop an item

INVENTORY

Display collected items

USE name [ON target]

Use an item

OPEN name

Open an object

INTERACT name

Interact with an object

QUIT

Exit the game

Verification Results
Local verification completed on December 11, 2026.

Package restoration: Successful.
Compilation: Successful.
Automated tests: 10 passed, 0 failed.
Game execution: Successful.
Manual verification: Movement, inventory, item transfers, lamp functionality and darkness mechanics.
Documentation
DEMO.MD — Gameplay demonstration instructions.
RTM.MD — Requirement Traceability Matrix.
Development History
The initial repository commit contains the consolidated game implementation. It does not establish a complete incremental lesson-by-lesson development history.

