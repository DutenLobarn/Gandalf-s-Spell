namespace SimpleMethod
{
    class Program
    {
        static void Main(string[] args)
        {
            //before using helper methods

            //Console.WriteLine("The Name Game");

            Console.Write("What's your first name? ");
            string fName = Console.ReadLine();

            Console.Write("What's your last name? ");
            string lName = Console.ReadLine();

            Console.Write("What's your city? ");
            string city = Console.ReadLine();

            //char[] fNameArray = fName.ToCharArray();
            //Array.Reverse(fNameArray);

            //char[] lNameArray = lName.ToCharArray();
            //Array.Reverse(lNameArray);

            //char[] cityArray = city.ToCharArray();
            //Array.Reverse(cityArray);

            //string result = "";

            //foreach (char item in fNameArray)
            //{
            //    result += item;
            //}

            //foreach (char item in lNameArray)
            //{
            //    result += item;
            //}

            //foreach (char item in cityArray)
            //{
            //    result += item;
            //}

            //Console.WriteLine("Results: " + result);



            //string reversedFName = ReverseString(fName);
            //string reversedLName = ReverseString(lName);
            //string reversedCity = ReverseString(city);

            DisplayResult(
                ReverseString(fName),
                ReverseString(lName),
                ReverseString(city)
                );

            Console.WriteLine();

            DisplayResult(
              ReverseString(fName)
              + " " +
              ReverseString(lName)
                + " " +
              ReverseString(city)
              );

            Console.ReadLine();


        }


        //private static void ReverseString(string message)
        //{

        //    char[] messageArray = message.ToCharArray();
        //    Array.Reverse(messageArray);


        //    foreach (char item in messageArray)
        //    {
        //        Console.Write(item);
        //    }
        //    Console.Write(" ");
        //}

        private static string ReverseString(string message)
        {
            char[] messageArray = message.ToCharArray();
            Array.Reverse(messageArray);
            return String.Concat(messageArray);
        }

        private static void DisplayResult(string reversedFName, string reversedLName, string reversedCity)
        {

            Console.Write("Results: ");

            Console.Write(String.Format("{0} {1} {2}",
               reversedFName,
               reversedLName,
               reversedCity));
        }

        private static void DisplayResult(string message)
        {

            Console.Write("Results: ");

            Console.Write(message);
        }

    }
}