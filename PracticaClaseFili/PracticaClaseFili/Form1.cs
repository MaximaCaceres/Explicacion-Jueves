using PracticaClaseFili.Models;

namespace PracticaClaseFili;

public partial class Form1 : Form
{
    string path = Application.StartupPath + "Multas.csv";
    List<Vehiculo> vehiculos = new List<Vehiculo>();
    public Form1()
    {
        InitializeComponent();
    }

    private void btnAbrir_Click(object sender, EventArgs e)
    {
        OpenFileDialog ofd = new OpenFileDialog();
        ofd.Filter = "Archivos CSV|*.csv|Todos los archivos|*.*";

        if (ofd.ShowDialog() == DialogResult.OK)
        {
            string path = ofd.FileName;
            FileStream? fs = null;
            StreamReader? sr = null;
            try
            {
                fs = new FileStream(path, FileMode.Open, FileAccess.Read);
                sr = new StreamReader(fs);

                string? linea = sr.ReadLine();
                while (!sr.EndOfStream)
                {
                    Vehiculo? vehiculo = null;
                    linea = sr.ReadLine().Trim();
                    vehiculo = new Vehiculo();
                    vehiculo.Importar(linea);


                    if (vehiculo != null)
                    {
                        txtMostrar.Text += vehiculo + "\r\n";
                        vehiculos.Add(vehiculo);
                    }
                }
            }
            catch (FormatException fe)
            {
                MessageBox.Show("El formato de los datos es incorrecto\n" + fe, "ERRROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (PatenteException pe)
            {
                MessageBox.Show(pe.Message, "ERRROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (sr != null) sr.Close();
                if (fs != null) fs.Close();
            }

        }

    }

    private void btnGuardar_Click(object sender, EventArgs e)
    {
        SaveFileDialog sfd = new SaveFileDialog();
        sfd.Filter = "Archivo CSV|*.csv|Todos los archivos|*.*";

        if (sfd.ShowDialog() == DialogResult.OK)
        {
            string path = sfd.FileName;
            FileStream fs = null;
            StreamWriter sw = null;

            try
            {
                fs = new FileStream(path, FileMode.OpenOrCreate, FileAccess.Write);
                sw = new StreamWriter(fs);
                sw.WriteLine("Patente;Importe");
                foreach (Vehiculo v in vehiculos)
                {
                    sw.WriteLine(v.Escribir());
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrio un error inesperado\n" + ex, "ERRROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (sw != null) sw.Close();
                if (fs != null) fs.Close();
            }
        }
    }

    private void btnActualizar_Click(object sender, EventArgs e)
    {
        string p = txtPatente.Text;
        string im = txtImporte.Text;

        vehiculos.Sort();

        try
        {
            float imc = Convert.ToSingle(im);
            Vehiculo v = new Vehiculo(p, 0f);

            int idx = vehiculos.BinarySearch(v);
            if (idx > -1)
            {
                vehiculos[idx].Importe = imc;
            }
            ActualizarLista();
        }
        catch (PatenteException pe)
        {
            MessageBox.Show(pe.Message, "ERRROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (FormatException fe)
        {
            MessageBox.Show("El formato de los datos es incorrecto\n" + fe, "ERRROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnAgregar_Click(object sender, EventArgs e)
    {
        string p = txtPatente.Text;
        float im = Convert.ToSingle(txtImporte.Text);

        Vehiculo v = new Vehiculo(p, im);

        vehiculos.Add(v);
        ActualizarLista();
    }

    private void ActualizarLista()
    {
        txtMostrar.Clear();
        foreach (Vehiculo v in vehiculos)
        {
            txtMostrar.Text += v + "\r\n";
        }
    }
}
