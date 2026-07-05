using System.Drawing.Text;

namespace CIFRADO_2
{
    public partial class Form1 : Form
    {

        public List<string> abecedario;
        public List<string> caracteres;
        public Form1()
        {
            InitializeComponent();

            abecedario = ["A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "Ñ", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z", "a", "b", "c", "d", "e", "f", "g", "h", "i", "j", "k", "l", "m", "n", "ñ", "o", "p", "q", "r", "s", "t", "u", "v", "x", "y", "z"];


            caracteres = ["1", "2", "3", "4", "5", "6", "7", "8", "9", "(", ")", "/", "&", "%", "$", "#", "!", "¡", "°", "*", "-", "+", ">", "<", ";", "A", "B", "C", "{", "]", "}", "[", "|", "*", ",", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "R", "S", "T"];

        }

        private void Form1_Load(object sender, EventArgs e)
        {





        }

        private void btninicio_Click(object sender, EventArgs e)
        {

            txtCifrado1.Text = "";
            int encontre = -1;
            string resultado = "";

            for (int i = 0; i < textBox1.Text.Length; i++)
            {
                for (int c = 0; c < abecedario.Count; c++)
                {
                    string variable = "" + textBox1.Text[i];

                    if (variable == abecedario[c])
                    {
                        encontre = c;
                    }

                }
                resultado += caracteres[encontre];
            }

            txtCifrado1.Text = resultado;
        }

        private void btnDecifrado_Click(object sender, EventArgs e)
        {
            txtDecifrado2.Text = "";
            int encontre1 = -1;
            string resultado1 = "";

            for (int c = 0; c < txtDecifrado.Text.Length; c++)
            {
                for (int i = 0; i < caracteres.Count; i++)
                {
                    string variable = "" + txtDecifrado.Text[c];

                    if (variable == caracteres[i])
                    {
                        encontre1 = i;
                    }

                }
                resultado1 += abecedario[encontre1];
            }

            txtDecifrado2.Text = resultado1;
        }
    }
}
       
