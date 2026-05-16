namespace laVentana;
//radioButtonFondo para cambiar el fondo de la ventana
using System.Drawing;
using System.Windows.Forms;
public class RadioButtonFondo
{
    private RadioButton[] radios;

    public RadioButtonFondo(string[] opciones, int x, int yInicial)//metodo radiobutton con constructor
    {
            radios = new RadioButton[opciones.Length];
            int y = yInicial;

            for (int i = 0; i < opciones.Length; i++)
            {
                radios[i] = new RadioButton()
                {
                    Text = opciones[i],
                    Location = new Point(x, y),
                    AutoSize = true
                };

                y += 25;
            }
        }
        
        public void AgregarA(Form form)                                // Agregando al formulario
        {
            foreach (var r in radios)            {                form.Controls.Add(r);            }
        }
        public RadioButton[] GetRadioButtons()        {            return radios;        }
}//FIN DE LA CLASE RadioButtonFondo
