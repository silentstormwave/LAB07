namespace LAB07
{
    public class Animal
    {
        private int age;
        private double weight;

        public string Species { get; set; }

        public int Age
        {
            get { return age; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Возраст не может быть отрицательным.");
                }
                age = value;
            }
        }

        public double Weight
        {
            get { return weight; }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Вес должен быть больше 0.");
                }
                weight = value;
            }
        }

        public string Habitat { get; set; }

        public bool IsPredator { get; set; }

        public Animal(string species, int age, double weight, string habitat, bool isPredator)
        {
            Species = species;
            Age = age;
            Weight = weight;
            Habitat = habitat;
            IsPredator = isPredator;
        }

        public virtual void Eat()
        {
            Console.WriteLine($"{Species} принимает пищу.");
        }

        public virtual void Move()
        {
            Console.WriteLine($"{Species} передвигается.");
        }

        public virtual void MakeSound()
        {
            Console.WriteLine($"{Species} издаёт звук.");
        }

        public virtual void ShowInfo()
        {
            Console.WriteLine(ToString());
        }

        public override string ToString()
        {
            string predatorText = IsPredator ? "Хищник" : "Не хищник";
            return $"{GetType().Name}: Вид={Species}, Возраст={Age}, Вес={Weight} кг, Среда={Habitat}, {predatorText}";
        }
    }
}
