// See https://aka.ms/new-console-template for more information
Console.WriteLine("Welcome to the Letter Grade Converter");

string choice = "y";
while (choice == "y"){
    string grade = "F";
    Console.Write("\nEnter numerical grade: ");
    int nbrGrade = Convert.ToInt32(Console.ReadLine());

    if (nbrGrade >= 88) { grade = "A"; }
    else if (nbrGrade >= 80) { grade = "B"; }
    else if (nbrGrade >= 67) { grade = "C"; }
    else if (nbrGrade >= 60) { grade = "D"; }
    else { grade = grade; }
    Console.WriteLine("Letter grade: "+grade);
    Console.Write("\nContinue? (y/n): ");
    choice = Console.ReadLine();
}
