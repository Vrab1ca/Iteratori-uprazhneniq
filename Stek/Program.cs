namespace Stek
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var stack = new CustomStack<int>();

            string line;
            while ((line = Console.ReadLine()) != "END")
            {
                string[] parts = line.Split(' ', 2);
                string command = parts[0];

                if (command == "Push")
                {
                    string[] numbers = parts[1].Split(", ");
                    foreach (var num in numbers)
                        stack.Push(int.Parse(num.Trim()));
                }
                else if (command == "Pop")
                {
                    try
                    {
                        stack.Pop();
                    }
                    catch
                    {
                        Console.WriteLine("No elements");
                    }
                }
            }

            foreach (var item in stack)
                Console.WriteLine(item);

            foreach (var item in stack)
                Console.WriteLine(item);
        }
    }
}
