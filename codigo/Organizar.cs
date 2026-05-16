//clase Organizar
public class Organizar
{
    //public String[] equipo = new String[14];                                                  //nombre de los equipo
    public string[] equipo = { "I","J","K","N","O","Q","W","X","Z",   "R","S","T","U","V"};
    public int[] win = new int[14];                                                           //victorias de los equipo
    public int[] care = new int[14];                                                          //carreras de los equipos
    //public int num = 0;                                                                       //contador de equipo

    public void Asignar(){                                          //METODOS PARA ASIGNAR VALORES
        Liga2 laLiga2 = new Liga2();
        Liga3 laLiga3 = new Liga3();
        //ASIGNANDO VALORES
        win[0] = laLiga2.I; care[0] = laLiga2.CaI; 
        win[1] = laLiga2.J; care[1] = laLiga2.CaJ; 
        win[2] = laLiga2.K; care[2] = laLiga2.CaK; 
        win[3] = laLiga2.N; care[3] = laLiga2.CaN; 
        win[4] = laLiga2.O; care[4] = laLiga2.CaO; 
        win[5] = laLiga2.Q; care[5] = laLiga2.CaQ; 
        win[6] = laLiga2.W; care[6] = laLiga2.CaW; 
        win[7] = laLiga2.X; care[7] = laLiga2.CaX; 
        win[8] = laLiga2.Z; care[8] = laLiga2.CaZ; 
        win[9] = laLiga3.R; care[9] = laLiga3.CaR; 
        win[10] = laLiga3.S; care[10] = laLiga3.CaS; 
        win[11] = laLiga3.T; care[11] = laLiga3.CaT; 
        win[12] = laLiga3.U; care[12] = laLiga3.CaU; 
        win[13] = laLiga3.V; care[13] = laLiga3.CaV;
    }//fin del metodo Asignar

    //CREAR METODO PARA ORGANIZAR LOS TEAM
    public void Ordenar()
    {
        for (int i = 0; i < win.Length - 1; i++)
        {
            for (int j = i + 1; j < win.Length; j++)
            {

                if (win[j] > win[i] || (win[j] == win[i] && care[j] > care[i]))
                {
                    // intercambiando victorias
                    int tempWin = win[i]; win[i] = win[j]; win[j] = tempWin;

                    // intercambiando carreras
                    int tempCare = care[i]; care[i] = care[j]; care[j] = tempCare;

                    // intercambiando equipos
                    string tempEquipo = equipo[i]; equipo[i] = equipo[j]; equipo[j] = tempEquipo;
                }
            }
        }
    }//fin del metodo Ordenar

    public void Posiciones(){                                      //Metodo para mostrar las variables en Orden
    Console.WriteLine("\nPOSICIONES:");
        for (int sum = 0; sum <= 13; sum++)                     //BUCLE for
        {
            Console.WriteLine(equipo[sum] + ": " + win[sum] + "W " + care[sum] + "C");
        }
    }//fin del metodo Mostrar

    public void Versus(){                                      //Metodo para colocar los versus de la liga 2 y 3
        Console.WriteLine("\nVersus:");
        Console.WriteLine("" + equipo[0] + " VS " + equipo[13]);
        Console.WriteLine(equipo[1] + " VS " + equipo[12]);
        Console.WriteLine(equipo[2] + " VS " + equipo[11]);
        Console.WriteLine(equipo[3] + " VS " + equipo[10]);
        Console.WriteLine(equipo[4] + " VS " + equipo[9]);
        Console.WriteLine(equipo[5] + " VS " + equipo[8]);
        Console.WriteLine(equipo[6] + " VS " + equipo[7] + "\n");
    }//fin de la clase Versus

    public void Mostrar()                                       //AQUI SE ORGANIZA LOS METODOS CREADO
    {
        //Asignar();
        Ordenar();
        //Posiciones();
        //Versus();
    }///fin del metodo Mostrar

}//fin de la clase Organizar