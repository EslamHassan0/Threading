namespace CASequential
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Wallet wallet = new Wallet("eslam", 80);

            wallet.RunRandomTransactions();
            Console.WriteLine("----------------");
            Console.WriteLine($"{wallet}\n");

            wallet.RunRandomTransactions();
            Console.WriteLine("----------------");
            Console.WriteLine($"{wallet}\n");

            Console.ReadKey();
        }

        class Wallet // internal class 
        {
            public Wallet(string name, int bitcoins)
            {
                Name = name;
                Bitcoins = bitcoins;
            }

            public string Name { get; private set; }
            public int Bitcoins { get; private set; }

            public void Debit(int amount)
            {
                Bitcoins -= amount;
            }

            public void Credit(int amount)
            {
                Bitcoins += amount;
            }

            public void RunRandomTransactions()
            {
               // int[] amounts = { 10, 20, 30, -20, 10, -10, 30, -10, 40, -20 };
                int[] amounts = { 10, 20, 30, -20, 10, -10, 30, -10, 40, -20 }; // 80
                foreach (int amount in amounts)
                {
                    var absValue = Math.Abs(amount);
                    if (absValue < 0)
                    {
                        Debit(absValue);
                    }
                    else
                    {
                        Credit(absValue);

                        Console.WriteLine($"[Thread: {Thread.CurrentThread.ManagedThreadId}" +
                                         $", Processor Id: {Thread.GetCurrentProcessorId()}] {amount}");
                    }
                }
            }
            public override string ToString()
            {
                return $"[{Name} -> {Bitcoins} Bitcoins]";
            }
        }
    }
}
