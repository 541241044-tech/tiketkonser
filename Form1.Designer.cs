namespace penjualantiketkonserFIKS
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBoxHp;
        private System.Windows.Forms.TextBox textBoxNama;
        private System.Windows.Forms.ComboBox comboBoxKonser;
        private System.Windows.Forms.RadioButton radioVIP;
        private System.Windows.Forms.RadioButton radioReguler;
        private System.Windows.Forms.NumericUpDown numericUpDownJumlah;
        private System.Windows.Forms.CheckBox checkMerch;
        private System.Windows.Forms.CheckBox checkMeet;
        private System.Windows.Forms.Button buttonSimpan;
        private System.Windows.Forms.Button buttonKembali;
        private System.Windows.Forms.ListBox listBoxData;
        private System.Windows.Forms.Label labelTotalHarga;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.textBoxHp = new System.Windows.Forms.TextBox();
            this.textBoxNama = new System.Windows.Forms.TextBox();
            this.comboBoxKonser = new System.Windows.Forms.ComboBox();
            this.radioVIP = new System.Windows.Forms.RadioButton();
            this.radioReguler = new System.Windows.Forms.RadioButton();
            this.numericUpDownJumlah = new System.Windows.Forms.NumericUpDown();
            this.checkMerch = new System.Windows.Forms.CheckBox();
            this.checkMeet = new System.Windows.Forms.CheckBox();
            this.buttonSimpan = new System.Windows.Forms.Button();
            this.buttonKembali = new System.Windows.Forms.Button();
            this.listBoxData = new System.Windows.Forms.ListBox();
            this.labelTotalHarga = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownJumlah)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(16, 18);
            this.label1.Text = "No. Hp";
            // 
            // textBoxHp
            // 
            this.textBoxHp.Location = new System.Drawing.Point(110, 15);
            this.textBoxHp.Size = new System.Drawing.Size(200, 23);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(16, 50);
            this.label2.Text = "Nama Pemesan";
            // 
            // textBoxNama
            // 
            this.textBoxNama.Location = new System.Drawing.Point(110, 47);
            this.textBoxNama.Size = new System.Drawing.Size(200, 23);
            // 
            // comboBoxKonser
            // 
            this.comboBoxKonser.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxKonser.Location = new System.Drawing.Point(110, 80);
            this.comboBoxKonser.Size = new System.Drawing.Size(200, 23);
            // 
            // radioVIP
            // 
            this.radioVIP.AutoSize = true;
            this.radioVIP.Location = new System.Drawing.Point(110, 115);
            this.radioVIP.Text = "VIP";
            // 
            // radioReguler
            // 
            this.radioReguler.AutoSize = true;
            this.radioReguler.Location = new System.Drawing.Point(170, 115);
            this.radioReguler.Text = "Reguler";
            // 
            // numericUpDownJumlah
            // 
            this.numericUpDownJumlah.Location = new System.Drawing.Point(110, 145);
            this.numericUpDownJumlah.Minimum = 1;
            this.numericUpDownJumlah.Value = 1;
            this.numericUpDownJumlah.Size = new System.Drawing.Size(80, 23);
            // 
            // checkMerch
            // 
            this.checkMerch.AutoSize = true;
            this.checkMerch.Location = new System.Drawing.Point(110, 180);
            this.checkMerch.Text = "Merchandise";
            // 
            // checkMeet
            // 
            this.checkMeet.AutoSize = true;
            this.checkMeet.Location = new System.Drawing.Point(210, 180);
            this.checkMeet.Text = "Meet & Greet";
            // 
            // buttonSimpan
            // 
            this.buttonSimpan.Location = new System.Drawing.Point(110, 210);
            this.buttonSimpan.Text = "Simpan";
            this.buttonSimpan.Click += new System.EventHandler(this.buttonSimpan_Click);
            // 
            // buttonKembali
            // 
            this.buttonKembali.Location = new System.Drawing.Point(200, 210);
            this.buttonKembali.Text = "Kembali";
            // 
            // listBoxData
            // 
            this.listBoxData.Location = new System.Drawing.Point(350, 15);
            this.listBoxData.Size = new System.Drawing.Size(300, 180);
            // 
            // labelTotalHarga
            // 
            this.labelTotalHarga.AutoSize = true;
            this.labelTotalHarga.Location = new System.Drawing.Point(350, 210);
            this.labelTotalHarga.Text = "Total Harga: Rp0";
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(680, 250);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBoxHp);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textBoxNama);
            this.Controls.Add(this.comboBoxKonser);
            this.Controls.Add(this.radioVIP);
            this.Controls.Add(this.radioReguler);
            this.Controls.Add(this.numericUpDownJumlah);
            this.Controls.Add(this.checkMerch);
            this.Controls.Add(this.checkMeet);
            this.Controls.Add(this.buttonSimpan);
            this.Controls.Add(this.buttonKembali);
            this.Controls.Add(this.listBoxData);
            this.Controls.Add(this.labelTotalHarga);
            this.Name = "Form1";
            this.Text = "Penjualan Tiket Konser";
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownJumlah)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}
