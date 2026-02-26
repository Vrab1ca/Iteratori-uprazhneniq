using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Klinika_za_domashni_lyubimtsi
{
    public class Clinic
    {
        private Pet[] rooms;
        private int center;

        public Clinic(string name, int roomCount)
        {
            if (roomCount % 2 == 0)
                throw new InvalidOperationException("Invalid Operation!");

            Name = name;
            rooms = new Pet[roomCount];
            center = roomCount / 2;
        }

        public string Name { get; }

        public bool Add(Pet pet)
        {
            // Ред: center, center-1, center+1, center-2, center+2, ...
            int[] order = GetAddOrder();
            foreach (int i in order)
            {
                if (rooms[i] == null)
                {
                    rooms[i] = pet;
                    return true;
                }
            }
            return false;
        }

        private int[] GetAddOrder()
        {
            var order = new List<int>();
            order.Add(center);
            int left = center - 1;
            int right = center + 1;
            while (left >= 0 || right < rooms.Length)
            {
                if (left >= 0) order.Add(left--);
                if (right < rooms.Length) order.Add(right++);
            }
            return order.ToArray();
        }

        public bool Release()
        {
            // Започваме от center, вдясно, после от начало до center
            for (int i = center; i < rooms.Length; i++)
            {
                if (rooms[i] != null)
                {
                    rooms[i] = null;
                    return true;
                }
            }
            for (int i = 0; i < center; i++)
            {
                if (rooms[i] != null)
                {
                    rooms[i] = null;
                    return true;
                }
            }
            return false;
        }

        public bool HasEmptyRooms()
        {
            foreach (var r in rooms)
                if (r == null) return true;
            return false;
        }

        public void PrintRoom(int roomNumber)
        {
            var pet = rooms[roomNumber - 1];
            Console.WriteLine(pet != null ? pet.ToString() : "Room empty");
        }

        public void PrintAll()
        {
            for (int i = 0; i < rooms.Length; i++)
                PrintRoom(i + 1);
        }
    }
}