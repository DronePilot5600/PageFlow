namespace PageFlow
{
    partial class CreateUser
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
            this.button2 = new System.Windows.Forms.Button();
            this.bt_save = new System.Windows.Forms.Button();
            this.cbk_AddManage_ReadingSkills = new System.Windows.Forms.CheckBox();
            this.cbk_RentReturn = new System.Windows.Forms.CheckBox();
            this.cbk_AddEditCustomers = new System.Windows.Forms.CheckBox();
            this.cbk_ResetPWDCustomer = new System.Windows.Forms.CheckBox();
            this.cbk_AddManageUsers = new System.Windows.Forms.CheckBox();
            this.cbk_ResetPWDUsers = new System.Windows.Forms.CheckBox();
            this.cbk_AddManageBooks = new System.Windows.Forms.CheckBox();
            this.cbk_AddManageGroups = new System.Windows.Forms.CheckBox();
            this.cbk_IsAdmin = new System.Windows.Forms.CheckBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.tb_pwd_control = new System.Windows.Forms.MaskedTextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.tb_pwd = new System.Windows.Forms.MaskedTextBox();
            this.tb_uname = new System.Windows.Forms.MaskedTextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(63)))), ((int)(((byte)(67)))));
            this.button2.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(63)))), ((int)(((byte)(67)))));
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.ForeColor = System.Drawing.Color.White;
            this.button2.Location = new System.Drawing.Point(369, 492);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 40;
            this.button2.Text = "verwerfen";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // bt_save
            // 
            this.bt_save.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(186)))), ((int)(((byte)(84)))));
            this.bt_save.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.bt_save.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(186)))), ((int)(((byte)(84)))));
            this.bt_save.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bt_save.ForeColor = System.Drawing.Color.White;
            this.bt_save.Location = new System.Drawing.Point(330, 463);
            this.bt_save.Name = "bt_save";
            this.bt_save.Size = new System.Drawing.Size(114, 23);
            this.bt_save.TabIndex = 39;
            this.bt_save.Text = "Speichern";
            this.bt_save.UseVisualStyleBackColor = false;
            this.bt_save.Click += new System.EventHandler(this.bt_save_Click);
            // 
            // cbk_AddManage_ReadingSkills
            // 
            this.cbk_AddManage_ReadingSkills.AutoSize = true;
            this.cbk_AddManage_ReadingSkills.ForeColor = System.Drawing.Color.White;
            this.cbk_AddManage_ReadingSkills.Location = new System.Drawing.Point(24, 430);
            this.cbk_AddManage_ReadingSkills.Name = "cbk_AddManage_ReadingSkills";
            this.cbk_AddManage_ReadingSkills.Size = new System.Drawing.Size(288, 20);
            this.cbk_AddManage_ReadingSkills.TabIndex = 38;
            this.cbk_AddManage_ReadingSkills.Text = "Darf Büchergruppen erstellen und verwalten";
            this.cbk_AddManage_ReadingSkills.UseVisualStyleBackColor = true;
            // 
            // cbk_RentReturn
            // 
            this.cbk_RentReturn.AutoSize = true;
            this.cbk_RentReturn.ForeColor = System.Drawing.Color.White;
            this.cbk_RentReturn.Location = new System.Drawing.Point(24, 248);
            this.cbk_RentReturn.Name = "cbk_RentReturn";
            this.cbk_RentReturn.Size = new System.Drawing.Size(157, 20);
            this.cbk_RentReturn.TabIndex = 37;
            this.cbk_RentReturn.Text = "Darf Bücher verleihen";
            this.cbk_RentReturn.UseVisualStyleBackColor = true;
            // 
            // cbk_AddEditCustomers
            // 
            this.cbk_AddEditCustomers.AutoSize = true;
            this.cbk_AddEditCustomers.ForeColor = System.Drawing.Color.White;
            this.cbk_AddEditCustomers.Location = new System.Drawing.Point(24, 274);
            this.cbk_AddEditCustomers.Name = "cbk_AddEditCustomers";
            this.cbk_AddEditCustomers.Size = new System.Drawing.Size(288, 20);
            this.cbk_AddEditCustomers.TabIndex = 36;
            this.cbk_AddEditCustomers.Text = "Darf Kunden/Schüler verwalten und anlegen";
            this.cbk_AddEditCustomers.UseVisualStyleBackColor = true;
            // 
            // cbk_ResetPWDCustomer
            // 
            this.cbk_ResetPWDCustomer.AutoSize = true;
            this.cbk_ResetPWDCustomer.ForeColor = System.Drawing.Color.White;
            this.cbk_ResetPWDCustomer.Location = new System.Drawing.Point(24, 300);
            this.cbk_ResetPWDCustomer.Name = "cbk_ResetPWDCustomer";
            this.cbk_ResetPWDCustomer.Size = new System.Drawing.Size(297, 20);
            this.cbk_ResetPWDCustomer.TabIndex = 35;
            this.cbk_ResetPWDCustomer.Text = "Darf Kunden/Schülerpasswörter zurücksetzen";
            this.cbk_ResetPWDCustomer.UseVisualStyleBackColor = true;
            // 
            // cbk_AddManageUsers
            // 
            this.cbk_AddManageUsers.AutoSize = true;
            this.cbk_AddManageUsers.ForeColor = System.Drawing.Color.White;
            this.cbk_AddManageUsers.Location = new System.Drawing.Point(24, 326);
            this.cbk_AddManageUsers.Name = "cbk_AddManageUsers";
            this.cbk_AddManageUsers.Size = new System.Drawing.Size(273, 20);
            this.cbk_AddManageUsers.TabIndex = 34;
            this.cbk_AddManageUsers.Text = "Darf Bibliothekare anlegen und verwalten";
            this.cbk_AddManageUsers.UseVisualStyleBackColor = true;
            // 
            // cbk_ResetPWDUsers
            // 
            this.cbk_ResetPWDUsers.AutoSize = true;
            this.cbk_ResetPWDUsers.ForeColor = System.Drawing.Color.White;
            this.cbk_ResetPWDUsers.Location = new System.Drawing.Point(24, 352);
            this.cbk_ResetPWDUsers.Name = "cbk_ResetPWDUsers";
            this.cbk_ResetPWDUsers.Size = new System.Drawing.Size(332, 20);
            this.cbk_ResetPWDUsers.TabIndex = 33;
            this.cbk_ResetPWDUsers.Text = "Darf das Passwort von Bibliothekaren zurücksetzen";
            this.cbk_ResetPWDUsers.UseVisualStyleBackColor = true;
            // 
            // cbk_AddManageBooks
            // 
            this.cbk_AddManageBooks.AutoSize = true;
            this.cbk_AddManageBooks.ForeColor = System.Drawing.Color.White;
            this.cbk_AddManageBooks.Location = new System.Drawing.Point(24, 378);
            this.cbk_AddManageBooks.Name = "cbk_AddManageBooks";
            this.cbk_AddManageBooks.Size = new System.Drawing.Size(328, 20);
            this.cbk_AddManageBooks.TabIndex = 32;
            this.cbk_AddManageBooks.Text = "Darf neue Bücher hinzufügen und Bücher verwalten";
            this.cbk_AddManageBooks.UseVisualStyleBackColor = true;
            // 
            // cbk_AddManageGroups
            // 
            this.cbk_AddManageGroups.AutoSize = true;
            this.cbk_AddManageGroups.ForeColor = System.Drawing.Color.White;
            this.cbk_AddManageGroups.Location = new System.Drawing.Point(24, 404);
            this.cbk_AddManageGroups.Name = "cbk_AddManageGroups";
            this.cbk_AddManageGroups.Size = new System.Drawing.Size(280, 20);
            this.cbk_AddManageGroups.TabIndex = 31;
            this.cbk_AddManageGroups.Text = "Darf Lesergruppen erstellen und verwalten";
            this.cbk_AddManageGroups.UseVisualStyleBackColor = true;
            // 
            // cbk_IsAdmin
            // 
            this.cbk_IsAdmin.AutoSize = true;
            this.cbk_IsAdmin.ForeColor = System.Drawing.Color.White;
            this.cbk_IsAdmin.Location = new System.Drawing.Point(24, 222);
            this.cbk_IsAdmin.Name = "cbk_IsAdmin";
            this.cbk_IsAdmin.Size = new System.Drawing.Size(148, 20);
            this.cbk_IsAdmin.TabIndex = 30;
            this.cbk_IsAdmin.Text = "Ist ein Systemadmin";
            this.cbk_IsAdmin.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(186)))), ((int)(((byte)(84)))));
            this.label6.Location = new System.Drawing.Point(13, 193);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(126, 20);
            this.label6.TabIndex = 29;
            this.label6.Text = "Berechtigungen";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(34, 138);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(70, 16);
            this.label5.TabIndex = 28;
            this.label5.Text = "bestätigen";
            // 
            // tb_pwd_control
            // 
            this.tb_pwd_control.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(63)))), ((int)(((byte)(67)))));
            this.tb_pwd_control.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tb_pwd_control.ForeColor = System.Drawing.Color.White;
            this.tb_pwd_control.Location = new System.Drawing.Point(112, 130);
            this.tb_pwd_control.Name = "tb_pwd_control";
            this.tb_pwd_control.Size = new System.Drawing.Size(332, 15);
            this.tb_pwd_control.TabIndex = 27;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(41, 124);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(62, 16);
            this.label4.TabIndex = 26;
            this.label4.Text = "Passwort";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(42, 97);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(62, 16);
            this.label3.TabIndex = 25;
            this.label3.Text = "Passwort";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(14, 66);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(93, 16);
            this.label2.TabIndex = 24;
            this.label2.Text = "Benutzername";
            // 
            // tb_pwd
            // 
            this.tb_pwd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(63)))), ((int)(((byte)(67)))));
            this.tb_pwd.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tb_pwd.ForeColor = System.Drawing.Color.White;
            this.tb_pwd.Location = new System.Drawing.Point(112, 99);
            this.tb_pwd.Name = "tb_pwd";
            this.tb_pwd.Size = new System.Drawing.Size(332, 15);
            this.tb_pwd.TabIndex = 23;
            // 
            // tb_uname
            // 
            this.tb_uname.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(63)))), ((int)(((byte)(67)))));
            this.tb_uname.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tb_uname.ForeColor = System.Drawing.Color.White;
            this.tb_uname.Location = new System.Drawing.Point(112, 67);
            this.tb_uname.Name = "tb_uname";
            this.tb_uname.Size = new System.Drawing.Size(332, 15);
            this.tb_uname.TabIndex = 22;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(186)))), ((int)(((byte)(84)))));
            this.label1.Location = new System.Drawing.Point(10, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(148, 29);
            this.label1.TabIndex = 21;
            this.label1.Text = "Create User";
            // 
            // CreateUser
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(40)))), ((int)(((byte)(43)))));
            this.ClientSize = new System.Drawing.Size(458, 532);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.bt_save);
            this.Controls.Add(this.cbk_AddManage_ReadingSkills);
            this.Controls.Add(this.cbk_RentReturn);
            this.Controls.Add(this.cbk_AddEditCustomers);
            this.Controls.Add(this.cbk_ResetPWDCustomer);
            this.Controls.Add(this.cbk_AddManageUsers);
            this.Controls.Add(this.cbk_ResetPWDUsers);
            this.Controls.Add(this.cbk_AddManageBooks);
            this.Controls.Add(this.cbk_AddManageGroups);
            this.Controls.Add(this.cbk_IsAdmin);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.tb_pwd_control);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.tb_pwd);
            this.Controls.Add(this.tb_uname);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "CreateUser";
            this.Text = "CreateUser";
            this.Load += new System.EventHandler(this.CreateUser_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button bt_save;
        private System.Windows.Forms.CheckBox cbk_AddManage_ReadingSkills;
        private System.Windows.Forms.CheckBox cbk_RentReturn;
        private System.Windows.Forms.CheckBox cbk_AddEditCustomers;
        private System.Windows.Forms.CheckBox cbk_ResetPWDCustomer;
        private System.Windows.Forms.CheckBox cbk_AddManageUsers;
        private System.Windows.Forms.CheckBox cbk_ResetPWDUsers;
        private System.Windows.Forms.CheckBox cbk_AddManageBooks;
        private System.Windows.Forms.CheckBox cbk_AddManageGroups;
        private System.Windows.Forms.CheckBox cbk_IsAdmin;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.MaskedTextBox tb_pwd_control;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.MaskedTextBox tb_pwd;
        private System.Windows.Forms.MaskedTextBox tb_uname;
        private System.Windows.Forms.Label label1;
    }
}