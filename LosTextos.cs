namespace laVentana;
//clase para crear los textos de la ventana
public class LosTextos : Label 
{
    public LosTextos()//***************************************** TEMA PRINCIPAL *****************************************
    {
        this.AutoSize = true;
        this.Font = new Font("Segoe UI", 18, FontStyle.Bold);//agregando tipo de letra, tamaño y estilo
        this.ForeColor = Color.Black;//agregando color al texto

        this.Text = "Temporada";//nombre del texto
        this.Padding = new Padding(0, 20, 0, 0); //baja el texto 20px
        
    }

    //*método para centrar horizontalmente el texto
    public void CentrarHorizontal(Control contenedor){        this.Left = (contenedor.ClientSize.Width - this.Width) / 2;    }

    public LosTextos(string texto, string tipoLetra, int tamaño, int x, int y)//************************ SUB TEMA ************************
    {
        this.AutoSize = true;
        this.Font = new Font(tipoLetra, tamaño, FontStyle.Bold);//agregando tipo de letra, tamaño y estilo
        this.ForeColor = Color.Black;//agregando color al texto

        this.Text = texto;//nombre del texto
        this.Location = new Point(x, y); // posición en la ventana
    }

    public LosTextos(string texto, int i, int x, int y)//***************************************** TEXTOS *****************************************
    {
        this.AutoSize = true;
        this.Font = new Font("Segoe UI", 12, FontStyle.Regular);//agregando tipo de letra, tamaño y estilo
        this.ForeColor = Color.Black;//agregando color al texto

        //** LAS VARIABLES **//
        Valores valores = new Valores();
        this.Text =  valores.equipo[i] + ": "+ valores.win[i] + "W - " + valores.los[i] + "L - " + valores.care[i] + "C";//aqui colocando el nombre del texto recerda poner los valores de la clase valores.cs
        this.Location = new Point(x, y); // posición en la ventana
    }


    //***************************************** TEXTO PARA LA CLASE JugarForm *****************************************
    public LosTextos(string texto)
    {
        this.AutoSize = true;
        this.Font = new Font("Calibri", 12, FontStyle.Bold);//agregando tipo de letra, tamaño y estilo
        this.Text = texto;
        this.ForeColor = Color.Black;//agregando color al texto
        this.BackColor = Color.FromArgb(238, 236, 225);//FONDO del texto
        this.Location = new Point(380, 33);
    }

    public LosTextos(int indice, int x, int y)
    {
        this.AutoSize = true;
        this.Font = new Font("Calibri", 12, FontStyle.Regular);//agregando tipo de letra, tamaño y estilo
        this.Text = "VERSUS " + indice;
        this.Location = new Point(x, y);
    }

    public LosTextos(string texto, int x, int y)
    {
        this.AutoSize = true;
        this.Font = new Font("Calibri", 28, FontStyle.Bold);//agregando tipo de letra, tamaño y estilo
        this.Text = texto;//nombre del texto
        this.Location = new Point(x, y);
    }


}//FIN DE LA CLASE LosTextos