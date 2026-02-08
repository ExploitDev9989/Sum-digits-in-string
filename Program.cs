namespace Sum_digits_in_string
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a sentance including 0-9 numbers to find the sum: ");
            Console.WriteLine("No double digits");
            string word = Console.ReadLine();
            int sum = 0;
            


            foreach (char words in word)
            {

                if (char.IsDigit(words))
                {
                   int num1 = int.Parse(words.ToString());
                    sum += num1;
                    
                    

                }
               
            }
            Console.WriteLine(sum);
        }
    }
}
