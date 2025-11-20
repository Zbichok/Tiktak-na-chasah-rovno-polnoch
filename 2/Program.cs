namespace SwitchTryCatch
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("try catch koos switch-ga");
            int input = int.Parse(Console.ReadLine());

            try
            {
                switch (input)
                {
                    case 1:
                        Console.WriteLine("1");
                        break;
                    case 2:
                        Console.WriteLine("2");
                        break;

                    default:
                        Console.WriteLine("tolstij");
                        break;

                }
            }
            catch (FormatException)
            {
              Console.WriteLine("palun sisesta kehtv number");
            }
            catch (OverflowException)
            {
              Console.WriteLine("sisestatud number on liiga suur või liiga väike.");
            }
            catch (Exception ex)
            {
              Console.WriteLine($"tekkis ootamati viga: {ex.Message}");
            }
        }
    }
}

