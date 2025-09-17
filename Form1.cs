using System;
using System.Windows.Forms;

namespace penjualantiketkonserFIKS
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // isi pilihan konser
            comboBoxKonser.Items.Clear();
            comboBoxKonser.Items.AddRange(new string[] { "Konser A", "Konser B", "Konser C" });
            if (comboBoxKonser.Items.Count > 0) comboBoxKonser.SelectedIndex = 0;

            // default
            radioReguler.Checked = true;
            numericUpDownJumlah.Value = 1;
            labelTotalHarga.Text = "Total Harga";
        }

        private void buttonSimpan_Click(object sender, EventArgs e)
        {
            // validasi sederhana
            string hp = textBoxHp.Text.Trim();
            string nama = textBoxNama.Text.Trim();

            if (string.IsNullOrWhiteSpace(hp))
            {
                MessageBox.Show("No. HP wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxHp.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(nama))
            {
                MessageBox.Show("Nama pemesan wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxNama.Focus();
                return;
            }

            string konser = comboBoxKonser.Text;
            string jenisTiket = radioVIP.Checked ? "VIP" : "Reguler";
            int jumlah = (int)numericUpDownJumlah.Value;

            int hargaSatuan = jenisTiket == "VIP" ? 500000 : 200000;

            int hargaTambahan = 0;
            string tambahanText = "";
            if (checkMerch.Checked)
            {
                hargaTambahan += 100000;
                tambahanText += "Merchandise ";
            }
            if (checkMeet.Checked)
            {
                hargaTambahan += 150000;
                tambahanText += "Meet & Greet ";
            }

            int total = (hargaSatuan * jumlah) + hargaTambahan;

            // Tambah ke ListBox satu per baris
            listBoxData.Items.Add($"Nama: {nama}");
            listBoxData.Items.Add($"HP: {hp}");
            listBoxData.Items.Add($"Konser: {konser}");
            listBoxData.Items.Add($"Tiket: {jenisTiket} x{jumlah}");
            listBoxData.Items.Add($"Tambahan: {tambahanText}");
            listBoxData.Items.Add($"Total: Rp{total:n0}");
            listBoxData.Items.Add("-----------------------------");

            // Tampilkan total harga (label)
            labelTotalHarga.Text = $"Total Harga: Rp{total:n0}";
        }


        private void buttonKembali_Click(object sender, EventArgs e)
        {
            // reset form
            textBoxHp.Clear();
            textBoxNama.Clear();
            comboBoxKonser.SelectedIndex = 0;
            radioReguler.Checked = true;
            numericUpDownJumlah.Value = 1;
            checkMerch.Checked = false;
            checkMeet.Checked = false;
            labelTotalHarga.Text = "Total Harga";
        }
    }
}
