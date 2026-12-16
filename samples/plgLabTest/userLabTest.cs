using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using EasyTeb;
using System.Threading;
using System.Drawing.Imaging;

namespace plgExam
{
    public partial class userLabTest : UserControl
    {
        string codeFile = "";
        string idAdmission = "";
        string autoSave = "";
        string plgExamFixToAdmission = "1";
        public userLabTest()
        {
            InitializeComponent();
            if (Timing.GetSetting("plgExamDirectionGrid1") == "LTR")
                plgExam1.RightToLeft = RightToLeft.No;
            else
                plgExam1.RightToLeft = RightToLeft.Yes;
            if (Timing.GetSetting("plgExamDirectionGrid2") == "LTR")
                plgExam2.RightToLeft = RightToLeft.No;
            else
                plgExam2.RightToLeft = RightToLeft.Yes;

            autoSave = Timing.GetSetting("plgExamAutoSave");
            if (autoSave == "1")
            {
                btnSave.BackColor = Color.LightGray;
                btnSave.Enabled = false;
            }
            else
            {
                btnSave.BackColor = Color.DarkViolet;
                btnSave.Enabled = true;
            }
        }

        private void ClearAll()
        {
            codeFile = "";
            idAdmission = "";

            lblFirstName.Text = "0";
            lblLastName.Text = "0";
            lblAge.Text = "0";

            lstSummery.DataSource = null;
            plgExam1.DataSource = null;
            plgExam2.DataSource = null;
        }

        private void AddDestination()
        {
            if (cmbDestination.DataSource == null)
            {
                Dictionary<string, string> data = new Dictionary<string, string>();
                data.Add("اتمام", "Finished");
                data.Add("ارجاع به معالج", "SendToDoctor");
                data.Add("ارجاع به تست تکمیلی", "SendToTest");
                data.Add("ارجاع به خارج مجموعه", "SendToExit");
                data.Add("ارجاع به دستیار اول", "SendToDastyar1");
                data.Add("ارجاع به دستیار دوم", "SendToDastyar2");

                cmbDestination.DataSource = new BindingSource(data, null);
                cmbDestination.DisplayMember = "Key";
                cmbDestination.ValueMember = "Value";

                cmbDestination.Text = Timing.GetSetting("plgPenLastDestination");

            }
        }

        public void userExam_Load(object sender, EventArgs e)
        {
            ClearAll();
            try
            {
                codeFile = ParentForm.Controls.Find("txtSearchCodeFile", true)[0].Text;
                try { idAdmission = ParentForm.Controls.Find("txtSearchAdmission", true)[0].Text; } catch { }

                if (codeFile != "")
                {
                    AddDestination();

                    PatientFile pf = new PatientFile(codeFile);
                    if (!string.IsNullOrEmpty(pf.id))
                    {
                        lblFirstName.Text = pf.FirstName;
                        lblLastName.Text = pf.LastName;
                        lblAge.Text = EasyTeb.Timing.CalculateAge(pf.Birthday);
                    }


                    plgExamFixToAdmission = Timing.GetSetting("plgExamFixToAdmission");

                    Dictionary<string, string> dic;

                    if (plgExamFixToAdmission == "" || plgExamFixToAdmission == "1")
                    {
                        btnAddCustomTarikh.Visible = false;
                        btnRemoveCustomTarikh.Visible = false;
                        dic = EasyTeb.SearchEngine.ListAdmission(codeFile);

                        if (dic.Count != 0)
                        {
                            lstSummery.SelectedIndexChanged -= lstSummery_SelectedIndexChanged;
                            lstSummery.DataSource = new BindingSource(dic, null);
                            lstSummery.DisplayMember = "Value";
                            lstSummery.ValueMember = "Key";
                            lstSummery.SelectedIndex = -1;
                            lstSummery.SelectedIndexChanged += lstSummery_SelectedIndexChanged;

                            try
                            {
                                if (idAdmission.Trim() != "")
                                    lstSummery.SelectedValue = idAdmission;
                                else
                                    lstSummery.SelectedIndex = 0;
                            }
                            catch { }
                        }
                    }
                    else
                    {
                        btnAddCustomTarikh.Visible = true;
                        btnRemoveCustomTarikh.Visible = true;
                        RefreshCustomDate();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "plgExam");
            }
        }

        private void RefreshCustomDate()
        {
            Dictionary<string, string> dic;
            btnAddCustomTarikh.Visible = true;
            btnRemoveCustomTarikh.Visible = true;
            dic = CustomDate.ListCustomTarikh(codeFile);


            if (dic.Count != 0)
            {
                lstSummery.SelectedIndexChanged -= lstSummery_SelectedIndexChanged;
                lstSummery.DataSource = new BindingSource(dic, null);
                lstSummery.DisplayMember = "Value";
                lstSummery.ValueMember = "Key";
                lstSummery.SelectedIndex = -1;
                lstSummery.SelectedIndexChanged += lstSummery_SelectedIndexChanged;

                try
                {
                    if (idAdmission.Trim() != "")
                        lstSummery.SelectedValue = idAdmission;
                    else
                        lstSummery.SelectedIndex = 0;
                }
                catch { }
            }
        }

        private void lstSummery_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstSummery.SelectedIndex != -1)
            {
                idAdmission = lstSummery.SelectedValue.ToString();

                if (plgExamFixToAdmission == "" || plgExamFixToAdmission == "1")
                {
                    Thread tr = new Thread(new ParameterizedThreadStart(LoadGridView));
                    tr.Start(new string[] { codeFile, idAdmission });
                }
                else
                {
                    Thread tr = new Thread(new ParameterizedThreadStart(LoadGridView));
                    tr.Start(new string[] { codeFile, idAdmission });
                }
            }
            else
            {
                ClearAll();
            }
        }

        private void LoadGridView(object cfia)
        {
            string[] loaded = (string[])cfia;
            string cf = loaded[0];
            string ia = loaded[1];

            Thread.Sleep(300);
            string gridstatic = Timing.GetSetting("plgExamGrid1");
            string grid2static = Timing.GetSetting("plgExamGrid2");
            DataTable dt = new DataTable();
            dt.Columns.Add("عنوان");
            dt.Columns.Add("مقدار");
            DataTable dt2 = new DataTable();
            dt2.Columns.Add("عنوان");
            dt2.Columns.Add("مقدار");
            CacheData(cf, ia);
            foreach (string s in gridstatic.Split(','))
            {
                if (s.Trim() != "")
                {
                    //string d = GetCellData(cf, ia, s, "plgExam1");
                    string d = GetCellDataFromCache(s, "plgExam1");
                    dt.Rows.Add(s, d);
                }
            }
            foreach (string s in grid2static.Split(','))
            {
                if (s.Trim() != "")
                {
                    //string d = GetCellData(cf, ia, s, "plgExam2");
                    string d = GetCellDataFromCache(s, "plgExam2");
                    dt2.Rows.Add(s, d);
                }
            }
            plgExam1.Invoke((Action)delegate
            {
                plgExam1.DataSource = dt;
            });
            plgExam2.Invoke((Action)delegate
            {
                plgExam2.DataSource = dt2;
            });
        }

        private void SaveAllGridView(string cf, string ia)
        {
            ClearStoreData(cf, ia, "plgExam1");
            for (int i = 0; i < plgExam1.Rows.Count; i++)
            {
                string obj = plgExam1.Rows[i].Cells[0].Value.ToString().Replace(",", " ");
                string val = plgExam1.Rows[i].Cells[1].Value.ToString().Replace(",", " ");
                SetCellData(cf, ia, obj, "plgExam1", val, false);
            }

            ClearStoreData(cf, ia, "plgExam2");
            for (int i = 0; i < plgExam2.Rows.Count; i++)
            {
                string obj = plgExam2.Rows[i].Cells[0].Value.ToString().Replace(",", " ");
                string val = plgExam2.Rows[i].Cells[1].Value.ToString().Replace(",", " ");
                SetCellData(cf, ia, obj, "plgExam2", val, false);
            }
        }

        private void SetCellData(string cf, string ia, string objectid, string frmid, string valueid, bool replaceInFastMode)
        {
            DBConnect db = new DBConnect();
            db.Connect();

            string deleteScript = "DELETE FROM [plgExam] WHERE [CodeFile] = '{0}'" +
                " AND [FrmId] = '{1}' AND [ObjectId] = N'{2}' AND [WhichId] = '{3}'";
            string insertScript = "INSERT INTO [plgExam] ([CodeFile],[FrmId],[ObjectId],[ValueId],[WhichId])" +
                " VALUES ('{0}', '{1}', N'{2}', N'{3}', '{4}') ";

            string deleteQuery = string.Format(deleteScript, cf, frmid, objectid, ia);
            string insertQuery = string.Format(insertScript, cf, frmid, objectid, valueid, ia);

            if (plgExamFixToAdmission == "0")
            {
                deleteQuery = $"DELETE FROM [plgExam] WHERE [CodeFile] = '{cf}'" +
                $" AND [FrmId] = '{frmid}' AND [ObjectId] = N'{objectid}' AND [TarikhId] = '{ia}'";
                insertQuery = "INSERT INTO [plgExam] ([CodeFile],[FrmId],[ObjectId],[ValueId],[TarikhId])" +
                $" VALUES ('{cf}', '{frmid}', N'{objectid}', N'{valueid}', '{ia}') ";
            }


            string err;
            if (replaceInFastMode)
                err = db.Script(deleteQuery);

            err = db.Script(insertQuery);

            db.DisConnect();
        }

        DataTable dtCache;
        private void CacheData(string cf, string ia)
        {
            string script = "SELECT [FrmId],[ObjectId],[ValueId] FROM [plgExam]" +
                " WHERE [CodeFile] LIKE '{0}' AND [WhichId] LIKE '{1}' ";
            string query = string.Format(script, cf, ia);

            if (plgExamFixToAdmission == "0")
            {
                query = $@"
SELECT [FrmId],[ObjectId],[ValueId] 
FROM [plgExam]
INNER JOIN [plgExamCustomDate] ON [plgExam].TarikhId = [plgExamCustomDate].id
    WHERE [plgExam].[CodeFile] = {cf} AND [plgExamCustomDate].id = {ia}
";
            }

            DBConnect db = new DBConnect();
            db.Connect();

            dtCache = db.Select(query);

            db.DisConnect();
        }
        private string GetCellDataFromCache(string objectid, string frmid)
        {
            DataRow[] drc = dtCache.Select("ObjectId LIKE '" + objectid + "' AND [FrmId] LIKE '" + frmid + "'");
            if (drc.Length != 0)
                return drc[0]["ValueId"].ToString();
            else
                return "";
        }


        private void ClearStoreData(string cf, string ia, string frmid)
        {
            string deletescript = "DELETE FROM [plgExam]" +
                " WHERE [CodeFile] LIKE '{0}' AND [WhichId] LIKE '{1}' AND [FrmId] LIKE '{2}'";
            string deletequery = string.Format(deletescript, cf, ia, frmid);
            if (plgExamFixToAdmission == "0")
            {
                deletequery = "DELETE FROM [plgExam]" +
                $" WHERE [CodeFile] LIKE '{cf}' AND [TarikhId] LIKE '{ia}' AND [FrmId] LIKE '{frmid}'";
            }

            DBConnect db = new DBConnect();

            db.Connect();
            db.Script(deletequery);
            db.DisConnect();
        }

        private void gridExam_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (autoSave == "1")
            {
                //SaveAllGridView(codeFile, idAdmission);
                DataGridView gg = ((DataGridView)sender);
                string gridName = gg.Name;
                int i = e.RowIndex;
                string obj = gg.Rows[i].Cells[0].Value.ToString().Replace(",", " ");
                string val = gg.Rows[i].Cells[1].Value.ToString().Replace(",", " ");
                SetCellData(codeFile, idAdmission, obj, gridName, val, true);
                OK();
            }
        }

        private void btnEditExam_Click(object sender, EventArgs e)
        {
            frmEditExam frm = new frmEditExam();
            frm.ShowDialog();

            autoSave = Timing.GetSetting("plgExamAutoSave");
            if (autoSave == "1")
            {
                btnSave.BackColor = Color.LightGray;
                btnSave.Enabled = false;
            }
            else
            {
                btnSave.BackColor = Color.DarkViolet;
                btnSave.Enabled = true;
            }
            userExam_Load(null, null);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveAllGridView(codeFile, idAdmission);
            OK();
        }

        private void btnFinal_Click(object sender, EventArgs e)
        {
            try
            {
                string maghsad = cmbDestination.SelectedValue.ToString();
                Timing.SetSetting("plgPenLastDestination", maghsad);
                EasyTeb.Admission a = new EasyTeb.Admission(codeFile, idAdmission);
                a.SendToGoal(maghsad);
                ((TabControl)(ParentForm.Controls.Find("tabMain", true)[0])).SelectedIndex = 0;
            }
            catch { }
        }

        private void OK()
        {
            picOK.Image = plgExam.Properties.Resources.loader;
            timerFadeOK.Enabled = false;
            timerFadeOK.Enabled = true;
            picOK.Visible = true;
        }

        private void timerFadeOK_Tick(object sender, EventArgs e)
        {
            timerFadeOK.Enabled = false;
            picOK.Visible = false;
        }

        private void label16_Click(object sender, EventArgs e)
        {
            //OK();
        }

        private void btnShowSummary_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(codeFile))
            {
                frmLabSummary frm = new frmLabSummary(codeFile, plgExamFixToAdmission);
                frm.Show(this);
            }
        }

        private void plgExam_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            var mygrid = (DataGridView)sender;
            string valueOfRow = mygrid.Rows[e.RowIndex].Cells[1].Value.ToString();
            if (valueOfRow.Contains("*") || valueOfRow.Contains("-") || valueOfRow.Contains("+"))
            {
                mygrid.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.Khaki;
                mygrid.Rows[e.RowIndex].DefaultCellStyle.Font = new Font(this.Font, FontStyle.Bold);
            }
            else if (mygrid.Rows[e.RowIndex].DefaultCellStyle.BackColor == Color.Khaki)
            {
                mygrid.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.White;
                mygrid.Rows[e.RowIndex].DefaultCellStyle.Font = this.Font;
            }
        }

        private void btnAddCustomTarikh_Click(object sender, EventArgs e)
        {
            frmOTP frm = new frmOTP("تاریخ آزمایش", Timing.NowTarikh, false);
            frm.ShowDialog(this);

            string customTarikh = frm.otp;

            if (customTarikh != "")
            {
                CustomDate.AddNewTarikh(codeFile, customTarikh);
                PluginManager.Alert.ShowSuccess("تاریخ جدید ایجاد شد");
                RefreshCustomDate();
            }
        }

        private void btnRemoveCustomTarikh_Click(object sender, EventArgs e)
        {
            if (lstSummery.SelectedIndex != -1)
            {
                string tarikhID = lstSummery.SelectedValue.ToString();
                CustomDate.RemoveTarikhById(codeFile, tarikhID);
                PluginManager.Alert.ShowInfo("تاریخ موردنظر حذف گردید");
                RefreshCustomDate();
            }
        }
    }
}
