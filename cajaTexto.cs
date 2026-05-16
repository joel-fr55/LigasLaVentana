namespace laVentana;
//clase para crear los caja Texto de la ventana


public class cajaTexto : TextBox
{
    public cajaTexto(int x, int y)
    {
        this.Multiline = true;
        this.ReadOnly = true; // Evita que se pueda escribir en el TextBox
        this.Cursor = Cursors.Default; // Quita el cursor de escritura
        this.TabStop = false; // Quita el foco con Tab

        this.Size = new Size(420, 30);
        this.Location = new Point(x, y);
        this.Left = (this.ClientSize.Width - this.Width) / 2;
        this.BackColor = Color.FromArgb(238, 236, 225);//FONDO caja de texto

    }
}//fin de la clase cajaTexto




