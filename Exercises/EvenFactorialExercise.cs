using System.Numerics;

public class EvenFactorialExercise : IExercise
{
    public string Name => "Even Factorial";

    public string Level => "Medium";

    public void Execute()
    {
        FindEvenFactorials(15,45);
    }

    public void FindEvenFactorials(int m, int n)
    {
        if (m < 0 || n < 0 || m > n)
        {
            Console.WriteLine("Rango invalido");
            return;
        }

        BigInteger currentFactorial = 1;

        for (int i = 1; i < m; i++)
        {
            currentFactorial *= i;
        }

        for (int i = m ; i <= n; i++)
        {
            if (i > 0)
            currentFactorial *= i;


            string factorialText = currentFactorial.ToString();

            char firstDigit = factorialText[0];


            if (firstDigit == '2'|| firstDigit == '4' || firstDigit == '6' || firstDigit == '8')
            {
                Console.WriteLine($"Número: {i} | Factorial empieza con: {firstDigit} | Valor completo: {factorialText}");
            }
        }
    }

}

