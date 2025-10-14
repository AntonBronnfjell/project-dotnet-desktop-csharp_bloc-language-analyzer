using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLOC
{
    class ClsLexico
    {
        public List<TablaSimbolos> TSimbolos = new List<TablaSimbolos>();
        TablaErrores tabla_errorres = new TablaErrores();

        public ClsLexico()
        {

        }
        public List<TablaSimbolos> TablaSimbolos
        {
            get { return TSimbolos; }
            set { TSimbolos = value; }
        }

        public void reinicialista()
        {
            TSimbolos.Clear();
        }

        public void inicialista()
        {
            TablaSimbolos ts = new TablaSimbolos("*/", "", -0, -0, -0, 0, "Comentario", "Inicio de un comentario de mas de una linea", "");
            TSimbolos.Add(ts);
            TablaSimbolos ts1 = new TablaSimbolos("/*", "", -0, -0, -0, 1, "Comentario", "Final de un comentario de mas de una linea", "");
            TSimbolos.Add(ts1);
            TablaSimbolos ts2 = new TablaSimbolos("//", "", -0, -0, -0, 2, "Comentario", "Inicio de un comentario de una linea", "");
            TSimbolos.Add(ts2);
            TablaSimbolos ts3 = new TablaSimbolos("\\", "", -0, -0, -0, 3, "comentario", "final de un comentario de una linea", "");
            TSimbolos.Add(ts3);
            TablaSimbolos ts4 = new TablaSimbolos("{", "", -0, -0, -0, 4, "Bloque", "Inicio de un bloque", "");
            TSimbolos.Add(ts4);
            TablaSimbolos ts5 = new TablaSimbolos("}", "", -0, -0, -0, 5, "Bloque", "Final de un bloque", "");
            TSimbolos.Add(ts5);
            TablaSimbolos ts6 = new TablaSimbolos("Int", "", -0, -0, -0, 6, "Palabra Reservada", "Numero Entero", "");
            TSimbolos.Add(ts6);
            TablaSimbolos ts7 = new TablaSimbolos("INT", "", -0, -0, -0, 7, "Palabra Reservada", "Numero Entero", "");
            TSimbolos.Add(ts7);
            TablaSimbolos ts8 = new TablaSimbolos("Double", "", -0, -0, -0, 8, "Palabra Reservada", "Decimales", "");
            TSimbolos.Add(ts8);
            TablaSimbolos ts9 = new TablaSimbolos("String", "", -0, -0, -0, 9, "Palabra Reservada", "Cadena", "");
            TSimbolos.Add(ts9);
            TablaSimbolos ts10 = new TablaSimbolos("Bool", "", -0, -0, -0, 10, "Palabra Reservada", "Bool True o False", "");
            TSimbolos.Add(ts10);
            TablaSimbolos ts11 = new TablaSimbolos("BOOL", "", -0, -0, -0, 11, "Palabra Reservada", "Bool True o False", "");
            TSimbolos.Add(ts11);
            TablaSimbolos ts12 = new TablaSimbolos("=", "", -0, -0, -0, 12, "Asignacion", "Simbolo de Asignacion", "");
            TSimbolos.Add(ts12);
            TablaSimbolos ts13 = new TablaSimbolos(";", "", -0, -0, -0, 13, "Posicionador", "Final de Linea", "");
            TSimbolos.Add(ts13);
            TablaSimbolos ts14 = new TablaSimbolos("'", "", -0, -0, -0, 14, "Indicador de texto", "Inicio y Final de Texto", "");
            TSimbolos.Add(ts14);
            TablaSimbolos ts15 = new TablaSimbolos("r/", "", -0, -0, -0, 15, "Posicionador", "Salto de Linea en Texto", "");
            TSimbolos.Add(ts15);
            TablaSimbolos ts16 = new TablaSimbolos("[", "", -0, -0, -0, 16, "Arreglo", "Inicio de un arreglo", "");
            TSimbolos.Add(ts16);
            TablaSimbolos ts17 = new TablaSimbolos("]", "", -0, -0, -0, 17, "Arreglo", "Final de un arreglo", "");
            TSimbolos.Add(ts17);
            TablaSimbolos ts18 = new TablaSimbolos("+", "", -0, -0, -0, 18, "Operador", "Suma/Mas", "");
            TSimbolos.Add(ts18);
            TablaSimbolos ts20 = new TablaSimbolos("-", "", -0, -0, -0, 20, "Operador", "Resta/Menos", "");
            TSimbolos.Add(ts20);
            TablaSimbolos ts21 = new TablaSimbolos("*", "", -0, -0, -0, 21, "Operador", "Multiplicador", "");
            TSimbolos.Add(ts21);
            TablaSimbolos ts22 = new TablaSimbolos("/", "", -0, -0, -0, 22, "Operador", "Divisor", "");
            TSimbolos.Add(ts22);
            TablaSimbolos ts23 = new TablaSimbolos("!", "", -0, -0, -0, 23, "Signo Relacionador", "Negacion", "");
            TSimbolos.Add(ts23);
            TablaSimbolos ts24 = new TablaSimbolos(">", "", -0, -0, -0, 24, "Signo Comparador", "Mayor", "");
            TSimbolos.Add(ts24);
            TablaSimbolos ts25 = new TablaSimbolos("<", "", -0, -0, -0, 25, "Signo Comparador", "Menor", "");
            TSimbolos.Add(ts25);
            TablaSimbolos ts26 = new TablaSimbolos(">=", "", -0, -0, -0, 26, "Signo comparador", "Mayor o Igual ", "");
            TSimbolos.Add(ts26);
            TablaSimbolos ts27 = new TablaSimbolos("<=", "", -0, -0, -0, 27, "signo comparador", "Menor o Igual", "");
            TSimbolos.Add(ts27);
            TablaSimbolos ts28 = new TablaSimbolos("&", "", -0, -0, -0, 28, "Signo Relacionador", "Expresion AND", "");
            TSimbolos.Add(ts28);
            TablaSimbolos ts29 = new TablaSimbolos("||", "", -0, -0, -0, 29, "Signo Relacionador", "Expresion OR", "");
            TSimbolos.Add(ts29);
            TablaSimbolos ts30 = new TablaSimbolos("==", "", -0, -0, -0, 30, "Signo Comparador", "Expresion Igual", "");
            TSimbolos.Add(ts30);
            TablaSimbolos ts31 = new TablaSimbolos("!=", "", -0, -0, -0, 31, "Signo Comparador", "Expresion Diferente", "");
            TSimbolos.Add(ts31);
            TablaSimbolos ts32 = new TablaSimbolos("If", "", -0, -0, -0, 32, "Palabra Reservada", "Si se condicion se cumple", "");
            TSimbolos.Add(ts32);
            TablaSimbolos ts33 = new TablaSimbolos("Else If", "", -0, -0, -0, 33, "Palabra Reservada", "si la condicion se cumple en vez de la anterior", "");
            TSimbolos.Add(ts33);
            TablaSimbolos ts34 = new TablaSimbolos("Else", "", -0, -0, -0, 34, "Palabra Reservada", "Si no se cumple la condicion", "");
            TSimbolos.Add(ts34);
            TablaSimbolos ts35 = new TablaSimbolos("Switch", "", -0, -0, -0, 35, "Palabra Reservada", "Opciones ", "");
            TSimbolos.Add(ts35);
            TablaSimbolos ts36 = new TablaSimbolos("Case", "", -0, -0, -0, 36, "Palabra Reservada", "Caso", "");
            TSimbolos.Add(ts36);
            TablaSimbolos ts37 = new TablaSimbolos("Break", "", -0, -0, -0, 37, "Palabra Reservada", "Final de un Case", "");
            TSimbolos.Add(ts37);
            TablaSimbolos ts38 = new TablaSimbolos("While", "", -0, -0, -0, 38, "Palabra Reservada", "Mientras", "");
            TSimbolos.Add(ts38);
            TablaSimbolos ts39 = new TablaSimbolos("For", "", -0, -0, -0, 39, "Palabra Reservada", "Metodo", "");
            TSimbolos.Add(ts39);
            TablaSimbolos ts40 = new TablaSimbolos("Foreach", "", -0, -0, -0, 40, "palabra reservada", "Metodo", "");
            TSimbolos.Add(ts40);
            TablaSimbolos ts41 = new TablaSimbolos("Public", "", -0, -0, -0, 41, "Palabra Reservada", "Expresion para determinar un metodo", "");
            TSimbolos.Add(ts41);
            TablaSimbolos ts42 = new TablaSimbolos("Try", "", -0, -0, -0, 42, "Palabra Reservada", "Intenta realizar el codigo contenido", "");
            TSimbolos.Add(ts42);
            TablaSimbolos ts43 = new TablaSimbolos("Catch", "", -0, -0, -0, 43, "Palabra reservada", "Muestra una accion a seguir en caso de Error", "");
            TSimbolos.Add(ts43);
            TablaSimbolos ts44 = new TablaSimbolos("Show", "", -0, -0, -0, 44, "Palabra reservada", "Muestra Mensaje", "");
            TSimbolos.Add(ts44);
            TablaSimbolos ts45 = new TablaSimbolos("Float", "", -0, -0, -0, 45, "Palabra Reservada", "Numero Real", "");
            TSimbolos.Add(ts45);
            TablaSimbolos ts47 = new TablaSimbolos("Class", "", -0, -0, -0, 47, "Palabra Reservada", "Clase", "");
            TSimbolos.Add(ts47);
            TablaSimbolos ts48 = new TablaSimbolos("(", "", -0, -0, -0, 48, "Parametro", "Inicia Peticion de Parametro", "");
            TSimbolos.Add(ts48);
            TablaSimbolos ts49 = new TablaSimbolos(")", "", -0, -0, -0, 49, "Parametro", "Termina Peticion de Parametro", "");
            TSimbolos.Add(ts49);
            TablaSimbolos ts50 = new TablaSimbolos(",", "", -0, -0, -0, 50, "Concatenador", "Concatena Variables", "");
            TSimbolos.Add(ts50);
        }
        public List<TablaSimbolos> llamatabla()
        {
            return TSimbolos;
        }

        public void añadir_obj(TablaSimbolos Ts)
        {
            TSimbolos.Add(Ts);
        }

        public bool compararAL(string argsplit)
        {
            bool bandera = false;
            foreach (var palabra in TSimbolos)
            {
                if (palabra.simbolo == argsplit)
                {
                    bandera = true;
                    break;
                }
                else
                {
                    bandera = false;
                }
            }
            return bandera;
        }

        public bool revisar_duplicados()
        {
            bool flag = false;
            foreach (var sent1 in TSimbolos)
            {
                foreach (var sent2 in TSimbolos)
                {
                    if (sent1.ID == sent2.ID)
                    {
                        flag = true;
                    }
                }
            }
            return flag;
        }
        public void compararALsemantic()
        {

            foreach (var palabra in TSimbolos)
            {
                foreach (var palabra2 in TSimbolos)
                {
                    if (palabra.Simbolo == palabra2.Simbolo)
                    {
                        palabra2.TipoVar = palabra.TipoVar;
                       
                    }
                }
            }

        }

        public int compararALRef(string argsplit)
        {
            int id = 0;
            foreach (var palabra in TSimbolos)
            {
                if (palabra.simbolo == argsplit)
                {
                    id = palabra.id;
                    break;
                }
                else
                {
                    id = 0;
                }
            }
            return id;
        }

        public int contlineas()
        {
            int numid = 0;
            foreach (var nlinea in TSimbolos)
            {
                numid = numid + 1;
            }
            return numid - 1;
        }
    }
}

