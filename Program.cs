class Program
{
	static void Main(string[] args)
	{
		Console.WriteLine("Simple Calculator App");
		while (true)
		{
			Console.WriteLine("\nEnter first number (or 'q' to quit):");
			var input1 = Console.ReadLine();
			if (string.IsNullOrWhiteSpace(input1))
			{
				Console.WriteLine("Input cannot be empty. Try again.");
				continue;
			}
			if (input1.Trim().ToLower() == "q") break;
			if (!double.TryParse(input1, out double num1))
			{
				Console.WriteLine("Invalid input. Try again.");
				continue;
			}

			Console.WriteLine("Enter operator (+, -, *, /):");
			var op = Console.ReadLine();
			if (op != "+" && op != "-" && op != "*" && op != "/")
			{
				Console.WriteLine("Invalid operator. Try again.");
				continue;
			}

			Console.WriteLine("Enter second number:");
			var input2 = Console.ReadLine();
			if (!double.TryParse(input2, out double num2))
			{
				Console.WriteLine("Invalid input. Try again.");
				continue;
			}

			double result = 0;
			bool valid = true;
			switch (op)
			{
				case "+": result = num1 + num2; break;
				case "-": result = num1 - num2; break;
				case "*": result = num1 * num2; break;
				case "/":
					if (num2 == 0)
					{
						Console.WriteLine("Cannot divide by zero.");
						valid = false;
					}
					else
						result = num1 / num2;
					break;
			}
			if (valid)
				Console.WriteLine($"Result: {result}");
		}
		Console.WriteLine("Goodbye!");
	}
}
