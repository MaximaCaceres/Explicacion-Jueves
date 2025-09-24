using System.ComponentModel;
using System.Text.RegularExpressions;

namespace PracticaClaseFili.Models;

internal class Vehiculo : IExportable, IComparable<Vehiculo>
{
    public string Patente;
    public float Importe;

    public Vehiculo(string patente, float importe)
    {
        ComprobarPatente(patente);
        Importe = importe;
    }
    public Vehiculo()
    {
    }

    public override string ToString()
    {
        return $"Patente: {Patente}, Importe: {Importe:$0.00}";
    }

    public string Escribir()
    {
        return $"{Patente};{Importe}";
    }

    public void Importar(string cadena)
    {
        string[] campos = cadena.Split(';');

        ComprobarPatente(campos[0]);
        Importe = Convert.ToSingle(campos[1]);
    }

    private void ComprobarPatente(string patente)
    {
        string pattern = "^[A-Za-z]{3}[0-9]{3}$";
        string pattern2 = "^[A-Za-z]{2}[0-9]{3}[A-Za-z]{2}$";

        Match match = Regex.Match(patente, pattern);
        Match match2 = Regex.Match(patente, pattern2);

        if (match.Success || match2.Success)
        {
            Patente = patente;
        }
        else
        {
            throw new PatenteException("Patente con Formato Incorrecto\n");
        }
    }

    public int CompareTo(Vehiculo v)
    {
        return Patente.CompareTo(v.Patente);
    }
}
