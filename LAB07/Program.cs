using LAB07;

Animal[] animals =
{
    new Bird("Орёл", 6, 4.5, "Горы", true, 2.1, true),
    new Bird("Пингвин", 4, 25.0, "Антарктида", true, 0.8, false),
    new Fish("Акула", 12, 520.0, "Океан", true, "Хрящевые", "Морская"),
    new Fish("Карп", 3, 2.5, "Пруд", false, "Лучепёрые", "Пресная"),
    new Insect("Стрекоза", 1, 0.002, "Луг", true, true, 6),
    new Insect("Муравей", 1, 0.001, "Лес", false, false, 6),
    new Mammal("Лев", 8, 190.0, "Саванна", true, "Золотистый", false),
    new Mammal("Слон", 25, 4500.0, "Саванна", false, "Серый", false),
    new Reptile("Крокодил", 15, 430.0, "Река", true, "Роговые щитки", false),
    new Reptile("Черепаха", 40, 12.0, "Суша", false, "Панцирь", false)
};

Console.WriteLine("=== Все обитатели зоопарка ===");
foreach (Animal animal in animals)
{
    animal.ShowInfo();
    animal.Eat();
    animal.Move();
    animal.MakeSound();

    if (animal is Bird bird)
    {
        bird.Fly();
    }
    else if (animal is Fish fish)
    {
        fish.Swim();
    }
    else if (animal is Insect insect)
    {
        insect.Crawl();
    }
    else if (animal is Mammal mammal)
    {
        mammal.NurseYoung();
    }
    else if (animal is Reptile reptile)
    {
        reptile.BreatheSun();
    }

    Console.WriteLine();
}

int predatorCount = 0;
int totalPredatorAge = 0;
Animal? heaviestPredator = null;

foreach (Animal animal in animals)
{
    if (animal.IsPredator)
    {
        predatorCount++;
        totalPredatorAge += animal.Age;

        if (heaviestPredator == null || animal.Weight > heaviestPredator.Weight)
        {
            heaviestPredator = animal;
        }
    }
}

if (predatorCount > 0)
{
    double averagePredatorAge = (double)totalPredatorAge / predatorCount;
    Console.WriteLine($"Средний возраст всех хищников: {averagePredatorAge:F2}");
    Console.WriteLine($"Самый тяжёлый хищник: {heaviestPredator}");
}
else
{
    Console.WriteLine("В массиве нет хищников.");
}
