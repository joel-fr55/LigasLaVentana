namespace laVentana;
//SEPTIMA VENTANA
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Imaging.Effects;

//Form para jugar los playoff de c/a partido
public class JugarForm : Form
{
    string[] titulo = {"WILD CARD", "BEST 2 POSITION", "1 ROUND", "BEST DIVITION","2 ROUND","SEMIFINAL","FINAL"};//ARREGLOS PARA LOS NOMBRES DE LOS TUTULOS
    LosTextos Titulo, SubTitulo,elemento1, elemento2, Visit, Home, TextoGanador;
    private Elementos elementoV, elementoH, Champion;
    private MiBoton cerrar;
    public string EquipoVisit, EquipoHome;                                              //poner los nombres de los eqsuipo
    public string EquipoIzquierda, EquipoDerecha;                                       //para poner las rutas de las imagenes
    public string Ganador { get; private set; }                                         //variable para el nombre del ganador
    //* VARIABLES PARA LA CLASE JUGAR*//
    public int sum, GAME, Eq1 = 0, Eq2 = 0, V, H;
    Random numerosAleatorios = new Random();//AGREGANDO ELEMENTO ALEATORIO Random
    public JugarForm(int title, string equipoIzq, string equipoDer, int cont, int juego)
    {
        this.MaximizeBox = false;   // desactiva maximizar
        this.FormBorderStyle = FormBorderStyle.FixedSingle; // tamaño fijo (no se puede redimensionar)
        // ***************************************************************************************************************************** //
        this.EquipoIzquierda = equipoIzq;
        this.EquipoDerecha = equipoDer;
        EquipoVisit = equipoIzq;
        EquipoHome = equipoDer;
        sum = cont;//enlazando variables de la otra Form
        GAME = juego;

        this.Text = "PLAYOFF";
        this.Size = new Size(850, 560);
        this.BackColor = Color.FromArgb(217, 217, 217);                                     //fondo de la ventana Y letras
        //localizacion de la ventana
        this.StartPosition = FormStartPosition.Manual;
        this.Location = new Point(100, 428);
        // ************************************************* TITULO\SUBTITULO ************************************************************* //
        Titulo = new LosTextos(titulo[title]);
        this.Controls.Add(Titulo);
        Titulo.Left = (this.ClientSize.Width - Titulo.Width) / 2;                            //centralizar horizontalmente

        cajaTexto CajaDeTexto = new cajaTexto(20, 30);
        this.Controls.Add(CajaDeTexto);
        CajaDeTexto.Left = (this.ClientSize.Width - CajaDeTexto.Width) / 2;                  //centralizar horizontalmente

        SubTitulo = new LosTextos(sum, 380, 60);
        this.Controls.Add(SubTitulo);
        SubTitulo.Left = (this.ClientSize.Width - SubTitulo.Width) / 2;                     //centralizar horizontalmente
        // **************************************************** ELEMENTOS **************************************************************** //
        //Agregando imagenes para los equipos de los Visitantes y en Casas
        elementoV = new Elementos(ObtenerRutaImagen(EquipoIzquierda), 100, 110);
        this.Controls.Add(elementoV);

        elementoH = new Elementos(ObtenerRutaImagen(EquipoDerecha), 510, 110);
        this.Controls.Add(elementoH);

        LosTextos VS = new LosTextos("VS", 380, 240);// TEXTO LLAMADO  VS
        this.Controls.Add(VS);

        //Ver Los Marcadores de ambos equipos
        elemento1 = new LosTextos("0", 185, 300);
        elemento1.Font = new Font("Calibri", 34, FontStyle.Regular);
        elemento1.ForeColor = Color.FromArgb(96, 73, 122);
        elemento1.Text = $"{Eq1}";//forma de cambiar el marcador del V
        this.Controls.Add(elemento1);
        
        elemento2 = new LosTextos("0", 600, 300);
        elemento2.Font = new Font("Calibri", 34, FontStyle.Regular);
        elemento2.ForeColor = Color.FromArgb(96, 73, 122);
        elemento2.Text = $"{Eq2}";//forma de cambiar el marcador del H
        this.Controls.Add(elemento2);
        // **************************************************** MARCADORES VISIT/HOME **************************************************** //
        LosTextos textos = new LosTextos("V - H", 700, 380);
        textos.Font = new Font("Calibri", 12, FontStyle.Regular);
        this.Controls.Add(textos);

        Visit = new LosTextos("0", 700, 407);
        Visit.Font = new Font("Calibri", 12, FontStyle.Regular);
        Visit.Text = $"{V}";
        this.Controls.Add(Visit);
        
        Home = new LosTextos("0", 728, 407);
        Home.Font = new Font("Calibri", 12, FontStyle.Regular);
        Home.Text = $"{H}";
        this.Controls.Add(Home);
        // ************************************************* Agregando BOTON ************************************************************* //
        Juego("PLAY", 320, 350);
    }//FIN DEL CONSTRUCTOR JugarForm

    public string ObtenerRutaImagen(string equipo){                             //metodo para obtener la ruta de la imagenes de c/a team
    if (string.IsNullOrEmpty(equipo))
        return "Img/Default.png";

    if (equipo == "Anahen") return "Img/LetrasA.png";    if (equipo == "Baltimore") return "Img/LetrasB.png";
    if (equipo == "Colorado") return "Img/LetrasC.png";    if (equipo == "Dallas") return "Img/LetrasD.png";
    if (equipo == "Eugene") return "Img/LetrasE.png";    if (equipo == "Florida") return "Img/LetrasF.png";
    if (equipo == "Georgia") return "Img/LetrasG.png";    if (equipo == "Houston") return "Img/LetrasH.png";
    if (equipo == "Indiana") return "Img/LetrasI.png";    if (equipo == "Jefferson") return "Img/LetrasJ.png";
    if (equipo == "Kansas City") return "Img/LetrasK.png";    if (equipo == "Los Angeles") return "Img/LetrasL.png";
    if (equipo == "Miami") return "Img/LetrasM.png";    if (equipo == "New Orleand") return "Img/LetrasN.png";
    if (equipo == "Oaklan") return "Img/LetrasO.png";    if (equipo == "Pistbull") return "Img/LetrasP.png";
    if (equipo == "Queen") return "Img/LetrasQ.png";    if (equipo == "Richmond") return "Img/LetrasR.png";
    if (equipo == "Sacramento") return "Img/LetrasS.png";    if (equipo == "Toronto") return "Img/LetrasT.png";
    if (equipo == "Utah") return "Img/LetrasU.png";    if (equipo == "Vancouver") return "Img/LetrasV.png";
    if (equipo == "Washington") return "Img/LetrasW.png";    if (equipo == "Xian") return "Img/LetrasX.png";
    if (equipo == "Yankee") return "Img/LetrasY.png";    if (equipo == "Zap Canon") return "Img/LetrasZ.png";

    return "Img/Default.png";
}//FIN DEL METODO ObtenerRutaImagen
    
    // *********************************************************************************************************************************** //
    public void Juego(string texto,int x, int y){                               //agregando boton para jugar los playoff
        Button juego = new Button();
        juego.Text = texto;                                                      //nombre del boton
        juego.Font = new Font("Segoe UI", 13, FontStyle.Bold);                   //agregando tipo de letra, tamaño y estilo
        
        juego.Size = new Size(190, 55);
        juego.Location = new Point(x, y);

        juego.BackColor = Color.FromArgb(102, 0, 102);  // morado
        juego.ForeColor = Color.FromArgb(146, 208, 80);  // verde

        // Estilo para que los colores se vean bien
        juego.FlatStyle = FlatStyle.Flat;
        juego.FlatAppearance.BorderSize = 0;

        //agregando el evento/Click
        juego.Click += (s, e) => {   
            do{ Eq1 = numerosAleatorios.Next( 0, 10 );       Eq2 = numerosAleatorios.Next( 0, 10 ); } while (Eq1 == Eq2);//sumando los marcadores de c/a team
            elemento1.Text = Eq1.ToString();            elemento2.Text = Eq2.ToString();            //reescribiendo los marcadores V/H
            if (Eq1 >Eq2){                V++;                Visit.Text = V.ToString();   }        //sumando las victoria de Visit
            else{                H++;                Home.Text = H.ToString();  }                   //sumando las victoria de Home

            //MOSTRANDO LA VICTORIA DEL EQUIPO
            if (V == GAME || H == GAME){
                if (V == GAME){ Ganador = "VISIT"; Ganador = EquipoVisit;          MessageBox.Show($"Victora de {Ganador} ", "Playoff"); }
                else{   Ganador = "HOME";          Ganador = EquipoHome;           MessageBox.Show($"Victora de {Ganador} ", "Playoff"); }
                Reiniciar();                                                                            //reinicia los marcadores
                this.Close();                                                                           //cierra esta ventana/Form
                if (sum == 15){                    CAMPIONS();              }            
            } //fin del if
            
        };//fin del Click Evento

        this.Controls.Add(juego);
    }//FIN DEL METODO Juego

    public void Reiniciar(){                                                                        //metodo para reiniciar los contadores
        V = 0;        H = 0;        Visit.Text = V.ToString();         Home.Text = H.ToString();
        Eq1 = 0;        Eq2 = 0;        elemento1.Text = Eq1.ToString();        elemento2.Text = Eq2.ToString();
    }//fin del método Reiniciar

    public void CAMPIONS(){                                  //METODO CHAMPIONS PARA AGREGAR AL GANADOR, con imagen texto boton y form
        Form campeon = new Form();                                                                  // FORM CAMPEÓN
        campeon.Text = "CHAMPION";
        campeon.Size = new Size(600, 500);
        campeon.BackColor = Color.LightBlue;
        campeon.MaximizeBox = false;
        campeon.FormBorderStyle = FormBorderStyle.FixedSingle;
        campeon.StartPosition = FormStartPosition.Manual;
        campeon.Location = new Point(700, 228);//428 ya funciono

        Champion = new Elementos(ObtenerRutaImagen(Ganador), 140, 100);                              // IMAGEN DEL EQUIPO
        Champion.Size = new Size(320, 280);

        Label texto = new Label();
        texto.Text = $"IS CHAMPION";
        texto.ForeColor = Color.Purple;
        texto.Font = new Font("Calibri", 16, FontStyle.Bold);
        texto.AutoSize = true;
        texto.Location = new Point(200, 60);
        
        nameComplete(Ganador);                                                                       //METODO COMPLETO

        TextoGanador = new LosTextos(Ganador, 0, 20);                                               // TEXTO CAMPEÓN
        TextoGanador.Text = Ganador;
        TextoGanador.Font = new Font("Calibri", 20, FontStyle.Bold);
        TextoGanador.ForeColor = Color.Navy;//Navy Brown BlueViolet
        TextoGanador.AutoSize = true;
        
        cerrar = new MiBoton("Cerrar");                                                             // BOTÓN CERRAR
        cerrar.Location = new Point(220, 390);
        cerrar.Left = (campeon.ClientSize.Width - cerrar.Width) / 2;

        //AGREGANDO TODOS LOS ELEMENTOS
        campeon.Controls.Add(texto);        texto.Left = (campeon.ClientSize.Width - texto.Width) / 2;
        campeon.Controls.Add(Champion);
        campeon.Controls.Add(TextoGanador);        TextoGanador.Left = (campeon.ClientSize.Width - TextoGanador.Width) / 2;
        campeon.Controls.Add(cerrar);
        campeon.ShowDialog();
    }//FIN DEL METODO CAMPIONS

    public string nameComplete(string equipo){
        if (string.IsNullOrEmpty(equipo))        Ganador =  "Team Default";

        if (equipo == "Anahen") Ganador = "Anahen Autentic";        if (equipo == "Baltimore") Ganador =  "Baltimore Bat";
        if (equipo == "Colorado") Ganador =  "Colorado Cobra";        if (equipo == "Dallas") Ganador =  "Dallas Dinamic Dragonfly";
        if (equipo == "Eugene") Ganador =  "Eugene Extraordinari Eangle";        if (equipo == "Florida") Ganador =  "Florida Fantastic Fish";
        if (equipo == "Georgia") Ganador =  "Georgia Gians";        if (equipo == "Houston") Ganador =  "Houston House";
        if (equipo == "Indiana") Ganador =  "Indiana Iguana";        if (equipo == "Jefferson") Ganador =  "Jefferson Jelly fish";
        if (equipo == "Kansas City") Ganador =  "Kansas City Kill Bull";        if (equipo == "Los Angeles") Ganador =  "Los Angeles Lion";
        if (equipo == "Miami") Ganador =  "Miami Marine";        if (equipo == "New Orleand") Ganador =  "New Orleand Neut";
        if (equipo == "Oaklan") Ganador =  "Oaklan Oriols";        if (equipo == "Pistbull") Ganador =  "Pistbull Pirahna ";
        if (equipo == "Queen") Ganador =  "Queen Quail";
        if (equipo == "Richmond") Ganador =  "Richmond Rabbit";        if (equipo == "Sacramento") Ganador =  "Sacramento Squirrel";
        if (equipo == "Toronto") Ganador =  "Toronto Tutle";        if (equipo == "Utah") Ganador =  "Utah Urraca";
        if (equipo == "Vancouver") Ganador =  "Vancouver Vixen";
        if (equipo == "Washington") Ganador =  "Washington Whale";        if (equipo == "Xian") Ganador =  "Xian Sox";
        if (equipo == "Yankee") Ganador =  "Yankee Yet";        if (equipo == "Zap Canon") Ganador =  "Zap Canon Zebra";
        return "Team Default";
    }//fin del método nameComplete

}//FIN DE LA CLASE JugarForm