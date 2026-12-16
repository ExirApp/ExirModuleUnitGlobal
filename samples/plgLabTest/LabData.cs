using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace plgExam
{
    public class LabData
    {
        public string TestName { get; set; }
        public string Value { get; set; }
        public string Date { get; set; }
        public string FormId { get; set; }

        public LabData(string testName, string value, string date, string formId)
        {
            TestName = testName;
            Value = value;
            Date = date;
            FormId = formId;
        }

    }
}
