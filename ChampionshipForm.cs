namespace laVentana;
//SEXTA VENTANA
using System.Windows.Forms;
using System.Drawing;

//Form para ver los cuadros de el campeonatos
public class ChampionshipForm : Form
{
    private TextBox[] textBoxes = new TextBox[15]; // Arreglo de 15 TextBox
    private Playoff losPlayoff;
    private Label[] labels = new Label[16], labels2 = new Label[14];    // Arreglo para nombrar los 30 espacios\equipos dentro de las casillas
    string[] equipos = new String[16], Ganador = new String[15];  
    public int cont = 1;

    public ChampionshipForm(Playoff valores)
    {
        this.MaximizeBox = false;   // desactiva maximizar
        this.FormBorderStyle = FormBorderStyle.FixedSingle; // tamaño fijo (no se puede redimensionar)
        // ***************************************************************************************************************************** //
        this.losPlayoff = valores;

        this.Text = "CHAMPIONSHIP";
        this.Size = new Size(873, 560);
        //localizacion de la ventana
        this.StartPosition = FormStartPosition.Manual;
        this.Location = new Point(930, 428);
        //fondo de la ventana Y letras
        this.BackColor = Color.FromArgb(15, 36, 62);
        this.ForeColor = Color.FromArgb(218, 238, 243);
        // **************************************************** TEXTOS **************************************************************** //
        equipos = new string[] {losPlayoff.Clasificados[15], losPlayoff.Clasificados[12], losPlayoff.Clasificados[14], losPlayoff.Clasificados[13], 
        losPlayoff.Clasificados[6], losPlayoff.Clasificados[7], losPlayoff.Clasificados[8], losPlayoff.Clasificados[2], 
        losPlayoff.Clasificados[9], losPlayoff.Clasificados[3], losPlayoff.Clasificados[10], losPlayoff.Clasificados[4], 
        losPlayoff.Clasificados[11], losPlayoff.Clasificados[5],  losPlayoff.Clasificados[0],  losPlayoff.Clasificados[1]}; 

        int x = 102, y = 39;  //el x debe sumar 100 + 2     y    el y debe sumar 35 + 4

        int indice = 0;
        //PARA WILLCARD     // y 67
        Texto(0, x, y); y +=28;            Texto(1, x, y); y +=57;        Texto(2, x, y); y +=28;           Texto(3, x, y); 

        //DIVICION        
        x = 223; y = 39;
        Ganadores(0, x, y); y +=28;        Texto(4, x, y); y +=57;        Ganadores(1, x, y); y +=28;        Texto(5, x, y); y +=57;
        Texto(6, x, y); y +=28;            Texto(7, x, y); y +=32;        Texto(8, x, y); y +=28;            Texto(9, x, y); y +=57;
        Texto(10, x, y); y +=28;           Texto(11, x, y); y +=32;       Texto(12, x, y); y +=28;           Texto(13, x, y);

        //2 RONDA   
        x = 344; y = 69;
        Ganadores(2, x, y); y +=28;        Texto(14, x, y); y +=57;        Ganadores(3, x, y); y +=28;        Texto(15, x, y);

        y = 269;
        Ganadores(4, x, y); y +=28;        Ganadores(5, x, y); y +=57;     Ganadores(6, x, y); y +=28;        Ganadores(7, x, y);
        
        //SEMIFINAL
        x = 465; y = 154;
        Ganadores(8, x, y); y +=28;        Ganadores(9, x, y); y +=57;     Ganadores(10, x, y); y +=28;       Ganadores(11, x, y);

        //FINALS
        Ganadores(12, 585, 184);           Ganadores(13, 585, 212);  
        //Texto(equipos[28],28, 585, 184); //Texto(equipos[29],29, 585, 212);      
        // **************************************************** CASILLA **************************************************************** //
        x = 100; y = 35;

        //agregar el metodo para crear las cajas de texto
        indice = 0;
        for (int i = 0; i < 15; i++){            
            if (i == 2) { y = 35; x += 121; }
            if (i == 5 || i == 7) { y -= 25; }
            if (i == 8) { y = 65; x += 121; }
            if (i == 10){ y += 30; }
            if (i == 12) { y = 150; x += 121; }
            if (i == 14) { y = 180; x += 121; }

            cajaTexto(indice, x, y);
            indice++;
            y += 85;
        }//fin del for

        //************************************************************** BUTTONS **************************************************************//
        MiBoton cerrar = new MiBoton("Cerrar");   
        cerrar.Location = new Point(20, 450);
        cerrar.BackColor = Color.Purple;
        cerrar.ForeColor = Color.Yellow;
        this.Controls.Add(cerrar);

        BotonJuego("Play", 730, 450);                                                       //Creando boton para jucar c/a partido
        //************************************************ RADIO BUTTONS *************************************************//
        string[] opcionesRadio = { "Oscuro", "Claro", "Figura", "Ventana" };//creando un array con las opciones para el RadioButton
    
        RadioButtonFondo radios = new RadioButtonFondo(opcionesRadio, 750, 20);              //intanciando y creando el RadioButton
        radios.AgregarA(this);
        
        // Aplicar tipografía en negrita después de instanciar
        foreach (var radio in radios.GetRadioButtons()){            radio.Font = new Font("Calibri", 10, FontStyle.Bold);        }

        // Crear la clase CambiarFondo para manejar el color de fondo y textos
        ColorFondoBracket FondoBracket = new ColorFondoBracket(this);

        //evento asociado para cada RadioButton
        foreach (var radio in radios.GetRadioButtons())
        {
            radio.CheckedChanged += (s, e) =>
            {
                if (s is RadioButton rb && rb.Checked){  FondoBracket.AplicarTema(rb.Text, textBoxes, labels, labels2); }
            };
        }//fin dek foreach
    }//fin del constructor ChampionshipForm
    
    public void Texto(int indice, int x, int y){
        labels[indice] = new Label(); 
        labels[indice].AutoSize = true;
        labels[indice].Font = new Font("Calibri", 11, FontStyle.Regular);
        labels[indice].Text = equipos[indice];
        labels[indice].BackColor = Color.FromArgb(218, 238, 243);//FONDO del texto 
        labels[indice].ForeColor = Color.FromArgb(15, 36, 62);//COLOR del texto
        labels[indice].Location = new Point(x, y);
        this.Controls.Add(labels[indice]);
    }//fin del método Texto

    public void Ganadores(int indice, int x, int y){
        labels2[indice] = new Label(); 
        labels2[indice].AutoSize = true;
        labels2[indice].Font = new Font("Calibri", 11, FontStyle.Regular);
        labels2[indice].Text = Ganador[indice];
        labels2[indice].BackColor = Color.FromArgb(218, 238, 243);//FONDO del texto 
        labels2[indice].ForeColor = Color.FromArgb(15, 36, 62);//COLOR del texto
        labels2[indice].Location = new Point(x, y);
        this.Controls.Add(labels2[indice]);
    }//fin del método Ganadores

    public void cajaTexto(int indice, int x, int y){
        textBoxes[indice] = new TextBox(); 
        textBoxes[indice].Multiline = true;
        textBoxes[indice].ReadOnly = true; // Evita que se pueda escribir en el TextBox
        textBoxes[indice].Cursor = Cursors.Default; // Quita el cursor de escritura
        textBoxes[indice].TabStop = false; // Quita el foco con Tab
        textBoxes[indice].Size = new Size(120, 60);
        textBoxes[indice].Location = new Point(x, y);
        textBoxes[indice].BackColor = Color.FromArgb(218, 238, 243);//FONDO caja de texto
        this.Controls.Add(textBoxes[indice]);
    }//fin del método cajaTexto

    public void BotonJuego(String texto, int x, int y){
        Button BotonPlay = new Button();
        BotonPlay.Text = texto;
        BotonPlay.Font = new Font("Segoe UI", 13, FontStyle.Bold);
        BotonPlay.BackColor = Color.Green;
        BotonPlay.ForeColor = Color.White;
        BotonPlay.Size = new Size(110, 50);
        BotonPlay.Location = new Point(x, y);
        BotonPlay.FlatStyle = FlatStyle.Flat;
        BotonPlay.FlatAppearance.BorderSize = 0;

        BotonPlay.Click += (s, e) => {   
            if (cont == 1){                    JugarYGuardar(0,0, equipos[0], equipos[1], cont, 1);               cont++;/*contador para c/a partida*/ }
            if (cont == 2){                    JugarYGuardar(1,0, equipos[2], equipos[3], cont, 1);               cont++; }

            if (cont == 3){                    JugarYGuardar(2,1, Ganador[0], equipos[4], cont, 2);               cont++; }
            if (cont == 4){                    JugarYGuardar(3,1, Ganador[1], equipos[5], cont, 2);               cont++; }
            if (cont == 5){                    JugarYGuardar(4,2, equipos[6], equipos[7], cont, 3);               cont++; }
            if (cont == 6){                    JugarYGuardar(5,2, equipos[8], equipos[9], cont, 3);               cont++; }
            if (cont == 7){                    JugarYGuardar(6,2, equipos[10], equipos[11], cont, 3);               cont++; }
            if (cont == 8){                    JugarYGuardar(7,2, equipos[12], equipos[13], cont, 3);               cont++; }

            if (cont == 9){                    JugarYGuardar(8,3, Ganador[2], equipos[14], cont, 3);               cont++; }
            if (cont == 10){                   JugarYGuardar(9,3, Ganador[3], equipos[15], cont, 3);               cont++; }
            if (cont == 11){                   JugarYGuardar(10,4, Ganador[4], Ganador[5], cont, 4);               cont++; }
            if (cont == 12){                   JugarYGuardar(11,4, Ganador[6], Ganador[7], cont, 4);               cont++; }

            if (cont == 13){                   JugarYGuardar(12,5, Ganador[8], Ganador[9], cont, 4);               cont++; }
            if (cont == 14){                   JugarYGuardar(13,5, Ganador[10], Ganador[11], cont, 4);               cont++; }
            if (cont == 15){                   JugarYGuardar(14,6, Ganador[12], Ganador[13], cont, 5);               cont++; }
        }; 
        this.Controls.Add(BotonPlay);
    }//fin del método BotonJuego

    public void JugarYGuardar(int indice, int titulo, string eq1, string eq2, int cont, int juego){
        JugarForm form = new JugarForm(titulo, eq1, eq2, cont, juego);
        form.ShowDialog();

        Ganador[indice] = form.Ganador;
        labels2[indice].Text = form.Ganador;
    }//fin del método JugarYGuardar


}//Fin de la clase LosClasficadosForm