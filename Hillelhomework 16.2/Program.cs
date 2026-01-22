double num;
string notNum;

Console.WriteLine("Enter a number:");
notNum = Console.ReadLine();

try
{

    if (double.TryParse(notNum, out num))
    {
        Console.WriteLine($"You entered the number: {num}");
    }
    else
    {
        throw new FormatException("Input was not a valid number.");
    }
}
catch (FormatException ex)
{
    Console.WriteLine(ex.Message);
    Console.WriteLine($"You entered: {notNum}");
}

