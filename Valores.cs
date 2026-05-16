namespace laVentana;
using laVentana.codigo; //intanciando/utilizando las clases de la carpeta codigo
public class Valores//CLASE PARA GUARDAR LOS VALORES DE VICTORIAS, DERROTAS Y CARRERAS
{
    //public String [] equipo = new String[26];
    public string[] equipo = { "A","B","C","D","E","F","M","P","G","H","L","Y", 
    "I","J","K","N","O","Q","W","X","Z",   "R","S","T","U","V"}; 
    public int[] win = new int[26];
    public int[] los = new int[26];
    public int[] care = new int[26];

    public void Asignar(){                                                          //METODO PARA ASIGNAR LOS VALORES DE LA LIGA 1 2 Y 3
        Liga1 laLiga1 = new Liga1();
        laLiga1.MostrarResultados();  

        Liga2 laLiga2 = new Liga2();
        laLiga2.MostrarResultado();

        Liga3 laLiga3 = new Liga3();
        laLiga3.MostrarResultado();

        win[0] = laLiga1.A; win[1] = laLiga1.B; win[2] = laLiga1.C; win[3] = laLiga1.D;
        win[4] = laLiga1.E; win[5] = laLiga1.F; win[6] = laLiga1.M; win[7] = laLiga1.P; 
        win[8] = laLiga1.G; win[9] = laLiga1.H; win[10] = laLiga1.L; win[11] = laLiga1.Y;
        /**/
        los[0] = laLiga1.LoA; los[1] = laLiga1.LoB; los[2] = laLiga1.LoC; los[3] = laLiga1.LoD;
        los[4] = laLiga1.LoE; los[5] = laLiga1.LoF; los[6] = laLiga1.LoM; los[7] = laLiga1.LoP; 
        los[8] = laLiga1.LoG; los[9] = laLiga1.LoH; los[10] = laLiga1.LoL; los[11] = laLiga1.LoY;
        /**/
        care[0] = laLiga1.CA; care[1] = laLiga1.CB; care[2] = laLiga1.CC; care[3] = laLiga1.CD;
        care[4] = laLiga1.CE; care[5] = laLiga1.CF; care[6] = laLiga1.CM; care[7] = laLiga1.CP; 
        care[8] = laLiga1.CG; care[9] = laLiga1.CH; care[10] = laLiga1.CL; care[11] = laLiga1.CY;


        //Organizar los Equipos
        Organizar PreOrg = new Organizar();

        PreOrg.win[0] = laLiga2.I; PreOrg.care[0] = laLiga2.CaI; 
        PreOrg.win[1] = laLiga2.J; PreOrg.care[1] = laLiga2.CaJ; 
        PreOrg.win[2] = laLiga2.K; PreOrg.care[2] = laLiga2.CaK; 
        PreOrg.win[3] = laLiga2.N; PreOrg.care[3] = laLiga2.CaN; 
        PreOrg.win[4] = laLiga2.O; PreOrg.care[4] = laLiga2.CaO; 
        PreOrg.win[5] = laLiga2.Q; PreOrg.care[5] = laLiga2.CaQ; 
        PreOrg.win[6] = laLiga2.W; PreOrg.care[6] = laLiga2.CaW; 
        PreOrg.win[7] = laLiga2.X; PreOrg.care[7] = laLiga2.CaX; 
        PreOrg.win[8] = laLiga2.Z; PreOrg.care[8] = laLiga2.CaZ; 
        PreOrg.win[9] = laLiga3.R; PreOrg.care[9] = laLiga3.CaR; 
        PreOrg.win[10] = laLiga3.S; PreOrg.care[10] = laLiga3.CaS; 
        PreOrg.win[11] = laLiga3.T; PreOrg.care[11] = laLiga3.CaT; 
        PreOrg.win[12] = laLiga3.U; PreOrg.care[12] = laLiga3.CaU; 
        PreOrg.win[13] = laLiga3.V; PreOrg.care[13] = laLiga3.CaV;

        PreOrg.Mostrar();

        //ASIGNANDO VALORES PARA PRESEASON
        PreSeason Pre = new PreSeason();

        //asignar los equipos a la  clase PreSeason 
        for (int cont = 0; cont <= 13; cont++)
        { Pre.equipo[cont] = PreOrg.equipo[cont]; }

        //asignar victorias a la  clase PreSeason
        for (int cont = 0; cont <= 13; cont++)
        { Pre.win[cont] = PreOrg.win[cont]; }

        //asignar carreras a la  clase PreSeason
        for (int cont = 0; cont <= 13; cont++)
        { Pre.care[cont] = PreOrg.care[cont]; }

        Pre.Mostrar();
        
        for (int i = 0; i <= 13; i++)
        {
            if (Pre.equipo[i] == "I"){   win[12] = Pre.win[i];  los[12] = Pre.los[i];                care[12] = Pre.care[i];  }
            if (Pre.equipo[i] == "J"){   win[13] = Pre.win[i];  los[13] = Pre.los[i];                care[13] = Pre.care[i]; }
            if (Pre.equipo[i] == "K"){   win[14] = Pre.win[i];  los[14] = Pre.los[i];                care[14] = Pre.care[i]; }

            if (Pre.equipo[i] == "N"){   win[15] = Pre.win[i];  los[15] = Pre.los[i];                care[15] = Pre.care[i]; }
            if (Pre.equipo[i] == "O"){   win[16] = Pre.win[i];  los[16] = Pre.los[i];                care[16] = Pre.care[i]; }
            if (Pre.equipo[i] == "Q"){   win[17] = Pre.win[i];  los[17] = Pre.los[i];                care[17] = Pre.care[i]; }

            if (Pre.equipo[i] == "W"){   win[18] = Pre.win[i];  los[18] = Pre.los[i];                care[18] = Pre.care[i]; }
            if (Pre.equipo[i] == "X"){   win[19] = Pre.win[i];  los[19] = Pre.los[i];                care[19] = Pre.care[i]; }
            if (Pre.equipo[i] == "Z"){   win[20] = Pre.win[i];  los[20] = Pre.los[i];                care[20] = Pre.care[i]; }
        
            if (Pre.equipo[i] == "R"){   win[21] = Pre.win[i];  los[21] = Pre.los[i];                care[21] = Pre.care[i]; }
            if (Pre.equipo[i] == "S"){   win[22] = Pre.win[i];  los[22] = Pre.los[i];                care[22] = Pre.care[i];  }
            if (Pre.equipo[i] == "T"){   win[23] = Pre.win[i];  los[23] = Pre.los[i];                care[23] = Pre.care[i];  }
            if (Pre.equipo[i] == "U"){   win[24] = Pre.win[i];  los[24] = Pre.los[i];                care[24] = Pre.care[i];  }
            if (Pre.equipo[i] == "V"){   win[25] = Pre.win[i];  los[25] = Pre.los[i];                care[25] = Pre.care[i];  }
        }//fin de bucle for

        //Asignando otros valores (usando variables estáticas de OrganizarSea)
        for (int i = 0; i < Pre.equipo.Length; i++)
        {
            OrganizarSea.equipo[i] = equipo[i];
            OrganizarSea.win[i] = win[i];
            OrganizarSea.los[i] = los[i];
            OrganizarSea.care[i] = care[i];
        }

    }//fin del metodo Asignar

}//FIN DE LA CLASE Valores