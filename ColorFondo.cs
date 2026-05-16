using System.Drawing;
using System.Windows.Forms;
//clase para cambiar el fondo y las letras de la ventana
namespace laVentana
{
    public class ColorFondo
    {
        //
        private Form formulario;

        public ColorFondo(Form form)        {            formulario = form;        }

        public void AplicarTema(string tema, Button botonCerrar, Action<Color> cambiarTextos, Action<Color> cambiarTextosDinamicos)
        {
            //*********************************** LOS CAMBIO SELECCIONADO CON EL SWITCH //***********************************//
            switch (tema)
            {
                case "Claro":
                    formulario.BackColor = Color.FromArgb(240, 240, 240);//PARA FONDO
                    formulario.ForeColor = Color.Black;//PARA FONDO

                    cambiarTextos(Color.Black);// Cambia temas principal y subtemas
                    cambiarTextosDinamicos(Color.Black);//Metodo textos dinámicos

                    botonCerrar.BackColor = Color.Black;//PARA BOTON CERRAR
                    botonCerrar.ForeColor = Color.White;//PARA BOTON CERRAR
                    break;

                case "Oscuro":
                    formulario.BackColor = Color.Black;//PARA FONDO
                    formulario.ForeColor = Color.White;//PARA FONDO

                    cambiarTextos(Color.Cyan);// Cambia temas principal y subtemas
                    cambiarTextosDinamicos(Color.YellowGreen);//Metodo textos dinámicos

                    botonCerrar.BackColor = Color.LightBlue;//PARA BOTON CERRAR
                    botonCerrar.ForeColor = Color.Black;//PARA BOTON CERRAR
                    break;

                case "Cian":
                    formulario.BackColor = Color.Cyan;//PARA FONDO
                    formulario.ForeColor = Color.BlueViolet;//PARA FONDO

                    cambiarTextos(Color.Purple);// Cambia temas principal y subtemas
                    cambiarTextosDinamicos(Color.Blue);//Metodo textos dinámicos

                    botonCerrar.BackColor = Color.Purple;//PARA BOTON CERRAR
                    botonCerrar.ForeColor = Color.White;//PARA BOTON CERRAR
                    break;

                case "Ventana":
                    formulario.BackColor = Color.LightBlue;//PARA FONDO
                    formulario.ForeColor = Color.Navy;//PARA FONDO

                    cambiarTextos(Color.Brown);// Cambia temas principal y subtemas
                    cambiarTextosDinamicos(Color.Navy);//Metodo textos dinámicos

                    botonCerrar.BackColor = Color.FromArgb(153, 26, 0);//PARA BOTON CERRAR
                    botonCerrar.ForeColor = Color.Yellow;//PARA BOTON CERRAR
                    break;
            }
        }
        

    }
}