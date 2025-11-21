using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task22._11
{
    class NotAvailableException : Exception
    {
        public NotAvailableException() : base("room is reserved ") { }

        public NotAvailableException(string message) : base(message) { }
    }

    class NotFoundException : Exception
    {
        public NotFoundException() : base("room not found") { }

        public NotFoundException(string message) : base(message) { }
    }
    internal class Room
    {
        private static int _id = 0;
        public int Id {  get; private set; }
        public string Name { get; set; }
        public double Price { get; set; }
        public bool IsAvailable { get; set; }=true;
        public int PersonCapacity { get; set; }
        public Room(string name,double price, int personCapacity)
        {
            Id = _id++;
            Name = name;
            Price = price;
            PersonCapacity = personCapacity;
        }
        public string ShowInfo()
        {
            return $"id:{Id}, name:{Name}, price:{Price}, isavailable:{IsAvailable}";
        }
        public override string ToString()
        {
            return ShowInfo();
        }


    }
}
