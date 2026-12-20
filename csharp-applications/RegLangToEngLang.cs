using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

class RegLanToEngLan
{
    // Class to represent a word and its translation.
    public class Words
    {
        public string TeluguWord { get; set; }
        public string EnglishTranslation { get; set; }
    }

    // Class that holds a list of Words for JSON deserialization.
    public class ListofWords
    {
        public List<Words> Words { get; set; } = new List<Words>();
    }

    static void Main()
    {
        string jsonFilePath = "MyWords.json"; // JSON file path

        List<Words> words;
        try
        {
            // Attempt to load words from the JSON file
            words = LoadWordsFromJson(jsonFilePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading words: {ex.Message}");
            return; // Exit program if loading fails
        }

        while (true)
        {
            Console.Write("\nPlease enter a Telugu word to translate to English: ");
            string userInput = Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(userInput))
            {
                Console.WriteLine("Invalid input. Please enter a non-empty Telugu word.");
                continue;
            }
            // Log input for debugging
            Console.WriteLine($"Searching for the word: '{userInput}'");

            // Find the word in the list (case-insensitive)
            var foundWord = words.Find(w => w.TeluguWord.Equals(userInput, StringComparison.OrdinalIgnoreCase));

            if (foundWord != null)
            {
                Console.WriteLine($"The English translation of '{userInput}' is: {foundWord.EnglishTranslation}");
            }
            else
            {
                Console.WriteLine($"Sorry, the word \"{userInput}\" was not found in the dictionary.");
            }

            // Ask the user if they want to continue
            Console.Write("Do you want to translate another word? [y/n] ");
            string continueInput = Console.ReadLine()?.ToLower();

            if (continueInput != "y")
            {
                break; // Exit the loop if the user doesn't want to continue
            }
        }

        Console.WriteLine("Thank you for using the translation, Happy to help. Goodbye!");
   
    }

    // Method to load words from the JSON file
    static List<Words> LoadWordsFromJson(string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException("The file was not found.");
        }

        using (StreamReader r = new StreamReader(filePath))
        {
            string json = r.ReadToEnd();
            if (string.IsNullOrWhiteSpace(json))
            {
                throw new InvalidDataException("The file is empty.");
            }

            ListofWords listOfWords = JsonSerializer.Deserialize<ListofWords>(json);
            if (listOfWords == null || listOfWords.Words == null)
            {
                throw new JsonException("Deserialization failed or 'Words' list is null.");
            }

            return listOfWords.Words;
        }
    }
}
