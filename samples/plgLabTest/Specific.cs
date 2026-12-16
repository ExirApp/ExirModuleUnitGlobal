using EasyTeb;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace plgExam
{
    public class Specific : PluginManager.PluginInterface
    {
        public int TabOrder => 10;
        public bool TabHidden => false;

        userLabTest user = new userLabTest();
        public UserControl Showing()
        {
            return user;
        }

        public string PersianName
        {
            get
            {
                //Load from general Setting file staticData
                string s = Timing.GetSetting("plgLabTestName");

                if (string.IsNullOrEmpty(s))
                {
                    return "آزمایشات";
                }
                else
                {
                    return s;
                }
            }
        }

        public string TabName
        {
            get
            {
                return "tabExam";
            }
        }

        public string DatabaseTable
        {
            get
            {
                string query =
@"IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[plgExam]') AND type in (N'U'))
 BEGIN
  CREATE TABLE [dbo].[plgExam](
	[CodeFile] [int] NOT NULL,
	[FrmId] [nvarchar](max) NULL,
	[ObjectId] [nvarchar](max) NULL,
	[ValueId] [nvarchar](max) NULL,
	[WhichId] [int] NULL,
	[TarikhId] [int] NULL
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

INSERT INTO [dbo].[Setting] ([SettingKey], [SettingValue], [IsBacked], [BackId], [isDel]) VALUES (N'plgExamGrid1', N'RBC,WBC,Hb,Plt,RDW,MCV,MCH,U/A,U/C,Blood culture,', NULL, NULL, NULL);
INSERT INTO [dbo].[Setting] ([SettingKey], [SettingValue], [IsBacked], [BackId], [isDel]) VALUES (N'plgExamGrid2', N'ALT,AST,ALP,Hbs Ag,Hbs Ab,HIV,', NULL, NULL, NULL);

 END


IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[plgExamCustomDate]') AND type in (N'U'))
 BEGIN
  CREATE TABLE [dbo].[plgExamCustomDate](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[CodeFile] [int] NOT NULL,
	[CustomTarikh] [nvarchar](max) NULL
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

 END


";
                return query;
            }
        }

        public void Testing()
        {
            user.userExam_Load(null, null);
        }

        public void Invoke1(object obj)
        {
            throw new NotImplementedException();
        }
    }
}
