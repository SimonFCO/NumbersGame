namespace NumbersGame
{
    internal class Program
    {
        static bool hasGuessedCorrectly = false;
        static void Main(string[] args)
        {

            //This just initialise the variables that i will use
            int playerGuess;
            int computerGuess;
            int guesses = 0;

            

            // This randomizes the number the computer picks
            Random random = new Random();
            computerGuess = random.Next(1, 21);

            Console.WriteLine("Välkommen! Jag tänker på ett nummer. Kan du gissa vilket? Du får fem försök.");

            // This is the main loop that will run a maximum of 5 times and each run will check if the input given (the answer) is correct or wrong
            while (hasGuessedCorrectly == false && guesses != 5)
            {
                guesses += 1;
                checkGuess(Convert.ToInt32(Console.ReadLine()), computerGuess);  
            }
            // If the player fails to guess the answer 5 times then this will run and output some text saying the user failed
            if (hasGuessedCorrectly == false)
            {
                Console.Clear();
                Console.WriteLine("Tyvärr du lyckades inte gissa talet på fem försök!");
            }
        }
        // This is the function that checks if the players guess is the same as the computers
        static void checkGuess(int playerGuess, int computerGuess)
        {
            if (playerGuess < computerGuess)
            {
                Console.WriteLine("Tyvärr du gissade för lågt!");
            }
            else if (playerGuess > computerGuess)
            {

                Console.WriteLine("Tyvärr du gissade för högt!");
            }
            else
            {
                Console.WriteLine("Wohoo! Du gjorde det!");
                hasGuessedCorrectly = true;
            }
        }
    }
}
