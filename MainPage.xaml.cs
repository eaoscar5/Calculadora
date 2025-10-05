using System.Data;

namespace calc;

public partial class MainPage : ContentPage
{
    string PantallaActual = "0";
    bool validarOperador = false;
    bool validarPunto = false;

    public MainPage()
    {
        InitializeComponent();
        Pantalla.Text = PantallaActual;
    }

    void BotonNumero(object sender, EventArgs e)
    {
        var num = ((Button)sender).Text;
        if (PantallaActual == "0")
        {
            PantallaActual = num;
        }
        else if (validarOperador)
        {
            PantallaActual += num; // Agrega el numero despues del operador
        }
        else
        {
            PantallaActual += num;
        }
        validarOperador = false;
        Pantalla.Text = PantallaActual;
    }

    void BotonOperador(object sender, EventArgs e)
    {
        var op = ((Button)sender).Text;
        if (validarOperador)
            return;

        if (op == "%")
        {
            int lastNumIndex = PantallaActual.LastIndexOfAny(new char[] { '+', '-', '*', '/' });
            if (lastNumIndex >= 0)
            {
                string before = PantallaActual.Substring(0, lastNumIndex + 1);
                string number = PantallaActual.Substring(lastNumIndex + 1);
                if (double.TryParse(number, out double num))
                {
                    PantallaActual = before + (num / 100.0).ToString();
                }
            }
            else
            {
                if (double.TryParse(PantallaActual, out double num))
                {
                    PantallaActual = (num / 100.0).ToString();
                }
            }
        }
        else
        {
            PantallaActual += op;
            validarPunto = false;
            validarOperador = true;
        }
        Pantalla.Text = PantallaActual;
    }

    void BotonPunto(object sender, EventArgs e)
    {
        if (validarPunto)
            return;

        if (validarOperador || PantallaActual == "0")
        {
            PantallaActual += ".";
        }
        else
        {
            int ultimoOperador = PantallaActual.LastIndexOfAny(new char[] { '+', '-', '*', '/' });
            string ultimoNum = ultimoOperador >= 0 ? PantallaActual.Substring(ultimoOperador + 1) : PantallaActual;
            if (ultimoNum.Contains("."))
                return;
            PantallaActual += ".";
        }
        validarPunto = true;
        validarOperador = false;
        Pantalla.Text = PantallaActual;
    }

    void BotonLimpiar(object sender, EventArgs e)
    {
        PantallaActual = "0";
        validarOperador = false;
        validarPunto = false;
        Pantalla.Text = PantallaActual;
    }

    void BotonBorrar(object sender, EventArgs e)
    {
        if (PantallaActual.Length > 1)
        {
            if (PantallaActual.EndsWith("."))
                validarPunto = false;
            PantallaActual = PantallaActual.Substring(0, PantallaActual.Length - 1);
        }
        else
        {
            PantallaActual = "0";
        }
        Pantalla.Text = PantallaActual;
    }

    void BotonIgual(object sender, EventArgs e)
    {
        try
        {
            if (PantallaActual.Any(c => char.IsLetter(c)))
            {
                Pantalla.Text = "Error: Solo números";
                return;
            }
            if (PantallaActual.Contains("/0"))
            {
                Pantalla.Text = "Error: División por cero";
                return;
            }
            var tabla = new DataTable();
            var resultado = tabla.Compute(PantallaActual, "");
            Pantalla.Text = resultado.ToString();
            PantallaActual = resultado.ToString();
        }
        catch
        {
            Pantalla.Text = "Error";
            PantallaActual = "0";
        }
        validarOperador = false;
        validarPunto = PantallaActual != null && PantallaActual.Contains(".");
    }
}
