public class KthPrimeExercise : IExercise
{
    public string Name => "Kth Prime";

    public string Level => "Medium";

    public void Execute()
    {
        FindKthPrime(14, 3);
    }

    public int FindKthPrime(int nStart, int kPrime) {

        int foundPrimes = 0;
        int currentNumber = nStart;

        while (foundPrimes < kPrime)
        {

            if (IsPrime(currentNumber))
            foundPrimes++;

            if (foundPrimes == kPrime)
            {
                Console.WriteLine($"number {currentNumber} is kth {kPrime} prime of {nStart}");
                return currentNumber;
            }

            currentNumber++;
        }

        return -1;
    }

    private bool IsPrime(int num) {

        if (num < 2) return false;
        if (num == 2) return true;
        if (num % 2 == 0) return false;

        int limit = (int)Math.Sqrt(num);
        for (int i = 3  ; i <= limit; i += 2)
        {
            if (num % i == 0)
            return false;
        }
 
        Console.WriteLine($"number {num} is prime");
        return true;
    }
}

