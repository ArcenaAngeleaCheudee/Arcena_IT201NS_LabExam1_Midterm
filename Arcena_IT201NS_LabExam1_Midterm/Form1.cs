using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Arcena_IT201NS_LabExam1_Midterm
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {

        }

        private void jeePOSIncToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmExample2 child = new frmExample2();
            child.MdiParent = this;
            child.Show();

        }

        private void jeePOSOrderingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmExample2 child = new frmExample2();
            child.MdiParent = this;
            child.Show();

        }

        private void samplePOSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmExample1 child = new frmExample1();
            child.MdiParent = this;
            child.Show();

        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void jeePOSIncToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmPOSAdmin child = new frmPOSAdmin();
            child.MdiParent = this;
            child.Show();

        }

        private void jeePOSOrderingToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmOrderingAdmin child = new frmOrderingAdmin();
            child.MdiParent = this;
            child.Show();

        }

        private void tileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        private void tileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void cascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);

        }
    }
}
