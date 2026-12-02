using System.Collections.Generic;

namespace WindowsFormsApplication1
{
    public enum AptStatus { Free, Booked, Process, Sold }

    public class Apartment
    {
        public int HouseId { get; set; }
        public int Number { get; set; }
        public int Floor { get; set; }
        public double Area { get; set; }
        public AptStatus Status { get; set; }
        public int? ClientId { get; set; }

        // заглушка: здесь будет алгоритм расчёта (скидки, рассрочка, ипотека)
        public decimal Price
        {
            get { return (decimal)Area * 115000m; }
        }
    }

    public class House
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int FloorsCount { get; set; }
        public override string ToString() { return Name; }
    }

    public class Client
    {
        private readonly List<string> _history = new List<string>();

        public int Id { get; set; }
        public string Name { get; set; }
        public string Pasport { get; set; }
        public string Phone { get; set; }
        public string Source { get; set; }
        public string Stage { get; set; }
        public string Manager { get; set; }
        public List<string> History { get { return _history; } }

        public override string ToString() { return Name; }
    }

    public class AppUser
    {
        public string User { get; set; }
        public string Role { get; set; }
        public string State { get; set; }
    }
}
