//clase Season
public class Season
{
    ///******************************************************DENTRO DEL SEASON **********************************************************///
    public String[] team = new String[22];                                              //variable para los nombre de los team
    public String[] Visit = new string[11];                                              //variable para nombrar los equipo de c/a juego V
    public String[] Home = new string[11];                                              //variable para nombrar los equipo de c/a juego H
    int[] Eq1 = new int[11];                                                             //variable para contar las carreras
    int[] Eq2 = new int[11];                                                             //variable para contar las carreras

    public int juego = 0;                                                             //variable para contar las partidas de c/a team

    int[] WinA = new int[11];                                                         //variables de las victorias de cada juego   
    int[] WinB = new int[11];                                                         //variables de las victorias de cada juego      

    public int[] VicS = new int[22];                                                         //variables para las victorias de c/a team
    public int[] DerS = new int[22];                                                         //variables para las derrotas de c/a team    
    public int[] CarS = new int[22];                                                         //variables para las carreras de c/a team  

    public int sum,dar;                                                             //variables contador

    public void Asignacion(){                                    //metodos para mostrar los equipos asignados en esta SEASON
        Console.WriteLine("Asignacion de los equipos:");
        Console.Write(team[0] + " " + team[1] + " " + team[2] + " " + team[3] + " " + team[4] + " " + team[5] + " " + team[6] + " " + team[7] + " ");
        Console.Write(team[8] + " " + team[9] + " " + team[10]);
        Console.Write("\t\t" + team[11] + " " + team[12] + " " + team[13] + " " + team[14] + " " + team[15] + " " + team[16] + " " + team[17] + " ");
        Console.WriteLine(team[18] + " " + team[19] + " " + team[20] + " " + team[21]);
    }
    
    public void Organizar(){                                    //metodos para organizar los equipos para c/a juego
        Visit[0] = team[0]; Home[0] = team[9]; Visit[1] = team[1]; Home[1] = team[8]; Visit[2] = team[2]; Home[2] = team[7];
        Visit[3] = team[3]; Home[3] = team[6]; Visit[4] = team[4]; Home[4] = team[5]; Visit[5] = team[10]; Home[5] = team[21];
        Visit[6] = team[11]; Home[6] = team[20]; Visit[7] = team[12]; Home[7] = team[19]; Visit[8] = team[13]; Home[8] = team[18];
        Visit[9] = team[14]; Home[9] = team[17]; Visit[10] = team[15]; Home[10] = team[16];

        if (juego == 1)
        {
            Visit[0] = team[0]; Home[0] = team[2]; Visit[1] = team[1]; Home[1] = team[3]; Visit[2] = team[4]; Home[2] = team[6];
            Visit[3] = team[5]; Home[3] = team[7]; Visit[4] = team[8]; Home[4] = team[10]; Visit[5] = team[9]; Home[5] = team[11];
            Visit[6] = team[12]; Home[6] = team[14]; Visit[7] = team[13]; Home[7] = team[15]; Visit[8] = team[16]; Home[8] = team[18];
            Visit[9] = team[17]; Home[9] = team[19]; Visit[10] = team[20]; Home[10] = team[21];
        }

        if (juego == 2)
        {
            Visit[0] = team[0]; Home[0] = team[21]; Visit[1] = team[1]; Home[1] = team[20]; Visit[2] = team[2]; Home[2] = team[19];
            Visit[3] = team[3]; Home[3] = team[18]; Visit[4] = team[4]; Home[4] = team[17]; Visit[5] = team[5]; Home[5] = team[16];
            Visit[6] = team[6]; Home[6] = team[15]; Visit[7] = team[7]; Home[7] = team[14]; Visit[8] = team[8]; Home[8] = team[13];
            Visit[9] = team[9]; Home[9] = team[12]; Visit[10] = team[10]; Home[10] = team[11];
        }

        if (juego == 3)
        {
            Visit[0] = team[0]; Home[0] = team[11]; Visit[1] = team[1]; Home[1] = team[12]; Visit[2] = team[2]; Home[2] = team[13];
            Visit[3] = team[3]; Home[3] = team[14]; Visit[4] = team[4]; Home[4] = team[15]; Visit[5] = team[5]; Home[5] = team[16];
            Visit[6] = team[6]; Home[6] = team[17]; Visit[7] = team[7]; Home[7] = team[18]; Visit[8] = team[8]; Home[8] = team[19];
            Visit[9] = team[9]; Home[9] = team[20]; Visit[10] = team[10]; Home[10] = team[21];
        }

        if (juego == 4)
        {
            Visit[0] = team[0]; Home[0] = team[1]; Visit[1] = team[2]; Home[1] = team[3]; Visit[2] = team[4]; Home[2] = team[5];
            Visit[3] = team[6]; Home[3] = team[7]; Visit[4] = team[8]; Home[4] = team[9]; Visit[5] = team[10]; Home[5] = team[11];
            Visit[6] = team[12]; Home[6] = team[13]; Visit[7] = team[14]; Home[7] = team[15]; Visit[8] = team[16]; Home[8] = team[17];
            Visit[9] = team[18]; Home[9] = team[19]; Visit[10] = team[20]; Home[10] = team[21];
        }
        
    }//fin del metodo Organizar

    public void Contar(){                                       //metodos para contar las carreras
        Random numerosAleatorios = new Random();

        for (int cont = 0; cont <= 10; cont++)        {
            do { Eq1[cont] = numerosAleatorios.Next(0, 10); Eq2[cont] = numerosAleatorios.Next(0, 10); } while (Eq1[cont] == Eq2[cont]);//contar los juegos
        }

        juego++;
    }//FIN del metodo Contar

    public void Conteo()    {                                        //metodos para contar las victoras de c/a Juego
        sum = 1;
        for (int cont = 0; cont <= 10; cont++){   if (Eq1[cont] >= Eq2[cont]) { WinA[cont] = 1; } else { WinB[cont] = 1; }        }
        
    }//Fin del metodo Conteo

    public void Victorias(){                                        //metodo para contar las victorias de C/A Team
        if (WinA[0] == 1){ VicS[0]++; }
        if (WinB[0] == 1){ for (int cont = 0; cont <= 21; cont++){ if (Home[0] == team[cont]) { VicS[cont]++; }}}

        for (int sum = 1; sum <= 10; sum++)
        {
            if (WinA[sum] == 1){ for (int cont = 1; cont <= 21; cont++){ if (Visit[sum] == team[cont]) { VicS[cont]++; }}}
            if (WinB[sum] == 1){ for (int cont = 1; cont <= 21; cont++){ if (Home[sum] == team[cont]) { VicS[cont]++; }}}
        }

    }//fin del metodo Victorias

    public void Carreras()    {                                         //metodos para contar las carreras de c/a equipos
        for (int sum = 0; sum <= 10; sum++){
            for (int cont = 0; cont <= 21; cont++) {  if (Visit[sum] == team[cont]) { CarS[cont] = CarS[cont] + Eq1[sum]; }  }  }
        
        for (int sum = 0; sum <= 10; sum++){
            for (int cont = 0; cont <= 21; cont++) {  if (Home[sum] == team[cont]) { CarS[cont] = CarS[cont] + Eq2[sum]; }   }  }

    }//fin del metodo Carreras

    public void Derrotas()    {                                         //metodos para contar las derrotas de c/a equipos
        for (int sum = 0; sum <= 21; sum++){            DerS[sum] = 5 - VicS[sum];        }
    }//fin del metodo Derrotas
    

    public void Dias()    {                                           //metodos para mostar cada metodos creado
        Contar();
        Conteo();
        Victorias();
        Derrotas();
        Carreras();
    }//FIN del metodo Dias
    
//metodos para Reiniciar contadores de cada team
    public void Reiniciar() { for (int cont = 0; cont <= 10; cont++) { WinA[cont] = 0; WinB[cont] = 0; } }//fin del metodo Reiniciar

    public void Juego(){                                            //metodo para mostrar/en cada juegos de cada equipo
        Console.WriteLine("\t  JUEGO " + juego);
        sum = 6;
        for (int cont = 0; cont <= 4; cont++)
        {
            Console.WriteLine(Visit[cont] + ":" + Eq1[cont] + " VS " + Home[cont] + ":" + Eq2[cont] + "\t" + Visit[sum] + ":" + Eq1[sum] + " VS " + Home[sum] + ":" + Eq2[sum]);
            sum++;
        }
        Console.WriteLine(Visit[5] + ":" + Eq1[5] + " VS " + Home[5] + ":" + Eq2[5]);
        
        //Reiniciar();
    }//fin del metodo Juego

    public void Resultado(){                                        //metodo para mostrar los resultados
        Console.WriteLine("Resultados:");

        sum = 8; dar = 16;
        for (int cont = 0; cont <= 5; cont++)
        {
            Console.WriteLine(team[cont] + ": " + VicS[cont] + "W-" + DerS[cont] + "L " + CarS[cont] + "C\t" + team[sum] + ": " + VicS[sum] + "W-" + DerS[sum] + "L " + CarS[sum] + "C\t" + team[dar] + ": " + VicS[dar] + "W-" + DerS[dar] + "L "+ CarS[dar] + "C");
            sum++; dar++;
        }
        Console.WriteLine(team[6] + ": " + VicS[6] + "W-" + DerS[6] + "L " + CarS[6] + "C\t" + team[14] + ": " + VicS[14] + "W-" + DerS[14] + "L "+ CarS[14] + "C");
        Console.WriteLine(team[7] + ": " + VicS[7] + "W-" + DerS[7] + "L " + CarS[7] + "C\t" + team[15] + ": " + VicS[15] + "W-" + DerS[15] + "L "+ CarS[15] + "C");

    }//fin del metodo Resultado

    public void Mostrar(){                                          //Metodo para mostrar los metodos en Orden
        //Console.WriteLine("\nBienvenido a la Season!");
        //Asignacion();
        //Console.ReadKey();//

        for (int cont = 1; cont <= 5; cont++)
        {
            Organizar(); Dias(); Juego(); Reiniciar();
            Console.WriteLine("");
            //Console.ReadKey();s
        }

        Resultado();//

    }//fin del metodo Mostrar

}//fin de la clase Season