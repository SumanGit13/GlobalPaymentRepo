// See https://aka.ms/new-console-template for more information
using ElevatorOperations;
using System.Text.RegularExpressions;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");

       
   
        //string pattern = "^[1-5]$";
        //bool val= Regex.IsMatch("3", pattern);

  


    ElevatorClass EC = new ElevatorClass();
        EC.MainMethod();
    }
}