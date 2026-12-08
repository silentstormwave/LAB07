namespace LAB07
{
    public class Reptile : Animal
    {
        public string ScaleType { get; set; }

        public bool IsVenomous { get; set; }

        public Reptile(
            string species,
            int age,
            double weight,
            string habitat,
            bool isPredator,
            string scaleType,
            bool isVenomous
        ) : base(species, age, weight, habitat, isPredator)
        {
            ScaleType = scaleType;
            IsVenomous = isVenomous;
        }

        public override void Eat()
        {
            Console.WriteLine($"{Species} заглатывает пищу.");
        }

        public override void Move()
        {
            Console.WriteLine($"{Species} ползает по земле.");
        }

        public override void MakeSound()
        {
            Console.WriteLine($"{Species} шипит.");
        }

        public void BreatheSun()
        {
            Console.WriteLine($"{Species} греется на солнце.");
        }

        public override string ToString()
        {
            return base.ToString() + $", Чешуя={ScaleType}, Ядовитый={IsVenomous}";
        }
    }
}
