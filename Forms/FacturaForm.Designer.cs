namespace LivrariDomiciliu.Forms
{
    partial class FacturaForm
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
            this.lblComanda = new System.Windows.Forms.Label();
            this.lblDataEmitere = new System.Windows.Forms.Label();
            this.lblDataScadenta = new System.Windows.Forms.Label();
            this.lblValoareTotala = new System.Windows.Forms.Label();
            this.lblTVA = new System.Windows.Forms.Label();
            this.lblValoareCuTVA = new System.Windows.Forms.Label();
            this.lblStatusPlata = new System.Windows.Forms.Label();
            this.lblObservatii = new System.Windows.Forms.Label();
            this.cmbComenzi = new System.Windows.Forms.ComboBox();
            this.dtpDataEmitere = new System.Windows.Forms.DateTimePicker();
            this.dtpDataScadenta = new System.Windows.Forms.DateTimePicker();
            this.txtValoareTotala = new System.Windows.Forms.TextBox();
            this.txtTVA = new System.Windows.Forms.TextBox();
            this.txtValoareCuTVA = new System.Windows.Forms.TextBox();
            this.cmbStatusPlata = new System.Windows.Forms.ComboBox();
            this.txtObservatii = new System.Windows.Forms.TextBox();
            this.btnSalveaza = new System.Windows.Forms.Button();
            this.btnAnuleaza = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblComanda
            // 
            this.lblComanda.AutoSize = true;
            this.lblComanda.Location = new System.Drawing.Point(20, 20);
            this.lblComanda.Name = "lblComanda";
            this.lblComanda.Size = new System.Drawing.Size(62, 15);
            this.lblComanda.TabIndex = 0;
            this.lblComanda.Text = "Comandă:";
            // 
            // lblDataEmitere
            // 
            this.lblDataEmitere.AutoSize = true;
            this.lblDataEmitere.Location = new System.Drawing.Point(20, 60);
            this.lblDataEmitere.Name = "lblDataEmitere";
            this.lblDataEmitere.Size = new System.Drawing.Size(84, 15);
            this.lblDataEmitere.TabIndex = 1;
            this.lblDataEmitere.Text = "Data emitere:";
            // 
            // lblDataScadenta
            // 
            this.lblDataScadenta.AutoSize = true;
            this.lblDataScadenta.Location = new System.Drawing.Point(20, 100);
            this.lblDataScadenta.Name = "lblDataScadenta";
            this.lblDataScadenta.Size = new System.Drawing.Size(98, 15);
            this.lblDataScadenta.TabIndex = 2;
            this.lblDataScadenta.Text = "Data scadență:";
            // 
            // lblValoareTotala
            // 
            this.lblValoareTotala.AutoSize = true;
            this.lblValoareTotala.Location = new System.Drawing.Point(20, 140);
            this.lblValoareTotala.Name = "lblValoareTotala";
            this.lblValoareTotala.Size = new System.Drawing.Size(98, 15);
            this.lblValoareTotala.TabIndex = 3;
            this.lblValoareTotala.Text = "Valoare totală:";
            // 
            // lblTVA
            // 
            this.lblTVA.AutoSize = true;
            this.lblTVA.Location = new System.Drawing.Point(20, 180);
            this.lblTVA.Name = "lblTVA";
            this.lblTVA.Size = new System.Drawing.Size(34, 15);
            this.lblTVA.TabIndex = 4;
            this.lblTVA.Text = "TVA:";
            // 
            // lblValoareCuTVA
            // 
            this.lblValoareCuTVA.AutoSize = true;
            this.lblValoareCuTVA.Location = new System.Drawing.Point(20, 220);
            this.lblValoareCuTVA.Name = "lblValoareCuTVA";
            this.lblValoareCuTVA.Size = new System.Drawing.Size(106, 15);
            this.lblValoareCuTVA.TabIndex = 5;
            this.lblValoareCuTVA.Text = "Valoare cu TVA:";
            // 
            // lblStatusPlata
            // 
            this.lblStatusPlata.AutoSize = true;
            this.lblStatusPlata.Location = new System.Drawing.Point(20, 260);
            this.lblStatusPlata.Name = "lblStatusPlata";
            this.lblStatusPlata.Size = new System.Drawing.Size(82, 15);
            this.lblStatusPlata.TabIndex = 6;
            this.lblStatusPlata.Text = "Status plată:";
            // 
            // lblObservatii
            // 
            this.lblObservatii.AutoSize = true;
            this.lblObservatii.Location = new System.Drawing.Point(20, 300);
            this.lblObservatii.Name = "lblObservatii";
            this.lblObservatii.Size = new System.Drawing.Size(71, 15);
            this.lblObservatii.TabIndex = 7;
            this.lblObservatii.Text = "Observații:";
            // 
            // cmbComenzi
            // 
            this.cmbComenzi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbComenzi.FormattingEnabled = true;
            this.cmbComenzi.Location = new System.Drawing.Point(150, 17);
            this.cmbComenzi.Name = "cmbComenzi";
            this.cmbComenzi.Size = new System.Drawing.Size(350, 23);
            this.cmbComenzi.TabIndex = 8;
            this.cmbComenzi.SelectedIndexChanged += new System.EventHandler(this.cmbComenzi_SelectedIndexChanged);
            // 
            // dtpDataEmitere
            // 
            this.dtpDataEmitere.Location = new System.Drawing.Point(150, 57);
            this.dtpDataEmitere.Name = "dtpDataEmitere";
            this.dtpDataEmitere.Size = new System.Drawing.Size(350, 23);
            this.dtpDataEmitere.TabIndex = 9;
            // 
            // dtpDataScadenta
            // 
            this.dtpDataScadenta.Location = new System.Drawing.Point(150, 97);
            this.dtpDataScadenta.Name = "dtpDataScadenta";
            this.dtpDataScadenta.Size = new System.Drawing.Size(350, 23);
            this.dtpDataScadenta.TabIndex = 10;
            // 
            // txtValoareTotala
            // 
            this.txtValoareTotala.Location = new System.Drawing.Point(150, 137);
            this.txtValoareTotala.Name = "txtValoareTotala";
            this.txtValoareTotala.ReadOnly = true;
            this.txtValoareTotala.Size = new System.Drawing.Size(350, 23);
            this.txtValoareTotala.TabIndex = 11;
            // 
            // txtTVA
            // 
            this.txtTVA.Location = new System.Drawing.Point(150, 177);
            this.txtTVA.Name = "txtTVA";
            this.txtTVA.Size = new System.Drawing.Size(100, 23);
            this.txtTVA.TabIndex = 12;
            this.txtTVA.Text = "19";
            this.txtTVA.TextChanged += new System.EventHandler(this.txtTVA_TextChanged);
            // 
            // txtValoareCuTVA
            // 
            this.txtValoareCuTVA.Location = new System.Drawing.Point(150, 217);
            this.txtValoareCuTVA.Name = "txtValoareCuTVA";
            this.txtValoareCuTVA.ReadOnly = true;
            this.txtValoareCuTVA.Size = new System.Drawing.Size(350, 23);
            this.txtValoareCuTVA.TabIndex = 13;
            // 
            // cmbStatusPlata
            // 
            this.cmbStatusPlata.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatusPlata.FormattingEnabled = true;
            this.cmbStatusPlata.Location = new System.Drawing.Point(150, 257);
            this.cmbStatusPlata.Name = "cmbStatusPlata";
            this.cmbStatusPlata.Size = new System.Drawing.Size(350, 23);
            this.cmbStatusPlata.TabIndex = 14;
            // 
            // txtObservatii
            // 
            this.txtObservatii.Location = new System.Drawing.Point(150, 300);
            this.txtObservatii.Multiline = true;
            this.txtObservatii.Name = "txtObservatii";
            this.txtObservatii.Size = new System.Drawing.Size(350, 60);
            this.txtObservatii.TabIndex = 15;
            // 
            // btnSalveaza
            // 
            this.btnSalveaza.Location = new System.Drawing.Point(150, 380);
            this.btnSalveaza.Name = "btnSalveaza";
            this.btnSalveaza.Size = new System.Drawing.Size(100, 30);
            this.btnSalveaza.TabIndex = 16;
            this.btnSalveaza.Text = "Salvează";
            this.btnSalveaza.UseVisualStyleBackColor = true;
            this.btnSalveaza.Click += new System.EventHandler(this.btnSalveaza_Click);
            // 
            // btnAnuleaza
            // 
            this.btnAnuleaza.Location = new System.Drawing.Point(260, 380);
            this.btnAnuleaza.Name = "btnAnuleaza";
            this.btnAnuleaza.Size = new System.Drawing.Size(100, 30);
            this.btnAnuleaza.TabIndex = 17;
            this.btnAnuleaza.Text = "Anulează";
            this.btnAnuleaza.UseVisualStyleBackColor = true;
            this.btnAnuleaza.Click += new System.EventHandler(this.btnAnuleaza_Click);
            // 
            // FacturaForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(550, 430);
            this.Controls.Add(this.btnAnuleaza);
            this.Controls.Add(this.btnSalveaza);
            this.Controls.Add(this.txtObservatii);
            this.Controls.Add(this.cmbStatusPlata);
            this.Controls.Add(this.txtValoareCuTVA);
            this.Controls.Add(this.txtTVA);
            this.Controls.Add(this.txtValoareTotala);
            this.Controls.Add(this.dtpDataScadenta);
            this.Controls.Add(this.dtpDataEmitere);
            this.Controls.Add(this.cmbComenzi);
            this.Controls.Add(this.lblObservatii);
            this.Controls.Add(this.lblStatusPlata);
            this.Controls.Add(this.lblValoareCuTVA);
            this.Controls.Add(this.lblTVA);
            this.Controls.Add(this.lblValoareTotala);
            this.Controls.Add(this.lblDataScadenta);
            this.Controls.Add(this.lblDataEmitere);
            this.Controls.Add(this.lblComanda);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FacturaForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Factura Form";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label lblComanda;
        private System.Windows.Forms.Label lblDataEmitere;
        private System.Windows.Forms.Label lblDataScadenta;
        private System.Windows.Forms.Label lblValoareTotala;
        private System.Windows.Forms.Label lblTVA;
        private System.Windows.Forms.Label lblValoareCuTVA;
        private System.Windows.Forms.Label lblStatusPlata;
        private System.Windows.Forms.Label lblObservatii;
        private System.Windows.Forms.ComboBox cmbComenzi;
        private System.Windows.Forms.DateTimePicker dtpDataEmitere;
        private System.Windows.Forms.DateTimePicker dtpDataScadenta;
        private System.Windows.Forms.TextBox txtValoareTotala;
        private System.Windows.Forms.TextBox txtTVA;
        private System.Windows.Forms.TextBox txtValoareCuTVA;
        private System.Windows.Forms.ComboBox cmbStatusPlata;
        private System.Windows.Forms.TextBox txtObservatii;
        private System.Windows.Forms.Button btnSalveaza;
        private System.Windows.Forms.Button btnAnuleaza;
    }
}
