





namespace ForIterations
{
    class Program
    {
        static void Main(string[] args)
        {
            for (int i = 0; i < 10; i++)
            {
                //Console.WriteLine($"Iteration {i + 1}");
                if (i == 7)
                {
                    Console.WriteLine("Found 7");
                    break;

                }
            }


            for (int myValue = 0; myValue < 12; myValue++)
            {
                Console.WriteLine(myValue);
            }

            Console.ReadLine();
        }
    }
}

//// For loop example
//Console.WriteLine("For Loop Example:");
//for (int i = 0; i < 5; i++)
//{
//    Console.WriteLine($"Iteration {i + 1}");
//}
//// Foreach loop example
//Console.WriteLine("\nForeach Loop Example:");
//string[] fruits = { "Apple", "Banana", "Cherry" };
//foreach (string fruit in fruits)
//{
//    Console.WriteLine(fruit);
//}
//// While loop example
//Console.WriteLine("\nWhile Loop Example:");
//int count = 0;
//while (count < 3)
//{
//    Console.WriteLine($"Count is {count}");
//    count++;
//}
//// Do-while loop example
//Console.WriteLine("\nDo-While Loop Example:");
//int number = 0;
//do
//{
//    Console.WriteLine($"Number is {number}");
//    number++;
//} while (number < 2);
