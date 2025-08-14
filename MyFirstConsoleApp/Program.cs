using PasswordGenerator;

Console.WriteLine("What is your name?");
var name = Console.ReadLine();
var currentDate = DateTime.Now;
var pwd = new Password();
var password = pwd.Next();

Console.WriteLine($"Hello, {name}! and date is {currentDate} and password is {password.ToString()}");