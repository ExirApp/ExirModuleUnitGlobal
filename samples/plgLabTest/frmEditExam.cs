using EasyTeb;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace plgExam
{
    public partial class frmEditExam : Form
    {
        public frmEditExam()
        {
            InitializeComponent(); cmbExamWhich.SelectedIndex = 0;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (lstExamOne.SelectedIndex != -1)
            {
                lstExamOne.Items.RemoveAt(lstExamOne.SelectedIndex);
                Timing.SetSetting("plgExam" + cmbExamWhich.Text, ListToSting(lstExamOne));
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtExam.Text != "")
            {
                lstExamOne.Items.Add(txtExam.Text);
                Timing.SetSetting("plgExam" + cmbExamWhich.Text, ListToSting(lstExamOne));
                MessageBox.Show("عنوان مورد نظر با موفقیت در لیست گروه ذخیره گردید", "Success x:3589", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtExam.Text = "";
                txtExam.Focus();
            }
            else
            {
                txtExam.Focus();
                MessageBox.Show("لطفا مقدار مناسب وارد نمایید.", "Error x:3588", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private string ListToSting(ListBox mylst)
        {
            string final = "";
            foreach (object itm in mylst.Items)
            {
                final += (string)itm + ",";
            }

            return final;
        }

        private void frmEditExam_Load(object sender, EventArgs e)
        {
            string gridstatic = Timing.GetSetting("plgExam" + cmbExamWhich.Text);
            lstExamOne.Items.Clear();
            foreach (string s in gridstatic.Split(','))
            {
                if (s.Trim() != "")
                lstExamOne.Items.Add(s);
            }

            if (Timing.GetSetting("plgExamAutoSave") == "1")
                rbtnAutoSave.Checked = true;

            if (Timing.GetSetting("plgExamFixToAdmission") == "0")
                rbtnFixToManual.Checked = true;

            txtPlgName.Text = Timing.GetSetting("plgLabTestName");
        }

        private void cmbExamWhich_SelectedIndexChanged(object sender, EventArgs e)
        {
            frmEditExam_Load(null, null);
        }

        private void txtExam_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Return)
                this.SelectNextControl((Control)sender, true, true, true, true);
            else if (e.KeyCode == Keys.Escape)
                this.Close();
        }

        private void btnUp_Click(object sender, EventArgs e)
        {
            int indexItem = lstExamOne.SelectedIndex;
            string textItem = lstExamOne.Text;
            if (indexItem != -1 && indexItem > 0)
            {
                lstExamOne.Items.RemoveAt(indexItem);
                lstExamOne.Items.Insert(indexItem -1, textItem);
                Timing.SetSetting("plgExam" + cmbExamWhich.Text, ListToSting(lstExamOne));
            }
        }

        private void btnDown_Click(object sender, EventArgs e)
        {
            int indexItem = lstExamOne.SelectedIndex;
            string textItem = lstExamOne.Text;
            if (indexItem != -1 && indexItem < lstExamOne.Items.Count - 1)
            {
                lstExamOne.Items.RemoveAt(indexItem);
                lstExamOne.Items.Insert(indexItem + 1, textItem);
                Timing.SetSetting("plgExam" + cmbExamWhich.Text, ListToSting(lstExamOne));
            }
        }

        private void btnRTL_Click(object sender, EventArgs e)
        {
            Timing.SetSetting("plgExamDirection" + cmbExamWhich.Text, "RTL");
        }

        private void btnLTR_Click(object sender, EventArgs e)
        {
            Timing.SetSetting("plgExamDirection" + cmbExamWhich.Text, "LTR");
        }

        private void lstExamOne_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                btnDelete_Click(sender, e);
            }
            else if (e.KeyCode == Keys.OemMinus || e.KeyCode == Keys.F8)
            {
                btnUp_Click(sender, e);
            }
            else if (e.KeyCode == Keys.Oemplus || e.KeyCode == Keys.F9 || e.KeyCode == Keys.Add)
            {
                btnDown_Click(sender, e);
            }
        }

        private void lstExamOne_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void btnModuleName_Click(object sender, EventArgs e)
        {
            Timing.SetSetting("plgLabTestName", txtPlgName.Text);
            MessageBox.Show("عنوان جدید ماژول تنظیم شد");
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnSaveSetting_Click(object sender, EventArgs e)
        {
            if (rbtnAutoSave.Checked)
            {
                Timing.SetSetting("plgExamAutoSave", "1");
            }
            else
            {
                Timing.SetSetting("plgExamAutoSave", "0");
            }

            if (rbtnFixToAdmission.Checked)
            {
                Timing.SetSetting("plgExamFixToAdmission", "1");
            }
            else
            {
                Timing.SetSetting("plgExamFixToAdmission", "0");
            }

            Timing.SetSetting("plgLabTestName", txtPlgName.Text);

            MessageBox.Show("تنظیمات ماژول آزمایشات با موفقیت ذخیره گردید");
            this.Close();
        }
    }
}
