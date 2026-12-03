using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Constructors_Allee_Derek
{
    internal class Game
    {
        //  Properties of the Game class
        public string title;
        public string genre;


        //   Parameterized constructor with default values for title and genre
        public Game(string title = "Unknown Title", string genre = "Casual")
        {
            this.title = title;
            this.genre = genre;
        }
    }
}
