
string letter = Console.ReadLine()!;
string sentence = Console.ReadLine()!;

// Jag använder två arrayer för att kunna jämföra
// varje bokstav med motsvarande ord på samma index.
string[] wordArray = sentence.Split(' ');
char[] characters = letter.ToCharArray();


// Om antalet ord och bokstäver inte är lika
// kan det inte finnas en korrekt one-to-one mapping.
if (wordArray.Length != characters.Length)
{
    Console.WriteLine("False");
    return;
}

// Jag använder en List istället för en vanlig array
// eftersom jag vill kunna lägga till objekt dynamiskt.
List<LetterWord> gandalfLetterWords = new List<LetterWord>();


// Jag valde for istället för foreach eftersom jag
// behöver använda samma index i båda arrayerna.
for (int i = 0; i < characters.Length; i++)
{
    char currentLetter = characters[i];
    string currentWord = wordArray[i];


    // Här använder jag foreach eftersom jag inte
    // behöver något index, bara objektets egenskaper.
    foreach (LetterWord letterWord in gandalfLetterWords)
    {
        // Conflict 1:
        // Samma bokstav är kopplad till olika ord.
        if (currentLetter == letterWord.Letter &&
            currentWord != letterWord.Word)
        {
            Console.WriteLine("False");
            return;
        }

<
        // Conflict 2:><
        // Samma ord är kopplat till olika bokstäver.
        if (currentLetter != letterWord.Letter &&
            currentWord == letterWord.Word)
        {
            Console.WriteLine("False");
            return;
        }
    }


    // Om ingen konflikt hittades skapar jag ett
    // objekt som innehåller bokstaven och ordet.
    LetterWord newPair = new LetterWord();

    newPair.Letter = currentLetter;
    newPair.Word = currentWord;


    // Objektet läggs till efter foreach-loopen.
    // Då har alla tidigare kopplingar kontrollerats,
    // och jag ändrar inte listan medan den itereras.
    gandalfLetterWords.Add(newPair);
}


Console.WriteLine("True");

// Klassen beskriver vilka egenskaper varje objekt
// i listan ska innehålla.
class LetterWord
{
    public char Letter { get; set; }
    public string Word { get; set; } = "";
}
