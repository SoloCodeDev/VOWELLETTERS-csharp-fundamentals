namespace VOWELLETTERS
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Write a program and ask the user to enter an English word.
            //Count the number of vowels (a, e, o, u, i) in the word.
            //So, if the user enters "inadequate", the program should display 6 on the console.

            {
                Console.WriteLine(" Please Enter an English Word");
                string inputWord = Console.ReadLine()!;

                inputWord = inputWord.ToLower();

                char[] vowels = { 'a', 'e', 'i', 'o', 'u' };
                int vowelCount = 0;

                foreach (Char c in inputWord) 

                {
                    if (Array.Exists(vowels, v => v == c ))
                        vowelCount++;

                }
                Console.WriteLine($"The total number of vowels in '{inputWord}' is: {vowelCount}");





            }
        }
    }
}
