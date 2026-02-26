namespace Obkhozhdane_na_svarzan_spisak
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n = int.Parse(Console.ReadLine());
            var list = new LinkedList<int>();

            for (int i = 0; i < n; i++)
            {
                string[] parts = Console.ReadLine().Split(' ');
                string command = parts[0];
                int number = int.Parse(parts[1]);

                if (command == "Add")
                    list.Add(number);
                else if (command == "Remove")
                    list.Remove(number);
            }

            Console.WriteLine(list.Count);
            Console.WriteLine(string.Join(" ", list));
        }
    }
}
