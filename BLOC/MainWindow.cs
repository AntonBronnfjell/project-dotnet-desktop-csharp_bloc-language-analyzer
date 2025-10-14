using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.IO;

namespace BLOC
{
    public partial class Form1 : Form
    {
        int cantLineas = 0;
        string nomarchivox;
        ClsLexico tablasimbolos = new ClsLexico();
        ClsSintactico tablaerrorres = new ClsSintactico();
        public Form1()
        {
            InitializeComponent();
        }

        public void Salvar()
        {
            SaveFileDialog save = new SaveFileDialog();
            save.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*";
            save.FilterIndex = 2;
            save.RestoreDirectory = true;
            if (save.ShowDialog() == DialogResult.OK)
            {
                rtbBloc.SaveFile(save.FileName, RichTextBoxStreamType.PlainText);
            }
        }

        private void nuevoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (rtbBloc.Text != "")
            {
                switch (MessageBox.Show("Deshacerte del archivo?", "WARNING", MessageBoxButtons.YesNoCancel))
                {
                    case DialogResult.Yes:
                        rtbBloc.Clear();
                        break;
                    case DialogResult.No:
                        Salvar();
                        break;
                    case DialogResult.Cancel:
                        break;
                    default:
                        break;
                }
            }
            else
            {
                rtbBloc.Clear();
            }
        }

        private void abrirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            abrirarchivo();           
        }

        // Aqui se lee el archivo pero no puedo correr el programa correctamente si no abro un archivo de a huevo 
        public void leerarchivo(string nomarchivo)
        {
            StreamReader reader = new StreamReader(nomarchivo, System.Text.Encoding.Default);
            string texto;
            texto = reader.ReadToEnd();
            reader.Close();
            rtbBloc.Text = texto;
        }

        // Aqui es donde se abre el archivo 
        public void abrirarchivo()
        {
            try
            {
                OpenFileDialog ofd = new OpenFileDialog();
                ofd.ShowDialog();
                if (File.Exists(ofd.FileName))
                {
                    using (Stream stream = ofd.OpenFile())
                    {
                        leerarchivo(ofd.FileName);
                        nomarchivox = ofd.FileName;
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("El archivo no se abrio correctamente");
                tablaerrorres.addliste(2);
            }
        }

        // Aqui es donde mas causa problema, porque de ahuevo se necesita abrir un archivo  para que jale bien 
        // Deje un archivo de prueba para que cales que pedo 
        // El datagridview de abajo es donde marcan los errores, ese no es problema
        // El datagridview de la derecha es donde aparecen los simbolos, los primeros 50 simbolos son de la clase ClsLexico
        // Pero al final de eso 50 simbolos estan los tokens utilizados en el RICHTEXTBOX donde escribes, pero se bugea por 
        // todo ese pedo del archivo de texto 
        // Si te quieres mamar, utiliza el datagridview de la derecha solo para que aparezcan esos 50 simbolos
        // y agregas otro datagridview para que aparezcan los nuevos

        public void leer_archivo_al(string nomarchivo)
        {
            int contador_Ambitoi = 0;
            int contador_Ambitf = 0;
            int ambito = 0;
            try
            {
                StreamReader reader = new StreamReader(nomarchivo);
                
                string[] Palabras_Separadas;
                string read;
                int numero_de_lineas = 0;
                rtbBloc.Select(0, rtbBloc.SelectionStart);
                while (reader != null)
                {
                    numero_de_lineas = numero_de_lineas + 1;
                    read = reader.ReadLine();
                    if (reader.EndOfStream)
                    {
                        break;
                    }
                    else
                    {
                        Palabras_Separadas = read.Split(' ');
                        foreach (var palabra in Palabras_Separadas)
                        {
                            if (palabra == "{")
                            {
                                contador_Ambitoi = contador_Ambitoi + 1;
                            }
                            if (palabra == "}")
                            {
                                contador_Ambitf = contador_Ambitf + 1;
                            }
                            ambito = contador_Ambitoi;
                            if (tablasimbolos.compararAL(palabra.ToString()) && palabra != null)
                            {
                                TablaSimbolos objnuevo = new TablaSimbolos(palabra, "", numero_de_lineas, -0, ambito, tablasimbolos.compararALRef(palabra.ToString()), "Palabra Nueva", "Palabra que coincide con Tabla de simbolos", "");
                                tablasimbolos.añadir_obj(objnuevo);
                                rtbBloc.SelectionStart = rtbBloc.Find(palabra);
                            }
                            else
                            {
                                if (Regex.IsMatch(palabra, @"[a-zA-Z]") && palabra != null)
                                {
                                    TablaSimbolos objnuevo = new TablaSimbolos(palabra, "", numero_de_lineas, -0, ambito, tablasimbolos.contlineas() + 1, "Palabra Nueva", "Palabra que NO coincide con  Tabla de simbolos, pero no es error", "");
                                    tablasimbolos.añadir_obj(objnuevo);
                                }
                                else if (Regex.IsMatch(palabra, @"\d{1}|\d{2}|\d{3}|\d{4}|\d{5}") && palabra != null)
                                {
                                    TablaSimbolos objnuevo = new TablaSimbolos(palabra, palabra, numero_de_lineas, -0, ambito, tablasimbolos.contlineas() + 1, "Numero Nuevo", "Numero", "");
                                    tablasimbolos.añadir_obj(objnuevo);
                                    rtbBloc.SelectionStart = rtbBloc.Find(palabra);                                 
                                }
                                else
                                {
                                }
                            }
                        }
                    }
                    Palabras_Separadas = null;
                    cantLineas = numero_de_lineas;
                }
                if (contador_Ambitf != contador_Ambitoi)
                {
                    tablaerrorres.addliste(8);
                }
                reader.Close();
            }
            catch (ArgumentNullException)
            {

                MessageBox.Show("El Archivo no se Abrio Correctamente");

                tablaerrorres.addliste(2);
            }
            catch (Exception)
            {
                MessageBox.Show("Error");
            }
        }

        public void leer_archivo_manual(string codigo)
        {
            int contador_Ambitoi = 0;
            int contador_Ambitf = 0;
            int ambito = 0;
            try
            {
                string[] Palabras_Separadas;
                int numero_de_lineas = rtbBloc.Lines.Length;
                //rtbBloc.Select(0, rtbBloc.SelectionStart);
                Palabras_Separadas = codigo.Split(' ');
                foreach (var palabra in Palabras_Separadas)
                {
                    if (palabra == "{")
                    {
                        contador_Ambitoi = contador_Ambitoi + 1;
                    }
                    if (palabra == "}")
                    {
                        contador_Ambitf = contador_Ambitf + 1;
                    }
                    ambito = contador_Ambitoi;
                    if (tablasimbolos.compararAL(palabra.ToString()) && palabra != null)
                    {
                        TablaSimbolos objnuevo = new TablaSimbolos(palabra, "", numero_de_lineas, -0, ambito, tablasimbolos.compararALRef(palabra.ToString()), "Palabra Nueva", "Palabra que coincide con Tabla de simbolos", "");
                        tablasimbolos.añadir_obj(objnuevo);
                        //rtbBloc.SelectionStart = rtbBloc.Find(palabra);
                    }
                    else
                    {
                        if (Regex.IsMatch(palabra, @"[a-zA-Z]") && palabra != null)
                        {
                            TablaSimbolos objnuevo = new TablaSimbolos(palabra, "", numero_de_lineas, -0, ambito, tablasimbolos.contlineas() + 1, "Palabra Nueva", "Palabra que NO coincide con  Tabla de simbolos, pero no es error", "");
                            tablasimbolos.añadir_obj(objnuevo);
                        }
                        else if (Regex.IsMatch(palabra, @"\d{1}|\d{2}|\d{3}|\d{4}|\d{5}") && palabra != null)
                        {
                            TablaSimbolos objnuevo = new TablaSimbolos(palabra, palabra, numero_de_lineas, -0, ambito, tablasimbolos.contlineas() + 1, "Numero Nuevo", "Numero", "");
                            tablasimbolos.añadir_obj(objnuevo);
                            //rtbBloc.SelectionStart = rtbBloc.Find(palabra);
                        }
                        else
                        {
                        }
                    }
                }

                Palabras_Separadas = null;
                cantLineas = numero_de_lineas;

                if (contador_Ambitf != contador_Ambitoi)
                {
                    tablaerrorres.addliste(8);
                }
            }
            catch (ArgumentNullException)
            {

                MessageBox.Show("El Archivo no se Abrio Correctamente");

                tablaerrorres.addliste(2);
            }
            catch (Exception)
            {
                MessageBox.Show("Error");
            }
        }

        public string[] uneSentencias()
        {
            string sentencia = null;
            string[] sentencias = new string[cantLineas];
            int bandera = 0;
            string tipov = "";

            for (int i = 1; i < cantLineas; i++) 
            {
                foreach (var token in tablasimbolos.llamatabla())
                {
                    if (token.NumLinea == i && token != null)
                    {
                        if (bandera == 0 && Regex.IsMatch(token.Simbolo, @"(Int|INT|Double|Bool|String|Float|BOOL)$"))
                        {
                            token.TipoVar = token.Simbolo;
                            tipov = token.Simbolo;
                        }
                        if (bandera != 0)
                        {
                            sentencia = sentencia + " " + token.simbolo.ToString();
                            token.TipoVar = tipov;
                        }
                        else
                        {
                            sentencia = sentencia + token.simbolo.ToString();
                            bandera = 1;
                        }
                    }
                }
                sentencias[i] = sentencia;
                sentencia = null;
                bandera = 0;
                tipov = "";
            }

            return sentencias;
        }

        public void AnlzdrSntctc(string[] sentencias)
        {
            for (int i = 1; i < sentencias.Length; i++)
            {   
                if (sentencias[i] != null)
                {
                    if (Regex.IsMatch(sentencias[i], @"^Int|INT\s+[a-z](1,15)(\s+:\s+\d(0,32000))*;$"))
                    {
                        
                        string[] separanum;
                        separanum = sentencias[i].Split(' ');
                        try
                        {
                            int num;
                            num = int.Parse(separanum[3]);
                         
                        }
                        catch (FormatException e)
                        {
                            tablaerrorres.addliste(0, i);
                        }
                        catch (IndexOutOfRangeException e)
                        {
                            tablaerrorres.addliste(10, i);
                        
                        }
                    }
                    else if (Regex.IsMatch(sentencias[i], @"^Double|Float\s+[a-z](1,15)(\s+:\s+\d(0,32000))*;$"))
                    {
                     
                        string[] separanum;
                        separanum = sentencias[i].Split(' ');
                        try
                        {
                            double num;
                            num = double.Parse(separanum[3]);
                            
                        }
                        catch (FormatException e)
                        {
                            tablaerrorres.addliste(0, i);
                          
                        }
                        catch (IndexOutOfRangeException e)
                        {
                            tablaerrorres.addliste(10, i);
                         
                        }
                    }
                    else if (Regex.IsMatch(sentencias[i], @"^String\s+[a-z](1,15)(\s+:\s+[a-z](1,15)')*;$"))
                    {
                       
                    }
                    else if (Regex.IsMatch(sentencias[i], @"^Bool|BOOL\s+[a-z](1,15)(\s+:\s+(true|false))*;$"))
                    {
                                            
                        string[] separavar;
                        separavar = sentencias[i].Split(' ');
                        try
                        {
                            bool var;
                            var = bool.Parse(separavar[3]);
                      
                        }
                        catch (FormatException e)
                        {
                            
                            tablaerrorres.addliste(0, i);
                        }                 
                    }
                    else if (Regex.IsMatch(sentencias[i], @"<<*.*>>$"))
                    {
                      
                    }
                    else if (Regex.IsMatch(sentencias[i], @"[a-z]\s+:\s[a-z]|(\w)*\s\+\s(\w)*|\d(0,32000)*\s;$"))
                    {
                      
                        string tpv1 = "";
                        string tpv2 = "";
                        string tpv3 = "";
                        string[] separavar;
                        separavar = sentencias[i].Split(' ');
                        if (Regex.IsMatch(sentencias[i], @"[a-z]\s+:\s(\w)*\s\+\s(\w)*\s;$"))
                        {
                            foreach (var token in tablasimbolos.llamatabla())
                            {
                                if (token.Simbolo == separavar[0])
                                {
                                    tpv1 = token.TipoVar;
                                }
                                if (token.Simbolo == separavar[2])
                                {
                                    tpv2 = token.TipoVar;
                                }
                                if (token.Simbolo == separavar[4])
                                {
                                    tpv3 = token.TipoVar;
                                }
                            }
                            if (tpv1 == tpv2 && tpv2 == tpv3 && tpv1 != "")
                            {
                              
                            }
                        }
                        if (Regex.IsMatch(sentencias[i], @"[a-z]\s+:\s(\w)*\s\-\s(\w)*\s;$"))
                        {
                            foreach (var token in tablasimbolos.llamatabla())
                            {
                                if (token.Simbolo == separavar[0])
                                {
                                    tpv1 = token.TipoVar;
                                }
                                if (token.Simbolo == separavar[2])
                                {
                                    tpv2 = token.TipoVar;
                                }
                                if (token.Simbolo == separavar[4])
                                {
                                    tpv3 = token.TipoVar;
                                }
                            }
                            if (tpv1 == tpv2 && tpv2 == tpv3 && tpv1 != "")
                            {
                              
                            }
                        }
                        if (Regex.IsMatch(sentencias[i], @"[a-z]\s+:\s(\w)*\s\/\s(\w)*\s;$"))
                        {
                            foreach (var token in tablasimbolos.llamatabla())
                            {
                                if (token.Simbolo == separavar[0])
                                {
                                    tpv1 = token.TipoVar;
                                }
                                if (token.Simbolo == separavar[2])
                                {
                                    tpv2 = token.TipoVar;
                                }
                                if (token.Simbolo == separavar[4])
                                {
                                    tpv3 = token.TipoVar;
                                }

                            }
                            if (tpv1 == tpv2 && tpv2 == tpv3 && tpv1 != "")
                            {
                        
                            }
                        }
                        if (Regex.IsMatch(sentencias[i], @"[a-z]\s+:\s(\w)*\s\*\s(\w)*\s;$"))
                        {

                            foreach (var token in tablasimbolos.llamatabla())
                            {
                                if (token.Simbolo == separavar[0])
                                {
                                    tpv1 = token.TipoVar;
                                }
                                if (token.Simbolo == separavar[2])
                                {
                                    tpv2 = token.TipoVar;
                                }
                                if (token.Simbolo == separavar[4])
                                {
                                    tpv3 = token.TipoVar;
                                }
                            }
                            if (tpv1 == tpv2 && tpv2 == tpv3 && tpv1 != "")
                            {
                                
                            }
                        }
                    }
                    else if (Regex.IsMatch(sentencias[i], @"^{$"))
                    {
                        
                    }
                    else if (Regex.IsMatch(sentencias[i], @"^}$"))
                    {
                        
                    }
                    else if (Regex.IsMatch(sentencias[i], @"If\s\(\s+\w+\s(<|>|<=|>=|==|!=)\s\w+\s\)\s\{$"))
                    {
                        
                    }
                    else if (Regex.IsMatch(sentencias[i], @"Else If\s\(\s+\w+\s(<|>|<=|>=|==|!=)\s\w+\s\)\s\{$"))
                    {
                        
                    }
                    else if (Regex.IsMatch(sentencias[i], @"Else\s*\{$"))
                    {
                       
                    }
                    else if (Regex.IsMatch(sentencias[i], @"Switch\s\(\s\w+\s(<|>|<=|>=|==|!=)\s\w+\s\)\s\{$"))
                    {
                        
                    }
                    else if (Regex.IsMatch(sentencias[i], @"Case\s\(\s(\w+|\d+)\s\)\s{$"))
                    {
                        
                    }
                    else if (Regex.IsMatch(sentencias[i], @"Break\s;$"))
                    {
                        
                    }
                    else if (Regex.IsMatch(sentencias[i], @"While\s\(\s\w+\s(<|>|<=|>=|==|!=)\s\w+\s\)\s{$"))
                    {
                        
                    }
                    else if (Regex.IsMatch(sentencias[i], @"Show\s\(\s(\w*)|'\w*'\)\s;$"))
                    {
                       
                    }
                    else
                    {
                        if (sentencias[i] != null)
                        {
                            tablaerrorres.addliste(9, i);
                        }
                    }
                }
            }
        }

        private void btnAnalizar_Click(object sender, EventArgs e)
        {
            tablasimbolos.reinicialista();
            tablaerrorres.reinicialista();
            tablaerrorres.inicialestaE();
            tablasimbolos.inicialista();
            leer_archivo_al(nomarchivox);
            string[] sent = uneSentencias();
            tablasimbolos.compararALsemantic();
            if (tablasimbolos.revisar_duplicados())
            {
            }
            AnlzdrSntctc(sent);
            dataGridView1.DataSource = null;
            dataGridView2.DataSource = null;
            dataGridView2.DataSource = tablasimbolos.llamatabla();
            dataGridView1.DataSource = tablaerrorres.llamatablaE();
            System.Media.SystemSounds.Asterisk.Play();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            tablaerrorres.inicialestaE();
            tablasimbolos.inicialista();
            rtbBloc.Select();
            rtbBloc.DetectUrls = true;
        }

        private void rtbBloc_TextChanged(object sender, EventArgs e)
        {
            tablasimbolos.reinicialista();
            tablaerrorres.reinicialista();
            tablaerrorres.inicialestaE();
            tablasimbolos.inicialista();
            leer_archivo_manual(rtbBloc.Text);
            string[] sent = uneSentencias();
            tablasimbolos.compararALsemantic();
            if (tablasimbolos.revisar_duplicados())
            {
            }
            AnlzdrSntctc(sent);
            dataGridView1.DataSource = null;
            dataGridView2.DataSource = null;
            dataGridView2.DataSource = tablasimbolos.llamatabla();
            dataGridView1.DataSource = tablaerrorres.llamatablaE();
            //System.Media.SystemSounds.Asterisk.Play();
        }
    }
} 