using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("airchie davaleba (1-10): ");
        int choice = int.Parse(Console.ReadLine());

        if (choice == 1)
            Login();
        else if (choice == 2)
            GradeCalculator();
        else if (choice == 3)
            Discount();
        else if (choice == 4)
            DayOfWeek();
        else if (choice == 5)
            TrafficLight();
        else if (choice == 6)
            ATM();
        else if (choice == 7)
            PassFail();
        else if (choice == 8)
            Calculator();
        else if (choice == 9)
            Voting();
        else if (choice == 10)
            Bonus();
        else
            Console.WriteLine("Invalid choice");
    }

    static void Login()
    {
        Console.Write("Enter username: ");
        string username = Console.ReadLine();
        Console.Write("Enter password: ");
        string password = Console.ReadLine();

        if (username == "admin" && password == "1234")
            Console.WriteLine("Login Successful!");
        else
            Console.WriteLine("Invalid credentials!");
    }

    static void GradeCalculator()
    {
        Console.Write("Enter marks: ");
        int marks = int.Parse(Console.ReadLine());

        if (marks >= 90)
            Console.WriteLine("Grade: A+");
        else if (marks >= 80)
            Console.WriteLine("Grade: A");
        else if (marks >= 70)
            Console.WriteLine("Grade: B");
        else
            Console.WriteLine("Grade: C or below");
    }

    static void Discount()
    {
        Console.Write("Enter amount: ");
        double amount = double.Parse(Console.ReadLine());

        double discount = (amount > 1000) ? amount * 0.10 : amount * 0.05;
        Console.WriteLine("Discount: " + discount);
    }

    static void DayOfWeek()
    {
        Console.Write("Enter day number (1-7): ");
        int day = int.Parse(Console.ReadLine());

        if (day == 1)
            Console.WriteLine("Monday");
        else if (day == 2)
            Console.WriteLine("Tuesday");
        else if (day == 3)
            Console.WriteLine("Wednesday");
        else if (day == 4)
            Console.WriteLine("Thursday");
        else if (day == 5)
            Console.WriteLine("Friday");
        else if (day == 6)
            Console.WriteLine("Saturday");
        else if (day == 7)
            Console.WriteLine("Sunday");
        else
            Console.WriteLine("Invalid day number");
    }

    static void TrafficLight()
    {
        Console.Write("Enter signal (Red/Yellow/Green): ");
        string signal = Console.ReadLine();

        if (signal == "Red")
            Console.WriteLine("Stop!");
        else if (signal == "Yellow")
            Console.WriteLine("Get Ready!");
        else if (signal == "Green")
            Console.WriteLine("Go!");
        else
            Console.WriteLine("Invalid signal");
    }

    static void ATM()
    {
        Console.Write("Enter balance: ");
        double balance = double.Parse(Console.ReadLine());

        Console.Write("Enter withdrawal amount: ");
        double withdrawal = double.Parse(Console.ReadLine());

        if (withdrawal <= 0)
            Console.WriteLine("Invalid withdrawal amount");
        else if (withdrawal > balance)
            Console.WriteLine("Insufficient balance");
        else
            Console.WriteLine("Withdrawal successful! Remaining balance: " + (balance - withdrawal));
    }

    static void PassFail()
    {
        Console.Write("Enter score: ");
        int score = int.Parse(Console.ReadLine());

        if (score >= 50)
            Console.WriteLine("Pass");
        else
            Console.WriteLine("Fail");
    }

    static void Calculator()
    {
        Console.Write("Enter first number: ");
        double a = double.Parse(Console.ReadLine());

        Console.Write("Enter second number: ");
        double b = double.Parse(Console.ReadLine());

        Console.Write("Enter operator (+, -, *, /): ");
        string op = Console.ReadLine();

        if (op == "+")
            Console.WriteLine("Result: " + (a + b));
        else if (op == "-")
            Console.WriteLine("Result: " + (a - b));
        else if (op == "*")
            Console.WriteLine("Result: " + (a * b));
        else if (op == "/")
        {
            if (b != 0)
                Console.WriteLine("Result: " + (a / b));
            else
                Console.WriteLine("Division by zero not allowed");
        }
        else
            Console.WriteLine("Invalid operator");
    }

    static void Voting()
    {
        Console.Write("Enter age: ");
        int age = int.Parse(Console.ReadLine());

        if (age < 0)
            Console.WriteLine("Invalid age");
        else if (age >= 18)
            Console.WriteLine("Eligible to vote");
        else
            Console.WriteLine("Not eligible to vote");
    }

    static void Bonus()
    {
        Console.Write("Enter role (Manager/Developer/Other): ");
        string role = Console.ReadLine();

        Console.Write("Enter salary: ");
        double salary = double.Parse(Console.ReadLine());

        double bonus;

        if (role == "Manager")
            bonus = (salary > 2500) ? salary * 0.15 : salary * 0.10;
        else if (role == "Developer")
            bonus = (salary > 2000) ? salary * 0.12 : salary * 0.08;
        else
            bonus = salary * 0.05;

        Console.WriteLine("Bonus: " + bonus);
    }
}

