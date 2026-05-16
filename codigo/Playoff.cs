//clase Playoff
public class Playoff
{
    public String[] Clasificados = new string[16];                                       //variables para los nombres de los team
    public String[] Ganador = new String[15];                                            //variables para definir los ganadores
    public String Visit, Home;                                                           //variables para los nombres de los team en c/a game
    public int V, H, WinV, WinH;                                                         //variables para contar las victorias 
    public int sum;

    public void AsignarNombre(){
        for (int cont = 0; cont <= 15; cont++){
            if (Clasificados[cont] == "A") { Clasificados[cont] = "Anahen"; } if (Clasificados[cont] == "B") { Clasificados[cont] = "Baltimore"; }
            if (Clasificados[cont] == "C") { Clasificados[cont] = "Colorado"; } if (Clasificados[cont] == "D") { Clasificados[cont] = "Dallas"; }

            if (Clasificados[cont] == "E") { Clasificados[cont] = "Eugene"; } if (Clasificados[cont] == "F") { Clasificados[cont] = "Florida"; }
            if (Clasificados[cont] == "G") { Clasificados[cont] = "Georgia"; } if (Clasificados[cont] == "H") { Clasificados[cont] = "Houston"; }

            if (Clasificados[cont] == "I") { Clasificados[cont] = "Indiana"; } if (Clasificados[cont] == "J") { Clasificados[cont] = "Jefferson"; }
            if (Clasificados[cont] == "K") { Clasificados[cont] = "Kansas City"; } if (Clasificados[cont] == "L") { Clasificados[cont] = "Los Angeles"; }

            if (Clasificados[cont] == "M") { Clasificados[cont] = "Miami"; } if (Clasificados[cont] == "N") { Clasificados[cont] = "New Orleand"; }
            if (Clasificados[cont] == "O") { Clasificados[cont] = "Oaklan"; } if (Clasificados[cont] == "P") { Clasificados[cont] = "Pistbull"; }
            if (Clasificados[cont] == "Q") { Clasificados[cont] = "Queen"; }

            if (Clasificados[cont] == "R") { Clasificados[cont] = "Richmond"; } if (Clasificados[cont] == "S") { Clasificados[cont] = "Sacramento"; }
            if (Clasificados[cont] == "T") { Clasificados[cont] = "Toronto"; } if (Clasificados[cont] == "U") { Clasificados[cont] = "Utah"; }
            if (Clasificados[cont] == "V") { Clasificados[cont] = "Vancouver"; }

            if (Clasificados[cont] == "W") { Clasificados[cont] = "Washington"; } if (Clasificados[cont] == "X") { Clasificados[cont] = "Xian"; }
            if (Clasificados[cont] == "Y") { Clasificados[cont] = "Yankee"; } if (Clasificados[cont] == "Z") { Clasificados[cont] = "Zap Canon"; }
        }
    }//fin del metodo AsignarNombre
    
    public void LosPlayoff(){
        Console.WriteLine("\n********************************* THE PLAYOFF ***********************************");
        Console.WriteLine("\t\t\t     Will Card");
        Console.WriteLine("(7 Clasification) \t" + Clasificados[12] + " - " + Clasificados[15] + "\t\t (10 Clasification)");
        Console.WriteLine("(8 Clasification) \t" + Clasificados[13] + " - " + Clasificados[14] + "\t\t (9 Clasification)");
        Console.WriteLine("\n\t\t      1 Round");
        Console.WriteLine("1 Best \t\t" + Clasificados[6] + " - 1 WillCard \t\t(7clVS10cl)");
        Console.WriteLine("2 Best \t\t" + Clasificados[7] + " - 2 WillCard \t\t(8clVS9cl)\n");
        Console.WriteLine("3 Divition \t" + Clasificados[2] + " - " + Clasificados[8] + "\t\t (3 Clasification)");
        Console.WriteLine("4 Divition \t" + Clasificados[3] + " - " + Clasificados[9] + "\t\t (4 Clasification)");
        Console.WriteLine("5 Divition \t" + Clasificados[4] + " - " + Clasificados[10] + "\t\t (5 Clasification)");
        Console.WriteLine("6 Divition \t" + Clasificados[5] + " - " + Clasificados[11] + "\t\t (6 Clasification)");
        Console.WriteLine("\n\t\t      2 Round");
        Console.WriteLine("1 Divition \t" + Clasificados[0] + " - 1 Winner Best");
        Console.WriteLine("2 Divition \t" + Clasificados[1] + " - 2 Winner Best\n");
        Console.WriteLine("\t\t3 Winner DivCla" + " - 4 Winner DivCla");
        Console.WriteLine("\t\t5 Winner DivCla" + " - 6 Winner DivCla\n");
    }//fin del metodo LosPlayoff
    
    public void Contar(){                                                               //metodo para contar las carreras
        Random numerosAleatorios = new Random();
        { do { V = numerosAleatorios.Next(0, 10); H = numerosAleatorios.Next(0, 10); } while (V == H); }     
    }//fin del metodo Contar
    
    public void Reiniciar() { WinV = 0; WinH = 0; }                                //metodo para Reiniciar las victorias y derrotas
    public void Versus(String team1, String team2){                                //metodo para Mostrar los Versus de c/a partido
        Visit = team1; Home = team2;
        Contar();
        Console.WriteLine(Visit + ":" + V + " VS " + Home + ":" + H);
    }

    public void Willcard(){                                                         //metodo para Jugar el Willcard
        Console.WriteLine("\t\tWILD CARD");
        Console.WriteLine("wildcard: 1");
        Versus(Clasificados[12], Clasificados[15]);
        Console.ReadKey();
        if (V >= H) { Ganador[0] = Visit; } else { Ganador[0] = Home; }
        Console.WriteLine("Winner: " + Ganador[0]); //CasillaA[5] = Winner;
        Console.ReadKey();

        Console.WriteLine(" ");
        Console.WriteLine("wildcard: 2");
        Versus(Clasificados[13], Clasificados[14]);
        Console.ReadKey();
        if (V >= H){ Ganador[1] = Visit; }else { Ganador[1] = Home; }
        Console.WriteLine("Winner: "+ Ganador[1]);
        Console.ReadKey();
    }//fin del metodo Willcard

    public void Round1() {                                                           //metodo para Juega el Round 1
        Console.WriteLine("\t\tROUND 1");
        Console.WriteLine("Versus: 1");
        do{ Versus(Clasificados[6], Ganador[0]);
            if (V >= H) { WinV++; } if (H >= V) { WinH++; }
            Console.ReadKey(); 
        } while (WinV <= 1 && WinH <= 1);
        if (WinV >= WinH) { Ganador[2] = Visit; } else { Ganador[2] = Home; }
        Console.WriteLine("Winner: " + Ganador[2] + "\t"); Console.WriteLine(WinV + " - " + WinH + "\n");
        Reiniciar();
        
        Console.WriteLine("Versus: 2");
        do{ Versus(Clasificados[7], Ganador[1]);
            if (V >= H) { WinV++; } if (H >= V) { WinH++; }
            Console.ReadKey(); 
        } while (WinV <= 1 && WinH <= 1);
        if (WinV >= WinH) { Ganador[3] = Visit; } else { Ganador[3] = Home; }
        Console.WriteLine("Winner: " + Ganador[3] + "\t"); Console.WriteLine(WinV + " - " + WinH + "\n");
        Reiniciar();

        Console.WriteLine("Versus: 3");
        do{ Versus(Clasificados[2], Clasificados[8]);
            if (V >= H) { WinV++; } if (H >= V) { WinH++; }
            Console.ReadKey(); 
        } while (WinV <= 2 && WinH <= 2);
        if (WinV >= WinH) { Ganador[4] = Visit; } else { Ganador[4] = Home; }
        Console.WriteLine("Winner: " + Ganador[4] + "\t"); Console.WriteLine(WinV + " - " + WinH + "\n");
        Reiniciar();

        Console.WriteLine("Versus: 4");
        do{ Versus(Clasificados[3], Clasificados[9]);
            if (V >= H) { WinV++; } if (H >= V) { WinH++; }
            Console.ReadKey(); 
        } while (WinV <= 2 && WinH <= 2);
        if (WinV >= WinH) { Ganador[5] = Visit; } else { Ganador[5] = Home; }
        Console.WriteLine("Winner: " + Ganador[5] + "\t"); Console.WriteLine(WinV + " - " + WinH + "\n");
        Reiniciar();

        Console.WriteLine("Versus: 5");
        do{ Versus(Clasificados[4], Clasificados[10]);
            if (V >= H) { WinV++; } if (H >= V) { WinH++; }
            Console.ReadKey(); 
        } while (WinV <= 2 && WinH <= 2);
        if (WinV >= WinH) { Ganador[6] = Visit; } else { Ganador[6] = Home; }
        Console.WriteLine("Winner: " + Ganador[6] + "\t"); Console.WriteLine(WinV + " - " + WinH + "\n");
        Reiniciar();

        Console.WriteLine("Versus: 6");
        do{ Versus(Clasificados[5], Clasificados[11]);
            if (V >= H) { WinV++; } if (H >= V) { WinH++; }
            Console.ReadKey(); 
        } while (WinV <= 2 && WinH <= 2);
        if (WinV >= WinH) { Ganador[7] = Visit; } else { Ganador[7] = Home; }
        Console.WriteLine("Winner: " + Ganador[7] + "\t"); Console.WriteLine(WinV + " - " + WinH + "\n");
        Reiniciar();
    }//fin del metodo Round1

    public void Round2(){                                                            //metodo para Juega el Round 2
        Console.WriteLine("\t\tROUND 2");
        Console.WriteLine("Versus: 7");
        do{ Versus(Clasificados[0], Ganador[2]);
            if (V >= H) { WinV++; } if (H >= V) { WinH++; }
            Console.ReadKey(); 
        } while (WinV <= 2 && WinH <= 2);
        if (WinV >= WinH) { Ganador[8] = Visit; } else { Ganador[8] = Home; }
        Console.WriteLine("Winner: " + Ganador[8] + "\t"); Console.WriteLine(WinV + " - " + WinH + "\n");
        Reiniciar();

        Console.WriteLine("Versus: 8");
        do{ Versus(Clasificados[1], Ganador[3]);
            if (V >= H) { WinV++; } if (H >= V) { WinH++; }
            Console.ReadKey(); 
        } while (WinV <= 2 && WinH <= 2);
        if (WinV >= WinH) { Ganador[9] = Visit; } else { Ganador[9] = Home; }
        Console.WriteLine("Winner: " + Ganador[9] + "\t"); Console.WriteLine(WinV + " - " + WinH + "\n");
        Reiniciar();

        Console.WriteLine("Versus: 9");
        do{ Versus(Ganador[4], Ganador[5]);
            if (V >= H) { WinV++; } if (H >= V) { WinH++; }
            Console.ReadKey(); 
        } while (WinV <= 3 && WinH <= 3);
        if (WinV >= WinH) { Ganador[10] = Visit; } else { Ganador[10] = Home; }
        Console.WriteLine("Winner: " + Ganador[10] + "\t"); Console.WriteLine(WinV + " - " + WinH + "\n");
        Reiniciar();

        Console.WriteLine("Versus: 10");
        do{ Versus(Ganador[6], Ganador[7]);
            if (V >= H) { WinV++; } if (H >= V) { WinH++; }
            Console.ReadKey(); 
        } while (WinV <= 3 && WinH <= 3);
        if (WinV >= WinH) { Ganador[11] = Visit; } else { Ganador[11] = Home; }
        Console.WriteLine("Winner: " + Ganador[11] + "\t"); Console.WriteLine(WinV + " - " + WinH + "\n");
        Reiniciar();
    }//fin del metodo Round2

    public void Semifinales(){                                                       //metodo para Juega las SemiFinales
        Console.WriteLine("\t\tSEMI FINALES");
        Console.WriteLine("Versus: 11");
        do{ Versus(Ganador[8], Ganador[9]);
            if (V >= H) { WinV++; } if (H >= V) { WinH++; }
            Console.ReadKey(); 
        } while (WinV <= 3 && WinH <= 3);
        if (WinV >= WinH) { Ganador[12] = Visit; 
        } else { Ganador[12] = Home; }
        Console.WriteLine("Winner: " + Ganador[12] + "\t"); Console.WriteLine(WinV + " - " + WinH + "\n");
        Reiniciar();
    
        Console.WriteLine("Versus: 12");
        do{ Versus(Ganador[10], Ganador[11]);
            if (V >= H) { WinV++; } if (H >= V) { WinH++; }
            Console.ReadKey(); 
        } while (WinV <= 3 && WinH <= 3);
        if (WinV >= WinH) { Ganador[13] = Visit; } else { Ganador[13] = Home; }
        Console.WriteLine("Winner: " + Ganador[13] + "\t"); Console.WriteLine(WinV + " - " + WinH + "\n");
        Reiniciar();
    }

    public void Final(){                                                             //metodo para Juega la Final
        Console.WriteLine("\t\tWOLD SERIES");
        Console.WriteLine("Versus: 13");
        do{ Versus(Ganador[12], Ganador[13]);
            if (V >= H) { WinV++; } if (H >= V) { WinH++; }
            Console.ReadKey(); 
        } while (WinV <= 4 && WinH <= 4);
        if (WinV >= WinH) { Ganador[14] = Visit; } else { Ganador[14] = Home; }
        //Console.WriteLine("\nGANADOR FINAL: " + Ganador[14] + "\t"); Console.WriteLine(WinV + " - " + WinH + "\n");
        //Reiniciar();
    }//fin del metodo Final

    public void nombreCompleto(){                                                   //metodo nombrar nombre completo del team
        if (Ganador[14] == "Ana") { Ganador[14] = "Anahen Autentic"; } if (Ganador[14] == "Bat") { Ganador[14] = "Baltimore Bat"; }
        if (Ganador[14] == "Col") { Ganador[14] = "Colorado Cobra"; }  if (Ganador[14] == "Dal") { Ganador[14] = "Dallas Dinamic Dragonfly"; }
        if (Ganador[14] == "Eug") { Ganador[14] = "Eugene Extraordinari Eangle"; } if (Ganador[14] == "Flo") { Ganador[14] = "Florida Fantastic Fish"; }
        if (Ganador[14] == "Geo") { Ganador[14] = "Georgia Gians"; } if (Ganador[14] == "Hou") { Ganador[14] = "Houston House"; }
        if (Ganador[14] == "Ind") { Ganador[14] = "Indiana Iguana"; } if (Ganador[14] == "Jef") { Ganador[14] = "Jefferson Jelly fish"; }
        if (Ganador[14] == "kan") { Ganador[14] = "Kansas City Kill Bull"; } if (Ganador[14] == "Los") { Ganador[14] = "Los Angeles Lion"; }
        if (Ganador[14] == "Mia") { Ganador[14] = "Miami Marine"; } if (Ganador[14] == "New") { Ganador[14] = "New Orleand Neut"; }
        if (Ganador[14] == "Oak") { Ganador[14] = "Oaklan Oriols"; } if (Ganador[14] == "Pit") { Ganador[14] = "Pistbull Pirahna "; }
        if (Ganador[14] == "Que") { Ganador[14] = "Queen Quail"; }
        if (Ganador[14] == "Ric") { Ganador[14] = "Richmond Rabbit"; } if (Ganador[14] == "Sac") { Ganador[14] = "Sacramento Squirrel"; }
        if (Ganador[14] == "Tor") { Ganador[14] = "Toronto Tutle"; } if (Ganador[14] == "Uta") { Ganador[14] = "Utah Urraca"; }
        if (Ganador[14] == "Van") { Ganador[14] = "Vancouver Vixen"; }
        if (Ganador[14] == "Was") { Ganador[14] = "Washington Whale"; } if (Ganador[14] == "Xia") { Ganador[14] = "Xian Sox"; }
        if (Ganador[14] == "Yan") { Ganador[14] = "Yankee Yet"; } if (Ganador[14] == "Zap") { Ganador[14] = "Zap Canon Zebra"; }
    }//fin del metodo nombreCompleto
                                                           //metodo para Anunciar el Ganador de esta Playoff
    public void Winner(){Console.WriteLine("\nGANADOR FINAL: " + Ganador[14] + "\t"); Console.WriteLine(WinV + " - " + WinH + "\n"); }//fin del metodo Winner

    public void Mostrar(){                                                           //metodo para mostrar los metodos en Orden
        /*AsignarNombre();
        LosPlayoff(); Console.ReadKey();
        Willcard();
        Round1();
        Round2();
        Semifinales();
        Final();
        nombreCompleto();
        Winner();*/
    }//fin del metodo Mostrar

}//fin de la clase Playoff