using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace plgEndocrineGrowthChart
{
    public class Specific : PluginManager.PluginInterface
    {
        public int TabOrder => 10;
        public bool TabHidden => false;

        userEndocrineGrowthChart user = new userEndocrineGrowthChart();
        public UserControl Showing()
        {
            return user;
        }

        public string PersianName
        {
            get
            {
                return "منحنی رشد بزرگسالان";
            }
        }

        public string TabName
        {
            get
            {
                return "tabEndocrineGrowthChart";
            }
        }

        public string DatabaseTable
        {
            get
            {
                string query =
@"";
                return query;
            }
        }

        public void Testing()
        {
            user.userEndocrineGrowthChart_Load(null, null);
        }

        public void Invoke1(object obj)
        {
            throw new NotImplementedException();
        }
    }

}
