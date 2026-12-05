namespace Decisions
{
    class Program
    {
        static void Main(string[] args)
        {

            //Console.WriteLine("Mandus gifts.");
            //Console.Write("Choose a door: 1, 2, or 3: ");
            //string userValue = Console.ReadLine();

            //string message = "";

            //if (userValue == "1")
            //    message = "You won!";
            //else if (userValue == "2")
            //    message = "You won a boat!";
            //else if (userValue == "3")
            //    message = "You won a dog!";
            //else
            //{
            //    message = "You lost or we didn't know what you chose, maybe you should try again!";
            //}

            //Console.WriteLine(message);
            //Console.ReadLine();


            Console.WriteLine("Mandus gifts.");
            Console.Write("Choose a door: 1, 2, or 3: ");
            string userValue = Console.ReadLine();

            string message = (userValue == "1") ? "boat" : "strand of lint";

            //Console.Write("You won a ");
            Console.WriteLine("You entered {0}, therefore you win {1}.", userValue, message);
            //Console.Write(".");
            Console.ReadLine();


            //(userValue == "2") ? "You won a boat!" :
            //                 (userValue == "3") ? "You won a dog!" :
            //                 "You lost or we didn't know what you chose, maybe you should try again!";


        }
    }
}