using EasyTeb;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;

namespace plgExam
{
    public static class CustomDate
    {
        public static void AddNewTarikh(string codeFile, string tarikh)
        {
            string query = $@"
INSERT INTO [plgExamCustomDate] ([CodeFile],[CustomTarikh])
VALUES ('{codeFile}', '{tarikh}')
";

            DBConnect db = new DBConnect();
            db.Connect();
            string err = db.Script(query);
            db.DisConnect();
        }

        public static void RemoveTarikhById(string codeFile, string tarikhID)
        {
            string query = $@"
DELETE FROM [plgExamCustomDate] WHERE [id] = {tarikhID}
";
            string deletequery = "DELETE FROM [plgExam]" +
            $" WHERE [CodeFile] = {codeFile} AND [TarikhId] = {tarikhID} ";

            DBConnect db = new DBConnect();
            db.Connect();
            string err = db.Script(query);
            string err2 = db.Script(deletequery);
            db.DisConnect();
        }

        public static Dictionary<string, string> ListCustomTarikh(string getcodefile)
        {
            string model = $"SELECT [id], [CustomTarikh] FROM [plgExamCustomDate] WHERE [CodeFile] = {getcodefile} ";

            DBConnect db = new DBConnect();
            db.Connect();
            DataTable dt = db.Select(model);
            db.DisConnect();

            Dictionary<string, string> dic = new Dictionary<string, string>();

            DataTableReader reader = new DataTableReader(dt);
            while (reader.Read())
            {
                string key = reader["id"].ToString();
                string value = reader["CustomTarikh"].ToString();

                dic.Add(key, value);
            }

            return dic;
        }
    }
}
