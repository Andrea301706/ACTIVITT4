Console.WriteLine("Leap Year");
Console.WriteLine("Enter a year :");
int year = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Please enter if it's a Leap Year (yes/no):");
Console.ReadLine();


if (DateTime.IsLeapYear(year))
{
    Console.WriteLine("{0} is a leap year.", year);
}
else
{
    Console.WriteLine("{0} is not a leap year.", year);

}
Console.WriteLine("You entered: " + year);

