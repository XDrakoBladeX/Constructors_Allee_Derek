namespace Constructors_Allee_Derek
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create an instance of the Game class using the parameterized constructor
            Game favoriteGame = new Game( "The Legend of Zelda", "Adventure");
            // Display the properties of the favorite game
            Console.WriteLine($"My favorite game is {favoriteGame.title}");
            Console.WriteLine($"The genre of the game is {favoriteGame.genre}");
            //  Create an instance of the Game class using the default constructor
            Game defaultGame = new Game();
            Console.WriteLine($"My default game is {defaultGame.title}");
            Console.WriteLine($"The genre of the default game is {defaultGame.genre}");
        }
    }
}
