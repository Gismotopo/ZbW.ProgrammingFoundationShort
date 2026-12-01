using System.Text;

namespace ZbW.ProgrammingFoundationShort.MeineLoesungen.Module05.Aufgabe2_HauptstadtLexikon;

public partial class HauptstadtLexikonForm : Form
{

  private readonly Dictionary<string, string> _dic = new();

  public HauptstadtLexikonForm()
  {
    InitializeComponent();

    _dic["Schweiz"] = "Bern";
    _dic["Deutschland"] = "Berlin";
    _dic["Österreich"] = "Wien";
    _dic["Frankreich"] = "Paris";
    _dic["Italien"] = "Rom";
  }

  private void CmdHauptstadt_Click(object sender, EventArgs e)
  {
    if( ! (_dic.TryGetValue(TxtSuche.Text, out string city)) || city == "")
    {
      LblErgebnis.Text = $"Keine Hauptstadt von \"{TxtSuche.Text}\" gefunden";
      return;
    }
    LblErgebnis.Text = $"Die Hauptstadt von {TxtSuche.Text} ist {city}";      
  }

  private void CmdLand_Click(object sender, EventArgs e)
  {
    string city = TxtSuche.Text;
    var found = _dic.FirstOrDefault(element => string.Equals(city, element.Value, StringComparison.OrdinalIgnoreCase));

    if (found.Value is null)
    {
      LblErgebnis.Text = $"Keine Land zu \"{city}\" gefunden";
      return;
    }
    LblErgebnis.Text = $"{city} ist die Hauptstadt von {found.Key}";    
  }

  private void CmdEintragHinzufuegen_Click(object sender, EventArgs e)
  {
    if (_dic.ContainsKey(TxtLandNeu.Text) || TxtLandNeu.Text == "")
    {
      LblErgebnis.Text = $"Das Land {TxtLandNeu.Text} ist bereits vorhanden oder Eingabe Ungültig";
      TxtLandNeu.Clear();
      TxtStadtNeu.Clear();
      return;
    }
    _dic[TxtLandNeu.Text] = TxtStadtNeu.Text;
  }

  private void CmdAlleAnzeigen_Click(object sender, EventArgs e)
  {
    StringBuilder sb = new();

    sb.AppendLine($"Erfasste Einträge: {_dic.Count()}");
    sb.AppendLine((new string('*', 20)));
    
    foreach (var element in _dic)
    {
      sb.AppendLine($"{element.Key} -> {element.Value}");
    }

    TxtAusgabe.Text = sb.ToString();
  }
}
