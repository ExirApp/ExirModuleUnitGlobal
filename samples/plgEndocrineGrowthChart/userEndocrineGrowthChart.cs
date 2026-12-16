using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using EasyTeb;

namespace plgEndocrineGrowthChart
{
    public partial class userEndocrineGrowthChart : UserControl
    {
        string codefile = "";


        double PixelPerMonthX = 2.4083;
        double PixelPerKilogramY = -5.422;
        double PixelPerCentimeterY = -5.43;
        int PixelStartYGhad = 1151;
        int PixelStartYVazn = 961;
        int PixelStartX = 35;


        public userEndocrineGrowthChart()
        {
            InitializeComponent();
        }

        private void ClearAll()
        {
            codefile = "";
            lblFirstName.Text = "0";
            lblLastName.Text = "0";
            lblAge.Text = "0";
            txtHeight.Text = "";
            txtWeight.Text = "";

            picChart.Image = null;

            lstSummery.DataSource = null;
        }

        private Point GetPointGhad(int Ruz, double Ghad)
        {
            double calculatedX;
            double calculatedY;
            double ruzdarsal = (double)Ruz / (double)365;

            calculatedX = ruzdarsal * 12 * PixelPerMonthX;
            calculatedY = Ghad * PixelPerCentimeterY;

            Point final = new Point(Convert.ToInt32((calculatedX + PixelStartX)), Convert.ToInt32(calculatedY + PixelStartYGhad));
            return final;
        }
        private Point GetPointVazn(int Ruz, double Vazn)
        {
            Vazn--;
            double calculatedX;
            double calculatedY;
            double ruzdarsal = (double)Ruz / (double)365;

            calculatedX = ruzdarsal * 12 * PixelPerMonthX;
            calculatedY = Vazn * PixelPerKilogramY;

            Point final = new Point(Convert.ToInt32((calculatedX + PixelStartX)), Convert.ToInt32(calculatedY + PixelStartYVazn));
            return final;
        }

        public void userEndocrineGrowthChart_Load(object sender, EventArgs e)
        {
            //try
            //{
            ClearAll();
            codefile = ParentForm.Controls.Find("txtSearchCodeFile", true)[0].Text;

            if (codefile.Trim() != "")
            {
                PatientFile pf = new PatientFile(codefile);
                string birthday = pf.Birthday;
                string gender = pf.Gender;
                if (!string.IsNullOrEmpty(pf.id))
                {
                    lblFirstName.Text = pf.FirstName;
                    lblLastName.Text = pf.LastName;
                    lblAge.Text = EasyTeb.Timing.CalculateAge(birthday);
                }

                Dictionary<string, string> dic = EasyTeb.SearchEngine.ListAdmission(codefile);

                if (dic.Count != 0)
                {
                    lstSummery.SelectedIndexChanged -= lstSummery_SelectedIndexChanged;
                    lstSummery.DataSource = new BindingSource(dic, null);
                    lstSummery.DisplayMember = "Value";
                    lstSummery.ValueMember = "Key";
                    lstSummery.SelectedIndex = -1;
                    lstSummery.SelectedIndexChanged += lstSummery_SelectedIndexChanged;
                }


                Dictionary<int, double> dicGhad = new Dictionary<int, double>();
                Dictionary<int, double> dicVazn = new Dictionary<int, double>();
                List<string> admissionsList = new List<string>(dic.Keys);
                for (int i = 0; i < admissionsList.Count; i++)
                {
                    double ghad = 0;
                    double vazn = 0;
                    Admission admiss = new Admission(codefile, admissionsList[i]);
                    string tarikh = admiss.tarikh.Trim();
                    double.TryParse(admiss._Height.Trim(), out ghad);
                    double.TryParse(admiss._Weight.Trim(), out vazn);
                    int totaldays = Timing.CalculateTotalDays(birthday, tarikh);
                    if (ghad != 0 && totaldays != 0)
                    {
                        if (!dicGhad.ContainsKey(totaldays))
                            dicGhad.Add(totaldays, ghad); // add new entry
                        else
                            dicGhad[totaldays] = ghad; // update entry value
                    }
                    if (vazn != 0 && totaldays != 0)
                    {
                        if (!dicVazn.ContainsKey(totaldays))
                            dicVazn.Add(totaldays, vazn); // add new entry
                        else
                            dicVazn[totaldays] = vazn; // update entry value
                    }
                }

                DrawCharts(dicGhad, dicVazn, gender);
            }
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.Message, "userGrowthChart");
            //}
        }


        Bitmap bmp;
        private void DrawCharts(Dictionary<int, double> dicGhad, Dictionary<int, double> dicVazn, string gender)
        {
            if (gender == "پسر" || gender == "مذکر" || gender == "مرد" || gender == "آقا" || gender == "اقا" || gender == "+" || gender == "")
                bmp = new Bitmap(Properties.Resources.EndocrineMale);
            else
                bmp = new Bitmap(Properties.Resources.EndocrineGirl);

            Graphics g = Graphics.FromImage(bmp);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;




            List<Point> lstGhad = new List<Point>();
            Dictionary<int, double>.KeyCollection ghadkeys = dicGhad.Keys;
            foreach (int getruz in ghadkeys)
            {
                double getghad;
                dicGhad.TryGetValue(getruz, out getghad);
                lstGhad.Add(GetPointGhad(getruz, getghad));
            }

            List<Point> lstVazn = new List<Point>();
            Dictionary<int, double>.KeyCollection vaznkeys = dicVazn.Keys;
            foreach (int getruz in vaznkeys)
            {
                double getvazn;
                dicVazn.TryGetValue(getruz, out getvazn);
                lstVazn.Add(GetPointVazn(getruz, getvazn));
            }

            foreach (Point point in lstGhad)
                g.FillEllipse(Brushes.Black, point.X - 4, point.Y - 4, 8, 8);
            if (lstGhad.Count > 1)
                g.DrawCurve(new Pen(Brushes.Red, 3), lstGhad.ToArray());

            foreach (Point point in lstVazn)
                g.FillEllipse(Brushes.Black, point.X - 4, point.Y - 4, 8, 8);
            if (lstVazn.Count > 1)
                g.DrawCurve(new Pen(Brushes.Red, 3), lstVazn.ToArray());

            picChart.Image = bmp;
        }

        private void btnSaveWeight_Click(object sender, EventArgs e)
        {
            if (lstSummery.SelectedIndex != -1)
            {
                Admission admiss = new Admission(codefile, lstSummery.SelectedValue.ToString());
                admiss._Weight = txtWeight.Text.Trim();
                admiss._Height = txtHeight.Text.Trim();
                admiss.updaterow(lstSummery.SelectedValue.ToString());
                MessageBox.Show("مقدار وزن و قد جدید ذخیره شد.", "Success x:2341", MessageBoxButtons.OK, MessageBoxIcon.Information);
                userEndocrineGrowthChart_Load(null, null);
            }
        }

        private void lstSummery_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstSummery.SelectedIndex != -1)
            {
                Admission admiss = new Admission(codefile, lstSummery.SelectedValue.ToString());
                txtWeight.Text = admiss._Weight;
                txtHeight.Text = admiss._Height;
                txtWeight.Enabled = true;
                txtHeight.Enabled = true;
            }
            else
            {
                txtWeight.Text = "";
                txtHeight.Text = "";
                txtWeight.Enabled = false;
                txtHeight.Enabled = false;
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (codefile != "")
            {
                EasyTeb.ExporterClass ex = new ExporterClass();
                ex.PrintImages(lblFirstName.Text + " " + lblLastName.Text, bmp);
            }
        }
    }
}
