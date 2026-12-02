using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace COSMOS
{
    public partial class COSMOSUL : Form
    {
        public COSMOSUL()
        {
            InitializeComponent();
        }

        private void btnLogare_Click(object sender, EventArgs e)
        {
            if (txtEmail.Text == "ojti@csharp.ro" && txtParola.Text == "Ojti2024")
            {
                AlegeOptiunea f = new AlegeOptiunea();
                this.Hide();
                f.ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show("Ceva nu a mers bine, mai încercați!");
                txtEmail.Clear();
                txtParola.Clear();
            }

        }
    }
}
