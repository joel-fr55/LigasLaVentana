using System.Drawing;
using System.Windows.Forms;
//clase para cambiar el fondo y las letras de la ventana pt.2
namespace laVentana
{
    public class ColorFondoBracket
    {
        private const int V = 16;
        private Form formulario;

        public ColorFondoBracket(Form form)        {            formulario = form;        }

        public void AplicarTema(string tema, TextBox[] cajasTexto, Label[] ColorTexto, Label[] ColorTexto2)
        {
            //*********************************** LOS CAMBIO SELECCIONADO CON EL SWITCH //***********************************//
            switch (tema)
            {
                case "Oscuro":
                    formulario.BackColor = Color.FromArgb(15, 36, 62);//PARA FONDO
                    formulario.ForeColor = Color.FromArgb(218, 238, 243);//PARA FONDO

                    foreach (var caja in cajasTexto)
                        caja.BackColor = Color.FromArgb(218, 238, 243);//FONDO caja de texto

                    //TEXTO
                    for (int i = 0; i < 16; i++){ 
                        ColorTexto[i].BackColor = Color.FromArgb(218, 238, 243);//FONDO del texto
                        ColorTexto[i].ForeColor = Color.FromArgb(15, 36, 62);//Color del texto
                    }
                    //TEXTO2
                    for (int i = 0; i < 14; i++){ 
                        ColorTexto2[i].BackColor = Color.FromArgb(218, 238, 243);//FONDO del texto
                        ColorTexto2[i].ForeColor = Color.FromArgb(15, 36, 62);//Color del texto
                    }
                    break;

                case "Claro":
                    formulario.BackColor = Color.FromArgb(218, 238, 243);//PARA FONDO
                    formulario.ForeColor = Color.FromArgb(15, 36, 62);//PARA FONDO

                    foreach (var caja in cajasTexto)
                        caja.BackColor = Color.FromArgb(15, 36, 62);//FONDO caja de texto

                    //TEXTO
                    for (int i = 0; i < 16; i++){ 
                        ColorTexto[i].BackColor = Color.FromArgb(15, 36, 62);//FONDO del texto
                        ColorTexto[i].ForeColor = Color.FromArgb(218, 238, 243);//Color del texto
                    }
                    //TEXTO2
                    for (int i = 0; i < 14; i++){ 
                        ColorTexto2[i].BackColor = Color.FromArgb(15, 36, 62);//FONDO del texto
                        ColorTexto2[i].ForeColor = Color.FromArgb(218, 238, 243);//Color del texto
                    }
                    break;

                case "Figura":
                    formulario.BackColor = Color.FromArgb(184, 204, 228);//PARA FONDO
                    formulario.ForeColor = Color.FromArgb(36, 64, 98);//PARA FONDO

                    //en esta parte no puede agregar al foreach, lo instala solo
                    for (int i = 0; i < 2; i++){    cajasTexto[i].BackColor = Color.FromArgb(15, 36, 62); }
                    for (int i = 2; i < 4; i++){    cajasTexto[i].BackColor = Color.FromArgb(64, 49, 81); }
                    for (int i = 4; i < 8; i++){    cajasTexto[i].BackColor = Color.FromArgb(33, 89, 103); }
                    for (int i = 8; i < 12; i++){    cajasTexto[i].BackColor = Color.FromArgb(36, 64, 98); }
                    for (int i = 12; i < 14; i++){    cajasTexto[i].BackColor = Color.FromArgb(0, 32, 96); }
                    cajasTexto[14].BackColor = Color.FromArgb(99, 37, 35);
                    
                    //TEXTO
                    for(int i = 0; i < 4; i++){     ColorTexto[i].BackColor = Color.FromArgb(15, 36, 62); ColorTexto[i].ForeColor = Color.FromArgb(218, 238, 243); }
                    for(int i = 4; i < 6; i++){     ColorTexto[i].BackColor = Color.FromArgb(64, 49, 81); ColorTexto[i].ForeColor = Color.FromArgb(255, 255, 0); }
                    for(int i = 6; i < 14; i++){     ColorTexto[i].BackColor = Color.FromArgb(33, 89, 103); ColorTexto[i].ForeColor = Color.FromArgb(255, 255, 204); }
                    for(int i = 14; i < V; i++){     ColorTexto[i].BackColor = Color.FromArgb(36, 64, 98); ColorTexto[i].ForeColor = Color.FromArgb(0, 255, 255); }
                    //TEXTO2
                    for(int i = 0; i < 2; i++){     ColorTexto2[i].BackColor = Color.FromArgb(64, 49, 81); ColorTexto2[i].ForeColor = Color.FromArgb(255, 255, 0); }
                    for(int i = 2; i < 8; i++){     ColorTexto2[i].BackColor = Color.FromArgb(36, 64, 98); ColorTexto2[i].ForeColor = Color.FromArgb(0, 255, 255); }
                    for (int i = 8; i < 12; i++){    ColorTexto2[i].BackColor = Color.FromArgb(0, 32, 96); ColorTexto2[i].ForeColor = Color.FromArgb(204, 255, 255);}
                    for (int i = 12; i < 14; i++){    ColorTexto2[i].BackColor = Color.FromArgb(99, 37, 35); ColorTexto2[i].ForeColor = Color.FromArgb(253, 253, 217);}
                    break;

                case "Ventana":
                    formulario.BackColor = Color.FromArgb(0, 0, 225);//PARA FONDO
                    formulario.ForeColor = Color.FromArgb(255, 255, 0);//PARA FONDO

                    foreach (var caja in cajasTexto)
                        caja.BackColor = Color.FromArgb(255, 255, 204);//FONDO caja de texto

                     //TEXTO
                    for (int i = 0; i < 16; i++){ 
                        ColorTexto[i].BackColor = Color.FromArgb(255, 255, 204);//FONDO del texto
                        ColorTexto[i].ForeColor = Color.FromArgb(255, 0, 102);//Color del texto
                    }
                    //TEXTO2
                    for (int i = 0; i < 14; i++){ 
                        ColorTexto2[i].BackColor = Color.FromArgb(255, 255, 204);//FONDO del texto
                        ColorTexto2[i].ForeColor = Color.FromArgb(255, 0, 102);//Color del texto
                    }
                    break;
            }
        }//FIN DEL METODO AplicarTema



    }//FIN DE LA CLASE ColorFondoBracket
}//FIN DEL namespace laVentana