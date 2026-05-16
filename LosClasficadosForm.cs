namespace laVentana;
//QUINTA VENTANA
using System.Windows.Forms;
using System.Drawing;

//Form para mostrar los equipos Clasificados
public class LosClasficadosForm : Form
{
    private LosTextos TemaPrincipal,SubTema;
    private Clasificados losClasificados;
    public LosClasficadosForm(Clasificados valores)
    {
        this.MaximizeBox = false;   // desactiva maximizar
        this.FormBorderStyle = FormBorderStyle.FixedSingle; // tamaño fijo (no se puede redimensionar)
        // ***************************************************************************************************************************** //
        this.losClasificados = valores;

        this.Text = "Los Clasificados";
        this.Size = new Size(1109, 490);
        this.BackColor = Color.FromArgb(15, 36, 62);
        //localizacion de la ventana
        this.StartPosition = FormStartPosition.Manual;
        this.Location = new Point(10, 10);
        // **************************************************** TÍTULO ***************************************************************** //
        TemaPrincipal = new LosTextos(); 
        TemaPrincipal.Text = "Posiciones";
        TemaPrincipal.Font = new Font("Segoe UI", 12, FontStyle.Bold);
        TemaPrincipal.ForeColor = Color.Red;
        TemaPrincipal.BackColor = Color.White;
        TemaPrincipal.Padding = new Padding(0, 0, 0, 0); // Quitar el padding que agrega espacio extra

        TemaPrincipal.Location = new Point(500, 39);
        this.Controls.Add(TemaPrincipal);   //vizualiando el tema principal 

        TextBox PrincipalBox = new TextBox();
        PrincipalBox.Multiline = true;
        PrincipalBox.Size = new Size(290, 30);
        PrincipalBox.Location = new Point(405, 39);
        PrincipalBox.ReadOnly = true; // Evita que se pueda escribir en el TextBox
        PrincipalBox.BorderStyle = BorderStyle.None; // Quita el borde
        PrincipalBox.Cursor = Cursors.Default; // Quita el cursor de escritura
        PrincipalBox.TabStop = false; // Quita el foco con Tab
        this.Controls.Add(PrincipalBox);
        //*************************************************** POSICIONES *******************************************************************
        int posicionesX = 85;        int posicionesY = 80;
        losClasificados.Mostrar(); //metodo para organizar los equipos

        for (int i = 0; i < 6; i++){
            var lbl = new LosTextos("División ", i, posicionesX, posicionesY);
            lbl.Text = $"A: 15W 90C";
            lbl.Text = $"{losClasificados.Lideres[i]}: {losClasificados.LideresWin[i]}W {losClasificados.LideresCa[i]}C";
            lbl.ForeColor = Color.Yellow;
            this.Controls.Add(lbl);
            posicionesY += 50;
        }
        posicionesX += 140;        posicionesY = 80;

        for (int i = 0; i < 10; i++){
            var lbl = new LosTextos("Posicion ", i, posicionesX, posicionesY);
            lbl.Text = $"A: 15W 90C";
            lbl.Text = $"{losClasificados.Equipos[i]}: {losClasificados.Victorias[i]}W {losClasificados.Carreras[i]}C";
            lbl.ForeColor = Color.Orange;
            this.Controls.Add(lbl);
            posicionesY += 25;
        }
        //*********************************************************** DIVICIONES *************************************************************
        posicionesX = 370;        posicionesY = 130;

        SubTema = new LosTextos("Best División","Segoe UI", 12, posicionesX, posicionesY);
        SubTema.ForeColor = Color.Yellow;
        this.Controls.Add(SubTema);
        posicionesY += 25;

        SubTema = new LosTextos("DIVISION","Segoe UI", 12, posicionesX, 230);
        SubTema.ForeColor = Color.Yellow;
        this.Controls.Add(SubTema);

        SubTema = new LosTextos("Best 2 Position","Segoe UI", 12, 588, 130);
        SubTema.ForeColor = Color.Yellow;
        this.Controls.Add(SubTema);

        SubTema = new LosTextos("CLASIFICADOS","Segoe UI", 12, 588, 230);
        SubTema.ForeColor = Color.Yellow;
        this.Controls.Add(SubTema);

        SubTema = new LosTextos("WILL CARD","Segoe UI", 12, 843, 230);
        SubTema.ForeColor = Color.Yellow;
        this.Controls.Add(SubTema);

        for (int i = 0; i < 2; i++){
            var lbl = new LosTextos("Lider Divi", 12, posicionesX, posicionesY);
            lbl.Text = $"Lider Divis";
            lbl.ForeColor = Color.Orange;
            this.Controls.Add(lbl);
            posicionesY += 25;
        }

        posicionesX = 370;        posicionesY = 255;
        for (int i = 0; i < 4; i++){
        var lbl = new LosTextos("División", 12, posicionesX, posicionesY);
        lbl.Text = $"División";
        lbl.ForeColor = Color.Orange;
        this.Controls.Add(lbl);
        posicionesY += 25;
        }

        posicionesX = 465;        posicionesY = 155;
        losClasificados.AsignarNombreLideres();                     //Completando los nombres

        for (int i = 0; i < 2; i++){
            var lbl = new LosTextos("team", i, posicionesX, posicionesY);
            lbl.Text = $"New Orleand";
            lbl.Text = $"{losClasificados.Lideres[i]}";
            lbl.ForeColor = Color.FromArgb(255, 255, 255);
            this.Controls.Add(lbl);
            posicionesY += 25;
        }

        posicionesX = 445;        posicionesY = 255;
        for (int i = 2; i < 6; i++){
        var lbl = new LosTextos("team", 12, posicionesX, posicionesY);
        lbl.Text = $"{losClasificados.Lideres[i]}";
        lbl.ForeColor = Color.FromArgb(255, 255, 255);
        this.Controls.Add(lbl);
        posicionesY += 25;
        }

        //******************************************************** CLASIFICADOS ********************************************************
        posicionesX = 588;        posicionesY = 155;
        for (int i = 0; i < 2; i++){
            var lbl = new LosTextos("Best Clasif", 12, posicionesX, posicionesY);
            lbl.Text = $"Best Clasif";
            lbl.ForeColor = Color.Orange;
            this.Controls.Add(lbl);
            posicionesY += 25;
        }

        posicionesX = 588;        posicionesY = 255;
        for (int i = 0; i < 4; i++){
        var lbl = new LosTextos("Clasification", 12, posicionesX, posicionesY);
        lbl.Text = $"Clasification";
        lbl.ForeColor = Color.Orange;
        this.Controls.Add(lbl);
        posicionesY += 25;
        }

        losClasificados.AsignarNombre();                     //Completando los nombres
        
        posicionesX = 682;        posicionesY = 155;
        for (int i = 0; i < 2; i++){
            var lbl = new LosTextos("team", i, posicionesX, posicionesY);
            lbl.Text = $"{losClasificados.Equipos[i]}";
            lbl.ForeColor = Color.FromArgb(255, 255, 255);
            this.Controls.Add(lbl);
            posicionesY += 25;
        }

        posicionesX = 700;        posicionesY = 255;
        for (int i = 2; i < 6; i++){
        var lbl = new LosTextos("team", 12, posicionesX, posicionesY);
        lbl.Text = $"{losClasificados.Equipos[i]}";
        lbl.ForeColor = Color.FromArgb(255, 255, 255);
        this.Controls.Add(lbl);
        posicionesY += 25;
        }

        //* Colocando los Will Card *///////////////////////////////////////////////////
        posicionesX = 843;        posicionesY = 255;
        for (int i = 0; i < 4; i++){
        var lbl = new LosTextos("Clasification", 12, posicionesX, posicionesY);
        lbl.Text = $"Clasification";
        lbl.ForeColor = Color.Orange;
        this.Controls.Add(lbl);
        posicionesY += 25;
        }

        posicionesX = 955;        posicionesY = 255;
        for (int i = 6; i < 10; i++){
        var lbl = new LosTextos("team", 12, posicionesX, posicionesY);
        lbl.Text = $"{losClasificados.Equipos[i]}";
        lbl.ForeColor = Color.FromArgb(255, 255, 255);
        this.Controls.Add(lbl);
        posicionesY += 25;
        }

        //*************************************************** BOTON *******************************************************************
        Button BotonNext = new Button();
        BotonNext.Text = "Next";              
        BotonNext.Font = new Font("Calibri", 17, FontStyle.Bold);
        BotonNext.BackColor = Color.Yellow;
        BotonNext.ForeColor = Color.Magenta;
        BotonNext.Size = new Size(240, 50);
        BotonNext.Location = new Point(848, 380);

        BotonNext.FlatStyle = FlatStyle.Flat;
        BotonNext.FlatAppearance.BorderSize = 0;
        this.Controls.Add(BotonNext);
        BotonNext.Click += (s, e) =>                                                          //agregando evento
        {
            Playoff losPlayoff = new Playoff();
            int b = 6;
            for (int i = 0; i < 6; i++){ losPlayoff.Clasificados[i] = losClasificados.Lideres[i]; }
            for (int i = 0; i < 10; i++){ losPlayoff.Clasificados[b] = losClasificados.Equipos[i]; b++; }

            ChampionshipForm form5 = new ChampionshipForm(losPlayoff);
            form5.ShowDialog();
        };//fin del evento
    }                                
}//Fin de la clase LosClasficadosForm