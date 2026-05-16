namespace laVentana;
using laVentana.codigo;  //intanciando/utilizando las clases de la carpeta codigo
//SEGUNDA VENTANA
using System.Windows.Forms;
using System.Drawing;

public partial class SeasonForm : Form                                          //Form para organizar y mostrar todos los equipos
{
    private OrganizarSea SeaOrg;
    private Dictionary<string, LosTextos> textosDinamicos = new Dictionary<string, LosTextos>();

    public SeasonForm(OrganizarSea valores)
    {
        this.MaximizeBox = false;   // desactiva maximizar
        this.FormBorderStyle = FormBorderStyle.FixedSingle; // tamaño fijo (no se puede redimensionar)
        // ***************************************************************************************************************************** //
        this.SeaOrg = valores;
        
        this.Text = "Las Ligas";
        this.Size = new Size(650, 450);//700
        this.StartPosition = FormStartPosition.CenterScreen;

        // **************************************************** TÍTULO ***************************************************************** //
        LosTextos titulo = new LosTextos();
        titulo.Text = "POSICIONES";
        titulo.CentrarHorizontal(this);

        titulo.Location = new Point(230, 0);
        this.Controls.Add(titulo);

        // **************************************************** EQUIPOS ***************************************************************** //
        int posicionesX = 50, posicionesY = 70;

        for (int i = 0; i < 26; i++){                                                       // MOSTRAR DATOS ORDENADOS //
            //var lbl = new LosTextos("", "Segoe UI", 11, x, posicionesY);
            var lbl = new LosTextos(OrganizarSea.equipo[i], i, posicionesX, posicionesY);
            lbl.Text = $"{OrganizarSea.equipo[i]}: {OrganizarSea.win[i]}W - {OrganizarSea.los[i]}L - {OrganizarSea.care[i]}C";
            this.Controls.Add(lbl);
            textosDinamicos.Add("elem" + i, lbl);

            posicionesY += 25;
            if (i == 10){   posicionesX = 250;  posicionesY = 70;   }
            if (i == 21){   posicionesX = 450;  posicionesY = 290;   }

            if (i == 20){   LosTextos SubTema = new LosTextos("Eliminados:","Segoe UI", 12, 450, 265); 
            this.Controls.Add(SubTema);   }
        }

        // **************************************************** botón ***************************************************************** //
        Button miBoton = new Button();                                                      //instanciando el boton
        miBoton.Text = "Season";                                                             //nombre del boton
        miBoton.Font = new Font("Segoe UI", 13, FontStyle.Bold);                            //tipografia del boton
        miBoton.Location = new Point(500, 30);                                              //posocion del boton
        miBoton.Location = new Point(450, 30);
        miBoton.Size = new Size(110, 100);                                                  //tamano del boton
        miBoton.Size = new Size(160, 100);

        // Color de fondo del boton
        miBoton.BackColor = Color.Cyan;//Color de fondo del boton
        miBoton.ForeColor = Color.BlueViolet;//Color de letra
        
        miBoton.BackColor = Color.FromArgb(153, 26, 0);//Color de fondo del boton
        miBoton.ForeColor = Color.Yellow;//Color de letra

        // Estilo para que los colores se vean bien
        miBoton.FlatStyle = FlatStyle.Flat;
        miBoton.FlatAppearance.BorderSize = 0;

        this.Controls.Add(miBoton);                                                         //agregando el boton
        miBoton.Click += (s, e) =>                                                          //agregando evento
        {   
            Season TheSeason = new Season();
            for (int i = 0; i < 22; i++){ TheSeason.team[i] = OrganizarSea.equipo[i]; }
            TheSeason.Mostrar();

            SeasonRForm form = new SeasonRForm(TheSeason);
            form.ShowDialog();

        };//fin del evento

        //* botón cerrar *//
        MiBoton cerrar = new MiBoton("Cerrar");   
        //cerrar.Location = new Point(500, 140);
        cerrar.Location = new Point(450, 140);
        
        cerrar.FlatStyle = FlatStyle.Flat;
        cerrar.FlatAppearance.BorderSize = 0;
        this.Controls.Add(cerrar);
        
    }


}//fin de la clase SeasonForm