using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;
namespace ExamenUnidad1
{
    public partial class Form1 : Form
    {
        String nombre;
        int edad;
        String Genero;
        String Intereses;

        public Form1()
        {
            InitializeComponent();
        }
        
        private void button1_Click(object sender, EventArgs e)
        {
            nombre = textNombre.Text;
            edad = Int32.Parse(textEdad.Text);
            Genero = "";
            if (rbM.Checked)
            {
                Genero=rbM.Text;
            }
            else if (rbF.Checked)
            {
                Genero=rbF.Text;
            }
            else if (rbO.Checked)
            {
                Genero=rbO.Text;
            }

            Intereses = "";

            if (cbD.Checked)
            {
                Intereses += cbD.Text;
            }
            else if (cbM.Checked)
            {
                Intereses += ", "+cbM.Text;
            }
            else if (cbL.Checked)
            {
                Intereses += ", " +cbL.Text;
            }


            if (textNombre.Text=="" )
            {
                MessageBox.Show("Ingrese un nombre");
            }
            else if (textEdad.Text == null)

            {
                MessageBox.Show("Ingrese la edad");
            }
            else if (Genero=="")
            {
                MessageBox.Show("Seleccione un genero");
            }
            else if (Intereses=="")
            {
                MessageBox.Show("Seleccione intereses");
            }
            else
                label7.Text = "Nombre: " + nombre + "\nEdad: " + edad + "\nGenero: " + Genero + "\nIntereses: " + Intereses;

        }
    }
}
