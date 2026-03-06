using System.Xml.Linq;

namespace FormsName
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void SayHelloTo(string name)
        {
            MessageBox.Show($"Hello, {name}!", "Приветствие");
        }

        private void Tom(object sender, EventArgs e)
        {
            SayHelloTo("Tom");
        }

        private void Bob(object sender, EventArgs e)
        {
            SayHelloTo("Bob");
        }

        private void Alice(object sender, EventArgs e)
        {
            SayHelloTo("Alice");
        }

        private void Name(object sender, EventArgs e)
        {
            string userName = txtName.Text.Trim();

            if (!string.IsNullOrEmpty(userName))
            {
                SayHelloTo(userName);
            }
            else
            {
                MessageBox.Show("Пожалуйста, введите имя!", "Ошибка");
            }
        }
    }
}