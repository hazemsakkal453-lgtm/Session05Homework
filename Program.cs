// See https://aka.ms/new-console-template for more information
//Console.WriteLine("enter num");
//int num = Convert.ToInt32(Console.ReadLine());
//if (num == 0)
//{
//    Console.WriteLine("the number is zero.");
//}
//else if (num < 0)
//{
//    Console.WriteLine($"{num} is negative.");
//}
//else
//{
//    Console.WriteLine($"{num} is positive.");
//}







//Console.WriteLine("username: ");
//string name = Console.ReadLine();
//if (name == "admin")
//{
//    Console.WriteLine("password: ");
//    string pass = Console.ReadLine();

//    if (pass == "1234")
//    {
//        Console.WriteLine("welcome, admin");

//    }
//    else
//    {
//        Console.WriteLine("wrong password");
//    }
//}
//else
//{
//    Console.WriteLine("user not found");
//}





//Console.Write("enter yuor age: ");
//int age = Convert.ToInt32(Console.ReadLine());
//if (age >= 18)
//{
//    Console.WriteLine("yor are: Adult");
//}
//else
//{
//    Console.WriteLine("You are: Minor");
//}



Console.Write("Enter first number: ");
int num1 = Convert.ToInt32(Console.ReadLine());
Console.Write("Enter second number: ");
int num2 = Convert.ToInt32(Console.ReadLine());
int max = num1 > num2 ? num1 : num2;
Console.WriteLine($"the bigger number is: {max}");

