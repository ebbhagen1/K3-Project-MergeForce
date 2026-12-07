var equipment = new List<Equipment>
{
    new Equipment(1, "Kamera", "Tillgänglig"),
    new Equipment(2, "Projektor", "Under underhåll")
};

foreach (Equipment item in equipment)
{
    Console.WriteLine($"{item.Name} - {item.Status}");
}