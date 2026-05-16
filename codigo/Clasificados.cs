//clase Clasificados
public class Clasificados
{
    public String[] Equipos = new String[20];                                              //variable las name de los team 
    public int[] Victorias = new int[20];                                                  //variable las Winner de los team 
    public int[] Carreras = new int[20];                                                   //variable las Carrer de los team 
    public String[] Lideres = new String[6];                                               //variable las name de los Lideres de c/a Divicion
    public int[] LideresWin = new int[6];                                            //variable las Victorias de los Lideres de c/a Divicion
    public int[] LideresCa = new int[6];                                             //variable las Carreras de los Lideres de c/a Divicion
    public String CHA = " ";
    public int vac = 0;
    public int valA, valB, var1 =2, var2 = 3;
    public String[] NombrePos = new String[20];                                           //variable para los nombres de las posiciones

    public void Ordenar(){                                            //metodos ordenar los equipos de mayor a menor
        // Ordenar los 9 equipos (índices 0-8) de mayor a menor por victorias y carreras
        for (int i = 0; i < 19; i++)
        {
            for (int j = i + 1; j < 19; j++)
            {
                // agregando el if en caso para ordenar los equipos
                if (Victorias[i] < Victorias[j] || (Victorias[i] == Victorias[j] && Carreras[i] < Carreras[j]))
                {
                    // Intercambiar equipos
                    CHA = Equipos[i]; Equipos[i] = Equipos[j]; Equipos[j] = CHA;
                    // Intercambiar victorias
                    vac = Victorias[i]; Victorias[i] = Victorias[j]; Victorias[j] = vac;
                    // Intercambiar carreras
                    vac = Carreras[i]; Carreras[i] = Carreras[j]; Carreras[j] = vac;
                }
            }
        }
    }//fin del metodo Ordenar

    public void AsigNomPosi(){
        NombrePos[0] = " 1ro: "; NombrePos[1] = " 2ro: "; NombrePos[2] = " 3ro: "; NombrePos[3] = " 4to: "; NombrePos[4] = " 5to: ";
        NombrePos[5] = " 6to: "; NombrePos[6] = " 7mo: "; NombrePos[7] = " 8vo: "; NombrePos[8] = " 9no: "; NombrePos[9] = "10mo: ";
        NombrePos[10] = "10mo: "; NombrePos[11] = " 9no: "; NombrePos[12] = " 8vo: "; NombrePos[13] = " 7mo: "; NombrePos[14] = " 6to: ";
        NombrePos[15] = " 5to: "; NombrePos[16] = " 4to: "; NombrePos[17] = " 3ro: "; NombrePos[18] = " 2ro: "; NombrePos[19] = " 1ro: ";
    }

    public void MostrarOrdenados()
    {                                            //metodos mostrar los clasificados y eliminados
        Console.WriteLine("Los Clasificados:\t\tLos Eliminados:");
        Console.WriteLine(NombrePos[0] + Equipos[0] + ": " + Victorias[0] + "W-" + Carreras[0] + "C\t\t" + NombrePos[10] + Equipos[10] + ": " + Victorias[10] + "W-" + Carreras[10] + "C");
        Console.WriteLine(NombrePos[1] + Equipos[1] + ": " + Victorias[1] + "W-" + Carreras[1] + "C\t\t" + NombrePos[11] + Equipos[11] + ": " + Victorias[11] + "W-" + Carreras[11] + "C");
        Console.WriteLine(NombrePos[2] + Equipos[2] + ": " + Victorias[2] + "W-" + Carreras[2] + "C\t\t" + NombrePos[12] + Equipos[12] + ": " + Victorias[12] + "W-" + Carreras[12] + "C");
        Console.WriteLine(NombrePos[3] + Equipos[3] + ": " + Victorias[3] + "W-" + Carreras[3] + "C\t\t" + NombrePos[13] + Equipos[13] + ": " + Victorias[13] + "W-" + Carreras[13] + "C");
        Console.WriteLine(NombrePos[4] + Equipos[4] + ": " + Victorias[4] + "W-" + Carreras[4] + "C\t\t" + NombrePos[14] + Equipos[14] + ": " + Victorias[14] + "W-" + Carreras[14] + "C");
        Console.WriteLine(NombrePos[5] + Equipos[5] + ": " + Victorias[5] + "W-" + Carreras[5] + "C\t\t" + NombrePos[15] + Equipos[15] + ": " + Victorias[15] + "W-" + Carreras[15] + "C");
        Console.WriteLine(NombrePos[6] + Equipos[6] + ": " + Victorias[6] + "W-" + Carreras[6] + "C\t\t" + NombrePos[16] + Equipos[16] + ": " + Victorias[16] + "W-" + Carreras[16] + "C");
        Console.WriteLine(NombrePos[7] + Equipos[7] + ": " + Victorias[7] + "W-" + Carreras[7] + "C\t\t" + NombrePos[17] + Equipos[17] + ": " + Victorias[17] + "W-" + Carreras[17] + "C");
        Console.WriteLine(NombrePos[8] + Equipos[8] + ": " + Victorias[8] + "W-" + Carreras[8] + "C\t\t" + NombrePos[18] + Equipos[18] + ": " + Victorias[18] + "W-" + Carreras[18] + "C");
        Console.WriteLine(NombrePos[9] + Equipos[9] + ": " + Victorias[9] + "W-" + Carreras[9] + "C\t\t" + NombrePos[19] + Equipos[19] + ": " + Victorias[19] + "W-" + Carreras[19] + "C");

    }//fin del metodo Mostrar

    //aclarar los nombres de los equipos
    public void AsignarNombreLideres(){
        for (int cont = 0; cont <= 5; cont++){
            if (Lideres[cont] == "A") { Lideres[cont] = "Anahen"; } if (Lideres[cont] == "B") { Lideres[cont] = "Baltimore"; }
            if (Lideres[cont] == "C") { Lideres[cont] = "Colorado"; } if (Lideres[cont] == "D") { Lideres[cont] = "Dallas"; }

            if (Lideres[cont] == "E") { Lideres[cont] = "Eugene"; } if (Lideres[cont] == "F") { Lideres[cont] = "Florida"; }
            if (Lideres[cont] == "G") { Lideres[cont] = "Georgia"; } if (Lideres[cont] == "H") { Lideres[cont] = "Houston"; }

            if (Lideres[cont] == "I") { Lideres[cont] = "Indiana"; } if (Lideres[cont] == "J") { Lideres[cont] = "Jefferson"; }
            if (Lideres[cont] == "K") { Lideres[cont] = "Kansas City"; } if (Lideres[cont] == "L") { Lideres[cont] = "Los Angeles"; }

            if (Lideres[cont] == "M") { Lideres[cont] = "Miami"; } if (Lideres[cont] == "N") { Lideres[cont] = "New Orleand"; }
            if (Lideres[cont] == "O") { Lideres[cont] = "Oaklan"; } if (Lideres[cont] == "P") { Lideres[cont] = "Pistbull"; }
            if (Lideres[cont] == "Q") { Lideres[cont] = "Queen"; }

            if (Lideres[cont] == "R") { Lideres[cont] = "Richmond"; } if (Lideres[cont] == "S") { Lideres[cont] = "Sacramento"; }
            if (Lideres[cont] == "T") { Lideres[cont] = "Toronto"; } if (Lideres[cont] == "U") { Lideres[cont] = "Utah"; }
            if (Lideres[cont] == "V") { Lideres[cont] = "Vancouver"; }

            if (Lideres[cont] == "W") { Lideres[cont] = "Washington"; } if (Lideres[cont] == "X") { Lideres[cont] = "Xian"; }
            if (Lideres[cont] == "Y") { Lideres[cont] = "Yankee"; } if (Lideres[cont] == "Z") { Lideres[cont] = "Zap Canon"; }
        }
    }//fin del metodo AsignarNombreLideres

    public void AsignarNombre(){
        for (int cont = 0; cont <= 19; cont++){
            if (Equipos[cont] == "A") { Equipos[cont] = "Anahen"; } if (Equipos[cont] == "B") { Equipos[cont] = "Baltimore"; }
            if (Equipos[cont] == "C") { Equipos[cont] = "Colorado"; } if (Equipos[cont] == "D") { Equipos[cont] = "Dallas"; }

            if (Equipos[cont] == "E") { Equipos[cont] = "Eugene"; } if (Equipos[cont] == "F") { Equipos[cont] = "Florida"; }
            if (Equipos[cont] == "G") { Equipos[cont] = "Georgia"; } if (Equipos[cont] == "H") { Equipos[cont] = "Houston"; }

            if (Equipos[cont] == "I") { Equipos[cont] = "Indiana"; } if (Equipos[cont] == "J") { Equipos[cont] = "Jefferson"; }
            if (Equipos[cont] == "K") { Equipos[cont] = "Kansas City"; } if (Equipos[cont] == "L") { Equipos[cont] = "Los Angeles"; }

            if (Equipos[cont] == "M") { Equipos[cont] = "Miami"; } if (Equipos[cont] == "N") { Equipos[cont] = "New Orleand"; }
            if (Equipos[cont] == "O") { Equipos[cont] = "Oaklan"; } if (Equipos[cont] == "P") { Equipos[cont] = "Pistbull"; }
            if (Equipos[cont] == "Q") { Equipos[cont] = "Queen"; }

            if (Equipos[cont] == "R") { Equipos[cont] = "Richmond"; } if (Equipos[cont] == "S") { Equipos[cont] = "Sacramento"; }
            if (Equipos[cont] == "T") { Equipos[cont] = "Toronto"; } if (Equipos[cont] == "U") { Equipos[cont] = "Utah"; }
            if (Equipos[cont] == "V") { Equipos[cont] = "Vancouver"; }

            if (Equipos[cont] == "W") { Equipos[cont] = "Washington"; } if (Equipos[cont] == "X") { Equipos[cont] = "Xian"; }
            if (Equipos[cont] == "Y") { Equipos[cont] = "Yankee"; } if (Equipos[cont] == "Z") { Equipos[cont] = "Zap Canon"; }
        }
    }//fin del metodo AsignarNombre

    public void Mostrar(){                                                      //metodos para mostrar los metodos en orden
        Ordenar();
        //AsigNomPosi();
        //MostrarOrdenados();
    }//fin del metodo Mostrar

}//fin de la clase Clasificados