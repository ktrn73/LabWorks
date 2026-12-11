static long Factorial(int n) => n <= 1 ? 1 : n * Factorial(n - 1);

for (int n = 1; n <= 10; n++)
    Console.WriteLine($"{n}! = {Factorial(n)}");
