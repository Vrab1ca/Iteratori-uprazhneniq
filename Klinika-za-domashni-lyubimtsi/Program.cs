namespace Klinika_za_domashni_lyubimtsi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n = int.Parse(Console.ReadLine());
            var pets = new Dictionary<string, Pet>();
            var clinics = new Dictionary<string, Clinic>();

            for (int i = 0; i < n; i++)
            {
                string[] parts = Console.ReadLine().Split(' ');
                string command = parts[0];

                try
                {
                    if (command == "Create")
                    {
                        if (parts[1] == "Pet")
                        {
                            string name = parts[2];
                            int age = int.Parse(parts[3]);
                            string kind = parts[4];
                            var pet = new Pet(name, age, kind);
                            pets[name] = pet;
                            Console.WriteLine(true);
                        }
                        else // Clinic
                        {
                            string name = parts[2];
                            int rooms = int.Parse(parts[3]);
                            var clinic = new Clinic(name, rooms);
                            clinics[name] = clinic;
                        }
                    }
                    else if (command == "Add")
                    {
                        string petName = parts[1];
                        string clinicName = parts[2];
                        if (!pets.ContainsKey(petName))
                            throw new InvalidOperationException("Invalid Operation!");
                        Console.WriteLine(clinics[clinicName].Add(pets[petName]));
                    }
                    else if (command == "Release")
                    {
                        Console.WriteLine(clinics[parts[1]].Release());
                    }
                    else if (command == "HasEmptyRooms")
                    {
                        Console.WriteLine(clinics[parts[1]].HasEmptyRooms());
                    }
                    else if (command == "Print")
                    {
                        if (parts.Length == 2)
                            clinics[parts[1]].PrintAll();
                        else
                            clinics[parts[1]].PrintRoom(int.Parse(parts[2]));
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message == "Invalid Operation!" ? "Invalid Operation!" : "Invalid Operation!");
                }
            }
        }
    }
}
