class Program
{
    static void Main()
    {
        Console.WriteLine("Enter the first number:");
        if (!int.TryParse(Console.ReadLine(), out int a))
        {
            Console.WriteLine("Error! Invalid input for the first number.");
            return;
        }

        Console.WriteLine("Enter the second number:");
        if (!int.TryParse(Console.ReadLine(), out int b))
        {
            Console.WriteLine("Error! Invalid input for the second number.");
            return;
        }

        Console.WriteLine("Enter operator (& | ^):");
        string op = Console.ReadLine();

        int result;
        switch (op)
        {
            case "&":
                result = a & b;
                break;
            case "|":
                result = a | b;
                break;
            case "^":
                result = a ^ b;
                break;
            default:
                Console.WriteLine("Error! Invalid operator.");
                return;
        }

        Console.WriteLine("Result:");
        Console.WriteLine($"Decimal: {result}");
        Console.WriteLine($"Binary: {Convert.ToString(result, 2)}");
        Console.WriteLine($"Hexadecimal: {result:X}");
    }
} 