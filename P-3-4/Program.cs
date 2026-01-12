namespace P_3_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcom to the change calculator");
            String choice = "y";

            while (choice == "y" || choice == "Y")
            {
                Console.Write("\nEnter number of cents (0-99): ");
                int remaining = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine(remaining);
                int quarters = (remaining / 25);
                remaining = remaining - (quarters * 25);
                int dimes = remaining /10;
                remaining = remaining - (dimes * 10);
                int nickels = remaining / 5;
                remaining = remaining - (nickels * 5);
                int pennies = remaining / 1;
                Console.WriteLine("\nquarters: " + quarters);
                Console.WriteLine("Dimes: "+dimes);
                Console.WriteLine("Nickels: "+nickels);
                Console.WriteLine("Pennies: "+pennies);
                Console.Write("\nContinue? (y/n): ");
                choice = Console.ReadLine();
            }
        }
    }
}
