namespace P_4_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to the Squares and Cubers Table");
            String choice = "y";
            while (choice == "y" || choice == "Y") 
            {
                Console.Write("\nEnter an integer: ");
                int nbr = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("\nnumber\tsquare\tcubed");
                Console.WriteLine("======\t======\t=====");
                for (int i = 0; i <= nbr; i++)
                {
                    int square = i * i;
                    int cubed = i * i * i;
                    Console.WriteLine(i + "\t" + square + "\t" + cubed);
                }
                Console.Write("\nContinue? (y/n): ");
                Console.ReadLine();
            }
        }
    }
}
