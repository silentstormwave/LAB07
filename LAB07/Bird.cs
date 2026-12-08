namespace LAB07
{
    public class Bird : Animal
    {
        public double Wingspan { get; set; }

        public bool CanFly { get; set; }

        public Bird(
            string species,
            int age,
            double weight,
            string habitat,
            bool isPredator,
            double wingspan,
            bool canFly
        ) : base(species, age, weight, habitat, isPredator)
        {
            Wingspan = wingspan;
            CanFly = canFly;
        }

        public override void Eat()
        {
            Console.WriteLine($"{Species} клюёт корм.");
        }

        public override void Move()
        {
            if (CanFly)
            {
                Console.WriteLine($"{Species} летит по небу.");
            }
            else
            {
                Console.WriteLine($"{Species} ходит по земле.");
            }
        }

        public override void MakeSound()
        {
            Console.WriteLine($"{Species} чирикает или кричит.");
        }

        public void Fly()
        {
            if (CanFly)
            {
                Console.WriteLine($"{Species} расправил крылья ({Wingspan} м) и взлетел.");
            }
            else
            {
                Console.WriteLine($"{Species} не умеет летать.");
            }
        }

        public override string ToString()
        {
            return base.ToString() + $", Размах крыльев={Wingspan} м, Летает={CanFly}";
        }
    }
}
