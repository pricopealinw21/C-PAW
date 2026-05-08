namespace LivrariDomiciliu.Forms
{
    partial class ClientForm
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
            lblNume = new Label();
            lblPrenume = new Label();
            lblAdresa = new Label();
            lblTelefon = new Label();
            lblEmail = new Label();
            txtNume = new TextBox();
            txtPrenume = new TextBox();
            txtAdresa = new TextBox();
            txtTelefon = new TextBox();
            txtEmail = new TextBox();
            btnSalveaza = new Button();
            btnAnuleaza = new Button();
            SuspendLayout();
            // 
            // lblNume
            // 
            lblNume.AutoSize = true;
            lblNume.Location = new Point(23, 27);
            lblNume.Name = "lblNume";
            lblNume.Size = new Size(52, 20);
            lblNume.TabIndex = 0;
            lblNume.Text = "Nume:";
            // 
            // lblPrenume
            // 
            lblPrenume.AutoSize = true;
            lblPrenume.Location = new Point(23, 80);
            lblPrenume.Name = "lblPrenume";
            lblPrenume.Size = new Size(70, 20);
            lblPrenume.TabIndex = 1;
            lblPrenume.Text = "Prenume:";
            // 
            // lblAdresa
            // 
            lblAdresa.AutoSize = true;
            lblAdresa.Location = new Point(23, 133);
            lblAdresa.Name = "lblAdresa";
            lblAdresa.Size = new Size(58, 20);
            lblAdresa.TabIndex = 2;
            lblAdresa.Text = "Adresă:";
            // 
            // lblTelefon
            // 
            lblTelefon.AutoSize = true;
            lblTelefon.Location = new Point(23, 187);
            lblTelefon.Name = "lblTelefon";
            lblTelefon.Size = new Size(61, 20);
            lblTelefon.TabIndex = 3;
            lblTelefon.Text = "Telefon:";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(23, 240);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(49, 20);
            lblEmail.TabIndex = 4;
            lblEmail.Text = "Email:";
            // 
            // txtNume
            // 
            txtNume.Location = new Point(137, 23);
            txtNume.Margin = new Padding(3, 4, 3, 4);
            txtNume.Name = "txtNume";
            txtNume.Size = new Size(342, 27);
            txtNume.TabIndex = 5;
            txtNume.TextChanged += txtNume_TextChanged;
            // 
            // txtPrenume
            // 
            txtPrenume.Location = new Point(137, 76);
            txtPrenume.Margin = new Padding(3, 4, 3, 4);
            txtPrenume.Name = "txtPrenume";
            txtPrenume.Size = new Size(342, 27);
            txtPrenume.TabIndex = 6;
            // 
            // txtAdresa
            // 
            txtAdresa.Location = new Point(137, 129);
            txtAdresa.Margin = new Padding(3, 4, 3, 4);
            txtAdresa.Name = "txtAdresa";
            txtAdresa.Size = new Size(342, 27);
            txtAdresa.TabIndex = 7;
            // 
            // txtTelefon
            // 
            txtTelefon.Location = new Point(137, 183);
            txtTelefon.Margin = new Padding(3, 4, 3, 4);
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(342, 27);
            txtTelefon.TabIndex = 8;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(137, 236);
            txtEmail.Margin = new Padding(3, 4, 3, 4);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(342, 27);
            txtEmail.TabIndex = 9;
            // 
            // btnSalveaza
            // 
            btnSalveaza.Location = new Point(137, 307);
            btnSalveaza.Margin = new Padding(3, 4, 3, 4);
            btnSalveaza.Name = "btnSalveaza";
            btnSalveaza.Size = new Size(114, 40);
            btnSalveaza.TabIndex = 10;
            btnSalveaza.Text = "Salvează";
            btnSalveaza.UseVisualStyleBackColor = true;
            btnSalveaza.Click += btnSalveaza_Click;
            // 
            // btnAnuleaza
            // 
            btnAnuleaza.Location = new Point(263, 307);
            btnAnuleaza.Margin = new Padding(3, 4, 3, 4);
            btnAnuleaza.Name = "btnAnuleaza";
            btnAnuleaza.Size = new Size(114, 40);
            btnAnuleaza.TabIndex = 11;
            btnAnuleaza.Text = "Anulează";
            btnAnuleaza.UseVisualStyleBackColor = true;
            btnAnuleaza.Click += btnAnuleaza_Click;
            // 
            // ClientForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(514, 373);
            Controls.Add(btnAnuleaza);
            Controls.Add(btnSalveaza);
            Controls.Add(txtEmail);
            Controls.Add(txtTelefon);
            Controls.Add(txtAdresa);
            Controls.Add(txtPrenume);
            Controls.Add(txtNume);
            Controls.Add(lblEmail);
            Controls.Add(lblTelefon);
            Controls.Add(lblAdresa);
            Controls.Add(lblPrenume);
            Controls.Add(lblNume);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ClientForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Client Form";
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label lblNume;
        private System.Windows.Forms.Label lblPrenume;
        private System.Windows.Forms.Label lblAdresa;
        private System.Windows.Forms.Label lblTelefon;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtNume;
        private System.Windows.Forms.TextBox txtPrenume;
        private System.Windows.Forms.TextBox txtAdresa;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Button btnSalveaza;
        private System.Windows.Forms.Button btnAnuleaza;
    }
}
