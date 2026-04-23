using System;
using System.Drawing;
using System.Windows.Forms;

namespace Arcena_IT201NS_LabExam1_Midterm
{
    public class frmOrderingAdmin : Form
    {
        private Label lblInfo;

        public frmOrderingAdmin()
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
            // frmOrderingAdmin
            // 
            this.ClientSize = new System.Drawing.Size(917, 619);
            this.Controls.Add(this.lblInfo);
            this.Name = "frmOrderingAdmin";
            this.Text = "Ordering Administration";
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
