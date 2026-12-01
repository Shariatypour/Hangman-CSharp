using System;

// Pick one word from a small array.
string[] words = { "apple", "banana", "orange", "school", "window" };
Random random = new Random();
string word = words[random.Next(words.Length)];

char[] hiddenWord = new char[word.Length];
for (int i = 0; i < hiddenWord.Length; i++)
{
    hiddenWord[i] = '_';
}

int lives = 6;
string guessedLetters = "";
bool won = false;

Console.WriteLine("Welcome to Hangman! Guess the English word.");

while (lives > 0 && !won)
{
    Console.WriteLine();
    for (int i = 0; i < hiddenWord.Length; i++)
    {
        Console.Write(hiddenWord[i] + " ");
    }
    Console.WriteLine();
    Console.WriteLine("Lives: " + lives);
    Console.WriteLine("Guessed letters: " + guessedLetters);
    Console.Write("Enter one letter (a-z): ");

    string? input = Console.ReadLine();
    if (input == null)
    {
        Console.WriteLine("Input ended. Goodbye!");
        return;
    }

    input = input.Trim().ToLowerInvariant();
    if (input.Length != 1 || input[0] < 'a' || input[0] > 'z')
    {
        Console.WriteLine("Please enter one English letter.");
        continue;
    }

    char letter = input[0];
    if (guessedLetters.Contains(letter))
    {
        Console.WriteLine("You already guessed that letter.");
        continue;
    }
    guessedLetters = guessedLetters + letter;

    // Reveal every matching letter, including repeated letters.
    bool found = false;
    for (int i = 0; i < word.Length; i++)
    {
        if (word[i] == letter)
        {
            hiddenWord[i] = letter;
            found = true;
        }
    }

    if (!found)
    {
        lives--;
        Console.WriteLine("Wrong guess!");
    }

    won = true;
    for (int i = 0; i < hiddenWord.Length; i++)
    {
        if (hiddenWord[i] == '_')
        {
            won = false;
        }
    }
}

if (won)
{
    Console.WriteLine("You won! The word was: " + word);
}
else
{
    Console.WriteLine("Game over! The word was: " + word);
}
