namespace TemperatureRooms
{
    class Room
    {
        public string Name { get; set; }

        protected int MinTemp;
        protected int MaxTemp;
        protected static Random random = new Random();

        public bool Stop = false;

        public void GenerateTemperature()
        {
            while (!Stop)
            {
                int temperature = random.Next(MinTemp, MaxTemp + 1);

                Console.WriteLine($"{Name}: {temperature}°C");

                Thread.Sleep(1000);
            }
        }
    }

    class Kitchen : Room
    {
        public Kitchen()
        {
            Name = "Kitchen";
            MinTemp = 20;
            MaxTemp = 27;
        }
    }

    class Bedroom : Room
    {
        public Bedroom()
        {
            Name = "Bedroom";
            MinTemp = 18;
            MaxTemp = 24;
        }
    }

    class Bathroom : Room
    {
        public Bathroom()
        {
            Name = "Bathroom";
            MinTemp = 20;
            MaxTemp = 28;
        }
    }

    class LivingRoom : Room
    {
        public LivingRoom()
        {
            Name = "Living Room";
            MinTemp = 19;
            MaxTemp = 25;
        }
    }

    class Home
    {
        public List<Room> Rooms = new List<Room>();

        public List<Thread> Threads = new List<Thread>();
    }
    public class Program
    {
        static void Main(string[] args)
        {

            Home home = new Home();

            home.Rooms.Add(new Kitchen());
            home.Rooms.Add(new Bedroom());
            home.Rooms.Add(new Bathroom());
            home.Rooms.Add(new LivingRoom());

            foreach(Room room in home.Rooms)
            {
                Thread thread = new Thread(room.GenerateTemperature);
                home.Threads.Add(thread);
                thread.Start();
            }

            Console.WriteLine("Датчики працюють...");
            Thread.Sleep(5000);

            foreach (Room room in home.Rooms)
            {
                room.Stop = true;
            }

            foreach (Thread thread in home.Threads)
            {
                thread.Join();
            }

            Console.WriteLine("Датчики зупинені");

        }
    }
}
