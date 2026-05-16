//clase OrganizarSea
public class OrganizarSea
{
    public static String[] equipo = new String[26];                                     //nombre de los equipo
    public static int[] win = new int[26];                                              //variables para las victorias
    public static int[] los = new int[26];                                              //variables para las victorias
    public static int[] care = new int[26];                                             //variables carreras

    public void Ordenar(){                                                               //Metodo paa oganiza los TEAM
        for (int i = 0; i < win.Length - 1; i++){
            for (int j = i + 1; j < win.Length; j++){
                if (win[j] > win[i] || (win[j] == win[i] && care[j] > care[i]))
                {
                    int tempWin = win[i]; win[i] = win[j]; win[j] = tempWin;                                  // intercambiando victorias
                    int templos = los[i]; los[i] = los[j]; los[j] = templos;                                  // intercambiando derrotas
                    int tempCare = care[i]; care[i] = care[j]; care[j] = tempCare;                            // intercambiando carreras
                    string tempEquipo = equipo[i]; equipo[i] = equipo[j]; equipo[j] = tempEquipo;             // intercambiando equipos
                }
            }
        }
    }//fin del metodo Ordenar
    
    public void Mostrar(){                                                               //metodo para mostrar tabla de c/a team
        Console.WriteLine("Posiciones:");/*21*/
        for (int cont = 0; cont < equipo.Length; cont++){
            Console.WriteLine("{0} {1}{2}\t{3} Care", equipo[cont], win[cont], los[cont], care[cont]);
            if (cont == 10){                Console.WriteLine(" ");        }
            if (cont == 21){                Console.WriteLine(" ");        }
        }

        Console.WriteLine("\nEliminaciones: {0} {1} {2} {3}", equipo[22],equipo[23],equipo[24],equipo[25]);
    }//fin del metodo Mostrar

}//FIN DE LA CLASE OrganizarSea
