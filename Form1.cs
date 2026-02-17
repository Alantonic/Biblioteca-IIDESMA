namespace Biblioteca_Digital_IIDESMA
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            string usuario = "tu_usuario";
            string contraseña = "tu_contraseña";

            string usuarioIngresado = textBox1.Text;
            string contraseñaIngresada = textBox2.Text;

            if (usuarioIngresado == usuario && contraseñaIngresada == contraseña)
            {
                MessageBox.Show("¡Inicio de sesión exitoso!");
                Form2 form = new Form2();
                form.ShowDialog();
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos. Inténtalo de nuevo.");
                textBox1.Clear();
                textBox2.Clear();
                textBox1.Focus();
            }
            
        }
    }
}
