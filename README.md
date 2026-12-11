# MathClash

A C# console-based educational math game that uses a turn-based monster battle system to make mathematics practice more interactive and engaging.

# MathClash – Student Math Learning Game

## Project Overview

MathClash is a console-based educational application developed using C#. It allows Grade 4 to 6 students to practice mathematics through monster battles, lessons, playground activities, and progress tracking.

Students can answer math questions, earn experience points (XP), level up, and compete through a leaderboard. Teachers can manage student accounts, class sections, monitor progress, and provide feedback.

The application uses text files (`.txt`) for data storage and persistence, allowing student records and progress to be retained even after the program is closed.

## Features

- **Student Authentication** – Login using student accounts with password hashing and salting.
- **First-Time Password Creation** – Students create their own passwords upon their first login.
- **Subject Selection** – Choose from Arithmetic, Measurement and Mensuration, Geometry, Algebra, or Random.
- **Difficulty Selection** – Select Easy, Medium, or Hard difficulty.
- **Battle Mode** – Answer mathematics questions to attack monsters and earn rewards.
- **Experience and Leveling System** – Earn XP and increase student levels.
- **Playground** – Practice specific mathematical topics without affecting battle records or health.
- **View Lessons** – Access step-by-step lessons based on grade level and topic.
- **Leaderboard** – View the top 10 students based on XP and wins.
- **Teacher Features** – Manage student accounts, class sections, progress, feedback, and password resets.

## Technologies Used

- C#
- .NET 10
- Spectre.Console
- System.IO
- Text File Handling (`.txt`)
- PBKDF2 with SHA-256

## Requirements

- .NET 10 SDK
- Visual Studio or another compatible C# development environment
- Spectre.Console NuGet package

## Installation and Running

1. Download or clone this repository.
2. Open the project using Visual Studio.
3. Make sure the .NET 10 SDK is installed.
4. Restore the required NuGet packages.
5. Configure the `DataFolder` path inside the `Game` class in `Program.cs`.
6. Place the required `Questions.txt` and `Lesson.txt` files in the designated data folder.
7. Build and run the application.

## Data Storage

The application stores its data using pipe-delimited text files:

| **File** | **Purpose** |
|---|---|
| `Questions.txt` | Stores mathematics questions, answers, grade levels, subjects, and difficulty. |
| `Lesson.txt` | Stores lessons organized by grade level and topic. |
| `Students/Grade4.txt` | Stores Grade 4 student accounts and progress. |
| `Students/Grade5.txt` | Stores Grade 5 student accounts and progress. |
| `Students/Grade6.txt` | Stores Grade 6 student accounts and progress. |
| `Feedback.txt` | Stores teacher feedback messages and statuses. |
| `Teacher.txt` | Stores hashed teacher password information. |

These files allow the application to save and retrieve student information and progress between program executions.

## Project Structure

The project is organized into separate classes based on their responsibilities, including game management, student accounts, monster battles, question management, lessons, class management, feedback, password security, and file handling.

This modular structure helps improve code readability, organization, reusability, and maintainability.

## Limitations

- The application uses a console-based interface.
- Data is stored locally using text files instead of a database.
- Only Grades 4 to 6 are currently supported.
- Student names are used as unique identifiers.
- Mathematics questions currently support numeric answers only.
- Questions and lessons must be manually added or edited through text files.
- The application uses a single shared teacher account.
- Student information and section assignments cannot be directly edited.

## Developer

Developed as a student programming project to demonstrate object-oriented programming, file handling, data persistence, inheritance, polymorphism, encapsulation, input validation, exception handling, and password security using C#.
