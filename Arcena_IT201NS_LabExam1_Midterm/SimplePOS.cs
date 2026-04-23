using System;
using System.Drawing;
using System.Windows.Forms;

namespace Arcena_IT201NS_LabExam1_Midterm
{
    public class frmExample1 : Form
    {
        private Label lblInfo;

        public frmExample1()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.lblInfo = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblInfo
            // 
            this.lblInfo.AutoSize = true;
            this.lblInfo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInfo.Location = new System.Drawing.Point(12, 9);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(0, 28);
            this.lblInfo.TabIndex = 0;
            // 
            // frmExample1
            // 
            this.ClientSize = new System.Drawing.Size(871, 594);
            this.Controls.Add(this.lblInfo);
            this.Name = "frmExample1";
            this.Text = "Sample POS";
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
