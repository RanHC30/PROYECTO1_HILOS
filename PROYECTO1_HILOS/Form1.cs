using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PROYECTO1_HILOS
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        int procesosTerminados = 0;

        public class Empleado
        {
            public string Cedula { get; set; }
            public string Nombre { get; set; }
            public decimal Salario { get; set; }
        }

        //Leer TXT y convertir a lista de objetos Empleado
        private List<Empleado> LeerArchivo()
        {
            List<Empleado> lista = new List<Empleado>();

            string ruta = Path.Combine(Application.StartupPath, "SALARIOS.TXT");

            foreach (var linea in File.ReadAllLines(ruta))
            {
                Empleado emp = new Empleado();

                emp.Cedula = linea.Substring(0, 9).Trim();
                emp.Nombre = linea.Substring(9, 40).Trim();

                // 🔥 Tomar los últimos caracteres como salario
                string salarioTexto = linea.Substring(linea.Length - 12).Trim();
                emp.Salario = decimal.Parse(salarioTexto);

                lista.Add(emp);
            }

            return lista;
        }


        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void ActualizarEstado(string mensaje)
        {
            Invoke(new Action(() =>
            {
                procesosTerminados++;
                lblEstado.Text = mensaje + " (" + procesosTerminados + "/3)";

                if (procesosTerminados == 3)
                {
                    lblEstado.Text = "Carga completa ✔";
                }
            }));
        }

        //Hilos para cargar los DataGridView de forma simultánea

        private void CargarBajos()
        {
            Thread.Sleep(2000);
            var lista = LeerArchivo();

            Invoke(new Action(() =>
            {
                dgvBajos.DataSource = lista;
            }));

            ActualizarEstado("Todos cargados");
        }


        private void CargarAltos()
        {
            Thread.Sleep(2000);
            var lista = LeerArchivo();

            Invoke(new Action(() =>
            {
                dgvAltos.DataSource = lista;
            }));

            ActualizarEstado("Todos cargados");
        }


        private void CargarOriginal()
        {
            Thread.Sleep(2000);
            var lista = LeerArchivo();

            Invoke(new Action(() =>
            {
                dgvTodos.DataSource = lista;
            }));

            ActualizarEstado("Todos cargados");
        }


        private void btnCargar_Click(object sender, EventArgs e)
        {
           
            Thread t1 = new Thread(CargarOriginal);
            Thread t2 = new Thread(CargarAltos);
            Thread t3 = new Thread(CargarBajos);

            t1.Start();
            t2.Start();
            t3.Start();
        }

    
}//Final namespace

}//Final 
