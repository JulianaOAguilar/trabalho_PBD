namespace Projeto_PBD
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
            groupBox1 = new GroupBox();
            label2 = new Label();
            label1 = new Label();
            Nome = new Label();
            textBox3 = new TextBox();
            btn_debito = new Button();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            groupBox2 = new GroupBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            textBox4 = new TextBox();
            btn_credito = new Button();
            textBox5 = new TextBox();
            textBox6 = new TextBox();
            groupBox3 = new GroupBox();
            textBox7 = new TextBox();
            label6 = new Label();
            groupBox4 = new GroupBox();
            btn_csv = new Button();
            btn_txt = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(Nome);
            groupBox1.Controls.Add(textBox3);
            groupBox1.Controls.Add(btn_debito);
            groupBox1.Controls.Add(textBox2);
            groupBox1.Controls.Add(textBox1);
            groupBox1.Location = new Point(41, 28);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(316, 192);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Débito";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(17, 82);
            label2.Name = "label2";
            label2.Size = new Size(33, 15);
            label2.TabIndex = 7;
            label2.Text = "Valor";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(17, 116);
            label1.Name = "label1";
            label1.Size = new Size(58, 15);
            label1.TabIndex = 6;
            label1.Text = "Descrição";
            // 
            // Nome
            // 
            Nome.AutoSize = true;
            Nome.Location = new Point(17, 44);
            Nome.Name = "Nome";
            Nome.Size = new Size(40, 15);
            Nome.TabIndex = 5;
            Nome.Text = "Nome";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(67, 79);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(99, 23);
            textBox3.TabIndex = 3;
            // 
            // btn_debito
            // 
            btn_debito.AutoSize = true;
            btn_debito.Location = new Point(187, 77);
            btn_debito.Name = "btn_debito";
            btn_debito.Size = new Size(106, 25);
            btn_debito.TabIndex = 4;
            btn_debito.Text = "Lançar Débito";
            btn_debito.UseVisualStyleBackColor = true;
            btn_debito.Click += btn_debito_Click;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(81, 116);
            textBox2.Multiline = true;
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(212, 55);
            textBox2.TabIndex = 2;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(66, 41);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(227, 23);
            textBox1.TabIndex = 1;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(textBox4);
            groupBox2.Controls.Add(btn_credito);
            groupBox2.Controls.Add(textBox5);
            groupBox2.Controls.Add(textBox6);
            groupBox2.Location = new Point(41, 246);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(316, 192);
            groupBox2.TabIndex = 8;
            groupBox2.TabStop = false;
            groupBox2.Text = "Crédito";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(17, 82);
            label3.Name = "label3";
            label3.Size = new Size(33, 15);
            label3.TabIndex = 7;
            label3.Text = "Valor";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(17, 116);
            label4.Name = "label4";
            label4.Size = new Size(58, 15);
            label4.TabIndex = 6;
            label4.Text = "Descrição";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(17, 44);
            label5.Name = "label5";
            label5.Size = new Size(40, 15);
            label5.TabIndex = 5;
            label5.Text = "Nome";
            // 
            // textBox4
            // 
            textBox4.Location = new Point(67, 79);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(99, 23);
            textBox4.TabIndex = 3;
            // 
            // btn_credito
            // 
            btn_credito.AutoSize = true;
            btn_credito.Location = new Point(187, 77);
            btn_credito.Name = "btn_credito";
            btn_credito.Size = new Size(106, 25);
            btn_credito.TabIndex = 4;
            btn_credito.Text = "Lançar Crédito";
            btn_credito.UseVisualStyleBackColor = true;
            btn_credito.Click += btn_credito_Click;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(81, 116);
            textBox5.Multiline = true;
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(212, 55);
            textBox5.TabIndex = 2;
            // 
            // textBox6
            // 
            textBox6.Location = new Point(66, 41);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(227, 23);
            textBox6.TabIndex = 1;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(textBox7);
            groupBox3.Controls.Add(label6);
            groupBox3.Location = new Point(512, 123);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(259, 65);
            groupBox3.TabIndex = 9;
            groupBox3.TabStop = false;
            groupBox3.Text = "Saldo";
            // 
            // textBox7
            // 
            textBox7.Location = new Point(88, 22);
            textBox7.Name = "textBox7";
            textBox7.Size = new Size(100, 23);
            textBox7.TabIndex = 1;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(43, 25);
            label6.Name = "label6";
            label6.Size = new Size(39, 15);
            label6.TabIndex = 0;
            label6.Text = "Saldo:";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(btn_csv);
            groupBox4.Controls.Add(btn_txt);
            groupBox4.Location = new Point(512, 240);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(259, 79);
            groupBox4.TabIndex = 10;
            groupBox4.TabStop = false;
            groupBox4.Text = "Exportar";
            // 
            // btn_csv
            // 
            btn_csv.Location = new Point(147, 39);
            btn_csv.Name = "btn_csv";
            btn_csv.Size = new Size(75, 23);
            btn_csv.TabIndex = 2;
            btn_csv.Text = "Aquivo csv";
            btn_csv.UseVisualStyleBackColor = true;
            btn_csv.Click += btn_csv_Click;
            // 
            // btn_txt
            // 
            btn_txt.Location = new Point(43, 39);
            btn_txt.Name = "btn_txt";
            btn_txt.Size = new Size(75, 23);
            btn_txt.TabIndex = 1;
            btn_txt.Text = "Aquivo Txt";
            btn_txt.UseVisualStyleBackColor = true;
            btn_txt.Click += btn_txt_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(812, 481);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox4.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label2;
        private Label label1;
        private Label Nome;
        private TextBox textBox3;
        private Button btn_debito;
        private TextBox textBox2;
        private TextBox textBox1;
        private GroupBox groupBox2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox textBox4;
        private Button btn_credito;
        private TextBox textBox5;
        private TextBox textBox6;
        private GroupBox groupBox3;
        private TextBox textBox7;
        private Label label6;
        private GroupBox groupBox4;
        private Button btn_csv;
        private Button btn_txt;
    }
}
