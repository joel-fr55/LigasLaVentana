//Clase liga 3
class Liga3
{
    public int R,S,T,U,V;                                                   //variable de cada equipo; se cuentas las victorias de cada uno    
    public int CaR,CaS,CaT,CaU,CaV;                                         //variable de cada equipo; se cuentas las victorias de cada uno    
    public int LoR,LoS,LoT,LoU,LoV;                                         //variable de las derrotas de c/a equipo         
    public int DifR,DifS,DifT,DifU,DifV;                                    //variable de las DIF de c/a equipo                         
    const int GAME = 16;                                                    //Variable contanste de juego.  
    public int Dia = 0;                                                    //Variables para contar los dias
    public int Eq1,Eq2,Eq3,Eq4;                                             //variables para las carreras
    public int Win1,Win2,Win3,Win4,Win5;                                    //contar las victorias de cada equipo
    public int Ca1,Ca2,Ca3,Ca4,Ca5;                                         //variable contar las carreras c/u
    public int Semana = 1;                                                 //contar las semanas, hasta 4

    public String Team1= "",Team2= "",Team3= "",Team4= "",Team5= "";                           //nombre de los equipos(estan vacio)

    public void Organizar(String team1,String team2,String team3,String team4,String team5){                    //metodo para Organizar
        Team1 = team1; Team2 = team2; Team3 = team3; Team4 = team4; Team5 = team5;    
        if (Semana == 2){            Team1 = "S";         Team2 = "T";        Team3 = "U";         Team4 = "V";         Team5 = "R";        }
        if (Semana == 3){            Team1 = "T";         Team2 = "U";        Team3 = "V";         Team4 = "R";         Team5 = "S";         }
        if (Semana == 4){            Team1 = "U";         Team2 = "V";        Team3 = "R";         Team4 = "S";         Team5 = "T";         }
    }//fin del metodo Organizar

    public void Contar(){                                                   //metodo para contar las carreras
        Random numerosAleatorios = new Random(); 
        do{ Eq1 = numerosAleatorios.Next( 0, 10 );      Eq2 = numerosAleatorios.Next( 0, 10 ); } while (Eq1 == Eq2);//contar seccion A
        do{ Eq3 = numerosAleatorios.Next( 0, 10 );      Eq4 = numerosAleatorios.Next( 0, 10 ); } while (Eq3 == Eq4);//contar seccion B
        Dia = Dia + 1;
    }//fin del metodo Contar

///******************************************************Metodos los Juegos**********************************************************///
    public void Juego1(){                                //metodo para mostrar/en cada juegos de cada equipo
        Console.Write(Team1 + ":" + Eq1 + " vs " + Team2 + ":" + Eq2 + "\t");
        Console.WriteLine(Team3 + ":" + Eq3 + " vs " + Team4 + ":" + Eq4 + "\t");  
    }
    public void Juego2(){                                //metodo para mostrar/en cada juegos de cada equipo
        Console.Write(Team5 + ":" + Eq1 + " vs " + Team1 + ":" + Eq2 + "\t");
        Console.WriteLine(Team2 + ":" + Eq3 + " vs " + Team3 + ":" + Eq4 + "\t");  
    }
    public void Juego3(){                                //metodo para mostrar/en cada juegos de cada equipo
        Console.Write(Team4 + ":" + Eq1 + " vs " + Team1 + ":" + Eq2 + "\t");
        Console.WriteLine(Team5 + ":" + Eq3 + " vs " + Team2 + ":" + Eq4 + "\t");  
    }
    public void Juego4(){                                //metodo para mostrar/en cada juegos de cada equipo
        Console.Write(Team1 + ":" + Eq1 + " vs " + Team3 + ":" + Eq2 + "\t");
        Console.WriteLine(Team4 + ":" + Eq3 + " vs " + Team5 + ":" + Eq4 + "\t");  
    }
    public void Juego5(){                                //metodo para mostrar/en cada juegos de cada equipo
        Console.Write(Team2 + ":" + Eq1 + " vs " + Team4 + ":" + Eq2 + "\t");
        Console.WriteLine(Team3 + ":" + Eq3 + " vs " + Team5 + ":" + Eq4 + "\t");  
    }
///**************************************************Fin de los Metodos Juegos**********************************************************///
///******************************************************Metodos los Conteos**********************************************************///
    public void Conteo1(){                              //metodo para contar las victorias y las carreras    
        Ca1 = Ca1 + Eq1;        Ca2 = Ca2 + Eq2;        Ca3 = Ca3 + Eq3;        Ca4 = Ca4 + Eq4;        
        if (Eq1 >= Eq2)        {            Win1 = Win1 + 1;        }else {            Win2 = Win2 + 1;        }
        if (Eq3 >= Eq4)        {            Win3 = Win3 + 1;        }else {            Win4 = Win4 + 1;        }
    }
    public void Conteo2(){                              //metodo para contar las victorias y las carreras                                      
        Ca5 = Ca5 + Eq1;        Ca1 = Ca1 + Eq2;        Ca2 = Ca2 + Eq3;        Ca3 = Ca3 + Eq4;       
        if (Eq1 >= Eq2)        {            Win5 = Win5 + 1;        }else {            Win1 = Win1 + 1;        }
        if (Eq3 >= Eq4)        {            Win2 = Win2 + 1;        }else {            Win3 = Win3 + 1;        }
    }
    public void Conteo3(){                              //metodo para contar las victorias y las carreras                                      
        Ca4 = Ca4 + Eq1;        Ca1 = Ca1 + Eq2;        Ca5 = Ca5 + Eq3;        Ca2 = Ca2 + Eq4;        
        if (Eq1 >= Eq2)        {            Win4 = Win4 + 1;        }else {            Win1 = Win1 + 1;        }
        if (Eq3 >= Eq4)        {            Win5 = Win5 + 1;        }else {            Win2 = Win2 + 1;        }
    }
    public void Conteo4(){                              //metodo para contar las victorias y las carreras                                  
        Ca1 = Ca1 + Eq1;        Ca3 = Ca3 + Eq2;        Ca4 = Ca4 + Eq3;        Ca5 = Ca5 + Eq4;        
        if (Eq1 >= Eq2)        {            Win1 = Win1 + 1;        }else {            Win3 = Win3 + 1;        }
        if (Eq3 >= Eq4)        {            Win4 = Win4 + 1;        }else {            Win5 = Win5 + 1;        }
    }
    public void Conteo5(){                              //metodo para contar las victorias y las carreras                                   
        Ca2 = Ca2 + Eq1;        Ca4 = Ca4 + Eq2;        Ca3 = Ca3 + Eq3;        Ca5 = Ca5 + Eq4;       
        if (Eq1 >= Eq2)        {            Win2 = Win2 + 1;        }else {            Win4 = Win4 + 1;        }
        if (Eq3 >= Eq4)        {            Win3 = Win3 + 1;        }else {            Win5 = Win5 + 1;        }
    }
///**************************************************Fin de los Metodos Conteos**********************************************************///
    public void Victorias(){                                //metodo para colocar las victoria derrotas carreras de c/a equipo
        if (Team1 == "R"){            R = Win1 + R;    CaR = Ca1 + CaR;    }                else if (Team2 == "R"){            R = Win2 + R;    CaR = Ca2 + CaR;    }                else if (Team3 == "R"){            R = Win3 + R;    CaR = Ca3 + CaR;    }                else if (Team4 == "R"){            R = Win4 + R;    CaR = Ca4 + CaR;    }              else if (Team5 == "R"){            R = Win5 + R;    CaR = Ca5 + CaR;    }
        if (Team1 == "S"){            S = Win1 + S;    CaS = Ca1 + CaS;    }                else if (Team2 == "S"){            S = Win2 + S;    CaS = Ca2 + CaS;    }                else if (Team3 == "S"){            S = Win3 + S;    CaS = Ca3 + CaS;    }               else if (Team4 == "S"){            S = Win4 + S;    CaS = Ca4 + CaS;    }              else if (Team5 == "S"){            S = Win5 + S;    CaS = Ca5 + CaS;    }
        if (Team1 == "T"){            T = Win1 + T;    CaT = Ca1 + CaT;    }                else if (Team2 == "T"){            T = Win2 + T;    CaT = Ca2 + CaT;    }                else if (Team3 == "T"){            T = Win3 + T;    CaT = Ca3 + CaT;    }               else if (Team4 == "T"){            T = Win4 + T;    CaT = Ca4 + CaT;    }              else if (Team5 == "T"){            T = Win5 + T;    CaT = Ca5 + CaT;    }
        if (Team1 == "U"){            U = Win1 + U;    CaU = Ca1 + CaU;    }                else if (Team2 == "U"){            U = Win2 + U;    CaU = Ca2 + CaU;    }                else if (Team3 == "U"){            U = Win3 + U;    CaU = Ca3 + CaU;    }               else if (Team4 == "U"){            U = Win4 + U;    CaU = Ca4 + CaU;    }               else if (Team5 == "U"){            U = Win5 + U;    CaU = Ca5 + CaU;    }
        if (Team1 == "V"){            V = Win1 + V;    CaV = Ca1 + CaV;    }                else if (Team2 == "V"){            V = Win2 + V;    CaV = Ca2 + CaV;    }                else if (Team3 == "V"){            V = Win3 + V;    CaV = Ca3 + CaV;    }               else if (Team4 == "V"){            V = Win4 + V;    CaV = Ca4 + CaV;    }               else if (Team5 == "V"){            V = Win5 + V;    CaV = Ca5 + CaV;    }

        LoR = GAME - R;        LoS = GAME - S;        LoT = GAME - T;        LoU = GAME - U;        LoV = GAME - V;
        DifR = R - (-LoR);     DifS = S - (-LoS);     DifT = T - (-LoT);     DifU = U - (-LoU);     DifV = V - (-LoV);
        
    }//fin del metodo Victorias

    public void Reiniciar(){                                //metodo para reiniciar las victirias y carreras
        Win1 = 0;        Win2 = 0;        Win3 = 0;        Win4 = 0;        Win5 = 0;
        Ca1 = 0; Ca2 = 0; Ca3 = 0; Ca4 = 0; Ca5 = 0;
    }//fin del metodo Reiniciar

    public void Resultados(){                                                //metodo para resultados de c/a equipo
        Console.Write("\nRESULTADOS: ");
        Console.Write("R:" + R + "W-" + CaR + "C  ");
        Console.Write("S:" + S + "W-" + CaS + "C  ");
        Console.Write("T:" + T + "W-" + CaT + "C  ");
        Console.Write("U:" + U + "W-" + CaU + "C  ");
        Console.Write("V:" + V + "W-" + CaV + "C  ");
    }//fin del metodo Resultados

    public void Mostrar(){                                                   //metodo para mostrar tablas de c/a juegos
        Team1 = "R";         Team2 = "S";        Team3 = "T";         Team4 = "U";         Team5 = "V";
        Console.WriteLine("***********************LIGA III*************************");
        Console.WriteLine("\t\t    ***Liga V***");
        do{                                                             //Iniciar el ciclo
        Organizar(Team1,Team2,Team3,Team4,Team5);
        Console.WriteLine("Semana " + Semana);
        Console.WriteLine("Equipos: " + Team1 + " " + Team2 + " " + Team3 + " " + Team4 + " " + Team5);
        
        Contar();        Juego1();        Conteo1();
        Contar();        Juego2();        Conteo2();
        Contar();        Juego3();        Conteo3();
        Contar();        Juego4();        Conteo4();
        Contar();        Juego5();        Conteo5();
        Semana++;

        Victorias();
        Console.Write("\nRESULTADOS: ");
        Console.Write(Team1 + ":" + Win1 + "W-" + Ca1 + "C  ");
        Console.Write(Team2 + ":" + Win2 + "W-" + Ca2 + "C  ");
        Console.Write(Team3 + ":" + Win3 + "W-" + Ca3 + "C  ");
        Console.Write(Team4 + ":" + Win4 + "W-" + Ca4 + "C  ");
        Console.WriteLine(Team5 + ":" + Win5 + "W-" + Ca5 + "C  ");
        Reiniciar();

        }while (Semana <= 4);                                      //Fin del ciclo
        Resultados();

    }//fin del metodo Mostrar

    public void MostrarResultado(){                                  //metodo para mostrar Solo los resultados
        Team1 = "R";         Team2 = "S";        Team3 = "T";         Team4 = "U";         Team5 = "V";
        Console.WriteLine("***********************LIGA III*************************");
        do{                                                             //Iniciar el ciclo
        Organizar(Team1,Team2,Team3,Team4,Team5);

        Contar();                Conteo1();
        Contar();                Conteo2();
        Contar();                Conteo3();
        Contar();                Conteo4();
        Contar();                Conteo5();
        Semana++;

        Victorias();
        Reiniciar();

        }while (Semana <= 4);                                      //Fin del ciclo
        //Console.WriteLine("RESULTADOS: ");
        Console.Write("R: " + R + "W-" + CaR + "C  ");
        Console.Write("\tS: " + S + "W-" + CaS + "C  ");
        Console.Write("\tT: " + T + "W-" + CaT + "C  ");
        Console.Write("\tU: " + U + "W-" + CaU + "C  ");
        Console.WriteLine("\tV: " + V + "W-" + CaV + "C  ");
    }//fin del metodo MostrarResultado

    public void a(){
        //Mostrar();

        MostrarResultado();

        Console.WriteLine();

    }

}//fin de la clase liga3