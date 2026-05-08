namespace LivrariDomiciliu;

partial class MainForm
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        this.tabControl1 = new System.Windows.Forms.TabControl();
        this.tabPageClienti = new System.Windows.Forms.TabPage();
        this.tabPageComenzi = new System.Windows.Forms.TabPage();
        this.tabPageFacturi = new System.Windows.Forms.TabPage();
        this.btnAdaugaClient = new System.Windows.Forms.Button();
        this.lstClienti = new System.Windows.Forms.ListBox();
        this.txtDetaliiClient = new System.Windows.Forms.TextBox();
        this.btnAdaugaComanda = new System.Windows.Forms.Button();
        this.lstComenzi = new System.Windows.Forms.ListBox();
        this.txtDetaliiComanda = new System.Windows.Forms.TextBox();
        this.btnAdaugaFactura = new System.Windows.Forms.Button();
        this.lstFacturi = new System.Windows.Forms.ListBox();
        this.txtDetaliiFactura = new System.Windows.Forms.TextBox();
        this.tabControl1.SuspendLayout();
        this.tabPageClienti.SuspendLayout();
        this.tabPageComenzi.SuspendLayout();
        this.tabPageFacturi.SuspendLayout();
        this.SuspendLayout();
        // 
        // tabControl1
        // 
        this.tabControl1.Controls.Add(this.tabPageClienti);
        this.tabControl1.Controls.Add(this.tabPageComenzi);
        this.tabControl1.Controls.Add(this.tabPageFacturi);
        this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tabControl1.Location = new System.Drawing.Point(0, 0);
        this.tabControl1.Name = "tabControl1";
        this.tabControl1.SelectedIndex = 0;
        this.tabControl1.Size = new System.Drawing.Size(1200, 700);
        this.tabControl1.TabIndex = 0;
        // 
        // tabPageClienti
        // 
        this.tabPageClienti.Controls.Add(this.btnAdaugaClient);
        this.tabPageClienti.Controls.Add(this.lstClienti);
        this.tabPageClienti.Controls.Add(this.txtDetaliiClient);
        this.tabPageClienti.Location = new System.Drawing.Point(4, 22);
        this.tabPageClienti.Name = "tabPageClienti";
        this.tabPageClienti.Padding = new System.Windows.Forms.Padding(3);
        this.tabPageClienti.Size = new System.Drawing.Size(1192, 674);
        this.tabPageClienti.TabIndex = 0;
        this.tabPageClienti.Text = "Clienți";
        this.tabPageClienti.UseVisualStyleBackColor = true;
        // 
        // btnAdaugaClient
        // 
        this.btnAdaugaClient.Location = new System.Drawing.Point(12, 12);
        this.btnAdaugaClient.Name = "btnAdaugaClient";
        this.btnAdaugaClient.Size = new System.Drawing.Size(100, 30);
        this.btnAdaugaClient.TabIndex = 0;
        this.btnAdaugaClient.Text = "Adaugă Client";
        this.btnAdaugaClient.UseVisualStyleBackColor = true;
        this.btnAdaugaClient.Click += new System.EventHandler(this.btnAdaugaClient_Click);
        // 
        // lstClienti
        // 
        this.lstClienti.FormattingEnabled = true;
        this.lstClienti.Location = new System.Drawing.Point(12, 48);
        this.lstClienti.Name = "lstClienti";
        this.lstClienti.Size = new System.Drawing.Size(400, 600);
        this.lstClienti.TabIndex = 1;
        this.lstClienti.SelectedIndexChanged += new System.EventHandler(this.lstClienti_SelectedIndexChanged);
        // 
        // txtDetaliiClient
        // 
        this.txtDetaliiClient.Location = new System.Drawing.Point(428, 48);
        this.txtDetaliiClient.Multiline = true;
        this.txtDetaliiClient.Name = "txtDetaliiClient";
        this.txtDetaliiClient.ReadOnly = true;
        this.txtDetaliiClient.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.txtDetaliiClient.Size = new System.Drawing.Size(750, 600);
        this.txtDetaliiClient.TabIndex = 2;
        // 
        // tabPageComenzi
        // 
        this.tabPageComenzi.Controls.Add(this.btnAdaugaComanda);
        this.tabPageComenzi.Controls.Add(this.lstComenzi);
        this.tabPageComenzi.Controls.Add(this.txtDetaliiComanda);
        this.tabPageComenzi.Location = new System.Drawing.Point(4, 22);
        this.tabPageComenzi.Name = "tabPageComenzi";
        this.tabPageComenzi.Padding = new System.Windows.Forms.Padding(3);
        this.tabPageComenzi.Size = new System.Drawing.Size(1192, 674);
        this.tabPageComenzi.TabIndex = 1;
        this.tabPageComenzi.Text = "Comenzi";
        this.tabPageComenzi.UseVisualStyleBackColor = true;
        // 
        // btnAdaugaComanda
        // 
        this.btnAdaugaComanda.Location = new System.Drawing.Point(12, 12);
        this.btnAdaugaComanda.Name = "btnAdaugaComanda";
        this.btnAdaugaComanda.Size = new System.Drawing.Size(100, 30);
        this.btnAdaugaComanda.TabIndex = 0;
        this.btnAdaugaComanda.Text = "Adaugă Comandă";
        this.btnAdaugaComanda.UseVisualStyleBackColor = true;
        this.btnAdaugaComanda.Click += new System.EventHandler(this.btnAdaugaComanda_Click);
        // 
        // lstComenzi
        // 
        this.lstComenzi.FormattingEnabled = true;
        this.lstComenzi.Location = new System.Drawing.Point(12, 48);
        this.lstComenzi.Name = "lstComenzi";
        this.lstComenzi.Size = new System.Drawing.Size(400, 600);
        this.lstComenzi.TabIndex = 1;
        this.lstComenzi.SelectedIndexChanged += new System.EventHandler(this.lstComenzi_SelectedIndexChanged);
        // 
        // txtDetaliiComanda
        // 
        this.txtDetaliiComanda.Location = new System.Drawing.Point(428, 48);
        this.txtDetaliiComanda.Multiline = true;
        this.txtDetaliiComanda.Name = "txtDetaliiComanda";
        this.txtDetaliiComanda.ReadOnly = true;
        this.txtDetaliiComanda.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.txtDetaliiComanda.Size = new System.Drawing.Size(750, 600);
        this.txtDetaliiComanda.TabIndex = 2;
        // 
        // tabPageFacturi
        // 
        this.tabPageFacturi.Controls.Add(this.btnAdaugaFactura);
        this.tabPageFacturi.Controls.Add(this.lstFacturi);
        this.tabPageFacturi.Controls.Add(this.txtDetaliiFactura);
        this.tabPageFacturi.Location = new System.Drawing.Point(4, 22);
        this.tabPageFacturi.Name = "tabPageFacturi";
        this.tabPageFacturi.Padding = new System.Windows.Forms.Padding(3);
        this.tabPageFacturi.Size = new System.Drawing.Size(1192, 674);
        this.tabPageFacturi.TabIndex = 2;
        this.tabPageFacturi.Text = "Facturi";
        this.tabPageFacturi.UseVisualStyleBackColor = true;
        // 
        // btnAdaugaFactura
        // 
        this.btnAdaugaFactura.Location = new System.Drawing.Point(12, 12);
        this.btnAdaugaFactura.Name = "btnAdaugaFactura";
        this.btnAdaugaFactura.Size = new System.Drawing.Size(100, 30);
        this.btnAdaugaFactura.TabIndex = 0;
        this.btnAdaugaFactura.Text = "Adaugă Factură";
        this.btnAdaugaFactura.UseVisualStyleBackColor = true;
        this.btnAdaugaFactura.Click += new System.EventHandler(this.btnAdaugaFactura_Click);
        // 
        // lstFacturi
        // 
        this.lstFacturi.FormattingEnabled = true;
        this.lstFacturi.Location = new System.Drawing.Point(12, 48);
        this.lstFacturi.Name = "lstFacturi";
        this.lstFacturi.Size = new System.Drawing.Size(400, 600);
        this.lstFacturi.TabIndex = 1;
        this.lstFacturi.SelectedIndexChanged += new System.EventHandler(this.lstFacturi_SelectedIndexChanged);
        // 
        // txtDetaliiFactura
        // 
        this.txtDetaliiFactura.Location = new System.Drawing.Point(428, 48);
        this.txtDetaliiFactura.Multiline = true;
        this.txtDetaliiFactura.Name = "txtDetaliiFactura";
        this.txtDetaliiFactura.ReadOnly = true;
        this.txtDetaliiFactura.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.txtDetaliiFactura.Size = new System.Drawing.Size(750, 600);
        this.txtDetaliiFactura.TabIndex = 2;
        // 
        // MainForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(1200, 700);
        this.Controls.Add(this.tabControl1);
        this.Name = "MainForm";
        this.Text = "Sistem Livrări la Domiciliu";
        this.tabControl1.ResumeLayout(false);
        this.tabPageClienti.ResumeLayout(false);
        this.tabPageClienti.PerformLayout();
        this.tabPageComenzi.ResumeLayout(false);
        this.tabPageComenzi.PerformLayout();
        this.tabPageFacturi.ResumeLayout(false);
        this.tabPageFacturi.PerformLayout();
        this.ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.TabControl tabControl1;
    private System.Windows.Forms.TabPage tabPageClienti;
    private System.Windows.Forms.TabPage tabPageComenzi;
    private System.Windows.Forms.TabPage tabPageFacturi;
    private System.Windows.Forms.Button btnAdaugaClient;
    private System.Windows.Forms.ListBox lstClienti;
    private System.Windows.Forms.TextBox txtDetaliiClient;
    private System.Windows.Forms.Button btnAdaugaComanda;
    private System.Windows.Forms.ListBox lstComenzi;
    private System.Windows.Forms.TextBox txtDetaliiComanda;
    private System.Windows.Forms.Button btnAdaugaFactura;
    private System.Windows.Forms.ListBox lstFacturi;
    private System.Windows.Forms.TextBox txtDetaliiFactura;
}
