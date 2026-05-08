namespace LivrariDomiciliu.Forms
{
    partial class ComandaForm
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
            this.lblClient = new System.Windows.Forms.Label();
            this.lblAdresa = new System.Windows.Forms.Label();
            this.lblDataComanda = new System.Windows.Forms.Label();
            this.lblDataLivrare = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblProduse = new System.Windows.Forms.Label();
            this.lblObservatii = new System.Windows.Forms.Label();
            this.cmbClienti = new System.Windows.Forms.ComboBox();
            this.txtAdresaLivrare = new System.Windows.Forms.TextBox();
            this.dtpDataComanda = new System.Windows.Forms.DateTimePicker();
            this.dtpDataLivrare = new System.Windows.Forms.DateTimePicker();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.lstProduse = new System.Windows.Forms.ListBox();
            this.btnAdaugaProdus = new System.Windows.Forms.Button();
            this.btnStergeProdus = new System.Windows.Forms.Button();
            this.txtObservatii = new System.Windows.Forms.TextBox();
            this.btnSalveaza = new System.Windows.Forms.Button();
            this.btnAnuleaza = new System.Windows.Forms.Button();
            this.lblValoareTotala = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblClient
            // 
            this.lblClient.AutoSize = true;
            this.lblClient.Location = new System.Drawing.Point(20, 20);
            this.lblClient.Name = "lblClient";
            this.lblClient.Size = new System.Drawing.Size(41, 15);
            this.lblClient.TabIndex = 0;
            this.lblClient.Text = "Client:";
            // 
            // lblAdresa
            // 
            this.lblAdresa.AutoSize = true;
            this.lblAdresa.Location = new System.Drawing.Point(20, 60);
            this.lblAdresa.Name = "lblAdresa";
            this.lblAdresa.Size = new System.Drawing.Size(49, 15);
            this.lblAdresa.TabIndex = 1;
            this.lblAdresa.Text = "Adresă:";
            // 
            // lblDataComanda
            // 
            this.lblDataComanda.AutoSize = true;
            this.lblDataComanda.Location = new System.Drawing.Point(20, 100);
            this.lblDataComanda.Name = "lblDataComanda";
            this.lblDataComanda.Size = new System.Drawing.Size(84, 15);
            this.lblDataComanda.TabIndex = 2;
            this.lblDataComanda.Text = "Data comandă:";
            // 
            // lblDataLivrare
            // 
            this.lblDataLivrare.AutoSize = true;
            this.lblDataLivrare.Location = new System.Drawing.Point(20, 140);
            this.lblDataLivrare.Name = "lblDataLivrare";
            this.lblDataLivrare.Size = new System.Drawing.Size(98, 15);
            this.lblDataLivrare.TabIndex = 3;
            this.lblDataLivrare.Text = "Data livrare:";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(20, 180);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(47, 15);
            this.lblStatus.TabIndex = 4;
            this.lblStatus.Text = "Status:";
            // 
            // lblProduse
            // 
            this.lblProduse.AutoSize = true;
            this.lblProduse.Location = new System.Drawing.Point(20, 220);
            this.lblProduse.Name = "lblProduse";
            this.lblProduse.Size = new System.Drawing.Size(55, 15);
            this.lblProduse.TabIndex = 5;
            this.lblProduse.Text = "Produse:";
            // 
            // lblObservatii
            // 
            this.lblObservatii.AutoSize = true;
            this.lblObservatii.Location = new System.Drawing.Point(20, 380);
            this.lblObservatii.Name = "lblObservatii";
            this.lblObservatii.Size = new System.Drawing.Size(71, 15);
            this.lblObservatii.TabIndex = 6;
            this.lblObservatii.Text = "Observații:";
            // 
            // cmbClienti
            // 
            this.cmbClienti.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbClienti.FormattingEnabled = true;
            this.cmbClienti.Location = new System.Drawing.Point(120, 17);
            this.cmbClienti.Name = "cmbClienti";
            this.cmbClienti.Size = new System.Drawing.Size(300, 23);
            this.cmbClienti.TabIndex = 7;
            // 
            // txtAdresaLivrare
            // 
            this.txtAdresaLivrare.Location = new System.Drawing.Point(120, 57);
            this.txtAdresaLivrare.Name = "txtAdresaLivrare";
            this.txtAdresaLivrare.Size = new System.Drawing.Size(300, 23);
            this.txtAdresaLivrare.TabIndex = 8;
            // 
            // dtpDataComanda
            // 
            this.dtpDataComanda.Location = new System.Drawing.Point(120, 97);
            this.dtpDataComanda.Name = "dtpDataComanda";
            this.dtpDataComanda.Size = new System.Drawing.Size(300, 23);
            this.dtpDataComanda.TabIndex = 9;
            // 
            // dtpDataLivrare
            // 
            this.dtpDataLivrare.Location = new System.Drawing.Point(120, 137);
            this.dtpDataLivrare.Name = "dtpDataLivrare";
            this.dtpDataLivrare.Size = new System.Drawing.Size(300, 23);
            this.dtpDataLivrare.TabIndex = 10;
            // 
            // cmbStatus
            // 
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Location = new System.Drawing.Point(120, 177);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(300, 23);
            this.cmbStatus.TabIndex = 11;
            // 
            // lstProduse
            // 
            this.lstProduse.FormattingEnabled = true;
            this.lstProduse.Location = new System.Drawing.Point(120, 220);
            this.lstProduse.Name = "lstProduse";
            this.lstProduse.Size = new System.Drawing.Size(300, 120);
            this.lstProduse.TabIndex = 12;
            // 
            // btnAdaugaProdus
            // 
            this.btnAdaugaProdus.Location = new System.Drawing.Point(120, 345);
            this.btnAdaugaProdus.Name = "btnAdaugaProdus";
            this.btnAdaugaProdus.Size = new System.Drawing.Size(100, 30);
            this.btnAdaugaProdus.TabIndex = 13;
            this.btnAdaugaProdus.Text = "Adaugă Produs";
            this.btnAdaugaProdus.UseVisualStyleBackColor = true;
            this.btnAdaugaProdus.Click += new System.EventHandler(this.btnAdaugaProdus_Click);
            // 
            // btnStergeProdus
            // 
            this.btnStergeProdus.Location = new System.Drawing.Point(230, 345);
            this.btnStergeProdus.Name = "btnStergeProdus";
            this.btnStergeProdus.Size = new System.Drawing.Size(100, 30);
            this.btnStergeProdus.TabIndex = 14;
            this.btnStergeProdus.Text = "Șterge Produs";
            this.btnStergeProdus.UseVisualStyleBackColor = true;
            this.btnStergeProdus.Click += new System.EventHandler(this.btnStergeProdus_Click);
            // 
            // txtObservatii
            // 
            this.txtObservatii.Location = new System.Drawing.Point(120, 380);
            this.txtObservatii.Multiline = true;
            this.txtObservatii.Name = "txtObservatii";
            this.txtObservatii.Size = new System.Drawing.Size(300, 60);
            this.txtObservatii.TabIndex = 15;
            // 
            // btnSalveaza
            // 
            this.btnSalveaza.Location = new System.Drawing.Point(120, 460);
            this.btnSalveaza.Name = "btnSalveaza";
            this.btnSalveaza.Size = new System.Drawing.Size(100, 30);
            this.btnSalveaza.TabIndex = 16;
            this.btnSalveaza.Text = "Salvează";
            this.btnSalveaza.UseVisualStyleBackColor = true;
            this.btnSalveaza.Click += new System.EventHandler(this.btnSalveaza_Click);
            // 
            // btnAnuleaza
            // 
            this.btnAnuleaza.Location = new System.Drawing.Point(230, 460);
            this.btnAnuleaza.Name = "btnAnuleaza";
            this.btnAnuleaza.Size = new System.Drawing.Size(100, 30);
            this.btnAnuleaza.TabIndex = 17;
            this.btnAnuleaza.Text = "Anulează";
            this.btnAnuleaza.UseVisualStyleBackColor = true;
            this.btnAnuleaza.Click += new System.EventHandler(this.btnAnuleaza_Click);
            // 
            // lblValoareTotala
            // 
            this.lblValoareTotala.AutoSize = true;
            this.lblValoareTotala.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblValoareTotala.Location = new System.Drawing.Point(430, 345);
            this.lblValoareTotala.Name = "lblValoareTotala";
            this.lblValoareTotala.Size = new System.Drawing.Size(113, 15);
            this.lblValoareTotala.TabIndex = 18;
            this.lblValoareTotala.Text = "Valoare Totală: 0,00";
            // 
            // ComandaForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 520);
            this.Controls.Add(this.lblValoareTotala);
            this.Controls.Add(this.btnAnuleaza);
            this.Controls.Add(this.btnSalveaza);
            this.Controls.Add(this.txtObservatii);
            this.Controls.Add(this.btnStergeProdus);
            this.Controls.Add(this.btnAdaugaProdus);
            this.Controls.Add(this.lstProduse);
            this.Controls.Add(this.cmbStatus);
            this.Controls.Add(this.dtpDataLivrare);
            this.Controls.Add(this.dtpDataComanda);
            this.Controls.Add(this.txtAdresaLivrare);
            this.Controls.Add(this.cmbClienti);
            this.Controls.Add(this.lblObservatii);
            this.Controls.Add(this.lblProduse);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblDataLivrare);
            this.Controls.Add(this.lblDataComanda);
            this.Controls.Add(this.lblAdresa);
            this.Controls.Add(this.lblClient);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ComandaForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Comanda Form";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label lblClient;
        private System.Windows.Forms.Label lblAdresa;
        private System.Windows.Forms.Label lblDataComanda;
        private System.Windows.Forms.Label lblDataLivrare;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblProduse;
        private System.Windows.Forms.Label lblObservatii;
        private System.Windows.Forms.ComboBox cmbClienti;
        private System.Windows.Forms.TextBox txtAdresaLivrare;
        private System.Windows.Forms.DateTimePicker dtpDataComanda;
        private System.Windows.Forms.DateTimePicker dtpDataLivrare;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.ListBox lstProduse;
        private System.Windows.Forms.Button btnAdaugaProdus;
        private System.Windows.Forms.Button btnStergeProdus;
        private System.Windows.Forms.TextBox txtObservatii;
        private System.Windows.Forms.Button btnSalveaza;
        private System.Windows.Forms.Button btnAnuleaza;
        private System.Windows.Forms.Label lblValoareTotala;
    }
}
