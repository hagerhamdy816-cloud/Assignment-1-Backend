using System.ComponentModel;
using System.Text;
using System.Threading.Channels;
using System.Xml;

namespace Assignment_1_Backend
{
    internal class Program
    {
        static void Main(string[] args)
           
        {
            //1. Write a program that reads two numbers from the user and prints their sum, difference,
            //product, and quotient(Arithmetic Operators).

            //Console.WriteLine("enter first number: ");
            //double num1 = Convert.ToDouble(Console.ReadLine());

            //Console.WriteLine("enter second number: ");
            //double num2 = Convert.ToDouble(Console.ReadLine());

            //double sum = num1 + num2;
            //double difference = num1 - num2;
            //double product = num1 * num2;

            //Console.WriteLine("Sum = " + (num1 + num2));
            //Console.WriteLine("difference = " + (num1 - num2));
            //Console.WriteLine("product = " + (num1 * num2));

            //if (num2 != 0)
            //    Console.WriteLine("Quotient: " + (num1 / num2));
            //else
            //    Console.WriteLine("Quotient: cannot divide by zero");


            // 2. Create a program that compares two numbers and prints whether they are equal or not 
            // (Relational Operators).

            //Console.WriteLine("enter first number: ");
            //int num1 = Convert.ToInt32(Console.ReadLine());

            //Console.WriteLine("enter second number: ");
            //int num2 = Convert.ToInt32(Console.ReadLine());

            //if (num1 == num2)
            //{
            //    Console.WriteLine("equals");
            //}
            //else
            //{
            //    Console.WriteLine("not equal");
            //}

            // 3.Write code using Logical Operators to check if the user’s age is greater than 18 and salary
            // is greater than 5000.

            //Console.WriteLine("enter your age: ");
            //int age = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine("enter your salary: ");
            //int salary = Convert.ToInt32(Console.ReadLine());
            //if (age > 18 && salary > 5000)
            //{
            //    Console.WriteLine("valid");
            //}
            //else
            //{
            //    Console.WriteLine("not valid");
            //}


            // 4. Demonstrate the difference between `x = y;` and `x += y;` with examples (Assignment Operators).

            // `x = y;` --> that mean assigns value of y to x (makes y and x equals whatever was they are)
            // `x += y;` --> it adds y to the current value of x

            // example 1
            //int x = 10;
            //int y = 2;
            //x = y;
            //Console.WriteLine(x);
            //Console.WriteLine("After x = y; x = " + x + ", y = " + y);

            //// example 2
            //int a = 10;
            //int b = 2;
            //Console.WriteLine(a);
            //Console.WriteLine("After a += b; a = " + a + ", b = " + b);


            // 5. Write a program that demonstrates the use of Unary Operators (++ and --) on a variable. 

            //int x = 10;
            //Console.WriteLine(++x); //11
            //Console.WriteLine(x++); //11
            //Console.WriteLine(x); //12

            //Console.WriteLine(--x); //11
            //Console.WriteLine(x--); //11
            //Console.WriteLine(x); //10


            // 6. Use the Ternary Operator to check if a number is even or odd. 

            //Console.WriteLine("enter your number: ");
            //int num = Convert.ToInt32(Console.ReadLine());
            //string result = (num % 2 == 0) ? "even" : "odd";
            //Console.WriteLine(result);

            // 7. Demonstrate the Null-Coalescing Operator (`??` and `??=`) on a nullable string variable. 

            // ?? → returns left if not null, otherwise right.
            // ??= → assign right if left is null.

            //string name = null;
            //string displayName = name ?? "Guest";
            //Console.WriteLine(displayName);

            //string user = null;
            //user ??= "DefaultUser";
            //Console.WriteLine(user);

            // 8. Write a program that shows the difference between string concatenation using `+` and 
            // string interpolation.

            //// string concatenation using `+`
            //string name = "Hager";
            //int age = 22;
            //string message = "Name: " + name + ", Age: " + age;
            //Console.WriteLine(message);

            //// string interpolation.
            //string namee = "Hager";
            //int agee = 22;
            //Console.WriteLine($"Name: {namee}, Age: {agee}");

            // 9. Write a program that prints the current date in the format `dd/MM/yyyy` using string formatting.

            //DateTime currentDate = DateTime.Now;
            //string formattedDate = currentDate.ToString("dd/MM/yyyy");
            //Console.WriteLine("currentDate: " + formattedDate);

            // 10. Show an example proving that strings are immutable (use `Replace` and check whether 
            // the reference changes or not).

            //string original = "Hello World";
            //int originalHash = original.GetHashCode();

            //string modified = original.Replace("World", "C#");
            //int modifiedHash = modified.GetHashCode();


            //Console.WriteLine("Original: " + original);
            //Console.WriteLine("Original hash code: " + originalHash);

            //Console.WriteLine("Modified: " + modified);
            //Console.WriteLine("Modified hash code: " + modifiedHash);

            //Console.WriteLine(Object.ReferenceEquals(original, modified));

            // 11. Write code using StringBuilder to add 3 different sentences and then remove one of them.

            //StringBuilder sb = new StringBuilder();
            //sb.AppendLine("Hello World ");
            //sb.AppendLine("How are you ?");
            //sb.AppendLine("Web Development");
            //Console.WriteLine(sb);

            //sb.Remove(12, 13);
            //Console.WriteLine(sb);


            // 12. Write a program that reads a student’s grade and prints 'Pass' if >= 50, otherwise 'Fail'. 

            //Console.WriteLine("Enter your Grade: ");
            //int grade = Convert.ToInt32(Console.ReadLine());
            //if (grade >= 50)
            //{
            //    Console.WriteLine("Pass");
            //}
            //else
            //{
            //    Console.WriteLine("Fail");
            //}

            // 13. Create a switch statement that checks a number from 1 to 3 and prints 'One', 'Two', or 'Three'.

            //Console.WriteLine("Enter Number (1-3): ");
            //int number = Convert.ToInt32(Console.ReadLine());
            //switch (number)
            //{
            //    case 1:
            //        Console.WriteLine("One");
            //        break;
            //    case 2:
            //        Console.WriteLine("Two");
            //        break;
            //    case 3:
            //        Console.WriteLine("Three");
            //        break;
            //    default:
            //        Console.WriteLine("Invalid number");
            //        break;
            //}


            // 14. Rewrite the previous example using a switch expression . 

            //Console.WriteLine("Enter Number (1-3): ");
            //int number = Convert.ToInt32(Console.ReadLine());
            //string result = number switch
            //{
            //    1 => "One",
            //    2 => "Two",
            //    3 => "Three",
            //    _ => "Other"
            //};
            //Console.WriteLine(result);

            // 15. Write a for loop that prints numbers from 1 to 10.
            //for (int i = 1; i <= 10; i++)
            //{
            //    Console.WriteLine(i);
            //}

            // 16. Write a foreach loop that prints the names of 5 students stored in an array.
            //string[] students = { "Hager", "Sara", "Omar", "Ali", "Mona" };
            //foreach (string student in students)
            //{
            //    Console.WriteLine(student);
            //}

            // 17. Write a while loop that keeps asking the user to enter numbers and sums them until the user enters 0.

            //int sum = 0;
            //int number;
            //Console.WriteLine("Enter numbers to sum (enter 0 to stop):");
            //while (true)
            //{
            //    number = Convert.ToInt32(Console.ReadLine());
            //    if (number == 0)
            //    {
            //        break;
            //    }
            //    sum += number;
            //}
            //Console.WriteLine("Total Sum = " + sum);

            // 18. Write a do-while loop that asks the user to enter a password and repeats until the user enters '1234'.

            //string password;
            //do
            //{
            //    Console.WriteLine("Enter password (enter 1234 to stop): ");
            //    password = Console.ReadLine();
            //}
            //while (password != "1234");
            //Console.WriteLine("Access");

            // 19. Create a 2D array (3x3), fill it with numbers 1–9, and print it.

            //int[,] matrix = new int[3, 3]
            //{
            //    {1, 2, 3},
            //    {4, 5, 6},
            //    {7, 8, 9}
            //};

            //for (int row = 0; row < 3; row++)
            //{
            //    for (int col = 0; col < 3; col++)
            //    {
            //        Console.Write(matrix[row, col] + " ");
            //    }
            //    Console.WriteLine();
            //}

            // 20. Write a program that demonstrates the difference between shallow copy and deep copy 
            // on an integer array.

            int[] original = { 1, 2, 3 };

            int[] shallowCopy = original;

            int[] deepCopy = (int[])original.Clone();

            shallowCopy[0] = 99;
            deepCopy[1] = 77;

            Console.WriteLine("Original:     " + string.Join(", ", original));
            Console.WriteLine("ShallowCopy:  " + string.Join(", ", shallowCopy));
            Console.WriteLine("DeepCopy:     " + string.Join(", ", deepCopy));
        }
    }
}
