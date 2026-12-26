namespace Kalkulator
{
    partial class Form1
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
            txtAngka1 = new TextBox();
            txtOperator = new TextBox();
            txtAngka2 = new TextBox();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            button7 = new Button();
            button8 = new Button();
            button9 = new Button();
            button10 = new Button();
            button11 = new Button();
            button12 = new Button();
            button13 = new Button();
            button14 = new Button();
            button15 = new Button();
            txtHasil = new TextBox();
            button16 = new Button();
            button17 = new Button();
            button18 = new Button();
            rbDecimal = new RadioButton();
            rbBinary = new RadioButton();
            rbHex = new RadioButton();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label1 = new Label();
            label6 = new Label();
            SuspendLayout();
            // 
            // txtAngka1
            // 
            txtAngka1.BackColor = Color.FromArgb(30, 40, 61);
            txtAngka1.BorderStyle = BorderStyle.FixedSingle;
            txtAngka1.Cursor = Cursors.Hand;
            txtAngka1.ForeColor = Color.White;
            txtAngka1.Location = new Point(12, 71);
            txtAngka1.Margin = new Padding(2, 2, 2, 2);
            txtAngka1.Name = "txtAngka1";
            txtAngka1.Size = new Size(350, 30);
            txtAngka1.TabIndex = 0;
            // 
            // txtOperator
            // 
            txtOperator.BackColor = Color.FromArgb(27, 35, 54);
            txtOperator.BorderStyle = BorderStyle.FixedSingle;
            txtOperator.ForeColor = Color.White;
            txtOperator.Location = new Point(12, 198);
            txtOperator.Margin = new Padding(2, 2, 2, 2);
            txtOperator.Name = "txtOperator";
            txtOperator.Size = new Size(160, 30);
            txtOperator.TabIndex = 1;
            // 
            // txtAngka2
            // 
            txtAngka2.BackColor = Color.FromArgb(27, 35, 54);
            txtAngka2.BorderStyle = BorderStyle.FixedSingle;
            txtAngka2.ForeColor = Color.White;
            txtAngka2.Location = new Point(12, 134);
            txtAngka2.Margin = new Padding(2, 2, 2, 2);
            txtAngka2.Name = "txtAngka2";
            txtAngka2.Size = new Size(350, 30);
            txtAngka2.TabIndex = 2;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(30, 40, 61);
            button1.Cursor = Cursors.Hand;
            button1.FlatAppearance.BorderColor = Color.White;
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button1.ForeColor = Color.Gold;
            button1.Location = new Point(12, 251);
            button1.Margin = new Padding(2, 2, 2, 2);
            button1.Name = "button1";
            button1.Size = new Size(47, 29);
            button1.TabIndex = 3;
            button1.Text = " C";
            button1.UseVisualStyleBackColor = false;
            button1.Click += btnClear_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(30, 40, 61);
            button2.Cursor = Cursors.Hand;
            button2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button2.ForeColor = Color.Gold;
            button2.Location = new Point(63, 251);
            button2.Margin = new Padding(2, 2, 2, 2);
            button2.Name = "button2";
            button2.Size = new Size(47, 29);
            button2.TabIndex = 4;
            button2.Text = "X";
            button2.UseVisualStyleBackColor = false;
            button2.Click += btnBackSpace_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(30, 40, 61);
            button3.Cursor = Cursors.Hand;
            button3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button3.ForeColor = Color.Gold;
            button3.Location = new Point(114, 251);
            button3.Margin = new Padding(2, 2, 2, 2);
            button3.Name = "button3";
            button3.Size = new Size(47, 29);
            button3.TabIndex = 5;
            button3.Text = ",";
            button3.UseVisualStyleBackColor = false;
            button3.Click += btnKoma_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.FromArgb(30, 40, 61);
            button4.Cursor = Cursors.Hand;
            button4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button4.ForeColor = Color.Gold;
            button4.Location = new Point(165, 251);
            button4.Margin = new Padding(2, 2, 2, 2);
            button4.Name = "button4";
            button4.Size = new Size(47, 29);
            button4.TabIndex = 6;
            button4.Text = "+";
            button4.UseVisualStyleBackColor = false;
            button4.Click += btnTambah_Click;
            // 
            // button5
            // 
            button5.BackColor = Color.FromArgb(30, 40, 61);
            button5.Cursor = Cursors.Hand;
            button5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button5.Location = new Point(12, 284);
            button5.Margin = new Padding(2, 2, 2, 2);
            button5.Name = "button5";
            button5.Size = new Size(47, 29);
            button5.TabIndex = 7;
            button5.Text = "0";
            button5.UseVisualStyleBackColor = false;
            button5.Click += btn0_Click;
            // 
            // button6
            // 
            button6.BackColor = Color.FromArgb(30, 40, 61);
            button6.Cursor = Cursors.Hand;
            button6.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button6.Location = new Point(63, 284);
            button6.Margin = new Padding(2, 2, 2, 2);
            button6.Name = "button6";
            button6.Size = new Size(47, 29);
            button6.TabIndex = 8;
            button6.Text = "1";
            button6.UseVisualStyleBackColor = false;
            button6.Click += btn1_Click;
            // 
            // button7
            // 
            button7.BackColor = Color.FromArgb(30, 40, 61);
            button7.Cursor = Cursors.Hand;
            button7.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button7.Location = new Point(114, 284);
            button7.Margin = new Padding(2, 2, 2, 2);
            button7.Name = "button7";
            button7.Size = new Size(47, 29);
            button7.TabIndex = 9;
            button7.Text = "2";
            button7.UseVisualStyleBackColor = false;
            button7.Click += btn2_Click;
            // 
            // button8
            // 
            button8.BackColor = Color.FromArgb(30, 40, 61);
            button8.Cursor = Cursors.Hand;
            button8.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button8.ForeColor = Color.Gold;
            button8.Location = new Point(165, 284);
            button8.Margin = new Padding(2, 2, 2, 2);
            button8.Name = "button8";
            button8.Size = new Size(47, 29);
            button8.TabIndex = 10;
            button8.Text = "-";
            button8.UseVisualStyleBackColor = false;
            button8.Click += btnKurang_Click;
            // 
            // button9
            // 
            button9.BackColor = Color.FromArgb(30, 40, 61);
            button9.Cursor = Cursors.Hand;
            button9.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button9.Location = new Point(12, 317);
            button9.Margin = new Padding(2, 2, 2, 2);
            button9.Name = "button9";
            button9.Size = new Size(47, 29);
            button9.TabIndex = 11;
            button9.Text = "3";
            button9.UseVisualStyleBackColor = false;
            button9.Click += btn3_Click;
            // 
            // button10
            // 
            button10.BackColor = Color.FromArgb(30, 40, 61);
            button10.Cursor = Cursors.Hand;
            button10.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button10.Location = new Point(63, 317);
            button10.Margin = new Padding(2, 2, 2, 2);
            button10.Name = "button10";
            button10.Size = new Size(47, 29);
            button10.TabIndex = 12;
            button10.Text = "4";
            button10.UseVisualStyleBackColor = false;
            button10.Click += btn4_Click;
            // 
            // button11
            // 
            button11.BackColor = Color.FromArgb(30, 40, 61);
            button11.Cursor = Cursors.Hand;
            button11.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button11.Location = new Point(114, 317);
            button11.Margin = new Padding(2, 2, 2, 2);
            button11.Name = "button11";
            button11.Size = new Size(47, 29);
            button11.TabIndex = 13;
            button11.Text = "5";
            button11.UseVisualStyleBackColor = false;
            button11.Click += btn5_Click;
            // 
            // button12
            // 
            button12.BackColor = Color.FromArgb(30, 40, 61);
            button12.Cursor = Cursors.Hand;
            button12.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button12.ForeColor = Color.Gold;
            button12.Location = new Point(165, 317);
            button12.Margin = new Padding(2, 2, 2, 2);
            button12.Name = "button12";
            button12.Size = new Size(47, 29);
            button12.TabIndex = 14;
            button12.Text = "*";
            button12.UseVisualStyleBackColor = false;
            button12.Click += btnKali_Click;
            // 
            // button13
            // 
            button13.BackColor = Color.FromArgb(30, 40, 61);
            button13.Cursor = Cursors.Hand;
            button13.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button13.Location = new Point(12, 350);
            button13.Margin = new Padding(2, 2, 2, 2);
            button13.Name = "button13";
            button13.Size = new Size(47, 29);
            button13.TabIndex = 15;
            button13.Text = "6";
            button13.UseVisualStyleBackColor = false;
            button13.Click += btn6_Click;
            // 
            // button14
            // 
            button14.BackColor = Color.FromArgb(30, 40, 61);
            button14.Cursor = Cursors.Hand;
            button14.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button14.Location = new Point(63, 350);
            button14.Margin = new Padding(2, 2, 2, 2);
            button14.Name = "button14";
            button14.Size = new Size(47, 29);
            button14.TabIndex = 16;
            button14.Text = "7";
            button14.UseVisualStyleBackColor = false;
            button14.Click += btn7_Click;
            // 
            // button15
            // 
            button15.BackColor = Color.FromArgb(30, 40, 61);
            button15.Cursor = Cursors.Hand;
            button15.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button15.Location = new Point(114, 350);
            button15.Margin = new Padding(2, 2, 2, 2);
            button15.Name = "button15";
            button15.Size = new Size(47, 29);
            button15.TabIndex = 17;
            button15.Text = "8";
            button15.UseVisualStyleBackColor = false;
            button15.Click += btn8_Click;
            // 
            // txtHasil
            // 
            txtHasil.BackColor = Color.FromArgb(27, 35, 54);
            txtHasil.BorderStyle = BorderStyle.FixedSingle;
            txtHasil.ForeColor = Color.White;
            txtHasil.Location = new Point(202, 198);
            txtHasil.Margin = new Padding(2, 2, 2, 2);
            txtHasil.Name = "txtHasil";
            txtHasil.Size = new Size(160, 30);
            txtHasil.TabIndex = 18;
            // 
            // button16
            // 
            button16.BackColor = Color.FromArgb(30, 40, 61);
            button16.Cursor = Cursors.Hand;
            button16.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button16.ForeColor = Color.Gold;
            button16.Location = new Point(165, 350);
            button16.Margin = new Padding(2, 2, 2, 2);
            button16.Name = "button16";
            button16.Size = new Size(47, 29);
            button16.TabIndex = 19;
            button16.Text = "/";
            button16.UseVisualStyleBackColor = false;
            button16.Click += btnBagi_Click;
            // 
            // button17
            // 
            button17.BackColor = Color.FromArgb(30, 40, 61);
            button17.Cursor = Cursors.Hand;
            button17.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button17.Location = new Point(12, 383);
            button17.Margin = new Padding(2, 2, 2, 2);
            button17.Name = "button17";
            button17.Size = new Size(47, 29);
            button17.TabIndex = 20;
            button17.Text = "9";
            button17.UseVisualStyleBackColor = false;
            button17.Click += btn9_Click;
            // 
            // button18
            // 
            button18.BackColor = Color.FromArgb(30, 40, 61);
            button18.Cursor = Cursors.Hand;
            button18.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button18.ForeColor = Color.Gold;
            button18.Location = new Point(63, 383);
            button18.Margin = new Padding(2, 2, 2, 2);
            button18.Name = "button18";
            button18.Size = new Size(149, 29);
            button18.TabIndex = 21;
            button18.Text = "=";
            button18.UseVisualStyleBackColor = false;
            button18.Click += button18_Click;
            // 
            // rbDecimal
            // 
            rbDecimal.AutoSize = true;
            rbDecimal.Location = new Point(244, 251);
            rbDecimal.Margin = new Padding(2, 2, 2, 2);
            rbDecimal.Name = "rbDecimal";
            rbDecimal.Size = new Size(92, 27);
            rbDecimal.TabIndex = 22;
            rbDecimal.Text = "Decimal";
            rbDecimal.UseVisualStyleBackColor = true;
            rbDecimal.CheckedChanged += rbDecimal_CheckedChanged;
            // 
            // rbBinary
            // 
            rbBinary.AutoSize = true;
            rbBinary.Location = new Point(244, 284);
            rbBinary.Margin = new Padding(2, 2, 2, 2);
            rbBinary.Name = "rbBinary";
            rbBinary.Size = new Size(78, 27);
            rbBinary.TabIndex = 22;
            rbBinary.Text = "Binary";
            rbBinary.UseVisualStyleBackColor = true;
            rbBinary.CheckedChanged += rbBinary_CheckedChanged;
            // 
            // rbHex
            // 
            rbHex.AutoSize = true;
            rbHex.Location = new Point(244, 317);
            rbHex.Margin = new Padding(2, 2, 2, 2);
            rbHex.Name = "rbHex";
            rbHex.Size = new Size(60, 27);
            rbHex.TabIndex = 22;
            rbHex.Text = "Hex";
            rbHex.UseVisualStyleBackColor = true;
            rbHex.CheckedChanged += rbHex_CheckedChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(188, 259);
            label2.Name = "label2";
            label2.Size = new Size(0, 23);
            label2.TabIndex = 24;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F);
            label3.ForeColor = Color.White;
            label3.Location = new Point(12, 49);
            label3.Name = "label3";
            label3.Size = new Size(55, 20);
            label3.TabIndex = 25;
            label3.Text = "Input 1";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F);
            label4.Location = new Point(12, 112);
            label4.Name = "label4";
            label4.Size = new Size(55, 20);
            label4.TabIndex = 26;
            label4.Text = "Input 2";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F);
            label5.Location = new Point(12, 176);
            label5.Name = "label5";
            label5.Size = new Size(69, 20);
            label5.TabIndex = 27;
            label5.Text = "Operator";
            // 
            // label1
            // 
            label1.BackColor = Color.Gold;
            label1.BorderStyle = BorderStyle.FixedSingle;
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(374, 40);
            label1.TabIndex = 23;
            label1.Text = "Kalkulator Digital";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F);
            label6.Location = new Point(201, 176);
            label6.Name = "label6";
            label6.Size = new Size(42, 20);
            label6.TabIndex = 28;
            label6.Text = "Hasil";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(20, 26, 41);
            ClientSize = new Size(374, 428);
            Controls.Add(label6);
            Controls.Add(label1);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(rbHex);
            Controls.Add(rbBinary);
            Controls.Add(rbDecimal);
            Controls.Add(button18);
            Controls.Add(button17);
            Controls.Add(button16);
            Controls.Add(txtHasil);
            Controls.Add(button15);
            Controls.Add(button14);
            Controls.Add(button13);
            Controls.Add(button12);
            Controls.Add(button11);
            Controls.Add(button10);
            Controls.Add(button9);
            Controls.Add(button8);
            Controls.Add(button7);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(txtAngka2);
            Controls.Add(txtOperator);
            Controls.Add(txtAngka1);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.White;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(2, 2, 2, 2);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Kalkulator Digital - Desktop App";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtAngka1;
        private TextBox txtOperator;
        private TextBox txtAngka2;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
        private Button button7;
        private Button button8;
        private Button button9;
        private Button button10;
        private Button button11;
        private Button button12;
        private Button button13;
        private Button button14;
        private Button button15;
        private TextBox txtHasil;
        private Button button16;
        private Button button17;
        private Button button18;
        private RadioButton rbDecimal;
        private RadioButton rbBinary;
        private RadioButton rbHex;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label1;
        private Label label6;
    }
}
