using EasyTeb;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace plgExam
{
    public partial class frmLabSummary : Form
    {
        private string _codeFile;
        private string _whichGrid;
        private string _plgExamFixToAdmission;
        public frmLabSummary(string codefile,string plgExamFixToAdmission)
        {
            InitializeComponent();
            _codeFile = codefile;
            _plgExamFixToAdmission = plgExamFixToAdmission;
        }

        private void frmLabSummary_Load(object sender, EventArgs e)
        {
            PatientFile patientFile = new PatientFile(_codeFile);
            lblPatientName.Text = patientFile.FirstName + " - " + patientFile.LastName;
            btnGrid1_Click(sender, e);
        }

        private void bwLabLoader_DoWork(object sender, DoWorkEventArgs e)
        {
            Thread.Sleep(500);

            string query = $@"SELECT [plgExam].CodeFile, [FrmId], [ObjectId], [ValueId], [WhichId], Admission.Tarikh,
  (Admission.Tarikh + '  ' + CAST([WhichId] AS nvarchar(max))) AS [UniqueTarikh]
  FROM [plgExam]
  INNER JOIN Admission
  ON WhichId = Admission.id
  WHERE [plgExam].CodeFile = {_codeFile} AND FrmId = '{_whichGrid}'";

            if (_plgExamFixToAdmission == "0")
            {
                query = $@"
SELECT [plgExam].CodeFile, [FrmId], [ObjectId], [ValueId], [TarikhId], plgExamCustomDate.CustomTarikh,
(plgExamCustomDate.CustomTarikh + '  ' + CAST([TarikhId] AS nvarchar(max))) AS [UniqueTarikh]
FROM [plgExam]
INNER JOIN plgExamCustomDate
ON TarikhId = plgExamCustomDate.id
WHERE [plgExam].CodeFile = {_codeFile} AND FrmId = '{_whichGrid}'";
            }

            DBConnect db = new DBConnect();
            db.Connect();
            var dtFull = db.Select(query);

            db.DisConnect();


            // Create a DataTable
            DataTable FinalTable = new DataTable();

            DataView viewUniqueTarikh = new DataView(dtFull);
            DataTable dtUniqueTarikh = viewUniqueTarikh.ToTable(true, "UniqueTarikh");

            FinalTable.Columns.Add("Test", typeof(string));
            for (int i = 0; i < dtUniqueTarikh.Rows.Count; i++)
            {
                string uniqeTarikh = dtUniqueTarikh.Rows[i][0].ToString();
                FinalTable.Columns.Add(uniqeTarikh, typeof(string));
            }



            // List of LabData objects
            List<LabData> labDataList = new List<LabData>();

            DataTableReader reader = new DataTableReader(dtFull);
            while (reader.Read())
            {
                var ld = new LabData(
                    reader["ObjectId"].ToString(),
                    reader["ValueId"].ToString(),
                    reader["UniqueTarikh"].ToString(),
                    _whichGrid
                    );
                labDataList.Add(ld);
            }

            //// Dictionary to organize data by test name and date
            //Dictionary<string, Dictionary<string, string>> data = new Dictionary<string, Dictionary<string, string>>();

            //foreach (LabData labData in labDataList)
            //{
            //    if (!data.ContainsKey(labData.TestName))
            //        data[labData.TestName] = new Dictionary<string, string>();

            //    data[labData.TestName][labData.Date] = labData.Value;
            //}

            //// Populate the DataTable from the dictionary
            //foreach (var item in data)
            //{
            //    DataRow row = table.NewRow();
            //    row["Test"] = item.Key;
            //    item.Value.TryGetValue("1403/02/01", out string value0201);
            //    item.Value.TryGetValue("1403/05/01", out string value0501);
            //    item.Value.TryGetValue("1403/10/01", out string value1001);
            //    row["1403/02/01"] = value0201;
            //    row["1403/05/01"] = value0501;
            //    row["1403/10/01"] = value1001;
            //    table.Rows.Add(row);
            //}



            // Dictionary to organize data by test name and date
            Dictionary<string, Dictionary<string, List<string>>> data = new Dictionary<string, Dictionary<string, List<string>>>();

            foreach (LabData labData in labDataList)
            {
                if (!data.ContainsKey(labData.TestName))
                    data[labData.TestName] = new Dictionary<string, List<string>>();

                if (!data[labData.TestName].ContainsKey(labData.Date))
                    data[labData.TestName][labData.Date] = new List<string>();

                data[labData.TestName][labData.Date].Add(labData.Value);
            }

            // Populate the DataTable from the dictionary
            foreach (var item in data)
            {
                DataRow row = FinalTable.NewRow();
                row["Test"] = item.Key;
                foreach (var dateValues in item.Value)
                {
                    string concatenatedValues = string.Join(", ", dateValues.Value);
                    row[dateValues.Key] = concatenatedValues;
                }
                FinalTable.Rows.Add(row);
            }

            // Bind the DataTable to the DataGridView
            dataGridView1.Invoke(new Action(() =>
            {
                dataGridView1.DataSource = FinalTable;
            }));

            ColoringGrid();
        }

        private void btnGrid1_Click(object sender, EventArgs e)
        {
            _whichGrid = "plgExam1";
            if (!bwLabLoader.IsBusy)
            {
                bwLabLoader.RunWorkerAsync();
                //bwLabLoader_DoWork(null, null);
            }
        }

        private void btnGrid2_Click(object sender, EventArgs e)
        {
            _whichGrid = "plgExam2";
            if (!bwLabLoader.IsBusy)
            {
                bwLabLoader.RunWorkerAsync();
                //bwLabLoader_DoWork(null, null);
            }
        }

        private void ColoringGrid()
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                foreach (DataGridViewCell cell in row.Cells)
                {
                    if (cell.Value.ToString().Contains("*"))
                    {

                        dataGridView1.Invoke(new Action(() =>
                        {
                            cell.Style.BackColor = Color.Khaki;
                            //row.DefaultCellStyle.BackColor = Color.Khaki;
                        }));

                    }
                }
            }
        }
    }
}
