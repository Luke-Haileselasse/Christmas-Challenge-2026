

namespace TwelveDaysTask
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] gifts = { "a partridge in a pear tree", "turtle doves", "French hens", "calling birds", "gold rings", "geese a-laying", "swans a-swimming", "maids a-milking", "ladies dancing", "lords a-leaping", "pipers piping", "drummers drumming" };
            Console.WriteLine("What day of Christmas is it?");
            int day = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine($"On the {day}th day of Christmas my true love sent to me {day} {gifts[day - 1]}");
            while ( day > 0 ) 
            {
                day = day - 1;
                Console.WriteLine(day + " " + (gifts[day - 1]));
            }

            Console.WriteLine("The rest of the song goes like this:");
            Console.WriteLine("On the 1st day of Christmas my true love sent to me");
            Console.WriteLine("a partridge in a pear tree");
            Console.WriteLine("On the 2nd day of Christmas my true love sent to me");
            Console.WriteLine()
            Console.WriteLine("a partridge in a pear tree");
            //For a given input n, output the gift given on that day
            //For a given input n, output all the gifts for a given day
            //E.g.
            //on the 3rd day of Christmas my true love sent to me
            //3 French Hens
            //2 Turtle Doves
            //And a partridge in a pear tree
            //Create the full lyrics from the 1st day to the 12th and output them on screen


            // Extension
            //Create a game so that the program asks the user which day a given gift is from and keep going until all the correct presents have been guessed
            //Create a scoring system so that if the person guesses all right first time, they get a perfect score, but it penalises them each time they get a guess wrong
            //Adapt your program so that the user has a choice at the start of which task they would like to do


        }
    }
}
