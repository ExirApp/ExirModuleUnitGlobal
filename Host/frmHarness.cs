using System;
using System.Drawing;
using System.Windows.Forms;
using PluginManager;

namespace ExirModuleUnitGlobal
{
    public partial class frmHarness : Form
    {
        private PluginInterface _currentPlugin;
        private UserControl _currentView;

        public frmHarness()
        {
            InitializeComponent();
            Text = "Exir Module Unit Global — harness";
            lblExirPath.Text = "Exir: " + ExirEnvironment.InstallPath;
            cmbModule.SelectedIndex = 0;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadSelectedModule(runTesting: true);
        }

        private void cmbModule_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadSelectedModule(runTesting: false);
        }

        private void LoadSelectedModule(bool runTesting)
        {
            try
            {
                if (_currentView != null)
                {
                    panelHost.Controls.Remove(_currentView);
                    _currentView.Dispose();
                    _currentView = null;
                }

                _currentPlugin = CreatePlugin(cmbModule.SelectedIndex);
                if (_currentPlugin == null)
                    return;

                if (!string.IsNullOrWhiteSpace(_currentPlugin.DatabaseTable))
                {
                    var db = new EasyTeb.DBConnect();
                    db.Connect();
                    db.Script(_currentPlugin.DatabaseTable, withoutTimeOut: true);
                    db.DisConnect();
                }

                _currentView = _currentPlugin.Showing();
                _currentView.Dock = DockStyle.Fill;
                panelHost.Controls.Add(_currentView);

                if (runTesting)
                    _currentPlugin.Testing();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to load module:\n\n" + ex.Message,
                    "Harness error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private static PluginInterface CreatePlugin(int index)
        {
            switch (index)
            {
                case 0:
                    return new plgExam.Specific();
                case 1:
                    return new plgEndocrineGrowthChart.Specific();
                default:
                    return null;
            }
        }
    }
}
