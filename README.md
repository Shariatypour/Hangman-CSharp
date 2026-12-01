# Hangman in C#

A beginner-friendly console game built with C# basics. Guess an English word before you run out of six lives.

## Rules

- Enter one English letter at a time (uppercase also works).
- Correct guesses reveal every matching letter.
- Each incorrect new letter costs one life.
- Invalid input and repeated guesses do not cost lives.
- Reveal the whole word to win.

## What this project practices

Arrays store the words and hidden letters. `Random` chooses a word. `for` loops reveal and display letters, while a `while` loop keeps the game running. `if` and `else` check guesses. `Console.ReadLine()` reads input and `Console.WriteLine()` displays messages.

## Run

This is a console game, not a GitHub Pages website. With .NET 10 SDK installed, run in the project folder:

```sh
dotnet run --project Hangman.csproj
```

Without installing locally, you can create a GitHub Codespace for this repository and run the same command if .NET 10 is available there. Codespaces availability and usage limits depend on your account.

## Automated checks

The GitHub Actions workflow builds the project and checks game completion, losing, invalid input, repeated guesses, and closed input using scripted console input. Actions verifies the code; it is not an interactive game demo.
