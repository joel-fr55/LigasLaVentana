namespace laVentana;
using laVentana.codigo;  //intanciando/utilizando las clases de la carpeta codigo
//CUARTA VENTANA
using System.Windows.Forms;
using System.Drawing;

//Form para mostrar los equipos con su divicion
public partial class DivisionForm : Form
{
    private LosTextos TemaPrincipal,SubTema, SubTema2, SubTema3,SubTema4,SubTema5,SubTema6;
    private Division TheDivision;
    private Dictionary<string, LosTextos> textosDinamicos = new Dictionary<string, LosTextos>();

    public DivisionForm(Division valores)
    {
        this.MaximizeBox = false;   // desactiva maximizar
        this.FormBorderStyle = FormBorderStyle.FixedSingle; // tamaño fijo (no se puede redimensionar)
        // ***************************************************************************************************************************** //
        this.TheDivision = valores;

        this.Text = "Las Ligas";
        this.Size = new Size(650, 465);
        
        this.StartPosition = FormStartPosition.Manual;
        this.Location = new Point(500, 100);
        // **************************************************** TÍTULO ***************************************************************** //
        TemaPrincipal = new LosTextos(); 
        TemaPrincipal.Text = "Divisiones";
        TemaPrincipal.CentrarHorizontal(this); // centra horizontalmente
        this.Controls.Add(TemaPrincipal);   //vizualiando el tema principal 

        this.Resize += (s, e) => { TemaPrincipal.CentrarHorizontal(this); }; // centralizar el tema principal hacia la ventana

        //*************************************************** SUBTEXTOS *******************************************************************
        SubTema = new LosTextos("1.División","Segoe UI", 12, 50, 65); 
        SubTema2 = new LosTextos("2.División", "Segoe UI", 12,230, 65); 
        SubTema3 = new LosTextos("3.División", "Segoe UI", 12, 410, 65); 

        SubTema4 = new LosTextos("4.División", "Segoe UI", 12,50, 200); 
        SubTema5 = new LosTextos("5.División", "Segoe UI", 12,230, 200); 
        SubTema6 = new LosTextos("6.División", "Segoe UI", 12,410, 200); 

        //poniendo/ vizualizando los subtema intanciado                                
        this.Controls.Add(SubTema);
        this.Controls.Add(SubTema2);
        this.Controls.Add(SubTema3);
        this.Controls.Add(SubTema4);
        this.Controls.Add(SubTema5);
        this.Controls.Add(SubTema6);
        //*************************************************** LOS TEXTOS ***********************************************************************
        string[] textos = { "A: ", "B: ", "C: ", "D: ", "E: ", "F: ","G: ","H: ", "I: ","J: ","K: ","L: ","M: ", "N: ", "O: ", "P: ", "Q: ", "R: ", "S: ", "T: ", "U: ","V: ", "W: ", "X: ", "Y: ", "Z: "};
        int posicionesX = 50; // posición inicial en X
        int posicionesY = 95; // posición inicial en Y

        TheDivision.Mostrar(); //metodo para organizar los equipos

        for (int i = 0; i < TheDivision.Team.Length; i++)
        {
            var lbl = new LosTextos(textos[i], i, posicionesX, posicionesY);//instanciando los textos dinamico
            lbl.Text = $"{TheDivision.Team[i]}: {TheDivision.WinD[i]}W-{TheDivision.LosD[i]}L {TheDivision.CarD[i]}C";
            posicionesY += 20; // incrementa la posición Y para el siguiente texto
            lbl.ForeColor = Color.Navy;
            this.Controls.Add(lbl);
            textosDinamicos.Add("elem" + i, lbl); // agregamos al diccionario

            if (i == 0 || i == 4 || i == 8 || i == 12 || i == 17 || i == 22 || i == 26){
                lbl.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                lbl.ForeColor = Color.Purple;
                }// Lideres de cada división

            // reiniciando la posicion y, incrementa la posición X
            if (i == 3 || i == 7){ posicionesY = 95; posicionesX += 180; }

            if (i == 11){ posicionesX = 50; posicionesY = 230;}
            if (i == 16 || i == 21){ posicionesY = 230; posicionesX += 180; }
        }
        // **************************************************** botón ***************************************************************** //
        Button BotonNext = new Button();
        BotonNext.Text = "División";              
        BotonNext.Text = "Lideres";
        BotonNext.Font = new Font("Segoe UI", 13, FontStyle.Bold);
        BotonNext.Size = new Size(110, 50);;
        BotonNext.Location = new Point(500, 355);
        this.Controls.Add(BotonNext);
        BotonNext.Click += (s, e) =>                                                          //agregando evento
        {
            //agregando a la clase Clasificados
            Clasificados losClasificados = new Clasificados();
            for (int cont = 0; cont <= 5; cont++){
            losClasificados.Lideres[cont] = TheDivision.Lider[cont]; losClasificados.LideresWin[cont] = TheDivision.LiderWin[cont];
            losClasificados.LideresCa[cont] = TheDivision.LiderCa[cont];
            }
            // Lideres
            losClasificados.Equipos[0] = TheDivision.Team[1]; losClasificados.Equipos[1] = TheDivision.Team[2]; losClasificados.Equipos[2] = TheDivision.Team[3];
            losClasificados.Equipos[3] = TheDivision.Team[5]; losClasificados.Equipos[4] = TheDivision.Team[6]; losClasificados.Equipos[5] = TheDivision.Team[7];
            losClasificados.Equipos[6] = TheDivision.Team[9]; losClasificados.Equipos[7] = TheDivision.Team[10]; losClasificados.Equipos[8] = TheDivision.Team[11];
            losClasificados.Equipos[9] = TheDivision.Team[13]; losClasificados.Equipos[10] = TheDivision.Team[14]; losClasificados.Equipos[11] = TheDivision.Team[15]; losClasificados.Equipos[12] = TheDivision.Team[16];
            losClasificados.Equipos[13] = TheDivision.Team[18]; losClasificados.Equipos[14] = TheDivision.Team[19]; losClasificados.Equipos[15] = TheDivision.Team[20]; losClasificados.Equipos[16] = TheDivision.Team[21];
            losClasificados.Equipos[17] = TheDivision.Team[23]; losClasificados.Equipos[18] = TheDivision.Team[24]; losClasificados.Equipos[19] = TheDivision.Team[25];
            //
            losClasificados.Victorias[0] = TheDivision.WinD[1]; losClasificados.Victorias[1] = TheDivision.WinD[2]; losClasificados.Victorias[2] = TheDivision.WinD[3];
            losClasificados.Victorias[3] = TheDivision.WinD[5]; losClasificados.Victorias[4] = TheDivision.WinD[6]; losClasificados.Victorias[5] = TheDivision.WinD[7];
            losClasificados.Victorias[6] = TheDivision.WinD[9]; losClasificados.Victorias[7] = TheDivision.WinD[10]; losClasificados.Victorias[8] = TheDivision.WinD[11];
            losClasificados.Victorias[9] = TheDivision.WinD[13]; losClasificados.Victorias[10] = TheDivision.WinD[14]; losClasificados.Victorias[11] = TheDivision.WinD[15]; losClasificados.Victorias[12] = TheDivision.WinD[16];
            losClasificados.Victorias[13] = TheDivision.WinD[18]; losClasificados.Victorias[14] = TheDivision.WinD[19]; losClasificados.Victorias[15] = TheDivision.WinD[20]; losClasificados.Victorias[16] = TheDivision.WinD[21];
            losClasificados.Victorias[17] = TheDivision.WinD[23]; losClasificados.Victorias[18] = TheDivision.WinD[24]; losClasificados.Victorias[19] = TheDivision.WinD[25];
            //
            losClasificados.Carreras[0] = TheDivision.CarD[1]; losClasificados.Carreras[1] = TheDivision.CarD[2];  losClasificados.Carreras[2] = TheDivision.CarD[3];
            losClasificados.Carreras[3] = TheDivision.CarD[5]; losClasificados.Carreras[4] = TheDivision.CarD[6]; losClasificados.Carreras[5] = TheDivision.CarD[7]; 
            losClasificados.Carreras[6] = TheDivision.CarD[9]; losClasificados.Carreras[7] = TheDivision.CarD[10]; losClasificados.Carreras[8] = TheDivision.CarD[11]; 
            losClasificados.Carreras[9] = TheDivision.CarD[13]; losClasificados.Carreras[10] = TheDivision.CarD[14]; losClasificados.Carreras[11] = TheDivision.CarD[15]; losClasificados.Carreras[12] = TheDivision.CarD[16];
            losClasificados.Carreras[13] = TheDivision.CarD[18]; losClasificados.Carreras[14] = TheDivision.CarD[19]; losClasificados.Carreras[15] = TheDivision.CarD[20]; losClasificados.Carreras[16] = TheDivision.CarD[21];
            losClasificados.Carreras[17] = TheDivision.CarD[23]; losClasificados.Carreras[18] = TheDivision.CarD[24]; losClasificados.Carreras[19] = TheDivision.CarD[25];
            //
            LosClasficadosForm form4 = new LosClasficadosForm(losClasificados);
            form4.ShowDialog();
        };//fin del evento

        MiBoton BB = new MiBoton("Cerrar"); //boton para cerrar la ventana
        BB.Location = new Point(55, 355);
        this.Controls.Add(BB);

/////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        //Agregando fondo y los colores para las vetanas
        this.BackColor = Color.LightBlue;
        this.ForeColor = Color.Navy;
        TemaPrincipal.ForeColor = Color.Brown;
        SubTema.ForeColor = Color.Brown;
        SubTema2.ForeColor = Color.Brown;
        SubTema3.ForeColor = Color.Brown;
        SubTema4.ForeColor = Color.Brown;
        SubTema5.ForeColor = Color.Brown;
        SubTema6.ForeColor = Color.Brown;

    }
}//FIN DE LA CLASE DivisionForm
