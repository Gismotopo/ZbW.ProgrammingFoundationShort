namespace ZbW.ProgrammingFoundationShort.Lessons.Module06.Auftrag3_ValidierteProperties;

// ============================================================
// AUFTRAG 3 – ValidierteProperties (⭐⭐⭐ Erweitert | ~30 Min.)
// ============================================================

public static class PersonDemo
{
  public static void Start()
  {
    // TODO 1: Person-Objekt erstellen: var p = new Person("Anna", 25, "anna@mail.ch");

    Person p = new Person("Anna", 25, "anna@mail.ch");

    // TODO 2: Console.WriteLine(p);

    Console.WriteLine(p);

    // TODO 3: Ungültige Werte testen (try-catch)
    //         new Person("", 200, "keine-email") -> Exception abfangen und ausgeben

    try
    {
      var p1 = new Person("", 200, "keine-mail");
    }
    catch (Exception ex)
    {
      Console.WriteLine($"Error{ex.Message}");
    }



    // Bonus/Ausblick: Wann wären Equals() und GetHashCode() sinnvoll?
  }
}
