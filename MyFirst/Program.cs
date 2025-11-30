class Program
{
    static void Main(string[] args)
    {
        Random random = new Random();
        bool playAgain = true;
        int min = 1;
        int max = 50;
        int guess;
        int num;
        int guesses;
        String response;

        while(playAgain)
        {
            guess = 0;
            guesses = 0;
            response = "";
            num = random.Next(1, 51);

            while(guess != num)
            {
                Console.WriteLine("Guess a number between " + min + " and " + max);
                guess = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Guess: " + guess);

                if (guess > num)
                {
                    Console.WriteLine(guess +" is too high");
                }
                else if(guess < num)
                {
                    Console.WriteLine(guess + " is too low");
                }
                guesses++;
            }

            Console.WriteLine("Number: "+num);
            Console.WriteLine("You Winnnnnnnn");
            Console.WriteLine("Guesses: " + guesses);
            Console.WriteLine("Would you like to play again?(Y/N)");
            response = Console.ReadLine();
            response = response.ToUpper();

            if (response == "Y")
            {
                playAgain = true;
            }
            else
            {
                playAgain = false;
            }
        }

        Console.WriteLine("thanks for playing");

    }
}