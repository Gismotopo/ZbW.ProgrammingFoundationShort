namespace ZbW.ProgrammingFoundationShort.MeineLoesungen.Module05.Aufgabe1_Leseliste;

public partial class LeselisteForm : Form
{
  private readonly List<string> _books = new();
  private int _readCounter = 0;

  public LeselisteForm()
  {
    InitializeComponent();
    RefreshLstBuecher();
    this.AcceptButton = CmdHinzufuegen;
  }

  #region --- Buttons ---
  private void CmdHinzufuegen_Click(object sender, EventArgs e) => AddNewBook(bookName: TxtTitel.Text);

  private void CmdGelesen_Click(object sender, EventArgs e) => MarkAsRead(selectedBookName: LstBuecher.SelectedItem);

  private void CmdSortieren_Click(object sender, EventArgs e) => SortBooks_ABC();

  private void CmdAlleLoeschen_Click(object sender, EventArgs e) => DelAll();

  #endregion

  #region --- Methoden ---

  private void RefreshLstBuecher()
  {
    TxtTitel.Clear();
    TxtTitel.Focus();
    LstBuecher.Items.Clear();

    foreach(string book in _books)
    {
      LstBuecher.Items.Add(book);
    }

    LblAnzahl.Text = $"Noch zu Lesen: {_books.Count} | Berreits gelesen: {_readCounter}";
  }

  private void AddNewBook(string bookName)
  {
    if (bookName == "") { return; }
    if (_books.Any(book => string.Equals(book, bookName, StringComparison.OrdinalIgnoreCase)))
    {
      MessageBox.Show($"Buch berreits Vorhanden");
      return;
    }

    _books.Add(bookName);

    RefreshLstBuecher();
  }

  private void MarkAsRead(object selectedBookName)
  {
    if( ! (selectedBookName is string book)) { return; }
    else
    {
      _books.RemoveAt((_books.IndexOf(book)));
      _readCounter++;
      RefreshLstBuecher();
    }       
  }

  private void SortBooks_ABC()
  {
    _books.Sort();
    RefreshLstBuecher();
  }

  private void DelAll()
  {
    _books.Clear();
    RefreshLstBuecher();
  }
  
  #endregion
}
