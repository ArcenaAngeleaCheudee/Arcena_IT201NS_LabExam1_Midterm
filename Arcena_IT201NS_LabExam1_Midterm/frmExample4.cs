using System;
using System.Drawing;
using System.Windows.Forms;

namespace Arcena_IT201NS_LabExam1_Midterm
{
    public class frmExample4 : Form
    {
        private Label lblInfo;

        public frmExample4()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.lblInfo = new Label();
            this.SuspendLayout();
          
            this.lblInfo.AutoSize = true;
            this.lblInfo.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));
            this.lblInfo.Location = new Point(12, 9);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new Size(240, 21);
            this.lblInfo.TabIndex = 0;
            
            
            this.ClientSize = new Size(480, 320);
            this.Controls.Add(this.lblInfo);
            this.Name = "frmExample4";
            this.Text = "Example 4";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
