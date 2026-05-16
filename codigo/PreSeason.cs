//clase PreSeason
public class PreSeason
{
    public String[] equipo = new String[14];                                                  //nombre de los equipo
    public int[] Eq = new int[14];                                                            //victorias de los carreras
    public int[] win = new int[14];                                                           //victorias de los equipo
    public int[] los = new int[14];                                                           //derrotas de los equipo
    public int[] care = new int[14];                                                          //carreras de los equipos
    public int cont = 7;                                                                     //contador de equipo
    public int a = 0, b = 1;

    public void Asignar(){                                                                  //METODOS PARA ASIGNAR VALORES
        Organizar PreOrg = new Organizar();

        //asignar los equipos a la  clase PreSeason 
        for (int cont = 0; cont <= 13; cont++)
        { equipo[cont] = PreOrg.equipo[cont]; }

        //asignar victorias a la  clase PreSeason
        for (int cont = 0; cont <= 13; cont++)
        { win[cont] = PreOrg.win[cont]; }

        //asignar carreras a la  clase PreSeason
        for (int cont = 0; cont <= 13; cont++)
        { care[cont] = PreOrg.care[cont]; }
    
    
    }//fin del metodo Asignar

    public void Contar(){                                                                   //metodo para contar las carreras
        Random numerosAleatorios = new Random();
        for (int i = 0; i < 14; i+=2)
        {
            do { Eq[i] = numerosAleatorios.Next(0, 10); Eq[i + 1] = numerosAleatorios.Next(0, 10); } while (Eq[i] == Eq[i + 1]);//contar los GAME 1
        }
    }//fin del metodo Contar

    public void Game(){                                                                     //Metodo mostrar las tablas de c/a partido
        Console.WriteLine("PreSeason:");
        Console.Write(equipo[0] + ":" + Eq[0] + " VS " + equipo[13] + ":" + Eq[1] + "\t");
        Console.Write(equipo[1] + ":" + Eq[2] + " VS " + equipo[12] + ":" + Eq[3] + "\t");
        Console.WriteLine(equipo[2] + ":" + Eq[4] + " VS " + equipo[11] + ":" + Eq[5] + "\t");
        Console.Write(equipo[3] + ":" + Eq[6] + " VS " + equipo[10] + ":" + Eq[7] + "\t");
        Console.Write(equipo[4] + ":" + Eq[8] + " VS " + equipo[9] + ":" + Eq[9] + "\t");
        Console.Write(equipo[5] + ":" + Eq[10] + " VS " + equipo[8] + ":" + Eq[11] + "\t");
        Console.WriteLine(equipo[6] + ":" + Eq[12] + " VS " + equipo[7] + ":" + Eq[13] + "\t");
    }//fin del metodo Game

    public void Conteo(){                                                                   //se cuentan las carreras
        //aqui se cuentas las victorias de C/U
        if (Eq[0] >= Eq[1])  {            win[0]++;}        else {            win[13]++; }
        if (Eq[2] >= Eq[3]) {            win[1]++; }        else {            win[12]++; }
        if (Eq[4] >= Eq[5]) {            win[2]++; }        else {            win[11]++; }
        if (Eq[6] >= Eq[7]) {            win[3]++; }        else {            win[10]++; }
        if (Eq[8] >= Eq[9]) {            win[4]++; }        else {            win[9]++; }
        if (Eq[10] >= Eq[11]) {            win[5]++; }        else {            win[8]++; }
        if (Eq[12] >= Eq[13]) {            win[6]++; }        else {            win[7]++; }
        //aqui se cuentas las carreras de C/U
        care[0] = care[0] + Eq[0];        care[13] = care[13] + Eq[1];
        care[1] = care[1] + Eq[2];        care[12] = care[12] + Eq[3];
        care[2] = care[2] + Eq[4];        care[11] = care[11] + Eq[5];
        care[3] = care[3] + Eq[6];        care[10] = care[10] + Eq[7];
        care[4] = care[4] + Eq[8];        care[9] = care[9] + Eq[9];
        care[5] = care[5] + Eq[10];        care[8] = care[8] + Eq[11];
        care[6] = care[6] + Eq[12];        care[7] = care[7] + Eq[13];
        // ------------------------------------------------------------------------------------------------------------------------- //
        for (int i = 0; i <= 13; i++) {            los[i] = 17 - win[i];        }               //aqui se cuentas las derrotas de C/U
    }//fin del metodo Conteo
    
    public void Resultado(){                                                   //metodo para mostar los resultados del Preseason
        Console.WriteLine("\nResultados:");

        for (int sum = 0; sum <= 6; sum++)                     //BUCLE for
        {
            Console.Write(equipo[sum] + ": " + win[sum] + "W" + los[sum] + "L " + care[sum] + "C\t");
            Console.WriteLine(equipo[cont] + ": " + win[cont] + "W" + los[cont] + "L " + care[cont] + "C");
            cont = cont + 1;
        }
    }//fin del metodo Resultado

    public void Mostrar(){                                                  //metodo para mostrar tabla de c/a juego PreSeason
        //Asignar();
        Contar();
        //Game();
        Conteo();
        //Resultado();
    }//fin del metodo Resultado

}//fin de la clase PreSeason
