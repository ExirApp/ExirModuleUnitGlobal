namespace plgExam
{
    partial class userLabTest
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.plgExam1 = new System.Windows.Forms.DataGridView();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnAddCustomTarikh = new System.Windows.Forms.Button();
            this.cmbDestination = new System.Windows.Forms.ComboBox();
            this.btnFinal = new System.Windows.Forms.Button();
            this.label26 = new System.Windows.Forms.Label();
            this.btnShowSummary = new System.Windows.Forms.Button();
            this.btnEditExam = new System.Windows.Forms.Button();
            this.lblAge = new System.Windows.Forms.Label();
            this.lblLastName = new System.Windows.Forms.Label();
            this.lblFirstName = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.lstSummery = new System.Windows.Forms.ListBox();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.plgExam2 = new System.Windows.Forms.DataGridView();
            this.btnSave = new System.Windows.Forms.Button();
            this.timerFadeOK = new System.Windows.Forms.Timer(this.components);
            this.picOK = new System.Windows.Forms.PictureBox();
            this.btnRemoveCustomTarikh = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.plgExam1)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.plgExam2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picOK)).BeginInit();
            this.SuspendLayout();
            // 
            // plgExam1
            // 
            this.plgExam1.AllowUserToAddRows = false;
            this.plgExam1.AllowUserToDeleteRows = false;
            this.plgExam1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.plgExam1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.plgExam1.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.plgExam1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.plgExam1.Location = new System.Drawing.Point(4, 5);
            this.plgExam1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.plgExam1.Name = "plgExam1";
            this.plgExam1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.plgExam1.Size = new System.Drawing.Size(300, 514);
            this.plgExam1.TabIndex = 0;
            this.plgExam1.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridExam_CellEndEdit);
            this.plgExam1.RowPrePaint += new System.Windows.Forms.DataGridViewRowPrePaintEventHandler(this.plgExam_RowPrePaint);
            // 
            // groupBox2
            // 
            this.groupBox2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox2.Controls.Add(this.btnRemoveCustomTarikh);
            this.groupBox2.Controls.Add(this.btnAddCustomTarikh);
            this.groupBox2.Controls.Add(this.cmbDestination);
            this.groupBox2.Controls.Add(this.btnFinal);
            this.groupBox2.Controls.Add(this.label26);
            this.groupBox2.Controls.Add(this.btnShowSummary);
            this.groupBox2.Controls.Add(this.btnEditExam);
            this.groupBox2.Controls.Add(this.lblAge);
            this.groupBox2.Controls.Add(this.lblLastName);
            this.groupBox2.Controls.Add(this.lblFirstName);
            this.groupBox2.Controls.Add(this.label16);
            this.groupBox2.Controls.Add(this.label18);
            this.groupBox2.Controls.Add(this.label20);
            this.groupBox2.Controls.Add(this.lstSummery);
            this.groupBox2.Location = new System.Drawing.Point(639, 14);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox2.Size = new System.Drawing.Size(244, 570);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Summery Information";
            // 
            // btnAddCustomTarikh
            // 
            this.btnAddCustomTarikh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddCustomTarikh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(198)))), ((int)(((byte)(128)))));
            this.btnAddCustomTarikh.ForeColor = System.Drawing.Color.White;
            this.btnAddCustomTarikh.Location = new System.Drawing.Point(194, 357);
            this.btnAddCustomTarikh.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnAddCustomTarikh.Name = "btnAddCustomTarikh";
            this.btnAddCustomTarikh.Size = new System.Drawing.Size(44, 35);
            this.btnAddCustomTarikh.TabIndex = 59;
            this.btnAddCustomTarikh.Text = "+";
            this.btnAddCustomTarikh.UseVisualStyleBackColor = false;
            this.btnAddCustomTarikh.Visible = false;
            this.btnAddCustomTarikh.Click += new System.EventHandler(this.btnAddCustomTarikh_Click);
            // 
            // cmbDestination
            // 
            this.cmbDestination.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbDestination.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDestination.FormattingEnabled = true;
            this.cmbDestination.Location = new System.Drawing.Point(94, 216);
            this.cmbDestination.Name = "cmbDestination";
            this.cmbDestination.Size = new System.Drawing.Size(142, 30);
            this.cmbDestination.TabIndex = 58;
            // 
            // btnFinal
            // 
            this.btnFinal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFinal.BackColor = System.Drawing.Color.DarkViolet;
            this.btnFinal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFinal.ForeColor = System.Drawing.Color.White;
            this.btnFinal.Location = new System.Drawing.Point(6, 215);
            this.btnFinal.Name = "btnFinal";
            this.btnFinal.Size = new System.Drawing.Size(82, 29);
            this.btnFinal.TabIndex = 57;
            this.btnFinal.Text = "ثبت";
            this.btnFinal.UseVisualStyleBackColor = false;
            this.btnFinal.Click += new System.EventHandler(this.btnFinal_Click);
            // 
            // label26
            // 
            this.label26.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label26.AutoSize = true;
            this.label26.Location = new System.Drawing.Point(6, 364);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(95, 22);
            this.label26.TabIndex = 23;
            this.label26.Text = "Patient History";
            // 
            // btnShowSummary
            // 
            this.btnShowSummary.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnShowSummary.BackColor = System.Drawing.Color.White;
            this.btnShowSummary.BackgroundImage = global::plgExam.Properties.Resources.company_summary_icon_outline_style_vector;
            this.btnShowSummary.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnShowSummary.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnShowSummary.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowSummary.ForeColor = System.Drawing.Color.White;
            this.btnShowSummary.Location = new System.Drawing.Point(36, 265);
            this.btnShowSummary.Name = "btnShowSummary";
            this.btnShowSummary.Size = new System.Drawing.Size(79, 74);
            this.btnShowSummary.TabIndex = 3;
            this.btnShowSummary.UseVisualStyleBackColor = false;
            this.btnShowSummary.Click += new System.EventHandler(this.btnShowSummary_Click);
            // 
            // btnEditExam
            // 
            this.btnEditExam.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEditExam.BackColor = System.Drawing.Color.White;
            this.btnEditExam.BackgroundImage = global::plgExam.Properties.Resources.gears;
            this.btnEditExam.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnEditExam.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnEditExam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditExam.ForeColor = System.Drawing.Color.White;
            this.btnEditExam.Location = new System.Drawing.Point(138, 265);
            this.btnEditExam.Name = "btnEditExam";
            this.btnEditExam.Size = new System.Drawing.Size(79, 74);
            this.btnEditExam.TabIndex = 3;
            this.btnEditExam.UseVisualStyleBackColor = false;
            this.btnEditExam.Click += new System.EventHandler(this.btnEditExam_Click);
            // 
            // lblAge
            // 
            this.lblAge.AutoSize = true;
            this.lblAge.Location = new System.Drawing.Point(121, 100);
            this.lblAge.Name = "lblAge";
            this.lblAge.Size = new System.Drawing.Size(17, 22);
            this.lblAge.TabIndex = 23;
            this.lblAge.Text = "0";
            // 
            // lblLastName
            // 
            this.lblLastName.AutoSize = true;
            this.lblLastName.Location = new System.Drawing.Point(121, 65);
            this.lblLastName.Name = "lblLastName";
            this.lblLastName.Size = new System.Drawing.Size(17, 22);
            this.lblLastName.TabIndex = 23;
            this.lblLastName.Text = "0";
            // 
            // lblFirstName
            // 
            this.lblFirstName.AutoSize = true;
            this.lblFirstName.Location = new System.Drawing.Point(121, 30);
            this.lblFirstName.Name = "lblFirstName";
            this.lblFirstName.Size = new System.Drawing.Size(17, 22);
            this.lblFirstName.TabIndex = 23;
            this.lblFirstName.Text = "0";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(7, 100);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(33, 22);
            this.label16.TabIndex = 23;
            this.label16.Text = "Age";
            this.label16.Click += new System.EventHandler(this.label16_Click);
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(7, 65);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(73, 22);
            this.label18.TabIndex = 23;
            this.label18.Text = "Last Name";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(7, 30);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(74, 22);
            this.label20.TabIndex = 23;
            this.label20.Text = "First Name";
            // 
            // lstSummery
            // 
            this.lstSummery.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lstSummery.FormattingEnabled = true;
            this.lstSummery.IntegralHeight = false;
            this.lstSummery.ItemHeight = 22;
            this.lstSummery.Location = new System.Drawing.Point(6, 395);
            this.lstSummery.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.lstSummery.Name = "lstSummery";
            this.lstSummery.Size = new System.Drawing.Size(232, 167);
            this.lstSummery.TabIndex = 0;
            this.lstSummery.SelectedIndexChanged += new System.EventHandler(this.lstSummery_SelectedIndexChanged);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.plgExam1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.plgExam2, 1, 0);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 14);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(616, 524);
            this.tableLayoutPanel1.TabIndex = 4;
            // 
            // plgExam2
            // 
            this.plgExam2.AllowUserToAddRows = false;
            this.plgExam2.AllowUserToDeleteRows = false;
            this.plgExam2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.plgExam2.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.plgExam2.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.plgExam2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.plgExam2.Location = new System.Drawing.Point(312, 5);
            this.plgExam2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.plgExam2.Name = "plgExam2";
            this.plgExam2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.plgExam2.Size = new System.Drawing.Size(300, 514);
            this.plgExam2.TabIndex = 0;
            this.plgExam2.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridExam_CellEndEdit);
            this.plgExam2.RowPrePaint += new System.Windows.Forms.DataGridViewRowPrePaintEventHandler(this.plgExam_RowPrePaint);
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.BackColor = System.Drawing.Color.DarkViolet;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(145, 544);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(332, 34);
            this.btnSave.TabIndex = 3;
            this.btnSave.Text = "ذخیره";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // timerFadeOK
            // 
            this.timerFadeOK.Interval = 1000;
            this.timerFadeOK.Tick += new System.EventHandler(this.timerFadeOK_Tick);
            // 
            // picOK
            // 
            this.picOK.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.picOK.Image = global::plgExam.Properties.Resources.loader;
            this.picOK.Location = new System.Drawing.Point(483, 544);
            this.picOK.Name = "picOK";
            this.picOK.Size = new System.Drawing.Size(39, 34);
            this.picOK.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picOK.TabIndex = 5;
            this.picOK.TabStop = false;
            this.picOK.Visible = false;
            // 
            // btnRemoveCustomTarikh
            // 
            this.btnRemoveCustomTarikh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRemoveCustomTarikh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(67)))), ((int)(((byte)(53)))));
            this.btnRemoveCustomTarikh.ForeColor = System.Drawing.Color.White;
            this.btnRemoveCustomTarikh.Location = new System.Drawing.Point(144, 357);
            this.btnRemoveCustomTarikh.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnRemoveCustomTarikh.Name = "btnRemoveCustomTarikh";
            this.btnRemoveCustomTarikh.Size = new System.Drawing.Size(44, 35);
            this.btnRemoveCustomTarikh.TabIndex = 59;
            this.btnRemoveCustomTarikh.Text = "--";
            this.btnRemoveCustomTarikh.UseVisualStyleBackColor = false;
            this.btnRemoveCustomTarikh.Visible = false;
            this.btnRemoveCustomTarikh.Click += new System.EventHandler(this.btnRemoveCustomTarikh_Click);
            // 
            // userLabTest
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.Controls.Add(this.picOK);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.groupBox2);
            this.Font = new System.Drawing.Font("IRANYekan", 9.749999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "userLabTest";
            this.Size = new System.Drawing.Size(898, 602);
            this.Load += new System.EventHandler(this.userExam_Load);
            ((System.ComponentModel.ISupportInitialize)(this.plgExam1)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.plgExam2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picOK)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView plgExam1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.Label lblAge;
        private System.Windows.Forms.Label lblLastName;
        private System.Windows.Forms.Label lblFirstName;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.ListBox lstSummery;
        private System.Windows.Forms.Button btnEditExam;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.DataGridView plgExam2;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.ComboBox cmbDestination;
        private System.Windows.Forms.Button btnFinal;
        private System.Windows.Forms.PictureBox picOK;
        private System.Windows.Forms.Timer timerFadeOK;
        private System.Windows.Forms.Button btnShowSummary;
        private System.Windows.Forms.Button btnAddCustomTarikh;
        private System.Windows.Forms.Button btnRemoveCustomTarikh;
    }
}
