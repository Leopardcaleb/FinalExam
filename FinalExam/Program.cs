Question1();

static void Question1()
{
    Console.WriteLine("Welcome to CSCI 1250!");
    Console.WriteLine("My motto is \"Practice makes progress.\"");
    Console.WriteLine("Time to write some code.");
    Console.WriteLine();
}
Question2();

static void Question2()
{
    string itemName = "Notebook";
    int Quantity = 5;
    double Price = 2.49;
    bool inStock = true;
    Console.WriteLine("Item Name: " + itemName);
    Console.WriteLine("Quantity: " + Quantity);
    Console.WriteLine("Price: " + Price);
    Console.WriteLine("In Stock: " + inStock);
}
Question3();

static void Question3()
{
    Console.WriteLine("What is your name? ");
    string name = Console.ReadLine();
    Console.WriteLine("How old are you? "); 
    int age = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine("Hello, " + name + "! " + "Next year, you will be " + (age + 1));
}

Question4();

static void Question4()
{
    Console.WriteLine("Enter two whole numbers: ");
    int num1 = Convert.ToInt32(Console.ReadLine());
    int num2 = Convert.ToInt32(Console.ReadLine());
    int sum = num1 + num2;
    int difference = num1 - num2;
    int product = num1 * num2;
    int quotient = num1 / num2;
    int remainder = num1 % num2;
    Console.WriteLine("Sum: " + sum);
    Console.WriteLine("Difference: " + difference);
    Console.WriteLine("Product: " + product);
    Console.WriteLine("Quotient: " + quotient);
    Console.WriteLine("Remainder: " + remainder);
}
Question5();

static void Question5()
{
   Console.WriteLine("What is the radius of the circle? ");
   double radius = Convert.ToDouble(Console.ReadLine());
   double area = Math.PI * radius * radius;
   area = Math.Round(area, 2);
   Console.WriteLine("The area of the circle is: " + area);
}
Question6();

static void Question6()
{
    Console.WriteLine("What is your score?");
    int score = Convert.ToInt32(Console.ReadLine());
    if (score >= 90)
    {
        Console.WriteLine("You got an A!");
    }
   else if (score >= 80 && score < 90)
    {
        Console.WriteLine("You got a B!");
    }
   else if (score >= 70 && score < 80)
    {
        Console.WriteLine("You got a C!");
    }
    else if (score >= 60 && score < 70)
    {
        Console.WriteLine("You got a D!");
    }
    else
    {
        Console.WriteLine("You got an F!");
    }      
}
question7();

static void question7()
{
    Console.WriteLine("What is your age?");
    int age = Convert.ToInt32(Console.ReadLine());
    if (age >= 0 && age < 13)
    {
        Console.WriteLine("You are a child.");
        Console.WriteLine("You get the discount ticket price.");
    }
    else if (age >= 13 && age < 20)
    {
        Console.WriteLine("You are a teenager.");
        Console.WriteLine("You get the regular ticket price.");
    }
    else if (age >= 20 && age < 65)
    {
        Console.WriteLine("You are an adult.");
        Console.WriteLine("You get the regular ticket price.");
    }
    else if (age >= 65)
    {
        Console.WriteLine("You are a senior citizen.");
        Console.WriteLine("You get the discount ticket price.");
    }
    else
    {
        Console.WriteLine("Invalid age entered.");
    }
}
Question8();

static void Question8()
{
   Console.WriteLine("Enter the magic word: ");
   string magicword = "please";
   string userInput = Console.ReadLine();
   int attempts = 1;
   while (userInput != magicword)
   {
       Console.WriteLine("That's not the magic word. Try again: "); 
       attempts++;
       userInput = Console.ReadLine();
   }
   Console.WriteLine("Congratulations! It took you " + attempts + " attempts");
}
Question9();

static void Question9()
{
   Console.WriteLine("Enter a positive whole number: ");
   int number = Convert.ToInt32(Console.ReadLine());
   int sum = 0;
   for (int i = 1; i <= number; i++)
   {
      sum += i;
   }
   Console.WriteLine("The sum of numbers from 1 to " + number + " is: " + sum);
}
Question10();

static void Question10()
{
    int number;
    string response;
   do 
   {
      Console.WriteLine("Enter a number: ");
      number = Convert.ToInt32(Console.ReadLine());
      Console.WriteLine( + number + " doubled is: " + (number * 2));
      Console.WriteLine("Go again? (y/n)");
      response = Console.ReadLine();
   } while (response.ToLower() == "y");
   Console.WriteLine("Goodbye!");
}
Question11();

static void Question11()
{
Console.WriteLine("How many rows do you want in the triangle? ");
int rows = Convert.ToInt32(Console.ReadLine());
for (int i = 1; i <= rows; i++)
{
    for (int j = 1; j <= i; j++)
    {
        Console.Write("*");
    }
    Console.WriteLine();
}
}
Question12();

static void Question12()
{
   Console.WriteLine("What is the temperature in Celsius?");
    double celsius = Convert.ToDouble(Console.ReadLine());
    double fahrenheit = (celsius * 9 / 5) + 32;
    fahrenheit = Math.Round(fahrenheit, 2);
    Console.WriteLine("The temperature in Fahrenheit is: " + fahrenheit);
}
Question13();

static void Question13()
{
   Console.WriteLine("Enter number 1: ");
   int num1 = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine("Enter number 2: ");
    int num2 = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine("Enter number 3: ");
    int num3 = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine("Enter number 4: ");
    int num4 = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine("Enter number 5: ");
    int num5 = Convert.ToInt32(Console.ReadLine());
    int[] numbers = new int[] { num1, num2, num3, num4, num5 };
    Console.WriteLine("In reverse order: ");
    for (int i = numbers.Length - 1; i >= 0; i--)
    {
        Console.WriteLine(numbers[i]);
    }

}
Question14();

static void Question14()
{
    Console.WriteLine("Enter a word: ");
    string word = Console.ReadLine();
    Console.WriteLine("Length of the word: " + word.Length);
    Console.WriteLine("Uppercase: " + word.ToUpper());
    Console.WriteLine("First letter: " + word[0]);
    Console.WriteLine("Last letter: " + word[word.Length - 1]);
}
Question15();

static void Question15()
{
  Console.WriteLine("Favorite food 1: ");
    string food1 = Console.ReadLine();
        Console.WriteLine("Favorite food 2: ");
        string food2 = Console.ReadLine();
        Console.WriteLine("Favorite food 3: ");
        string food3 = Console.ReadLine();
        string[] favoriteFoods = new string[] { food1, food2, food3 };
        StreamWriter sw = new StreamWriter("foods.txt");
        sw.WriteLine(food1);
        sw.WriteLine(food2);
        sw.WriteLine(food3);
        sw.Close();
        Console.WriteLine("Saved to foods.txt. Here is what the file contains: ");
        StreamReader sr = new StreamReader("foods.txt");
        string line;
        while ((line = sr.ReadLine()) != null)
        {
            Console.WriteLine(line);
        }
        sr.Close(); 
}