// See https://aka.ms/new-console-template for more information
// going to create a student registration card
Console.WriteLine("Student Registration Form ");
Console.Write("Enter first name: ");
String firstName = Console.ReadLine();
Console.Write("Enter last name: ");
String lastName = Console.ReadLine();
Console.Write("Enter year of birth: ");
// doing int b/c validation of nbr
int birthYear = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Welcome " + firstName +" " + lastName +"!");
Console.WriteLine("Your regestration is complete.");
Console.WriteLine("Your temporary password is: "+ firstName+"*"+birthYear);