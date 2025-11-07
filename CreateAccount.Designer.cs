namespace USERS_WINDOW
{
    partial class CreateAccount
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
            txt_ca_name = new TextBox();
            txt_ca_specialty = new TextBox();
            txt_ca_contact = new TextBox();
            textBox4 = new TextBox();
            txt_ca_email = new TextBox();
            txt_ca_username = new TextBox();
            txt_ca_password = new TextBox();
            btn_createaccount = new Panel();
            btn_ca_cancel = new Panel();
            SuspendLayout();
            // 
            // txt_ca_name
            // 
            txt_ca_name.BorderStyle = BorderStyle.None;
            txt_ca_name.Font = new Font("Century Gothic", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txt_ca_name.Location = new Point(732, 294);
            txt_ca_name.Name = "txt_ca_name";
            txt_ca_name.Size = new Size(796, 45);
            txt_ca_name.TabIndex = 0;
            // 
            // txt_ca_specialty
            // 
            txt_ca_specialty.BorderStyle = BorderStyle.None;
            txt_ca_specialty.Font = new Font("Century Gothic", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txt_ca_specialty.Location = new Point(732, 379);
            txt_ca_specialty.Name = "txt_ca_specialty";
            txt_ca_specialty.Size = new Size(796, 45);
            txt_ca_specialty.TabIndex = 1;
            // 
            // txt_ca_contact
            // 
            txt_ca_contact.BorderStyle = BorderStyle.None;
            txt_ca_contact.Font = new Font("Century Gothic", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txt_ca_contact.Location = new Point(732, 461);
            txt_ca_contact.Name = "txt_ca_contact";
            txt_ca_contact.Size = new Size(796, 45);
            txt_ca_contact.TabIndex = 2;
            // 
            // textBox4
            // 
            textBox4.BorderStyle = BorderStyle.None;
            textBox4.Font = new Font("Century Gothic", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox4.Location = new Point(732, 544);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(796, 45);
            textBox4.TabIndex = 3;
            // 
            // txt_ca_email
            // 
            txt_ca_email.BorderStyle = BorderStyle.None;
            txt_ca_email.Font = new Font("Century Gothic", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txt_ca_email.Location = new Point(732, 544);
            txt_ca_email.Name = "txt_ca_email";
            txt_ca_email.Size = new Size(796, 45);
            txt_ca_email.TabIndex = 4;
            // 
            // txt_ca_username
            // 
            txt_ca_username.BorderStyle = BorderStyle.None;
            txt_ca_username.Font = new Font("Century Gothic", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txt_ca_username.Location = new Point(732, 627);
            txt_ca_username.Name = "txt_ca_username";
            txt_ca_username.Size = new Size(796, 45);
            txt_ca_username.TabIndex = 5;
            // 
            // txt_ca_password
            // 
            txt_ca_password.BorderStyle = BorderStyle.None;
            txt_ca_password.Font = new Font("Century Gothic", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txt_ca_password.Location = new Point(730, 711);
            txt_ca_password.Name = "txt_ca_password";
            txt_ca_password.Size = new Size(796, 45);
            txt_ca_password.TabIndex = 6;
            // 
            // btn_createaccount
            // 
            btn_createaccount.BackColor = Color.Transparent;
            btn_createaccount.Location = new Point(572, 809);
            btn_createaccount.Name = "btn_createaccount";
            btn_createaccount.Size = new Size(350, 64);
            btn_createaccount.TabIndex = 7;
            btn_createaccount.Click += btn_createaccount_Click;
            // 
            // btn_ca_cancel
            // 
            btn_ca_cancel.BackColor = Color.Transparent;
            btn_ca_cancel.Location = new Point(1008, 809);
            btn_ca_cancel.Name = "btn_ca_cancel";
            btn_ca_cancel.Size = new Size(350, 64);
            btn_ca_cancel.TabIndex = 8;
            btn_ca_cancel.Click += btn_ca_cancel_Click;
            // 
            // CreateAccount
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Account_Registration;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1898, 1024);
            Controls.Add(btn_ca_cancel);
            Controls.Add(btn_createaccount);
            Controls.Add(txt_ca_password);
            Controls.Add(txt_ca_username);
            Controls.Add(txt_ca_email);
            Controls.Add(textBox4);
            Controls.Add(txt_ca_contact);
            Controls.Add(txt_ca_specialty);
            Controls.Add(txt_ca_name);
            Name = "CreateAccount";
            WindowState = FormWindowState.Maximized;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txt_ca_name;
        private TextBox txt_ca_specialty;
        private TextBox txt_ca_contact;
        private TextBox textBox4;
        private TextBox txt_ca_email;
        private TextBox txt_ca_username;
        private TextBox txt_ca_password;
        private Panel btn_createaccount;
        private Panel btn_ca_cancel;
    }
}