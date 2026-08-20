namespace Statement
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //IF - ELSE IF - ELSE Statement
            Console.WriteLine("Enter your marks : ");
            int marks = Convert.ToInt32(Console.ReadLine());

            if (marks >= 80)
            {
                Console.WriteLine("You have got A grade");
            }
            else if (marks >= 75)
            {
                Console.WriteLine("You have got B grade");

            }
            else if (marks >= 60)
            {
                Console.WriteLine("You have got C grade");
            }
            else if (marks >= 50)
            {
                Console.WriteLine("You have got D grade");
            }
            else
            {
                Console.WriteLine("You have got F grade");
            }
        }
    }
}
