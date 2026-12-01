namespace ZbW.ProgrammingFoundationShort.Lessons.Module06.Auftrag2_FahrzeugVerwaltung;

// ============================================================
// AUFTRAG 2 – FahrzeugVerwaltung (⭐⭐ Mittel | ~30 Min.)
//
// Verwaltet Fahrzeuge mit einer Klasse Vehicle.
//
// Anforderungen:
//   - Vehicle.cs: Klasse mit Make/Model/Year/Price/Age/Description
//   - TxtMake/Model/Year/Price + CmdHinzufuegen
//   - LstFahrzeuge: alle Fahrzeuge anzeigen
//   - CmdGuenstigstes: günstigstes Fahrzeug in LblErgebnis anzeigen
// ============================================================

public partial class FahrzeugVerwaltungForm : Form
{
  // TODO 1: private List<Vehicle> _fahrzeuge = new();

  private List<Vehicle> _fahrzeuge = new();

  public FahrzeugVerwaltungForm()
  {
    InitializeComponent();
  }

  private void CmdHinzufuegen_Click(object sender, EventArgs e)
  {
    // TODO 2: Vehicle-Objekt mit Konstruktor aus Eingabefeldern erstellen
    Vehicle fahrzeug = new Vehicle
      (
      marke: TxtMake.Text,
      model: TxtModel.Text,
      year: Convert.ToInt32(TxtYear.Text),
      price: Convert.ToInt32(TxtPrice.Text)
      );

    // TODO 3: Zur Liste hinzufügen, ListBox aktualisieren

    _fahrzeuge.Add(fahrzeug);
    AktualisiereListBox();

    TxtMake.Clear(); TxtModel.Clear();
    TxtYear.Clear(); TxtPrice.Clear();
  }

  private void CmdGuenstigstes_Click(object sender, EventArgs e)
  {
    // TODO 4: Prüfen ob Liste leer
    if (_fahrzeuge.Count <= 0) { return; }

    // TODO 5: Günstigstes Fahrzeug per Schleife finden


    // TODO 6: LblErgebnis.Text = günstigstes.Description()
    Vehicle günstigste = _fahrzeuge.MinBy(x => x.Price);

    LblErgebnis.Text = $"Günstigste Fahrzeug: {günstigste.Description()}";

  }

  private void AktualisiereListBox()
  {
    LstFahrzeuge.Items.Clear();
    foreach (var f in _fahrzeuge)
    {
      LstFahrzeuge.Items.Add(f.Description());
    }
  }
}
