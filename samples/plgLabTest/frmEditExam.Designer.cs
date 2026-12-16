namespace plgExam
{
    partial class frmEditExam
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lstExamOne = new System.Windows.Forms.ListBox();
            this.txtExam = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.cmbExamWhich = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnUp = new System.Windows.Forms.Button();
            this.btnDown = new System.Windows.Forms.Button();
            this.btnRTL = new System.Windows.Forms.Button();
            this.btnLTR = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.rbtnManualSave = new System.Windows.Forms.RadioButton();
            this.rbtnAutoSave = new System.Windows.Forms.RadioButton();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.label4 = new System.Windows.Forms.Label();
            this.txtPlgName = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.btnSaveSetting = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.rbtnFixToManual = new System.Windows.Forms.RadioButton();
            this.rbtnFixToAdmission = new System.Windows.Forms.RadioButton();
            this.statusStrip1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // lstExamOne
            // 
            this.lstExamOne.FormattingEnabled = true;
            this.lstExamOne.IntegralHeight = false;
            this.lstExamOne.ItemHeight = 20;
            this.lstExamOne.Location = new System.Drawing.Point(13, 63);
            this.lstExamOne.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.lstExamOne.Name = "lstExamOne";
            this.lstExamOne.Size = new System.Drawing.Size(287, 270);
            this.lstExamOne.TabIndex = 0;
            this.lstExamOne.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.lstExamOne_KeyPress);
            this.lstExamOne.KeyUp += new System.Windows.Forms.KeyEventHandler(this.lstExamOne_KeyUp);
            // 
            // txtExam
            // 
            this.txtExam.Location = new System.Drawing.Point(106, 14);
            this.txtExam.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtExam.Name = "txtExam";
            this.txtExam.Size = new System.Drawing.Size(139, 27);
            this.txtExam.TabIndex = 1;
            this.txtExam.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtExam_KeyDown);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(253, 17);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(47, 20);
            this.label1.TabIndex = 2;
            this.label1.Text = "نام آیتم";
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(198)))), ((int)(((byte)(128)))));
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(13, 10);
            this.btnAdd.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(44, 35);
            this.btnAdd.TabIndex = 3;
            this.btnAdd.Text = "+";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(0)))), ((int)(((byte)(84)))));
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(13, 343);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(124, 32);
            this.btnDelete.TabIndex = 4;
            this.btnDelete.Text = "حذف آیتم";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // cmbExamWhich
            // 
            this.cmbExamWhich.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbExamWhich.FormattingEnabled = true;
            this.cmbExamWhich.Items.AddRange(new object[] {
            "Grid1",
            "Grid2"});
            this.cmbExamWhich.Location = new System.Drawing.Point(404, 29);
            this.cmbExamWhich.Name = "cmbExamWhich";
            this.cmbExamWhich.Size = new System.Drawing.Size(159, 28);
            this.cmbExamWhich.TabIndex = 5;
            this.cmbExamWhich.SelectedIndexChanged += new System.EventHandler(this.cmbExamWhich_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(570, 32);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(90, 20);
            this.label2.TabIndex = 2;
            this.label2.Text = "انتخاب لیست";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnUp
            // 
            this.btnUp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(115)))), ((int)(((byte)(232)))));
            this.btnUp.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.btnUp.ForeColor = System.Drawing.Color.White;
            this.btnUp.Location = new System.Drawing.Point(144, 341);
            this.btnUp.Name = "btnUp";
            this.btnUp.Size = new System.Drawing.Size(75, 34);
            this.btnUp.TabIndex = 6;
            this.btnUp.Text = "↑";
            this.btnUp.UseVisualStyleBackColor = false;
            this.btnUp.Click += new System.EventHandler(this.btnUp_Click);
            // 
            // btnDown
            // 
            this.btnDown.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(115)))), ((int)(((byte)(232)))));
            this.btnDown.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.btnDown.ForeColor = System.Drawing.Color.White;
            this.btnDown.Location = new System.Drawing.Point(225, 341);
            this.btnDown.Name = "btnDown";
            this.btnDown.Size = new System.Drawing.Size(75, 34);
            this.btnDown.TabIndex = 6;
            this.btnDown.Text = "↓";
            this.btnDown.UseVisualStyleBackColor = false;
            this.btnDown.Click += new System.EventHandler(this.btnDown_Click);
            // 
            // btnRTL
            // 
            this.btnRTL.Location = new System.Drawing.Point(488, 63);
            this.btnRTL.Name = "btnRTL";
            this.btnRTL.Size = new System.Drawing.Size(75, 30);
            this.btnRTL.TabIndex = 7;
            this.btnRTL.Text = "RTL";
            this.btnRTL.UseVisualStyleBackColor = true;
            this.btnRTL.Click += new System.EventHandler(this.btnRTL_Click);
            // 
            // btnLTR
            // 
            this.btnLTR.Location = new System.Drawing.Point(404, 63);
            this.btnLTR.Name = "btnLTR";
            this.btnLTR.Size = new System.Drawing.Size(75, 30);
            this.btnLTR.TabIndex = 7;
            this.btnLTR.Text = "LTR";
            this.btnLTR.UseVisualStyleBackColor = true;
            this.btnLTR.Click += new System.EventHandler(this.btnLTR_Click);
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(570, 227);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(90, 20);
            this.label3.TabIndex = 2;
            this.label3.Text = "ذخیره اتوماتیک";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // rbtnManualSave
            // 
            this.rbtnManualSave.AutoSize = true;
            this.rbtnManualSave.Checked = true;
            this.rbtnManualSave.Location = new System.Drawing.Point(3, 5);
            this.rbtnManualSave.Name = "rbtnManualSave";
            this.rbtnManualSave.Size = new System.Drawing.Size(54, 24);
            this.rbtnManualSave.TabIndex = 8;
            this.rbtnManualSave.TabStop = true;
            this.rbtnManualSave.Text = "نباشد";
            this.rbtnManualSave.UseVisualStyleBackColor = true;
            // 
            // rbtnAutoSave
            // 
            this.rbtnAutoSave.AutoSize = true;
            this.rbtnAutoSave.Location = new System.Drawing.Point(106, 5);
            this.rbtnAutoSave.Name = "rbtnAutoSave";
            this.rbtnAutoSave.Size = new System.Drawing.Size(50, 24);
            this.rbtnAutoSave.TabIndex = 8;
            this.rbtnAutoSave.Text = "باشد";
            this.rbtnAutoSave.UseVisualStyleBackColor = true;
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1});
            this.statusStrip1.Location = new System.Drawing.Point(0, 466);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(673, 22);
            this.statusStrip1.TabIndex = 9;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(190, 17);
            this.toolStripStatusLabel1.Text = "Shorcuts:   + or F9 | - or F8  | Delete";
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(570, 148);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(90, 20);
            this.label4.TabIndex = 2;
            this.label4.Text = "عنوان ماژول";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtPlgName
            // 
            this.txtPlgName.Location = new System.Drawing.Point(404, 145);
            this.txtPlgName.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtPlgName.Name = "txtPlgName";
            this.txtPlgName.Size = new System.Drawing.Size(159, 27);
            this.txtPlgName.TabIndex = 1;
            this.txtPlgName.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtExam_KeyDown);
            // 
            // label5
            // 
            this.label5.Location = new System.Drawing.Point(570, 284);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(90, 20);
            this.label5.TabIndex = 2;
            this.label5.Text = "متصل به پذیرش";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label5.Click += new System.EventHandler(this.label3_Click);
            // 
            // btnSaveSetting
            // 
            this.btnSaveSetting.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(198)))), ((int)(((byte)(128)))));
            this.btnSaveSetting.ForeColor = System.Drawing.Color.White;
            this.btnSaveSetting.Location = new System.Drawing.Point(192, 402);
            this.btnSaveSetting.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnSaveSetting.Name = "btnSaveSetting";
            this.btnSaveSetting.Size = new System.Drawing.Size(287, 35);
            this.btnSaveSetting.TabIndex = 3;
            this.btnSaveSetting.Text = "ذخیره";
            this.btnSaveSetting.UseVisualStyleBackColor = false;
            this.btnSaveSetting.Click += new System.EventHandler(this.btnSaveSetting_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.rbtnManualSave);
            this.panel1.Controls.Add(this.rbtnAutoSave);
            this.panel1.Location = new System.Drawing.Point(404, 220);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(159, 32);
            this.panel1.TabIndex = 10;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.rbtnFixToManual);
            this.panel2.Controls.Add(this.rbtnFixToAdmission);
            this.panel2.Location = new System.Drawing.Point(404, 278);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(159, 32);
            this.panel2.TabIndex = 11;
            // 
            // rbtnFixToManual
            // 
            this.rbtnFixToManual.AutoSize = true;
            this.rbtnFixToManual.Location = new System.Drawing.Point(3, 5);
            this.rbtnFixToManual.Name = "rbtnFixToManual";
            this.rbtnFixToManual.Size = new System.Drawing.Size(54, 24);
            this.rbtnFixToManual.TabIndex = 8;
            this.rbtnFixToManual.Text = "نباشد";
            this.rbtnFixToManual.UseVisualStyleBackColor = true;
            // 
            // rbtnFixToAdmission
            // 
            this.rbtnFixToAdmission.AutoSize = true;
            this.rbtnFixToAdmission.Checked = true;
            this.rbtnFixToAdmission.Location = new System.Drawing.Point(106, 5);
            this.rbtnFixToAdmission.Name = "rbtnFixToAdmission";
            this.rbtnFixToAdmission.Size = new System.Drawing.Size(50, 24);
            this.rbtnFixToAdmission.TabIndex = 8;
            this.rbtnFixToAdmission.TabStop = true;
            this.rbtnFixToAdmission.Text = "باشد";
            this.rbtnFixToAdmission.UseVisualStyleBackColor = true;
            // 
            // frmEditExam
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(673, 488);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.btnLTR);
            this.Controls.Add(this.btnRTL);
            this.Controls.Add(this.btnDown);
            this.Controls.Add(this.btnUp);
            this.Controls.Add(this.cmbExamWhich);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnSaveSetting);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtPlgName);
            this.Controls.Add(this.txtExam);
            this.Controls.Add(this.lstExamOne);
            this.Font = new System.Drawing.Font("B Yekan", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "frmEditExam";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "تنظیمات چک لیست";
            this.Load += new System.EventHandler(this.frmEditExam_Load);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox lstExamOne;
        private System.Windows.Forms.TextBox txtExam;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.ComboBox cmbExamWhich;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnUp;
        private System.Windows.Forms.Button btnDown;
        private System.Windows.Forms.Button btnRTL;
        private System.Windows.Forms.Button btnLTR;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.RadioButton rbtnManualSave;
        private System.Windows.Forms.RadioButton rbtnAutoSave;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtPlgName;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnSaveSetting;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.RadioButton rbtnFixToManual;
        private System.Windows.Forms.RadioButton rbtnFixToAdmission;
    }
}