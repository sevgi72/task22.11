using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task22._11
{
    internal class Hotel
    {
        public string Name { get; set; }
        private Room[] Rooms { get; set; } = new Room[0];
        public void AddRoom(Room room)
        {
            int currentLength = Rooms.Length;
            Array.Resize(ref Rooms, currentLength + 1);
            Rooms[currentLength-1] = room;
        }
    }
}
