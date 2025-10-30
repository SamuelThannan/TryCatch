namespace TryCatch
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");


            List<string> list = new List<string>() { "potatis", "lök", "champinjoner", "Snikers", "Kalsonger" };

            Console.WriteLine("Välj produkt nedan:");

            for(int i = 0; i < list.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {list[i]}");
            }

            try
            {
                int choice = Int32.Parse(Console.ReadLine());
                Console.WriteLine($"Du valde produkten: {list[choice - 1]}");
            }
            catch(Exception e)
            {
                Console.WriteLine(e.Message);
            }
            //int x;
            //int y;
            //int result;
            //try
            //{

            //Console.WriteLine("Enter first number: ");
            //x = Int32.Parse(Console.ReadLine());

            //Console.WriteLine("Enter second number: ");
            //y = Int32.Parse(Console.ReadLine());

            //result = x / y;

            //Console.WriteLine("The result is: " + result);
            //}
            //catch(Exception e)
            //{
            //    Console.WriteLine("Something went wrong...");
            //    Console.WriteLine(e);

        //}
            



        }
    }
}
