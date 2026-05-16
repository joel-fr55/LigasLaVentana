namespace laVentana.codigo;
class Liga1{

    public int A,B,C,D,E,F,G,H,M,P,L,Y;                                         //variables de las winner de cada equipo
    public int LoA,LoB,LoC,LoD,LoE,LoF,LoG,LoH,LoM,LoP,LoL,LoY;                 //variables de las Loser de cada equipo
    public int DifA,DifB,DifC,DifD,DifE,DifF,DifG,DifH,DifM,DifP,DifL,DifY;                 //variables de las DIF de cada equipo
    public int CA, CB, CC, CD, CE, CF, CG, CH, CM, CP, CL, CY;                              //Variables para las carreras de c/a equipo
    const int GAME = 17;                                          //Variable contanste de juego.

    public String Team1 = " ",Team2= " ",Team3= " ",Team4= " ",Team5= " ",Team6= " ",Team7= " ",Team8= " " ,Team9= " ",Team10= " ",Team11= " ",Team12= " ";       //nombre de los equipos(estan vacio)

    public int Dia = 0;                                                    //Variables para contar los dias
    public int Eq1,Eq2,Eq3,Eq4,Eq5,Eq6,Eq7,Eq8,Eq9,Eq10,Eq11,Eq12;          //variables para las carreras

    public int WinA1,WinA2,WinA3,WinA4,WinA5,WinA6,WinB1,WinB2,WinB3,WinB4,WinB5,WinB6;         //variables de las victorias de cada juego

    //metodos para organizar(Con constructor) los equipos
    public void Organizar(String team1, String team2, String team3, String team4, String team5, String team6, String team7, String team8, String team9, String team10, String team11, String team12){
        Team1 = team1; Team2 = team2; Team3 = team3; Team4 = team4; Team5 = team5; Team6 = team6; Team7 = team7; Team8 = team8; Team9 = team9; Team10 = team10; Team11 = team11; Team12 = team12;
    }//FIN del metodo Organizar

    public void Contar(){                               //metodos para contar las carreras
    Random numerosAleatorios = new Random(); 
        
        do{ Eq1 = numerosAleatorios.Next( 0, 10 );       Eq2 = numerosAleatorios.Next( 0, 10 ); } while (Eq1 == Eq2);//contar seccion A
        do{ Eq3 = numerosAleatorios.Next( 0, 10 );       Eq4 = numerosAleatorios.Next( 0, 10 ); } while (Eq3 == Eq4);//contar seccion A
        do{ Eq5 = numerosAleatorios.Next( 0, 10 );       Eq6 = numerosAleatorios.Next( 0, 10 ); } while (Eq5 == Eq6);//contar seccion B
        do{ Eq7 = numerosAleatorios.Next( 0, 10 );        Eq8 = numerosAleatorios.Next( 0, 10 ); } while (Eq7 == Eq8);//contar seccion B
        do{ Eq9 = numerosAleatorios.Next( 0, 10 );        Eq10 = numerosAleatorios.Next( 0, 10 ); } while (Eq9 == Eq10);//contar seccion C
        do{ Eq11 = numerosAleatorios.Next( 0, 10 );       Eq12 = numerosAleatorios.Next( 0, 10 ); } while (Eq11 == Eq12);//contar seccion C        
        Dia = Dia + 1;
    }//FIN del metodo Contar

    public void Conteo(){                               //metodos para contar las victoras de c/a Game
        if (Eq1 >= Eq2)      {         WinA1 = 1;    }else {            WinB1 = 1;        }
        if (Eq3 >= Eq4)      {         WinA2 = 1;    }else {            WinB2 = 1;        }
        if (Eq5 >= Eq6)      {         WinA3 = 1;    }else {            WinB3 = 1;        }
        if (Eq7 >= Eq8)      {         WinA4 = 1;    }else {            WinB4 = 1;        }
        if (Eq9 >= Eq10)      {         WinA5 = 1;    }else {            WinB5 = 1;        }
        if (Eq11 >= Eq12)      {         WinA6 = 1;    }else {            WinB6 = 1;        }
    }//FIN del metodo Conteo

    public void Victorias(){                           //metodo para contar las victorias de C/A Team
        if (WinA1 == 1){ A = A + 1;    WinA1 = 0 ;    }
        else if (WinB1 == 1){  
            if (Team2 == "B"){      B = B + 1;     }             if (Team2 == "C"){      C = C + 1;     }             if (Team2 == "D"){      D = D + 1;     }             if (Team2 == "E"){      E = E + 1;     } 
            if (Team2 == "F"){      F = F + 1;     }             if (Team2 == "M"){      M = M + 1;     }             if (Team2 == "P"){      P = P + 1;     }             if (Team2 == "G"){      G = G + 1;     } 
            if (Team2 == "H"){      H = H + 1;     }             if (Team2 == "L"){      L = L + 1;     }             if (Team2 == "Y"){      Y = Y + 1;     }    WinB1 = 0 ;  } 

        if (WinA2 == 1){   if (Team3 == "B"){    B = B + 1;   }      if (Team3 == "C"){    C = C + 1;   }    WinA2 = 0; }
        else if(WinB2 == 1){
            if (Team4 == "C"){      C = C + 1;     }            if (Team4 == "D"){      D = D + 1;     }             if (Team4 == "E"){      E = E + 1;     } 
            if (Team4 == "F"){      F = F + 1;     }            if (Team4 == "M"){      M = M + 1;     }             if (Team4 == "P"){      P = P + 1;     }             
            if (Team4 == "G"){      G = G + 1;     }            if (Team4 == "H"){      H = H + 1;     }             if (Team4 == "L"){      L = L + 1;     }             if (Team4 == "Y"){      Y = Y + 1;     }    WinB2 = 0 ; }
        
        if (WinA3 == 1){    if (Team5 == "C"){    C = C + 1;   }      if (Team5 == "E"){    E = E + 1;   }    WinA3 = 0; }
        else if (WinB3 == 1){
            if (Team6 == "E"){      E = E + 1;     }            if (Team6 == "F"){      F = F + 1;     }             if (Team6 == "M"){      M = M + 1;     }             if (Team6 == "P"){      P = P + 1;     }             
            if (Team6 == "G"){      G = G + 1;     }            if (Team6 == "H"){      H = H + 1;     }             if (Team6 == "L"){      L = L + 1;     }             if (Team6 == "Y"){      Y = Y + 1;     }    WinB3 = 0 ; }

        if (WinA4 == 1){    if (Team7 == "D"){    D = D + 1;   }      if (Team7 == "M"){    M = M + 1;   }    if (Team7 == "F"){    F = F + 1;   }  WinA4 = 0; }
        else if (WinB4 == 1){
            if (Team8 == "E"){      E = E + 1;     }            if (Team8 == "F"){      F = F + 1;     }             if (Team8 == "M"){      M = M + 1;     }             if (Team8 == "P"){      P = P + 1;     }             
            if (Team8 == "G"){      G = G + 1;     }            if (Team8 == "H"){      H = H + 1;     }             if (Team8 == "L"){      L = L + 1;     }             if (Team8 == "Y"){      Y = Y + 1;     }    WinB4 = 0 ; }

        if (WinA5 == 1){    if (Team9 == "E"){    E = E + 1;   }      if (Team9 == "G"){    G = G + 1;   }    if (Team9 == "M"){    M = M + 1;   }  WinA5 = 0; }
        else if (WinB5 == 1){
            if (Team10 == "E"){      E = E + 1;     }            if (Team10 == "F"){      F = F + 1;     }             if (Team10 == "G"){      G = G + 1;     }            
            if (Team10 == "H"){      H = H + 1;     }            if (Team10 == "L"){      L = L + 1;     }             if (Team10 == "Y"){      Y = Y + 1;     }    WinB5 = 0 ; }

        if (WinA6 == 1){    if (Team11 == "F"){    F = F + 1;   }      if (Team11 == "P"){    P = P + 1;   }    if (Team11 == "H"){    H = H + 1;   }  if (Team11 == "L"){    L = L + 1;   }  WinA6 = 0; }
        else if (WinB6 == 1){
            if (Team12 == "E"){      E = E + 1;     }            if (Team12 == "F"){      F = F + 1;     }             if (Team12 == "G"){      G = G + 1;     }            
            if (Team12 == "H"){      H = H + 1;     }            if (Team12 == "L"){      L = L + 1;     }             if (Team12 == "Y"){      Y = Y + 1;     }    WinB6 = 0 ; }      
    }//FIN del metodo Victoria

    //metodo para contar las carreras de c/a equipo
    public void Carreras(){
        if (Team1 == "A" ){            CA = CA + Eq1;        }
        if (Team2 == "B"){      CB = CB + Eq2;     }             
            else if (Team2 == "C"){      CC = CC + Eq2;     }             else if (Team2 == "D"){      CD = CD + Eq2;     }             else if (Team2 == "E"){      CE = CE + Eq2;     } 
            else if (Team2 == "F"){      CF = CF + Eq2;     }             else if (Team2 == "M"){      CM = CM + Eq2;     }             else if (Team2 == "P"){      CP = CP + Eq2;     }             else if (Team2 == "G"){      CG = CG + Eq2;     } 
            else if (Team2 == "H"){      CH = CH + Eq2;     }             else if (Team2 == "L"){      CL = CL + Eq2;     }             else if (Team2 == "Y"){      CY = CY + Eq2;     }      

        if (Team3 == "B") { CB = CB + Eq3; }         else if (Team3 == "C" ){    CC = CC + Eq3;        }
        if (Team4 == "C"){      CC = CC + Eq4;     }            
            else if (Team4 == "D"){      CD = CD + Eq4;     }            else if (Team4 == "E"){      CE = CE + Eq4;     } 
            else if (Team4 == "F"){      CF = CF + Eq4;     }            else if (Team4 == "M"){      CM = CM + Eq4;     }             else if (Team4 == "P"){      CP = CP + Eq4;     }             
            else if (Team4 == "G"){      CG = CG + Eq4;     }            else if (Team4 == "H"){      CH = CH + Eq4;     }             else if (Team4 == "L"){      CL = CL + Eq4;     }             else if (Team4 == "Y"){      CY = CY + Eq4;     }    

        if (Team5 == "C"){    CC = CC + Eq5;   }     else if (Team5 == "E"){    CE = CE + Eq5;   }   
        if (Team6 == "E"){    CE = CE + Eq6;     }           
            else if (Team6 == "F"){      CF = CF + Eq6;     }            else if (Team6 == "M"){      CM = CM + Eq6;     }            else if (Team6 == "P"){      CP = CP + Eq6;     }             
            else if (Team6 == "G"){      CG = CG + Eq6;     }            else if (Team6 == "H"){      CH = CH + Eq6;     }            else if (Team6 == "L"){      CL = CL + Eq6;     }            else if (Team6 == "Y"){      CY = CY + Eq6;     }   

        if (Team7 == "D"){    CD = CD + Eq7;   }     else if (Team7 == "M"){    CM = CM + Eq7;   }   else if (Team7 == "F"){    CF = CF + Eq7;   }
        if (Team8 == "E"){    CE = CE + Eq8;     }            
           else if (Team8 == "F"){      CF = CF + Eq8;     }            else if (Team8 == "M"){      CM = CM + Eq8;     }            else if (Team8 == "P"){      CP = CP + Eq8;     }             
           else if (Team8 == "G"){      CG = CG + Eq8;     }            else if (Team8 == "H"){      CH = CH + Eq8;     }            else if (Team8 == "L"){      CL = CL + Eq8;     }            else if (Team8 == "Y"){      CY = CY + Eq8;     }  

        if (Team9 == "E"){    CE = CE + Eq9;   }      else if (Team9 == "G"){    CG = CG + Eq9;   }    else if (Team9 == "M"){    CM = CM + Eq9;   } 
        if (Team10 == "E"){   CE = CE + Eq10;     }            
            else if (Team10 == "F"){      CF = CF + Eq10;     }             else if (Team10 == "G"){      CG = CG + Eq10;     }            
            else if (Team10 == "H"){      CH = CH + Eq10;     }             else if (Team10 == "L"){      CL = CL + Eq10;     }               else if (Team10 == "Y"){      CY = CY + Eq10;     }    

       if (Team11 == "F"){    CF = CF + Eq11;   }          else if (Team11 == "P"){    CP = CP + Eq11;   }       else if (Team11 == "H"){    CH = CH + Eq11;   }  else if (Team11 == "L"){    CL = CL + Eq11;   }
       if (Team12 == "E"){    CE = CE + Eq12;     }            
           else if (Team12 == "F"){      CF = CF + Eq12;     }            else if (Team12 == "G"){      CG = CG + Eq12;     }            
           else if (Team12 == "H"){      CH = CH + Eq12;     }            else if (Team12 == "L"){      CL = CL + Eq12;     }            else if (Team12 == "Y"){      CY = CY + Eq12;     }     

    }



    public void Dias(){                             //metodos para mostar cada partido jugados
        Contar();
        Conteo();
        Victorias();
        Carreras();
    }//FIN del metodo Dias


    public void Juego(){                                //metodo para mostrar/en cada juegos de cada equipo
        Console.WriteLine("dia " + Dia); 
        Console.Write(Team1 + " VS " + Team2 + "\t" + Team3 + " VS " + Team4 + "\t\t" + Team5 + " VS " + Team6 + "\t"); 
        Console.WriteLine(Team7 + " VS " + Team8 + "\t\t" + Team9 + " VS " + Team10 + "\t" + Team11 + " VS " + Team12); 
        Console.WriteLine(Eq1 + " - " + Eq2 + "\t" + Eq3 + " - " + Eq4 + "\t\t" + Eq5 + " - " + Eq6 + "\t" + Eq7 + " - " + Eq8 + "\t\t" + Eq9 + " - " + Eq10 + "\t" + Eq11 + " - " + Eq12); 
    }

    public void Resultados(){                            //metodos para contar las derrotas y diferencia de c/a team
       LoA = GAME - A ;   LoB = GAME - B;   LoC = GAME - C;  LoD = GAME - D; LoE = GAME - E;   LoF = GAME - F;   LoG = GAME - G;  LoH = GAME - H; LoM = GAME - M;   LoP = GAME - P;   LoL = GAME - L;  LoY = GAME - Y;
    
       DifA = A - (-LoA);  DifB = B - (-LoB);  DifC = C - (-LoC);  DifD = D - (-LoD);  DifE = E - (-LoE);  DifF = F - (-LoF);   DifG = G - (-LoG);   DifH = H - (-LoH);   DifM = M - (-LoM);    DifP = P - (-LoP);   DifL = L - (-LoL);  DifY = Y - (-LoY);               
  
        /*Console.WriteLine("resultados:");
        Console.WriteLine("A:" + A + LoA + " dif:" + DifA + "\tB:" + B + LoB + " dif:" + DifB + "\tC:" + C + LoC + " dif:" + DifC + "\tD:" + D + LoD + " dif:" + DifD);
        Console.WriteLine("E:" + E + LoE + " dif:" + DifE + "\tF:" + F + LoF + " dif:" + DifF + "\tM:" + M + LoM + " dif:" + DifM + "\tP:" + P + LoP + " dif:" + DifP);
        Console.WriteLine("G:" + G + LoG + " dif:" + DifG + "\tH:" + H + LoH + " dif:" + DifH + "\tL:" + L + LoL + " dif:" + DifL + "\tY:" + Y + LoY + " dif:" + DifY);
*/
    }
    public void Mostrar(){                                              //metodo para mostrar cada partido y sus resultado
        Console.WriteLine("***********************LIGA I***************************");   
        Organizar("A", "B", "C", "D", "E", "F", "M", "P", "G", "H", "L", "Y"); 
        Dias();
        Juego();
        Organizar("A","C","B","D","E","M","F","P","G","L","H","Y");
        Dias();
        Juego();
        Organizar("A","D","B","C","E","P","F","M","G","Y","H","L");
        Dias();
        Juego();
         /////////////////////////////// sema 2 //////////////////////////////////
        Organizar("A","E","B","F","C","G","D","H","M","L","P","Y");
        Dias();
        Juego();
        Organizar("A","F","B","E","C","H","D","G","M","Y","P","L");
        Dias();
        Juego();
        /////////////////////////////// sema 3 //////////////////////////////////
        Organizar("A","M","B","P","C","L","D","Y","G","E","H","F");
        Dias();
        Juego();
        Organizar("A","P","B","M","C","Y","D","L","G","F","H","E");
        Dias();
        Juego();
        /////////////////////////////// sema 4 //////////////////////////////////
        Organizar("A", "B", "C", "D", "E", "F", "M", "P", "G", "H", "L", "Y");
        Dias();
        Juego();
        Organizar("A","C","B","D","E","M","F","P","G","L","H","Y");
        Dias();
        Juego();
        Organizar("A","D","B","C","E","P","F","M","G","Y","H","L");
        Dias();
        Juego();
        /////////////////////////////// sema 5 //////////////////////////////////
        Organizar("A","G","B","H","C","M","D","P","E","L","F","Y");
        Dias();
        Juego();
        Organizar("A","H","B","G","C","P","D","M","E","Y","F","L");
        Dias();
        Juego();
        /////////////////////////////// sema 6 //////////////////////////////////
        Organizar("A","L","B","Y","C","E","D","F","E","G","F","H");
        Dias();
        Juego();
        Organizar("A","Y","B","L","C","F","D","E","E","H","F","G");
        Dias();
        Juego();
        /////////////////////////////// sema 7 //////////////////////////////////
        Organizar("A", "B", "C", "D", "E", "F", "M", "P", "G", "H", "L", "Y");
        Dias();    
        Juego();    
        Organizar("A","C","B","D","E","M","F","P","G","L","H","Y");
        Dias();
        Juego();
        Organizar("A","D","B","C","E","P","F","M","G","Y","H","L");
        Dias();
        Juego();

        //mostrar resultado
        Resultados();
    }

    public void MostrarResultados(){                                        //metodo para mostrar solo los resultado de la liga 1
        A = 0; B = 0; C = 0; D = 0; E = 0; F = 0; G = 0; H = 0; M = 0; P = 0; L = 0; Y= 0;          //reiniciar las victorias de c/d TEAM
        CA = 0; CB = 0; CC = 0; CD = 0; CE = 0; CF = 0; CG = 0; CH = 0; CM = 0; CP = 0; CL = 0; CY= 0;          //reiniciar las carreras de c/d TEAM

        Console.WriteLine("***********************LIGA I***************************");    
        Organizar("A", "B", "C", "D", "E", "F", "M", "P", "G", "H", "L", "Y");
        Dias();
        Organizar("A","C","B","D","E","M","F","P","G","L","H","Y");
        Dias();
        Organizar("A","D","B","C","E","P","F","M","G","Y","H","L");
        Dias();
        /////////////////////////////// sema 2 //////////////////////////////////
        Organizar("A","E","B","F","C","G","D","H","M","L","P","Y");
        Dias();
        Organizar("A","F","B","E","C","H","D","G","M","Y","P","L");
        Dias();
        /////////////////////////////// sema 3 //////////////////////////////////
        Organizar("A","M","B","P","C","L","D","Y","G","E","H","F");
        Dias();
        Organizar("A","P","B","M","C","Y","D","L","G","F","H","E");
        Dias();
        /////////////////////////////// sema 4 //////////////////////////////////
        Organizar("A", "B", "C", "D", "E", "F", "M", "P", "G", "H", "L", "Y");
        Dias();
        Organizar("A","C","B","D","E","M","F","P","G","L","H","Y");
        Dias();
        Organizar("A","D","B","C","E","P","F","M","G","Y","H","L");
        Dias();
        /////////////////////////////// sema 5 //////////////////////////////////
        Organizar("A","G","B","H","C","M","D","P","E","L","F","Y");
        Dias();
        Organizar("A","H","B","G","C","P","D","M","E","Y","F","L");
        Dias();
        /////////////////////////////// sema 6 //////////////////////////////////
        Organizar("A","L","B","Y","C","E","D","F","E","G","F","H");
        Dias();
        Organizar("A","Y","B","L","C","F","D","E","E","H","F","G");
        Dias();
        /////////////////////////////// sema 7 //////////////////////////////////
        Organizar("A", "B", "C", "D", "E", "F", "M", "P", "G", "H", "L", "Y");
        Dias();        
        Organizar("A","C","B","D","E","M","F","P","G","L","H","Y");
        Dias();
        Organizar("A","D","B","C","E","P","F","M","G","Y","H","L");
        Dias();   

        //mostrar resultado
        Resultados();
    }//Fin del metodo Mostrar

    public void ResultadosVC(){
        Console.WriteLine(" Resultados");

        Organizar("A", "B", "C", "D", "E", "F", "M", "P", "G", "H", "L", "Y");
        Dias(); 
        Organizar("A","C","B","D","E","M","F","P","G","L","H","Y");
        Dias();
        Organizar("A","D","B","C","E","P","F","M","G","Y","H","L");
        Dias();
        /////////////////////////////// sema 2 //////////////////////////////////
        Organizar("A","E","B","F","C","G","D","H","M","L","P","Y");
        Dias();
        Organizar("A","F","B","E","C","H","D","G","M","Y","P","L");
        Dias();
        /////////////////////////////// sema 3 //////////////////////////////////
        Organizar("A","M","B","P","C","L","D","Y","G","E","H","F");
        Dias();
        Organizar("A","P","B","M","C","Y","D","L","G","F","H","E");
        Dias();
        /////////////////////////////// sema 4 //////////////////////////////////
        Organizar("A", "B", "C", "D", "E", "F", "M", "P", "G", "H", "L", "Y");
        Dias();
        Organizar("A","C","B","D","E","M","F","P","G","L","H","Y");
        Dias();
        Organizar("A","D","B","C","E","P","F","M","G","Y","H","L");
        Dias();
        /////////////////////////////// sema 5 //////////////////////////////////
        Organizar("A","G","B","H","C","M","D","P","E","L","F","Y");
        Dias();
        Organizar("A","H","B","G","C","P","D","M","E","Y","F","L");
        Dias();
        /////////////////////////////// sema 6 //////////////////////////////////
        Organizar("A","L","B","Y","C","E","D","F","E","G","F","H");
        Dias();
        Organizar("A","Y","B","L","C","F","D","E","E","H","F","G");
        Dias();
        /////////////////////////////// sema 7 //////////////////////////////////
        Organizar("A", "B", "C", "D", "E", "F", "M", "P", "G", "H", "L", "Y");
        Dias();        
        Organizar("A","C","B","D","E","M","F","P","G","L","H","Y");
        Dias();
        Organizar("A","D","B","C","E","P","F","M","G","Y","H","L");
        Dias();   
        ///-------------------------------------------------------------------
        Console.WriteLine("A: " + A + " Win " + CA + " Carre\t" + "E: " + E + " Win " + CE + " Carre\t" + "G: " + G + " Win " + CG + " Carre\t");
        Console.WriteLine("B: " + B + " Win " + CB + " Carre\t" + "F: " + F + " Win " + CF + " Carre\t" + "H: " + H + " Win " + CH + " Carre\t");
        Console.WriteLine("C: " + C + " Win " + CC + " Carre\t" + "M: " + M + " Win " + CM + " Carre\t" + "L: " + L + " Win " + CL + " Carre\t");
        Console.WriteLine("D: " + D + " Win " + CD + " Carre\t" + "P: " + P + " Win " + CP + " Carre\t" + "Y: " + Y + " Win " + CY + " Carre\t");
    }

}//FIN de la Liga1