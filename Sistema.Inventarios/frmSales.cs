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
    public partial class frmSales : Form
    {
        public frmSales()
        {
            InitializeComponent();
        }

        private void btnCollectSale_Click(object sender, EventArgs e)
        {
            frmMenu frmMenu = this.ParentForm as frmMenu;

            if(frmMenu != null)
            {
                frmCollectSale frmsales = new();
                frmsales.ShowDialog();  
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }
    }
}
