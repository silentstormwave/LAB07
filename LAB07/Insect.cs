namespace LAB07
{
    public class Insect : Animal
    {
        public bool Winged { get; set; }

        public int LegsCount { get; set; }

        public Insect(
            string species,
            int age,
            double weight,
            string habitat,
            bool isPredator,
            bool winged,
            int legsCount
        ) : base(species, age, weight, habitat, isPredator)
        {
            Winged = winged;
            LegsCount = legsCount;
        }

        public override void Eat()
        {
            Console.WriteLine($"{Species} питается нектаром или мелкими насекомыми.");
        }

        public override void Move()
        {
            if (Winged)
            {
                Console.WriteLine($"{Species} перелетает или ползает.");
            }
            else
            {
                Console.WriteLine($"{Species} ползает на {LegsCount} лапках.");
            }
        }

        public override void MakeSound()
        {
            Console.WriteLine($"{Species} тихо жужжит.");
        }

        public void Crawl()
        {
            Console.WriteLine($"{Species} быстро ползёт по поверхности.");
        }

        public override string ToString()
        {
            return base.ToString() + $", Крылья={Winged}, Лапки={LegsCount}";
        }
    }
}
