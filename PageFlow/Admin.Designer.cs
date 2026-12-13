namespace PageFlow
{
    partial class Admin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Admin));
            this.label1 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.btn_groups = new System.Windows.Forms.Button();
            this.btn_readers = new System.Windows.Forms.Button();
            this.btn_books = new System.Windows.Forms.Button();
            this.btn_return = new System.Windows.Forms.Button();
            this.btn_create_user = new System.Windows.Forms.Button();
            this.btn_modify_user = new System.Windows.Forms.Button();
            this.btn_delete_user = new System.Windows.Forms.Button();
            this.btn_reset_password = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btn_acitvate_user = new System.Windows.Forms.Button();
            this.btn_change_rights = new System.Windows.Forms.Button();
            this.btn_change_role = new System.Windows.Forms.Button();
            this.btn_user_deactivate = new System.Windows.Forms.Button();
            this.btn_search_user = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.dgvUsers = new System.Windows.Forms.DataGridView();
            this.panel1 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label1.Location = new System.Drawing.Point(267, 27);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(86, 29);
            this.label1.TabIndex = 2;
            this.label1.Text = "Admin";
            // 
            // button1
            // 
            this.button1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(186)))), ((int)(((byte)(84)))));
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(473, 23);
            this.button1.Margin = new System.Windows.Forms.Padding(4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(116, 33);
            this.button1.TabIndex = 7;
            this.button1.Text = "Users";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // btn_groups
            // 
            this.btn_groups.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btn_groups.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(63)))), ((int)(((byte)(67)))));
            this.btn_groups.FlatAppearance.BorderSize = 0;
            this.btn_groups.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_groups.ForeColor = System.Drawing.Color.White;
            this.btn_groups.Location = new System.Drawing.Point(597, 23);
            this.btn_groups.Margin = new System.Windows.Forms.Padding(4);
            this.btn_groups.Name = "btn_groups";
            this.btn_groups.Size = new System.Drawing.Size(116, 33);
            this.btn_groups.TabIndex = 8;
            this.btn_groups.Text = "Groups";
            this.btn_groups.UseVisualStyleBackColor = false;
            this.btn_groups.Click += new System.EventHandler(this.btn_groups_Click);
            // 
            // btn_readers
            // 
            this.btn_readers.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btn_readers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(63)))), ((int)(((byte)(67)))));
            this.btn_readers.FlatAppearance.BorderSize = 0;
            this.btn_readers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_readers.ForeColor = System.Drawing.Color.White;
            this.btn_readers.Location = new System.Drawing.Point(721, 23);
            this.btn_readers.Margin = new System.Windows.Forms.Padding(4);
            this.btn_readers.Name = "btn_readers";
            this.btn_readers.Size = new System.Drawing.Size(116, 33);
            this.btn_readers.TabIndex = 9;
            this.btn_readers.Text = "Readers";
            this.btn_readers.UseVisualStyleBackColor = false;
            this.btn_readers.Click += new System.EventHandler(this.btn_readers_Click);
            // 
            // btn_books
            // 
            this.btn_books.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btn_books.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(63)))), ((int)(((byte)(67)))));
            this.btn_books.FlatAppearance.BorderSize = 0;
            this.btn_books.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_books.ForeColor = System.Drawing.Color.White;
            this.btn_books.Location = new System.Drawing.Point(845, 23);
            this.btn_books.Margin = new System.Windows.Forms.Padding(4);
            this.btn_books.Name = "btn_books";
            this.btn_books.Size = new System.Drawing.Size(116, 33);
            this.btn_books.TabIndex = 10;
            this.btn_books.Text = "Books";
            this.btn_books.UseVisualStyleBackColor = false;
            this.btn_books.Click += new System.EventHandler(this.btn_books_Click);
            // 
            // btn_return
            // 
            this.btn_return.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btn_return.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(186)))), ((int)(((byte)(84)))));
            this.btn_return.FlatAppearance.BorderSize = 0;
            this.btn_return.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_return.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_return.ForeColor = System.Drawing.Color.White;
            this.btn_return.Location = new System.Drawing.Point(1212, 15);
            this.btn_return.Margin = new System.Windows.Forms.Padding(4);
            this.btn_return.Name = "btn_return";
            this.btn_return.Size = new System.Drawing.Size(161, 71);
            this.btn_return.TabIndex = 11;
            this.btn_return.Text = "Zurück zu Pageflow";
            this.btn_return.UseVisualStyleBackColor = false;
            this.btn_return.Click += new System.EventHandler(this.btn_return_Click);
            // 
            // btn_create_user
            // 
            this.btn_create_user.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btn_create_user.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(186)))), ((int)(((byte)(84)))));
            this.btn_create_user.FlatAppearance.BorderSize = 0;
            this.btn_create_user.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_create_user.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_create_user.ForeColor = System.Drawing.Color.White;
            this.btn_create_user.Location = new System.Drawing.Point(29, 122);
            this.btn_create_user.Margin = new System.Windows.Forms.Padding(4);
            this.btn_create_user.Name = "btn_create_user";
            this.btn_create_user.Size = new System.Drawing.Size(157, 38);
            this.btn_create_user.TabIndex = 17;
            this.btn_create_user.Text = "User erstellen";
            this.btn_create_user.UseVisualStyleBackColor = false;
            this.btn_create_user.Click += new System.EventHandler(this.btn_create_user_Click);
            // 
            // btn_modify_user
            // 
            this.btn_modify_user.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btn_modify_user.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(186)))), ((int)(((byte)(84)))));
            this.btn_modify_user.FlatAppearance.BorderSize = 0;
            this.btn_modify_user.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_modify_user.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_modify_user.ForeColor = System.Drawing.Color.White;
            this.btn_modify_user.Location = new System.Drawing.Point(29, 167);
            this.btn_modify_user.Margin = new System.Windows.Forms.Padding(4);
            this.btn_modify_user.Name = "btn_modify_user";
            this.btn_modify_user.Size = new System.Drawing.Size(157, 38);
            this.btn_modify_user.TabIndex = 18;
            this.btn_modify_user.Text = "User bearbeiten";
            this.btn_modify_user.UseVisualStyleBackColor = false;
            this.btn_modify_user.Click += new System.EventHandler(this.btn_modify_user_Click);
            // 
            // btn_delete_user
            // 
            this.btn_delete_user.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btn_delete_user.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(186)))), ((int)(((byte)(84)))));
            this.btn_delete_user.FlatAppearance.BorderSize = 0;
            this.btn_delete_user.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_delete_user.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_delete_user.ForeColor = System.Drawing.Color.White;
            this.btn_delete_user.Location = new System.Drawing.Point(29, 213);
            this.btn_delete_user.Margin = new System.Windows.Forms.Padding(4);
            this.btn_delete_user.Name = "btn_delete_user";
            this.btn_delete_user.Size = new System.Drawing.Size(157, 38);
            this.btn_delete_user.TabIndex = 19;
            this.btn_delete_user.Text = "User löschen";
            this.btn_delete_user.UseVisualStyleBackColor = false;
            // 
            // btn_reset_password
            // 
            this.btn_reset_password.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btn_reset_password.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(186)))), ((int)(((byte)(84)))));
            this.btn_reset_password.FlatAppearance.BorderSize = 0;
            this.btn_reset_password.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_reset_password.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_reset_password.ForeColor = System.Drawing.Color.White;
            this.btn_reset_password.Location = new System.Drawing.Point(29, 258);
            this.btn_reset_password.Margin = new System.Windows.Forms.Padding(4);
            this.btn_reset_password.Name = "btn_reset_password";
            this.btn_reset_password.Size = new System.Drawing.Size(157, 58);
            this.btn_reset_password.TabIndex = 20;
            this.btn_reset_password.Text = "Passwort zurücksetzen";
            this.btn_reset_password.UseVisualStyleBackColor = false;
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label2.Location = new System.Drawing.Point(51, 82);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(97, 25);
            this.label2.TabIndex = 21;
            this.label2.Text = "Aktionen";
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label3.Location = new System.Drawing.Point(39, 384);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(120, 25);
            this.label3.TabIndex = 22;
            this.label3.Text = "Verwaltung";
            this.label3.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // btn_acitvate_user
            // 
            this.btn_acitvate_user.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btn_acitvate_user.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(186)))), ((int)(((byte)(84)))));
            this.btn_acitvate_user.FlatAppearance.BorderSize = 0;
            this.btn_acitvate_user.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_acitvate_user.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_acitvate_user.ForeColor = System.Drawing.Color.White;
            this.btn_acitvate_user.Location = new System.Drawing.Point(29, 538);
            this.btn_acitvate_user.Margin = new System.Windows.Forms.Padding(4);
            this.btn_acitvate_user.Name = "btn_acitvate_user";
            this.btn_acitvate_user.Size = new System.Drawing.Size(157, 58);
            this.btn_acitvate_user.TabIndex = 25;
            this.btn_acitvate_user.Text = "User aktivieren";
            this.btn_acitvate_user.UseVisualStyleBackColor = false;
            // 
            // btn_change_rights
            // 
            this.btn_change_rights.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btn_change_rights.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(186)))), ((int)(((byte)(84)))));
            this.btn_change_rights.FlatAppearance.BorderSize = 0;
            this.btn_change_rights.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_change_rights.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_change_rights.ForeColor = System.Drawing.Color.White;
            this.btn_change_rights.Location = new System.Drawing.Point(29, 473);
            this.btn_change_rights.Margin = new System.Windows.Forms.Padding(4);
            this.btn_change_rights.Name = "btn_change_rights";
            this.btn_change_rights.Size = new System.Drawing.Size(157, 58);
            this.btn_change_rights.TabIndex = 24;
            this.btn_change_rights.Text = "Berechtigungen verwalten";
            this.btn_change_rights.UseVisualStyleBackColor = false;
            // 
            // btn_change_role
            // 
            this.btn_change_role.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btn_change_role.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(186)))), ((int)(((byte)(84)))));
            this.btn_change_role.FlatAppearance.BorderSize = 0;
            this.btn_change_role.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_change_role.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_change_role.ForeColor = System.Drawing.Color.White;
            this.btn_change_role.Location = new System.Drawing.Point(29, 427);
            this.btn_change_role.Margin = new System.Windows.Forms.Padding(4);
            this.btn_change_role.Name = "btn_change_role";
            this.btn_change_role.Size = new System.Drawing.Size(157, 38);
            this.btn_change_role.TabIndex = 23;
            this.btn_change_role.Text = "Rolle ändern";
            this.btn_change_role.UseVisualStyleBackColor = false;
            // 
            // btn_user_deactivate
            // 
            this.btn_user_deactivate.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btn_user_deactivate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(186)))), ((int)(((byte)(84)))));
            this.btn_user_deactivate.FlatAppearance.BorderSize = 0;
            this.btn_user_deactivate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_user_deactivate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_user_deactivate.ForeColor = System.Drawing.Color.White;
            this.btn_user_deactivate.Location = new System.Drawing.Point(29, 603);
            this.btn_user_deactivate.Margin = new System.Windows.Forms.Padding(4);
            this.btn_user_deactivate.Name = "btn_user_deactivate";
            this.btn_user_deactivate.Size = new System.Drawing.Size(157, 58);
            this.btn_user_deactivate.TabIndex = 27;
            this.btn_user_deactivate.Text = "User deaktivieren";
            this.btn_user_deactivate.UseVisualStyleBackColor = false;
            // 
            // btn_search_user
            // 
            this.btn_search_user.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btn_search_user.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(186)))), ((int)(((byte)(84)))));
            this.btn_search_user.FlatAppearance.BorderSize = 0;
            this.btn_search_user.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_search_user.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_search_user.ForeColor = System.Drawing.Color.White;
            this.btn_search_user.Location = new System.Drawing.Point(29, 324);
            this.btn_search_user.Margin = new System.Windows.Forms.Padding(4);
            this.btn_search_user.Name = "btn_search_user";
            this.btn_search_user.Size = new System.Drawing.Size(157, 38);
            this.btn_search_user.TabIndex = 29;
            this.btn_search_user.Text = "User suchen";
            this.btn_search_user.UseVisualStyleBackColor = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(-191, 15);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(639, 49);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.pictureBox2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(63)))), ((int)(((byte)(67)))));
            this.pictureBox2.Location = new System.Drawing.Point(456, 15);
            this.pictureBox2.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(528, 49);
            this.pictureBox2.TabIndex = 12;
            this.pictureBox2.TabStop = false;
            // 
            // dgvUsers
            // 
            this.dgvUsers.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.dgvUsers.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(63)))), ((int)(((byte)(67)))));
            this.dgvUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUsers.Location = new System.Drawing.Point(597, 82);
            this.dgvUsers.Name = "dgvUsers";
            this.dgvUsers.RowHeadersWidth = 51;
            this.dgvUsers.RowTemplate.Height = 24;
            this.dgvUsers.Size = new System.Drawing.Size(528, 579);
            this.dgvUsers.TabIndex = 30;
            // 
            // panel1
            // 
            this.panel1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panel1.Location = new System.Drawing.Point(12, 7);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1373, 666);
            this.panel1.TabIndex = 31;
            // 
            // Admin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(28)))), ((int)(((byte)(30)))));
            this.ClientSize = new System.Drawing.Size(1389, 676);
            this.Controls.Add(this.dgvUsers);
            this.Controls.Add(this.btn_search_user);
            this.Controls.Add(this.btn_user_deactivate);
            this.Controls.Add(this.btn_acitvate_user);
            this.Controls.Add(this.btn_change_rights);
            this.Controls.Add(this.btn_change_role);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btn_reset_password);
            this.Controls.Add(this.btn_delete_user);
            this.Controls.Add(this.btn_modify_user);
            this.Controls.Add(this.btn_create_user);
            this.Controls.Add(this.btn_return);
            this.Controls.Add(this.btn_books);
            this.Controls.Add(this.btn_readers);
            this.Controls.Add(this.btn_groups);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.panel1);
            this.HelpButton = true;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Admin";
            this.Text = "Admin";
            this.Load += new System.EventHandler(this.Admin_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btn_groups;
        private System.Windows.Forms.Button btn_readers;
        private System.Windows.Forms.Button btn_books;
        private System.Windows.Forms.Button btn_return;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Button btn_create_user;
        private System.Windows.Forms.Button btn_modify_user;
        private System.Windows.Forms.Button btn_delete_user;
        private System.Windows.Forms.Button btn_reset_password;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btn_acitvate_user;
        private System.Windows.Forms.Button btn_change_rights;
        private System.Windows.Forms.Button btn_change_role;
        private System.Windows.Forms.Button btn_user_deactivate;
        private System.Windows.Forms.Button btn_search_user;
        private System.Windows.Forms.DataGridView dgvUsers;
        private System.Windows.Forms.Panel panel1;
    }
}