namespace LAB07
{
    public class Fish : Animal
    {
        public string FinType { get; set; }

        public string WaterType { get; set; }

        public Fish(
            string species,
            int age,
            double weight,
            string habitat,
            bool isPredator,
            string finType,
            string waterType
        ) : base(species, age, weight, habitat, isPredator)
        {
            FinType = finType;
            WaterType = waterType;
        }

        public override void Eat()
        {
            Console.WriteLine($"{Species} заглатывает добычу в воде.");
        }

        public override void Move()
        {
            Console.WriteLine($"{Species} плывёт с помощью плавников ({FinType}).");
        }

        public override void MakeSound()
        {
            Console.WriteLine($"{Species} не издаёт звуков.");
        }

        public void Swim()
        {
            Console.WriteLine($"{Species} плавает в водоёме ({WaterType}).");
        }

        public override string ToString()
        {
            return base.ToString() + $", Плавники={FinType}, Вода={WaterType}";
        }
    }
}
