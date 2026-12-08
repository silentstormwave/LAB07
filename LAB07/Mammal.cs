namespace LAB07
{
    public class Mammal : Animal
    {
        public string FurColor { get; set; }

        public bool IsDomestic { get; set; }

        public Mammal(
            string species,
            int age,
            double weight,
            string habitat,
            bool isPredator,
            string furColor,
            bool isDomestic
        ) : base(species, age, weight, habitat, isPredator)
        {
            FurColor = furColor;
            IsDomestic = isDomestic;
        }

        public override void Eat()
        {
            Console.WriteLine($"{Species} жуёт пищу.");
        }

        public override void Move()
        {
            Console.WriteLine($"{Species} ходит и бегает по суше.");
        }

        public override void MakeSound()
        {
            Console.WriteLine($"{Species} рычит или подаёт голос.");
        }

        public void NurseYoung()
        {
            Console.WriteLine($"{Species} кормит детёнышей молоком.");
        }

        public override string ToString()
        {
            return base.ToString() + $", Окрас шерсти={FurColor}, Домашнее={IsDomestic}";
        }
    }
}
