namespace Kalkulator
{
    public partial class Form1 : Form
    {
        private string operatorAktif = "";
        public Form1()
        {
            InitializeComponent();
        }

        //Script tombol angka (0-9) dan koma
        private void InputAngka(string angka)
        {
            if (string.IsNullOrEmpty(operatorAktif))
            {
                if (angka == "," && txtAngka1.Text.Contains(",")) return;
                txtAngka1.Text += angka;
            }
            else
            {
                if (angka == "," && txtAngka2.Text.Contains(",")) return;
                txtAngka2.Text += angka;
            }
        }

        private void btn0_Click(object sender, EventArgs e)
        {
            InputAngka("0");
        }
        private void btn1_Click(object sender, EventArgs e)
        {
            InputAngka("1");
        }
        private void btn2_Click(object sender, EventArgs e)
        {
            InputAngka("2");
        }
        private void btn3_Click(object sender, EventArgs e)
        {
            InputAngka("3");
        }
        private void btn4_Click(object sender, EventArgs e)
        {
            InputAngka("4");
        }
        private void btn5_Click(object sender, EventArgs e)
        {
            InputAngka("5");
        }
        private void btn6_Click(object sender, EventArgs e)
        {
            InputAngka("6");
        }
        private void btn7_Click(object sender, EventArgs e)
        {
            InputAngka("7");
        }
        private void btn8_Click(object sender, EventArgs e)
        {
            InputAngka("8");
        }
        private void btn9_Click(object sender, EventArgs e)
        {
            InputAngka("9");
        }
        private void btnKoma_Click(object sender, EventArgs e)
        {
            InputAngka(",");
        }

        //Script tombol operator (+, -, *, /)
        private void SetOperator(string op)
        {
            if (string.IsNullOrEmpty(txtAngka1.Text))
            {
                MessageBox.Show("Masukkan Angka Pertama Terlebih Dahulu!", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            operatorAktif = op;
            txtOperator.Text = op;
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            SetOperator("+");
        }
        private void btnKurang_Click(object sender, EventArgs e)
        {
            SetOperator("-");
        }
        private void btnKali_Click(object sender, EventArgs e)
        {
            SetOperator("*");
        }
        private void btnBagi_Click(object sender, EventArgs e)
        {
            SetOperator("/");
        }

        //Scipt tombol sama dengan (=)
        private void button18_Click(object sender, EventArgs e)
        {
            HitungHasil();
        }

        private void HitungHasil()
        {
            bool isAngka1Valid = double.TryParse(txtAngka1.Text, out double angka1);
            bool isAngka2Valid = double.TryParse(txtAngka2.Text, out double angka2);

            if (!isAngka1Valid || !isAngka2Valid)
            {
                MessageBox.Show("Lengkapi Angka Pertama dan Angka Kedua dengan benar!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(operatorAktif))
            {
                MessageBox.Show("Pilih operator perhitungan terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            double hasil = 0;

            switch (operatorAktif)
            {
                case "+":
                    hasil = angka1 + angka2;
                    break;
                case "-":
                    hasil = angka1 - angka2;
                    break;
                case "*":
                    hasil = angka1 * angka2;
                    break;
                case "/":
                    if (angka2 == 0)
                    {
                        MessageBox.Show("Tidak dapat membagi angka dengan Nol!", "Error Matematika", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtHasil.Text = "Error";
                        return;
                    }
                    hasil = angka1 / angka2;
                    break;
            }

            FormatHasil(hasil);
        }

        //Script tombol clear (C) dan BackSpace (X)
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtAngka1.Clear();
            txtOperator.Clear();
            txtAngka2.Clear();
            txtHasil.Clear();
            operatorAktif = "";
        }

        private void btnBackSpace_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtHasil.Text))
            {
                txtHasil.Clear();
            }
            else if (!string.IsNullOrEmpty(txtAngka2.Text))
            {
                txtAngka2.Text = txtAngka2.Text.Substring(0, txtAngka2.Text.Length - 1);
            }
            else if (!string.IsNullOrEmpty(txtOperator.Text))
            {
                txtOperator.Clear();
                operatorAktif = "";
            }
            else if (!string.IsNullOrEmpty(txtAngka1.Text))
            {
                txtAngka1.Text = txtAngka1.Text.Substring(0, txtAngka1.Text.Length - 1);
            }
        }

        private void rbDecimal_CheckedChanged(object sender, EventArgs e)
        {
            rbFormat_CheckedChanged(sender, e);
        }

        private void rbBinary_CheckedChanged(object sender, EventArgs e)
        {
            rbFormat_CheckedChanged(sender, e);
        }

        private void rbHex_CheckedChanged(object sender, EventArgs e)
        {
            rbFormat_CheckedChanged(sender, e);
        }

        //Sript konversi hasil (radioButton)
        private void FormatHasil(double nilai)
        {
            long nilaiBulat = (long)Math.Round(nilai);

            if (rbBinary.Checked)
            {
                txtHasil.Text = Convert.ToString(nilaiBulat, 2).PadLeft(8, '0');
            }
            else if (rbHex.Checked)
            {
                txtHasil.Text = Convert.ToString(nilaiBulat, 16).ToUpper();
            }
            else
            {
                txtHasil.Text = nilai.ToString();
            }
        }

        private void rbFormat_CheckedChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtHasil.Text) && txtHasil.Text != "Error")
            {
                HitungHasil();
            }
        }
    }
}
