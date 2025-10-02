using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace Projeto_PBD
{


    public partial class Form1 : Form
    {
        float saldo = 0.00f;
        List<Transacao> transacoes = new List<Transacao>();

        public class Transacao
        {
            public string Tipo { get; set; }
            public string Nome { get; set; }
            public string Descricao { get; set; }
            public float Valor { get; set; }
        }


        public Form1()
        {
            InitializeComponent();
            textBox7.Text = saldo.ToString("F2");

        }

        private void Form1_Load(object sender, EventArgs e)
        {


        }

        private void btn_debito_Click(object sender, EventArgs e)
        {
            string nome = textBox1.Text;
            string descricao = textBox2.Text;
            string valor_temp = textBox3.Text;

            if (nome == null || descricao == null || valor_temp == null)
            {
                MessageBox.Show("Impossivel adicionar preencha todos os campos primeiro!");
                return;
            }

            float valor = float.Parse(valor_temp);

            if (valor < 0)
            {
                MessageBox.Show("Impossivel debitar valor negativo");
                return;
            }

            saldo -= valor;
            textBox7.Text = saldo.ToString("F2");

            transacoes.Add(new Transacao
            {
                Tipo = "Debito",
                Nome = nome,
                Descricao = descricao,
                Valor = valor,
            });
        }



        private void btn_credito_Click(object sender, EventArgs e)
        {
            string nome = textBox6.Text;
            string descricao = textBox5.Text;
            string valor_temp = textBox4.Text;

            if (nome == null || descricao == null || valor_temp == null)
            {
                MessageBox.Show("Impossivel adicionar preencha todos os campos primeiro!");
                return;
            }

            float valor = float.Parse(valor_temp);

            if (valor < 0)
            {
                MessageBox.Show("Impossivel creditar valor negativo");
                return;
            }

            saldo += valor;
            textBox7.Text = saldo.ToString("F2");


            transacoes.Add(new Transacao
            {
                Tipo = "Crédito",
                Nome = nome,
                Descricao = descricao,
                Valor = valor,
            });



        }

        private void btn_txt_Click(object sender, EventArgs e)
        {
            using (StreamWriter sw = new StreamWriter("C:\\Users\\Aluno\\Downloads\\transacoes.txt"))
            {
                foreach (var t in transacoes)
                {

                    sw.WriteLine($"{t.Tipo}: {t.Nome} - {t.Descricao} - {t.Valor:F2}");
                    sw.WriteLine("saldo final: " + saldo);

                }
            }

            MessageBox.Show("Arquivo TXT salvo com sucesso!");

        }

        private void btn_csv_Click(object sender, EventArgs e)
        {
            using (StreamWriter sw = new StreamWriter("C:\\Users\\Aluno\\Downloads\\transacoes.csv"))
            {
                foreach (var t in transacoes)
                {

                    sw.WriteLine($"{t.Tipo};{t.Nome};{t.Descricao};{t.Valor:F2}");
                    sw.WriteLine("saldo final: " + saldo);
                }
            }

            MessageBox.Show("Arquivo csv salvo com sucesso!");
        }
    }
}


