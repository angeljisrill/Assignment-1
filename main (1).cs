using System;

class Student
{
    string studentID;
    string name;
    string course;

   
    public Student(string studentID, string name, string course)
    {
        this.studentID = studentID;
        this.name = name;
        this.course = course;
    }

    
    public void displayInfo()
    {
        Console.WriteLine("Student ID: " + studentID);
        Console.WriteLine("Name: " + name);
        Console.WriteLine("Course: " + course);
        Console.WriteLine();
    }
}

class BankAccount
{
    private string accountNumber;
    private string accountHolder;
    private double balance;


    public BankAccount(string accountNumber, string accountHolder, double balance)
    {
        this.accountNumber = accountNumber;
        this.accountHolder = accountHolder;
        this.balance = balance;
    }


    public void deposit(double amount)
    {
        if (amount > 0)
        {
            balance += amount;
            Console.WriteLine("Deposit Successful!");
        }
        else
        {
            Console.WriteLine("Invalid deposit amount.");
        }
    }

  
    public void withdraw(double amount)
    {
        if (amount <= balance && amount > 0)
        {
            balance -= amount;
            Console.WriteLine("Withdrawal Successful!");
        }
        else
        {
            Console.WriteLine("Insufficient balance.");
        }
    }

    public void displayBalance()
    {
        Console.WriteLine("Account Number: " + accountNumber);
        Console.WriteLine("Account Holder: " + accountHolder);
        Console.WriteLine("Current Balance: " + balance.ToString("F2"));
    }
}

class Program
{
    static void Main(string[] args)
    {
  
        Student student1 = new Student("2023005", "Angel Reyes", "BS Computer Science");
        Student student2 = new Student("2023006", "Juan Dela Cruz", "BS Information Technology");

        student1.displayInfo();
        student2.displayInfo();

        BankAccount account = new BankAccount("09362717338", "Jose Rizal", 10000.00);

        account.deposit(400.00);
        account.withdraw(5000.00);
        account.displayBalance();
    }
}
