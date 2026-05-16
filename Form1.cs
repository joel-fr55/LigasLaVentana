namespace laVentana;
using laVentana.codigo; //intanciando/utilizando las clases de la carpeta codigo
//Form para agregar elementos a la ventana
public partial class Form1 : Form
{
    // Declaramos los textos principales como campos para poder acceder a ellos desde los métodos
    private LosTextos TemaPrincipal,SubTema, SubTema2, SubTema3;

    // Agregando Diccionarios para los textos dinámicos
    private Dictionary<string, LosTextos> textosDinamicos = new Dictionary<string, LosTextos>();
    private Valores valores = new Valores();

    public Form1()
    {
        this.MaximizeBox = false;   // desactiva maximizar
        this.FormBorderStyle = FormBorderStyle.FixedSingle; // tamaño fijo (no se puede redimensionar)
        InitializeComponent();                                                         //corriendo el programa/ventana

        //*************************************************** TEXTO PRINCIPAL **************************************************************
        TemaPrincipal = new LosTextos(); 
        TemaPrincipal.CentrarHorizontal(this); // centra horizontalmente
        this.Controls.Add(TemaPrincipal);   //vizualiando el tema principal 

        this.Resize += (s, e) => { TemaPrincipal.CentrarHorizontal(this); }; // centralizar el tema principal hacia la ventana

        //*************************************************** SUBTEXTOS *******************************************************************
        SubTema = new LosTextos("Liga I","Segoe UI", 12, 50, 50); 
        SubTema2 = new LosTextos("Liga II", "Segoe UI", 12,50, 180); 
        SubTema3 = new LosTextos("Liga III", "Segoe UI", 12, 50, 290); 

        //poniendo/ vizualizando los subtema intanciado                                
        this.Controls.Add(SubTema);
        this.Controls.Add(SubTema2);
        this.Controls.Add(SubTema3);

        //valores.Asignar();
        //*************************************************** LOS TEXTOS ***********************************************************************
        string[] textos = { "A: ", "B: ", "C: ", "D: ", "E: ", "F: ","M: ","P: ", "G: ","H: ","L: ","Y: ","I: ", "J: ", "K: ", "N: ", "O: ", "Q: ", "W: ", "X: ", "Z: ","R: ", "S: ", "T: ", "U: ", "V: "};
        int posicionesX = 50; // posición inicial en X
        int posicionesY = 80; // posición inicial en Y

        for (int i = 0; i < textos.Length; i++)
        {
            var lbl = new LosTextos(textos[i], i, posicionesX, posicionesY);//instanciando los textos dinamico
            posicionesY += 20; // incrementa la posición Y para el siguiente texto
            this.Controls.Add(lbl);
            textosDinamicos.Add("elem" + i, lbl); // agregamos al diccionario
            
            // reiniciando la posicion y, incrementa la posición X
            if (i == 3 || i == 7){ posicionesY = 80; posicionesX += 180; }

            if (i == 11){ posicionesX = 50; posicionesY = 210;} //* liga 2*//
            if (i == 14 || i == 17){ posicionesY = 210; posicionesX += 180; } //* liga 2*//

            if (i == 20){ posicionesX = 50; posicionesY = 320;} //* liga V*//
        }


        //**************************************************** BOTON ****************************************************//
        MiBoton cerrar = new MiBoton("Cerrar");                                         //instanciando el boton cerrar
        MiBoton Play = new MiBoton(this, "Play", 680, 130, textosDinamicos, valores);
        //MiBoton Generar = new MiBoton(this, 680, 350, textosDinamicos, valores);
        
        this.Controls.Add(cerrar);
        this.Controls.Add(Play);
        //this.Controls.Add(Generar);
        
        
        //************************************************ RADIO BUTTONS *************************************************//
        string[] opcionesRadio = { "Claro", "Oscuro", "Cian", "Ventana" };//creando un array con las opciones para el RadioButton

        RadioButtonFondo radios = new RadioButtonFondo(opcionesRadio, 680, 20);              //intanciando y creando el RadioButton
        radios.AgregarA(this);

        // Crear la clase CambiarFondo para manejar el color de fondo y textos
        ColorFondo CambiarFondo = new ColorFondo(this);

        //evento asociado para cada RadioButton
        foreach (var radio in radios.GetRadioButtons())
        {
            radio.CheckedChanged += (s, e) =>
            {
                if (s is RadioButton rb && rb.Checked)
                {
                    CambiarFondo.AplicarTema(
                        rb.Text,
                        cerrar,
                        CambiarColorTextos,
                        CambiarColorTextosDinamicos
                    );
                }
            };
        }
    //
    }//FIN DEL CONSTRUCTOR Form1

    // **************************************************** MÉTODOS ****************************************************
    private void CambiarColorTextos(Color color) // Método para cambiar color del tema principal y subtemas
    {
        TemaPrincipal.ForeColor = color;
        SubTema.ForeColor = color;
        SubTema2.ForeColor = color;
        SubTema3.ForeColor = color;
    }

    private void CambiarColorTextosDinamicos(Color color) //Método para cambiar todos los colores de los textos/restante
    {
        foreach (var lbl in textosDinamicos.Values) lbl.ForeColor = color;
    }
}//FIN DE LA CLASE Form1