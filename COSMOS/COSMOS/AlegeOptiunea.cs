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
    public partial class AlegeOptiunea : Form
    {
        public AlegeOptiunea()
        {
            InitializeComponent();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (rbMiscare.Checked == true)
            {
                MiscarePamantLuna f = new MiscarePamantLuna();
                this.Hide();
                f.ShowDialog();
                this.Show();
            }
            else if (rbSpaceWar.Checked == true)
            {
                SpaceWar f = new SpaceWar();
                this.Hide();
                f.ShowDialog();
                this.Show();
            }
            else
            {
                MessageBox.Show("Alege o optiune!");
            }

        }

        private void btnIesire_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
