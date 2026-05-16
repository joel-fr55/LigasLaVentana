namespace laVentana;
using laVentana.codigo;  //intanciando/utilizando las clases de la carpeta codigo
//clase para crear los botones
using System.Windows.Forms;
using System.Drawing;
//clase para agregar elementos a la ventana
public class MiBoton : Button
{
    public int Ancho = 110, Alto = 50;
    private Valores valores;
    private Dictionary<string, LosTextos> labels;
    private Form form;

    public MiBoton(Form form, string texto, int x, int y,Dictionary<string, LosTextos> labels, Valores valores)  //BOTON PLAY
    {
        this.form = form;
        this.labels = labels;
        this.valores = valores;

        // PROPIEDADES DEL BOTÓN
        this.Text = texto;
        this.Font = new Font("Segoe UI", 13, FontStyle.Bold);
        this.Size = new Size(Ancho, Alto);
        this.Location = new Point(x, y);

        // EVENTO CLICK
        this.Click += GenerarDatos;
    }

    public MiBoton(Form form, int x, int y, Dictionary<string, LosTextos> labels, Valores valores)          //boton abre la otra NUEVO
    {
        this.form = form;
        this.labels = labels;
        this.valores = valores;

        // PROPIEDADES DEL BOTÓN
        this.Text = "Nuevo";
        this.Font = new Font("Segoe UI", 13, FontStyle.Bold);
        this.Size = new Size(Ancho, Alto);
        this.Location = new Point(x, y);

        // EVENTO CLICK
        this.Click += AbrirSeasonForm!;

    }

    private void GenerarDatos(object sender, EventArgs e){                  //METODO HABRE GENERE LOS VALORES
        // GENERAR LOS DATOS
        valores.Asignar();

        // ACTUALIZAR LOS LABELS DEL FORM1
        int i = 0;
        foreach (var lbl in labels.Values)
        {
            if (i >= 26) break;

            lbl.Text = $"{valores.equipo[i]}: {valores.win[i]}W - {valores.los[i]}L - {valores.care[i]}C";
            i++;
        }

        // VERIFICAR SI YA EXISTE EL BOTÓN "Nuevo"
        foreach (Control c in form.Controls)
        {
            if (c is MiBoton btn && btn.Text == "Nuevo")
                return; // ya existe → no lo crea otra vez
        }

        //CREAR BOTÓN "Nuevo" usando el constructor que ya abre SeasonForm
        MiBoton nuevoBoton = new MiBoton(form, 680, 350, labels, valores);
        form.Controls.Add(nuevoBoton);

    }//FIN DEL METODO GenerarDatos

    private void AbrirSeasonForm(object sender, EventArgs e){                  //METODO HABRE UNA NUEVA VENTANA
        // Copiar valores a las variables estáticas de OrganizarSea
        for (int j = 0; j < 26; j++)
        {
            OrganizarSea.equipo[j] = valores.equipo[j];
            OrganizarSea.win[j] = valores.win[j];
            OrganizarSea.los[j] = valores.los[j];
            OrganizarSea.care[j] = valores.care[j];
        }

        OrganizarSea sea = new OrganizarSea();
        sea.Ordenar();

        SeasonForm form2 = new SeasonForm(sea);
        form2.ShowDialog();
    }//FIN DEL METODO AbrirSeasonForm

    //
    public MiBoton(string texto)                                                // BOTON PARA CERRAR //
    {
        this.Text = texto;                                                      //nombre del boton
        this.Font = new Font("Segoe UI", 13, FontStyle.Bold);                   //agregando tipo de letra, tamaño y estilo
        this.Width = Ancho;                                                      //agregando Ancho del boton
        this.Height = Alto;                                                      //agregando Alto del boton

        this.Top = 410;                                                          //para posicionar la altura del boton
        this.Left = 680;                                                         //para posicionar la derecha del boton

        // Color de fondo: RGB
        this.BackColor = Color.FromArgb(0, 0, 0);  // negro
        this.ForeColor = Color.FromArgb(255, 255, 255);  // Blanco

        // Estilo para que los colores se vean bien
        this.FlatStyle = FlatStyle.Flat;
        this.FlatAppearance.BorderSize = 0;
        
        this.Click += (s, e) => {   Application.Exit();    };                    //creando el evento para cerrar la apicacion
    }//fin del boton CERRAR

    // BOTON PARA CERRAR SOLO ESTA VENTANA
    public MiBoton(string texto, Form formulario)                                // BOTON PARA CERRAR SOLO ESTA VENTANA //
    {
        this.Text = texto;                                                      //nombre del boton
        this.Font = new Font("Segoe UI", 13, FontStyle.Bold);                   //agregando tipo de letra, tamaño y estilo
        this.Width = Ancho;                                                      //agregando Ancho del boton
        this.Height = Alto;                                                      //agregando Alto del boton

        this.Top = 410;                                                          //para posicionar la altura del boton
        this.Left = 680;                                                         //para posicionar la derecha del boton

        // Color de fondo: RGB
        this.BackColor = Color.FromArgb(0, 0, 0);  // negro
        this.ForeColor = Color.FromArgb(255, 255, 255);  // Blanco

        // Estilo para que los colores se vean bien
        this.FlatStyle = FlatStyle.Flat;
        this.FlatAppearance.BorderSize = 0;
        
        this.Click += (s, e) => {   formulario.Close();    };                    //creando el evento para cerrar solo esta ventana
    }//fin del boton CERRAR VENTANA



}//FIN DE LA CLASE MiBoton