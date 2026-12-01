namespace ZbW.ProgrammingFoundationShort.Lessons.Module06.Auftrag2_FahrzeugVerwaltung;

// ============================================================
// KLASSE Vehicle – von dir zu schreiben
//
//   - Properties Make, Model (string), Year (int), Price (decimal)
//   - Konstruktor, der alle vier Properties setzt
//   - Property Age (nur get): DateTime.Now.Year - Year
//   - Methode string Description(): z. B. "2020 VW Golf – 18500.00 CHF (Alter: 6 Jahre)"
// ============================================================

public class Vehicle
{
  // TODO 1: Properties Make, Model, Year, Price

  public string Marke { get; set; }
  public string Model { get; set; }
  public int Year { get; set; }
  public decimal Price { get; set; } 

  // TODO 2: Konstruktor Vehicle(string make, string model, int year, decimal price)

  public Vehicle(string marke, string model,int year, decimal price)
  {
    Marke = marke;
    Model = model;
    Year = year;
    Price = price;
    Age = DateTime.Now.Year - Year;
  }

  // TODO 3: Property Age

  public int Age { get; private set; }

  // TODO 4: Methode Description()

  public string Description()
  {
    return $"{Marke} | {Model} | {Year} | {Age} | {Price:F2}";
  }
}
