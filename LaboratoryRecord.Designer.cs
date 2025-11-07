namespace USERS_WINDOW
{
    partial class LaboratoryRecord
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LaboratoryRecord));
            btn_record_back = new FlowLayoutPanel();
            dgv_laboratoryrecord = new DataGridView();
            txt_record_search = new TextBox();
            lbl_record_patientname = new Label();
            btn_record_printreport = new Panel();
            lbl_record_room = new Label();
            lbl_record_doctorname = new Label();
            lbl_record_specialty = new Label();
            cb_record = new ComboBox();
            btn_record_assigntest = new Panel();
            btn_record_complete = new Panel();
            ((System.ComponentModel.ISupportInitialize)dgv_laboratoryrecord).BeginInit();
            SuspendLayout();
            // 
            // btn_record_back
            // 
            btn_record_back.BackColor = Color.Transparent;
            btn_record_back.Location = new Point(1538, 912);
            btn_record_back.Name = "btn_record_back";
            btn_record_back.Size = new Size(231, 64);
            btn_record_back.TabIndex = 2;
            btn_record_back.Click += btn_record_back_Click;
            // 
            // dgv_laboratoryrecord
            // 
            dgv_laboratoryrecord.AllowUserToAddRows = false;
            dgv_laboratoryrecord.AllowUserToDeleteRows = false;
            dgv_laboratoryrecord.BackgroundColor = Color.White;
            dgv_laboratoryrecord.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_laboratoryrecord.Location = new Point(209, 524);
            dgv_laboratoryrecord.Name = "dgv_laboratoryrecord";
            dgv_laboratoryrecord.ReadOnly = true;
            dgv_laboratoryrecord.RowHeadersWidth = 62;
            dgv_laboratoryrecord.Size = new Size(1496, 308);
            dgv_laboratoryrecord.TabIndex = 3;
            // 
            // txt_record_search
            // 
            txt_record_search.BorderStyle = BorderStyle.None;
            txt_record_search.Location = new Point(224, 431);
            txt_record_search.Multiline = true;
            txt_record_search.Name = "txt_record_search";
            txt_record_search.Size = new Size(991, 65);
            txt_record_search.TabIndex = 4;
            txt_record_search.KeyDown += txt_record_search_KeyDown;
            // 
            // lbl_record_patientname
            // 
            lbl_record_patientname.AutoSize = true;
            lbl_record_patientname.BackColor = Color.White;
            lbl_record_patientname.Font = new Font("Century Gothic", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_record_patientname.ForeColor = Color.MidnightBlue;
            lbl_record_patientname.Location = new Point(635, 231);
            lbl_record_patientname.Name = "lbl_record_patientname";
            lbl_record_patientname.Size = new Size(140, 47);
            lbl_record_patientname.TabIndex = 5;
            lbl_record_patientname.Text = "label1";
            // 
            // btn_record_printreport
            // 
            btn_record_printreport.BackColor = Color.Transparent;
            btn_record_printreport.Location = new Point(140, 918);
            btn_record_printreport.Name = "btn_record_printreport";
            btn_record_printreport.Size = new Size(589, 58);
            btn_record_printreport.TabIndex = 7;
            btn_record_printreport.Click += btn_record_printreport_Click;
            // 
            // lbl_record_room
            // 
            lbl_record_room.AutoSize = true;
            lbl_record_room.BackColor = Color.White;
            lbl_record_room.Font = new Font("Century Gothic", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_record_room.Location = new Point(429, 278);
            lbl_record_room.Name = "lbl_record_room";
            lbl_record_room.Size = new Size(99, 34);
            lbl_record_room.TabIndex = 8;
            lbl_record_room.Text = "label1";
            // 
            // lbl_record_doctorname
            // 
            lbl_record_doctorname.AutoSize = true;
            lbl_record_doctorname.BackColor = Color.White;
            lbl_record_doctorname.Font = new Font("Century Gothic", 20F, FontStyle.Bold);
            lbl_record_doctorname.ForeColor = Color.MidnightBlue;
            lbl_record_doctorname.Location = new Point(1421, 231);
            lbl_record_doctorname.Name = "lbl_record_doctorname";
            lbl_record_doctorname.Size = new Size(140, 47);
            lbl_record_doctorname.TabIndex = 9;
            lbl_record_doctorname.Text = "label1";
            // 
            // lbl_record_specialty
            // 
            lbl_record_specialty.AutoSize = true;
            lbl_record_specialty.BackColor = Color.White;
            lbl_record_specialty.Font = new Font("Century Gothic", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_record_specialty.ForeColor = Color.Black;
            lbl_record_specialty.Location = new Point(1120, 277);
            lbl_record_specialty.Name = "lbl_record_specialty";
            lbl_record_specialty.Size = new Size(113, 38);
            lbl_record_specialty.TabIndex = 10;
            lbl_record_specialty.Text = "label1";
            // 
            // cb_record
            // 
            cb_record.BackColor = Color.White;
            cb_record.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_record.Font = new Font("Century Gothic", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cb_record.FormattingEnabled = true;
            cb_record.Location = new Point(1371, 449);
            cb_record.Name = "cb_record";
            cb_record.Size = new Size(332, 47);
            cb_record.TabIndex = 11;
            // 
            // btn_record_assigntest
            // 
            btn_record_assigntest.BackColor = Color.Transparent;
            btn_record_assigntest.Location = new Point(767, 912);
            btn_record_assigntest.Name = "btn_record_assigntest";
            btn_record_assigntest.Size = new Size(257, 64);
            btn_record_assigntest.TabIndex = 12;
            btn_record_assigntest.Click += btn_record_assigntest_Click_1;
            // 
            // btn_record_complete
            // 
            btn_record_complete.BackColor = Color.Transparent;
            btn_record_complete.Location = new Point(1072, 916);
            btn_record_complete.Name = "btn_record_complete";
            btn_record_complete.Size = new Size(249, 58);
            btn_record_complete.TabIndex = 13;
            // 
            // LaboratoryRecord
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1898, 1024);
            Controls.Add(btn_record_complete);
            Controls.Add(btn_record_assigntest);
            Controls.Add(cb_record);
            Controls.Add(lbl_record_specialty);
            Controls.Add(lbl_record_doctorname);
            Controls.Add(lbl_record_room);
            Controls.Add(btn_record_printreport);
            Controls.Add(lbl_record_patientname);
            Controls.Add(txt_record_search);
            Controls.Add(dgv_laboratoryrecord);
            Controls.Add(btn_record_back);
            Name = "LaboratoryRecord";
            WindowState = FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)dgv_laboratoryrecord).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private FlowLayoutPanel btn_record_back;
        private DataGridView dgv_laboratoryrecord;
        private TextBox txt_record_search;
        private Label lbl_record_patientname;
        private Panel btn_record_printreport;
        private Label lbl_record_room;
        private Label lbl_record_doctorname;
        private Label lbl_record_specialty;
        private ComboBox cb_record;
        private Panel btn_record_assigntest;
        private Panel btn_record_complete;
    }
}