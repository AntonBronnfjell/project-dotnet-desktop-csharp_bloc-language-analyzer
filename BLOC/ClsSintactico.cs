using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLOC
{
    class ClsSintactico
    {
        public List<TablaErrores> TErrores = new List<TablaErrores>();
        public List<TablaErrores> TErroresed = new List<TablaErrores>();
        public ClsSintactico()
        {

        }
        public List<TablaErrores> TablaErrores
        {
            get { return TErrores; }
            set { TErrores = value; }
        }
        public void reinicialista()
        {
            TErrores.Clear();
            TErroresed.Clear();
        }
        public void inicialestaE()
        {
            TablaErrores te = new TablaErrores(0, "Valor Invalido", "Escriba valor aceptable", "Valor Diferente al aceptable");
            TErrores.Add(te);
            TablaErrores te1 = new TablaErrores(1, "Se Espera Valor", "Escriba un Valor ", "Falta un valor despues de algo");
            TErrores.Add(te1);
            TablaErrores te2 = new TablaErrores(2, "Error al Abrir", "Checar el archivo o direccion", "Error al Abrir Archivo Seleccionado");
            TErrores.Add(te2);
            TablaErrores te3 = new TablaErrores(3, "Error Aritmetico", "Revise la operación ", "Excepciones Producidas Durante Operaciones Aritméticas");
            TErrores.Add(te3);
            TablaErrores te4 = new TablaErrores(4, "Error Dividir por Cero ", "Seleccione algo mas que no sea 0", "Incongruencia en Divicion");
            TErrores.Add(te4);
            TablaErrores te5 = new TablaErrores(5, "Error de Conversion", "Verifique los tipos de variables", "Algo salio mal al convertir");
            TErrores.Add(te5);
            TablaErrores te6 = new TablaErrores(6, "Error Referencia Nula", "Revise que esta dando un valor a la variable", "Puede que un objeto sea de valor null.");
            TErrores.Add(te6);
            TablaErrores te7 = new TablaErrores(7, "Error de Desbordamiento", "Asegure el tamaño del Resultado ", "Sucede cuando una operación aritmética  produce un desbordamiento.");
            TErrores.Add(te7);
            TablaErrores te8 = new TablaErrores(8, "Error de Ambito", "Asegure que las llaves '{' tengan su contraparte '}' ", "Se produce cuando hay alguna llave sin cerrar, ambito incompleto");
            TErrores.Add(te8);
            TablaErrores te9 = new TablaErrores(9, "Sintax desconocida", "Asegurese que la sintaxis sea correcta ", "Se produce cuando se desconoce la sintaxis de la sentencia");
            TErrores.Add(te9);
            TablaErrores te10 = new TablaErrores(10, "Sintax ERROR", "Asegurese que la sintaxis sea correcta", "Se produce cuando la sintaxis contiene algun error");
            TErrores.Add(te10);
        }
        public List<TablaErrores> llamatablaE()
        {
            return TErroresed;
        }
        public void addliste(int id, int nl)
        {
            foreach (var error in TErrores)
            {
                if (error.Id == id)
                {
                    TablaErrores er = new TablaErrores();
                    er.Descripcion = error.Descripcion;
                    er.Solucion = error.Solucion;
                    er.Error = error.Error;
                    er.NumerodeLinea = nl;
                    TErroresed.Add(er);
                }
            }
        }
        public void addliste(int id)
        {
            foreach (var error in TErrores)
            {
                if (error.Id == id)
                {
                    TablaErrores er = new TablaErrores();
                    er.Descripcion = error.Descripcion;
                    er.Solucion = error.Solucion;
                    er.Id = error.Id;
                    TErroresed.Add(er);
                }
            }
        }
    }
}

