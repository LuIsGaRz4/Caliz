using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sistema.Inventarios
{
    public partial class frmInventory : Form
    {
        public frmInventory()
        {
            InitializeComponent();

            ListUnitMeasurement();
        }

        private void ListUnitMeasurement()
        {
            cbUnitMeasurement.Items.Add("Seleccione una opción");

            cbUnitMeasurement.Items.Add("Centímetros");
            cbUnitMeasurement.Items.Add("Metros");
            cbUnitMeasurement.Items.Add("Gramos");
            cbUnitMeasurement.Items.Add("Kilogramos");
            cbUnitMeasurement.Items.Add("Cajas");
            cbUnitMeasurement.Items.Add("Unidades");
            cbUnitMeasurement.Items.Add("Docenas");
            cbUnitMeasurement.Items.Add("Frascos");
            cbUnitMeasurement.Items.Add("Caja");
            cbUnitMeasurement.Items.Add("Paquete");
            cbUnitMeasurement.Items.Add("Litros");
            cbUnitMeasurement.Items.Add("Mililitros");            
            cbUnitMeasurement.Items.Add("Metros");
            cbUnitMeasurement.Items.Add("Metros Cuadrados");
            cbUnitMeasurement.Items.Add("Metros Cúbicos");
            cbUnitMeasurement.Items.Add("Individual");
            cbUnitMeasurement.Items.Add("Matrimonial");
            cbUnitMeasurement.Items.Add("Queen Size");
            cbUnitMeasurement.Items.Add("King Size");
            cbUnitMeasurement.Items.Add("California King");
            cbUnitMeasurement.Items.Add("Otros");

            cbUnitMeasurement.SelectedIndex = 0;
        }
    }
}
