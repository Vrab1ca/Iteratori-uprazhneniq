namespace Kolekciq
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ListyIterator<string> iterator = null;

            string line;
            while ((line = Console.ReadLine()) != "END")
            {
                string[] parts = line.Split(' ');
                string command = parts[0];

                try
                {
                    if (command == "Create")
                    {
                        var elements = parts.Length > 1
                            ? new List<string>(parts[1..])
                            : new List<string>();
                        iterator = new ListyIterator<string>(elements);
                    }
                    else if (command == "Move")
                    {
                        Console.WriteLine(iterator.Move());
                    }
                    else if (command == "HasNext")
                    {
                        Console.WriteLine(iterator.HasNext());
                    }
                    else if (command == "Print")
                    {
                        iterator.Print();
                    }
                    else if (command == "PrintAll")
                    {
                        Console.WriteLine(string.Join(" ", iterator));
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }
    }
}
