using System.Diagnostics;
using System.Text;

namespace c__Assignment_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            // Q1 
            //a => because string is immutable create new object with every change heavy GC pressure

            //b
            //var productList = new StringBuilder();

            //for (int i = 0; i < 5000; i++) 
            //{
            //    productList.Append("prod-" + $"{i}" + "," );
            //}

            //Console.WriteLine(productList);
            //c 
            //Stopwatch sw = new Stopwatch();
            //sw.Start();
            //var productList = new StringBuilder();

            //for (int i = 0; i < 5000; i++)
            //{
            //    productList.Append("prod-" + $"{i}" + ",");
            //}

            //Console.WriteLine(productList);
            //sw.Stop();

            //Console.WriteLine(sw);
            //sw.Start();
            //var productList2 = "";

            //for (int i = 0; i < 5000; i++)
            //{
            //    productList2 += "prod-" + $"{i}" + ",";
            //}

            //Console.WriteLine(productList2);
            //sw.Stop();
            //TimeSpan ts = sw.Elapsed;
            //Console.WriteLine(sw); 
            //#endregion


            //#region Q2
            ////q2 

            ////Console.WriteLine("Enter Your Age");
            ////int age =  Convert.ToInt32(Console.ReadLine() );
            ////double price;
            ////Console.WriteLine("Enter dayOfWeek");
            ////int dayOfWeek = Convert.ToInt32(Console.ReadLine());
            ////Console.WriteLine("You have Student Valid ID");
            ////string id = Console.ReadLine();

            ////if (age < 5)
            ////{

            ////    Console.WriteLine("price : Free");
            ////}
            ////else if (age < 12)
            ////{
            ////    price = 30;
            ////    if (dayOfWeek == 6 || dayOfWeek == 7)
            ////    {
            ////        if (id == "yes")
            ////        {
            ////            Console.WriteLine($"Ticket Price is : {price += price * 0.2 }LE ");
            ////        }
            ////        else
            ////        {
            ////            Console.WriteLine($"Ticket Price is : {price + 10}LE ");
            ////        }
            ////    }

            ////    else
            ////    {
            ////        if (id == "yes")
            ////        {
            ////            Console.WriteLine($"Ticket Price is : {price += price * 0.2} LE");
            ////        }
            ////        else
            ////        {
            ////            Console.WriteLine($"Ticket Price is : {price}LE ");
            ////        }
            ////    }
            ////}
            ////else if (age < 59)
            ////{
            ////    price = 50;
            ////    if (dayOfWeek == 6 || dayOfWeek == 7)
            ////    {
            ////        if (id == "yes")
            ////        {
            ////            Console.WriteLine($"Ticket Price is : {price += price * 0.2}LE ");
            ////        }
            ////        else
            ////        {
            ////            Console.WriteLine($"Ticket Price is : {price + 10}LE ");
            ////        }
            ////    }

            ////    else
            ////    {
            ////        if (id == "yes")
            ////        {
            ////            Console.WriteLine($"Ticket Price is : {price += price * 0.2} LE");
            ////        }
            ////        else
            ////        {
            ////            Console.WriteLine($"Ticket Price is : {price}LE ");
            ////        }
            ////    }
            ////}
            ////else if (age > 60)
            ////{
            ////    price = 25;
            ////    if (dayOfWeek == 6 || dayOfWeek == 7)
            ////    {

            ////        if (id == "yes")
            ////        {
            ////            Console.WriteLine($"Ticket Price is : {price += price * 0.2}LE ");
            ////        }
            ////        else
            ////        {
            ////            Console.WriteLine($"Ticket Price is : {price + 10}LE ");
            ////        }
            ////    }

            ////    else
            ////    {
            ////        if (id == "yes")
            ////        {
            ////            Console.WriteLine($"Ticket Price is : {price += price * 0.2} LE");
            ////        }
            ////        else
            ////        {
            ////            Console.WriteLine($"Ticket Price is : {price}LE ");
            ////        }
            ////    }
            ////} 
            //#endregion


            //#region Q3
            ////string fileExtention = ".png";
            ////string fileType;


            ////switch (fileExtention)
            ////{
            ////    case ".pdf":
            ////        fileType = "PDF Document";
            ////        break;
            ////    case ".docs":
            ////        case ".doc":
            ////        fileType = "WordDocument ";
            ////        break;
            ////    case ".xlsx":
            ////    case ".xls":
            ////        fileType = "Excel SpreadSheet";
            ////        break;
            ////    case ".jpg":
            ////    case ".png":
            ////    case  ".gif":
            ////        fileType = "Image File";
            ////        break;
            ////    default:
            ////        fileType = "Unknown FileType";
            ////        break;
            ////}
            ////Console.WriteLine(fileType);

            //#endregion



            //#region Q4
            ////int temperature = 35;
            ////string wheatherAdvice =
            ////temperature < 0 ?  "Freezing!Stay indoor" : temperature < 15 ?  "Cold. wear a jacket" : temperature < 25 ? 
            ////  "Pleasent, Wheather" : temperature < 35 ? "warm , Stay hydrated" :
            ////    "Hot avoid sun exposure";
            ////Console.WriteLine(wheatherAdvice); 
            //#endregion




            //#region Q5
            ////int attempts = 0;
            ////string password;

            ////do
            ////{
            ////    Console.Write("Enter your password: ");
            ////    password = Console.ReadLine();

            ////    attempts++;

            ////    bool hasUpper = false;
            ////    bool hasDigit = false;
            ////    bool hasSpace = false;

            ////    foreach (char c in password)
            ////    {
            ////        if (char.IsUpper(c))
            ////            hasUpper = true;

            ////        if (char.IsDigit(c))
            ////            hasDigit = true;

            ////        if (char.IsWhiteSpace(c))
            ////            hasSpace = true;
            ////    }

            ////    bool isValid = true;


            ////    if (password.Length < 8)
            ////    {
            ////        Console.WriteLine("Password must be at least 8 characters.");
            ////        isValid = false;
            ////    }

            ////    else if (!hasUpper)
            ////    {
            ////        Console.WriteLine("Password must contain at least one uppercase letter.");
            ////        isValid = false;
            ////    }

            ////   else if (!hasDigit)
            ////    {
            ////        Console.WriteLine("Password must contain at least one digit.");
            ////        isValid = false;
            ////    }

            ////   else if (hasSpace)
            ////    {
            ////        Console.WriteLine("Password must NOT contain spaces.");
            ////        isValid = false;
            ////    }

            ////   else if (isValid)
            ////    {
            ////        Console.WriteLine("Password accepted!");
            ////        return;
            ////    }

            ////   else if (attempts == 5)
            ////    {
            ////        Console.WriteLine("Account locked.");
            ////        return;
            ////    }

            ////    Console.WriteLine($"Attempts left: {5 - attempts}\n");

            ////} while (true); 
            //#endregion



            //#region Q6
            ////Q6
            ////    int[] scores = { 95, 82, 47, 66, 74, 91, 38, 59, 88, 100 };


            ////    Console.WriteLine("Failing Scores:");
            ////    foreach (int score in scores)
            ////    {
            ////        if (score < 50)
            ////            Console.WriteLine(score);
            ////    }


            ////    Console.WriteLine("\nFirst score above 90:");
            ////    foreach (int score in scores)
            ////    {
            ////        if (score > 90)
            ////        {
            ////            Console.WriteLine(score);
            ////            break; 
            ////        }
            ////    }


            ////    int sum = 0;
            ////    int count = 0;

            ////    foreach (int score in scores)
            ////    {
            ////        if (score >= 40)
            ////        {
            ////            sum += score;
            ////            count++;
            ////        }
            ////    }

            ////    if (count > 0)
            ////        Console.WriteLine($"\nAverage = {sum / (double)count}");


            ////    int A = 0, B = 0, C = 0, D = 0;

            ////    foreach (int score in scores)
            ////    {
            ////        if (score >= 90 && score <= 100)
            ////            A++;
            ////        else if (score >= 80)
            ////            B++;
            ////        else if (score >= 70)
            ////            C++;
            ////        else if (score >= 60)
            ////            D++;
            ////    }

            ////    Console.WriteLine("\nGrade Count:");
            ////    Console.WriteLine($"A: {A}");
            ////    Console.WriteLine($"B: {B}");
            ////    Console.WriteLine($"C: {C}");
            ////    Console.WriteLine($"D: {D}");
            //// 
            //#endregion
        }


    } 
}


