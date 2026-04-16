using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BUMANGLAG_IT202WM_LABACT2_MIDTERM
{
    public partial class HospitalDashboard : Form
    {
        public HospitalDashboard()
        {
            InitializeComponent();
            this.Text = "Hospital Management System";
            this.WindowState = FormWindowState.Maximized;
        }

        private void OpenPatientForm()
        {
            PatientForm pf = new PatientForm();
            pf.MdiParent = this;
            pf.Show();
        }

        private void OpenDoctorForm()
        {
            DoctorForm df = new DoctorForm();
            df.MdiParent = this;
            df.Show();
        }

        private void OpenBillingForm()
        {
            BillingForm bf = new BillingForm();
            bf.MdiParent = this;
            bf.Show();
        }

        // MenuStrip Events
        private void newPatientToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenPatientForm();
        }

        private void newDoctorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenDoctorForm();
        }

        private void newBillingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenBillingForm();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // Window Layout Events
        private void cascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }

        private void tileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void tileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        // ToolStrip Events
        private void tsbPatient_Click(object sender, EventArgs e)
        {
            OpenPatientForm();
        }

        private void tsbDoctor_Click(object sender, EventArgs e)
        {
            OpenDoctorForm();
        }

        private void tsbBilling_Click(object sender, EventArgs e)
        {
            OpenBillingForm();
        }

        private void tsbArrangeWindows_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }

        // ContextMenuStrip Events
        private void openPatientFormToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenPatientForm();
        }

        private void openDoctorFormToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenDoctorForm();
        }

        private void closeAllWindowsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form child in this.MdiChildren)
            {
                child.Close();
            }
        }
    }
}