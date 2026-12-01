namespace ZbW.ProgrammingFoundationShort.MeineLoesungen.Module05.Aufgabe2_HauptstadtLexikon;

partial class HauptstadtLexikonForm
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
    LblSuche = new Label();
    TxtSuche = new TextBox();
    CmdHauptstadt = new Button();
    CmdLand = new Button();
    LblLandNeu = new Label();
    TxtLandNeu = new TextBox();
    LblStadtNeu = new Label();
    TxtStadtNeu = new TextBox();
    CmdEintragHinzufuegen = new Button();
    CmdAlleAnzeigen = new Button();
    LblErgebnis = new Label();
    TxtAusgabe = new TextBox();
    SuspendLayout();
    // 
    // LblSuche
    // 
    LblSuche.AutoSize = true;
    LblSuche.Location = new Point(12, 15);
    LblSuche.Name = "LblSuche";
    LblSuche.Size = new Size(42, 15);
    LblSuche.TabIndex = 0;
    LblSuche.Text = "Suche:";
    // 
    // TxtSuche
    // 
    TxtSuche.Location = new Point(70, 12);
    TxtSuche.Name = "TxtSuche";
    TxtSuche.Size = new Size(150, 23);
    TxtSuche.TabIndex = 1;
    // 
    // CmdHauptstadt
    // 
    CmdHauptstadt.Location = new Point(230, 11);
    CmdHauptstadt.Name = "CmdHauptstadt";
    CmdHauptstadt.Size = new Size(110, 25);
    CmdHauptstadt.TabIndex = 2;
    CmdHauptstadt.Text = "Hauptstadt von";
    CmdHauptstadt.Click += CmdHauptstadt_Click;
    // 
    // CmdLand
    // 
    CmdLand.Location = new Point(345, 11);
    CmdLand.Name = "CmdLand";
    CmdLand.Size = new Size(110, 25);
    CmdLand.TabIndex = 3;
    CmdLand.Text = "Land zu Stadt";
    CmdLand.Click += CmdLand_Click;
    // 
    // LblLandNeu
    // 
    LblLandNeu.AutoSize = true;
    LblLandNeu.Location = new Point(12, 50);
    LblLandNeu.Name = "LblLandNeu";
    LblLandNeu.Size = new Size(36, 15);
    LblLandNeu.TabIndex = 4;
    LblLandNeu.Text = "Land:";
    // 
    // TxtLandNeu
    // 
    TxtLandNeu.Location = new Point(70, 47);
    TxtLandNeu.Name = "TxtLandNeu";
    TxtLandNeu.Size = new Size(130, 23);
    TxtLandNeu.TabIndex = 5;
    // 
    // LblStadtNeu
    // 
    LblStadtNeu.AutoSize = true;
    LblStadtNeu.Location = new Point(210, 50);
    LblStadtNeu.Name = "LblStadtNeu";
    LblStadtNeu.Size = new Size(69, 15);
    LblStadtNeu.TabIndex = 6;
    LblStadtNeu.Text = "Hauptstadt:";
    // 
    // TxtStadtNeu
    // 
    TxtStadtNeu.Location = new Point(290, 47);
    TxtStadtNeu.Name = "TxtStadtNeu";
    TxtStadtNeu.Size = new Size(130, 23);
    TxtStadtNeu.TabIndex = 7;
    // 
    // CmdEintragHinzufuegen
    // 
    CmdEintragHinzufuegen.Location = new Point(12, 80);
    CmdEintragHinzufuegen.Name = "CmdEintragHinzufuegen";
    CmdEintragHinzufuegen.Size = new Size(135, 25);
    CmdEintragHinzufuegen.TabIndex = 8;
    CmdEintragHinzufuegen.Text = "Eintrag hinzufügen";
    CmdEintragHinzufuegen.Click += CmdEintragHinzufuegen_Click;
    // 
    // CmdAlleAnzeigen
    // 
    CmdAlleAnzeigen.Location = new Point(155, 80);
    CmdAlleAnzeigen.Name = "CmdAlleAnzeigen";
    CmdAlleAnzeigen.Size = new Size(110, 25);
    CmdAlleAnzeigen.TabIndex = 9;
    CmdAlleAnzeigen.Text = "Alle anzeigen";
    CmdAlleAnzeigen.Click += CmdAlleAnzeigen_Click;
    // 
    // LblErgebnis
    // 
    LblErgebnis.AutoSize = true;
    LblErgebnis.Location = new Point(12, 118);
    LblErgebnis.Name = "LblErgebnis";
    LblErgebnis.Size = new Size(0, 15);
    LblErgebnis.TabIndex = 10;
    // 
    // TxtAusgabe
    // 
    TxtAusgabe.Location = new Point(12, 138);
    TxtAusgabe.Multiline = true;
    TxtAusgabe.Name = "TxtAusgabe";
    TxtAusgabe.ReadOnly = true;
    TxtAusgabe.ScrollBars = ScrollBars.Vertical;
    TxtAusgabe.Size = new Size(443, 150);
    TxtAusgabe.TabIndex = 11;
    // 
    // HauptstadtLexikonForm
    // 
    AutoScaleDimensions = new SizeF(7F, 15F);
    AutoScaleMode = AutoScaleMode.Font;
    ClientSize = new Size(470, 305);
    Controls.Add(LblSuche);
    Controls.Add(TxtSuche);
    Controls.Add(CmdHauptstadt);
    Controls.Add(CmdLand);
    Controls.Add(LblLandNeu);
    Controls.Add(TxtLandNeu);
    Controls.Add(LblStadtNeu);
    Controls.Add(TxtStadtNeu);
    Controls.Add(CmdEintragHinzufuegen);
    Controls.Add(CmdAlleAnzeigen);
    Controls.Add(LblErgebnis);
    Controls.Add(TxtAusgabe);
    Name = "HauptstadtLexikonForm";
    Text = "Hauptstadt-Lexikon – Aufgabe 2";
    ResumeLayout(false);
    PerformLayout();
  }

  private Label LblSuche; private TextBox TxtSuche;
  private Button CmdHauptstadt; private Button CmdLand;
  private Label LblLandNeu; private TextBox TxtLandNeu;
  private Label LblStadtNeu; private TextBox TxtStadtNeu;
  private Button CmdEintragHinzufuegen; private Button CmdAlleAnzeigen;
  private Label LblErgebnis; private TextBox TxtAusgabe;
}
