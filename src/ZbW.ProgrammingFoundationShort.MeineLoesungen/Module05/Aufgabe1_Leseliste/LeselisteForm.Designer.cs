namespace ZbW.ProgrammingFoundationShort.MeineLoesungen.Module05.Aufgabe1_Leseliste;

partial class LeselisteForm
{
  private System.ComponentModel.IContainer components = null;

  protected override void Dispose(bool disposing)
  {
    if (disposing && (components != null))
    {
      components.Dispose();
    }

    base.Dispose(disposing);
  }

  private void InitializeComponent()
  {
    LblTitel = new Label();
    TxtTitel = new TextBox();
    CmdHinzufuegen = new Button();
    CmdGelesen = new Button();
    CmdSortieren = new Button();
    CmdAlleLoeschen = new Button();
    LstBuecher = new ListBox();
    LblAnzahl = new Label();
    SuspendLayout();
    // 
    // LblTitel
    // 
    LblTitel.AutoSize = true;
    LblTitel.Location = new Point(12, 20);
    LblTitel.Name = "LblTitel";
    LblTitel.Size = new Size(57, 15);
    LblTitel.TabIndex = 0;
    LblTitel.Text = "Buchtitel:";
    // 
    // TxtTitel
    // 
    TxtTitel.Location = new Point(80, 17);
    TxtTitel.Name = "TxtTitel";
    TxtTitel.Size = new Size(200, 23);
    TxtTitel.TabIndex = 1;
    // 
    // CmdHinzufuegen
    // 
    CmdHinzufuegen.Location = new Point(290, 16);
    CmdHinzufuegen.Name = "CmdHinzufuegen";
    CmdHinzufuegen.Size = new Size(100, 25);
    CmdHinzufuegen.TabIndex = 2;
    CmdHinzufuegen.Text = "Hinzufügen";
    CmdHinzufuegen.Click += CmdHinzufuegen_Click;
    // 
    // CmdGelesen
    // 
    CmdGelesen.Location = new Point(12, 50);
    CmdGelesen.Name = "CmdGelesen";
    CmdGelesen.Size = new Size(120, 25);
    CmdGelesen.TabIndex = 3;
    CmdGelesen.Text = "Als gelesen entfernen";
    CmdGelesen.Click += CmdGelesen_Click;
    // 
    // CmdSortieren
    // 
    CmdSortieren.Location = new Point(140, 50);
    CmdSortieren.Name = "CmdSortieren";
    CmdSortieren.Size = new Size(120, 25);
    CmdSortieren.TabIndex = 4;
    CmdSortieren.Text = "Alphabetisch";
    CmdSortieren.Click += CmdSortieren_Click;
    // 
    // CmdAlleLoeschen
    // 
    CmdAlleLoeschen.Location = new Point(268, 50);
    CmdAlleLoeschen.Name = "CmdAlleLoeschen";
    CmdAlleLoeschen.Size = new Size(120, 25);
    CmdAlleLoeschen.TabIndex = 5;
    CmdAlleLoeschen.Text = "Alle löschen";
    CmdAlleLoeschen.Click += CmdAlleLoeschen_Click;
    // 
    // LstBuecher
    // 
    LstBuecher.Location = new Point(12, 85);
    LstBuecher.Name = "LstBuecher";
    LstBuecher.Size = new Size(376, 154);
    LstBuecher.TabIndex = 6;
    // 
    // LblAnzahl
    // 
    LblAnzahl.AutoSize = true;
    LblAnzahl.Location = new Point(12, 258);
    LblAnzahl.Name = "LblAnzahl";
    LblAnzahl.Size = new Size(0, 15);
    LblAnzahl.TabIndex = 7;
    // 
    // LeselisteForm
    // 
    AutoScaleDimensions = new SizeF(7F, 15F);
    AutoScaleMode = AutoScaleMode.Font;
    ClientSize = new Size(400, 290);
    Controls.Add(LblTitel);
    Controls.Add(TxtTitel);
    Controls.Add(CmdHinzufuegen);
    Controls.Add(CmdGelesen);
    Controls.Add(CmdSortieren);
    Controls.Add(CmdAlleLoeschen);
    Controls.Add(LstBuecher);
    Controls.Add(LblAnzahl);
    Name = "LeselisteForm";
    Text = "Leseliste – Aufgabe 1";
    ResumeLayout(false);
    PerformLayout();
  }

  private Label LblTitel; private TextBox TxtTitel;
  private Button CmdHinzufuegen; private Button CmdGelesen; private Button CmdSortieren; private Button CmdAlleLoeschen;
  private ListBox LstBuecher; private Label LblAnzahl;
}
