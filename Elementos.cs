namespace laVentana;

//clase para agregar imangenes a la ventana
public class Elementos : PictureBox
{
    public Elementos(string ruta,int x, int y)
    {
        this.Size = new Size(220, 180);//TAMANO DE LA IMAGEN
        this.Location = new Point(x, y);
        this.SizeMode = PictureBoxSizeMode.StretchImage;
        this.Image = Image.FromFile(ruta);
    }
}
