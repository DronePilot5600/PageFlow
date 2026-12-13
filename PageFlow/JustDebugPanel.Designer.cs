using System.Diagnostics;

namespace PageFlow
{
    partial class JustDebugPanel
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
            this.label1 = new System.Windows.Forms.Label();
            this.user = new System.Windows.Forms.TextBox();
            this.pwd = new System.Windows.Forms.TextBox();
            this.bt_add_debugpanel = new System.Windows.Forms.Button();
            this.User_L = new System.Windows.Forms.TextBox();
            this.pwd_L = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            this.tb_perm = new System.Windows.Forms.TextBox();
            this.button3 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(25, 18);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(57, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "Add User";
            // 
            // user
            // 
            this.user.Location = new System.Drawing.Point(27, 41);
            this.user.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.user.Name = "user";
            this.user.Size = new System.Drawing.Size(76, 20);
            this.user.TabIndex = 1;
            // 
            // pwd
            // 
            this.pwd.Location = new System.Drawing.Point(27, 65);
            this.pwd.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pwd.Name = "pwd";
            this.pwd.Size = new System.Drawing.Size(76, 20);
            this.pwd.TabIndex = 2;
            // 
            // bt_add_debugpanel
            // 
            this.bt_add_debugpanel.Location = new System.Drawing.Point(28, 94);
            this.bt_add_debugpanel.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.bt_add_debugpanel.Name = "bt_add_debugpanel";
            this.bt_add_debugpanel.Size = new System.Drawing.Size(74, 21);
            this.bt_add_debugpanel.TabIndex = 3;
            this.bt_add_debugpanel.Text = "add";
            this.bt_add_debugpanel.UseVisualStyleBackColor = true;
            this.bt_add_debugpanel.Click += new System.EventHandler(this.bt_add_debugpanel_Click);
            // 
            // User_L
            // 
            this.User_L.Location = new System.Drawing.Point(134, 41);
            this.User_L.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.User_L.Name = "User_L";
            this.User_L.Size = new System.Drawing.Size(76, 20);
            this.User_L.TabIndex = 4;
            this.User_L.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // pwd_L
            // 
            this.pwd_L.Location = new System.Drawing.Point(134, 64);
            this.pwd_L.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pwd_L.Name = "pwd_L";
            this.pwd_L.Size = new System.Drawing.Size(76, 20);
            this.pwd_L.TabIndex = 5;
            this.pwd_L.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(135, 94);
            this.button1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(74, 21);
            this.button1.TabIndex = 6;
            this.button1.Text = "add";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(133, 18);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(38, 15);
            this.label2.TabIndex = 7;
            this.label2.Text = "Login";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(239, 41);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(195, 15);
            this.label3.TabIndex = 11;
            this.label3.Text = "CheckPermissions_NEEDSLOGIN";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(242, 94);
            this.button2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(74, 21);
            this.button2.TabIndex = 10;
            this.button2.Text = "add";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // tb_perm
            // 
            this.tb_perm.Location = new System.Drawing.Point(240, 64);
            this.tb_perm.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tb_perm.Name = "tb_perm";
            this.tb_perm.Size = new System.Drawing.Size(76, 20);
            this.tb_perm.TabIndex = 9;
            this.tb_perm.Text = "PM";
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(27, 151);
            this.button3.Margin = new System.Windows.Forms.Padding(2);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(74, 21);
            this.button3.TabIndex = 12;
            this.button3.Text = "add";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // JustDebugPanel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 366);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.tb_perm);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.pwd_L);
            this.Controls.Add(this.User_L);
            this.Controls.Add(this.bt_add_debugpanel);
            this.Controls.Add(this.pwd);
            this.Controls.Add(this.user);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "JustDebugPanel";
            this.Text = "JustDebugPanel";
            this.Load += new System.EventHandler(this.JustDebugPanel_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox user;
        private System.Windows.Forms.TextBox pwd;
        private System.Windows.Forms.Button bt_add_debugpanel;
        private System.Windows.Forms.TextBox User_L;
        private System.Windows.Forms.TextBox pwd_L;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.TextBox tb_perm;
        private System.Windows.Forms.Button button3;
    }
}