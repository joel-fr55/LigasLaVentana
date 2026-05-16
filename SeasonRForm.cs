namespace laVentana;
using laVentana.codigo;  //intanciando/utilizando las clases de la carpeta codigo
//TERCERA VENTANA
using System.Windows.Forms;
using System.Drawing;

public partial class SeasonRForm : Form                                          //Form para mostrar los resultados del SEASOM
{
    private Season TheSeason;
    private Dictionary<string, LosTextos> textosDinamicos = new Dictionary<string, LosTextos>();
    
    public SeasonRForm(Season valores)
    {
        this.MaximizeBox = false;   // desactiva maximizar
        this.FormBorderStyle = FormBorderStyle.FixedSingle; // tamaño fijo (no se puede redimensionar)
        // ***************************************************************************************************************************** //
        this.TheSeason = valores;

        this.Text = "Las Ligas";
        this.Size = new Size(650, 450);//700
        this.Size = new Size(450, 450);
        this.StartPosition = FormStartPosition.CenterScreen;
        
        // **************************************************** TÍTULO ***************************************************************** //
        LosTextos titulo = new LosTextos();
        titulo.Text = "RESULTADOS";
        titulo.CentrarHorizontal(this);
        titulo.Location = new Point(112, 0);
        this.Controls.Add(titulo);

        // **************************************************** EQUIPOS ***************************************************************** //
        int posicionesX = 50, posicionesY = 70;

        for (int i = 0; i < 22; i++){                                                       // MOSTRAR DATOS ORDENADOS //
            var lbl = new LosTextos(TheSeason.team[i], i, posicionesX, posicionesY);
            lbl.Text = $"{TheSeason.team[i]}: {TheSeason.VicS[i]}W-{TheSeason.DerS[i]}L {TheSeason.CarS[i]}C";
            this.Controls.Add(lbl);
            textosDinamicos.Add("elem" + i, lbl);

            posicionesY += 25;
            if (i == 10){   posicionesX = 250;  posicionesY = 70;   }            
        }

        // **************************************************** botón ***************************************************************** //
        Button BotonDivisiion = new Button();   
        BotonDivisiion.Text = "División";                                                             //nombre del boton
        BotonDivisiion.Font = new Font("Segoe UI", 13, FontStyle.Bold);                            //tipografia del boton  
        BotonDivisiion.Size = new Size(110, 45);
        BotonDivisiion.Location = new Point(162, 352);
        this.Controls.Add(BotonDivisiion);
        
        BotonDivisiion.Click += (s, e) =>                                                          //agregando evento
        {   
        Division TheDivision = new Division();
        //asignando los valores del season a division
        string[] textos = { "A","B","C","D","E","F","G","H", "I","J","K","L", "M","N","O","P","Q", "R","S","T","U","V","W","X","Y","Z" };

        for (int i = 0; i < 22; i++){ 
            for (int sa = 0; sa < 26; sa++){ 
                if(TheSeason.team[i] == textos[sa]){ TheDivision.WinD[sa] = TheSeason.VicS[i] + OrganizarSea.win[i]; 
                TheDivision.LosD[sa] = TheSeason.DerS[i] + OrganizarSea.los[i]; TheDivision.CarD[sa] = TheSeason.CarS[i] + OrganizarSea.care[i];}
        } }
        //Los 4 equipos eliminados
        for (int i = 22; i < 26; i++){ 
            for (int sa = 0; sa < 26; sa++){ 
                if(OrganizarSea.equipo[i] == textos[sa]){ 
                    TheDivision.WinD[sa] = OrganizarSea.win[i]; 
                TheDivision.LosD[sa] = OrganizarSea.los[i]; 
                TheDivision.CarD[sa] = OrganizarSea.care[i];}
        } }

        DivisionForm form3 = new DivisionForm(TheDivision);
        form3.ShowDialog();

        };//fin del evento

    }
}//fin de la clase SeasonRForm
