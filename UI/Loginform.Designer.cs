namespace POS.UI
{
    partial class Loginform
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            cmdLogin = new Button();
            cmdCan = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20.16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(346, 84);
            label1.Name = "label1";
            label1.Size = new Size(193, 47);
            label1.TabIndex = 0;
            label1.Text = "Đăng nhập";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13.8239994F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(200, 212);
            label2.Name = "label2";
            label2.Size = new Size(145, 32);
            label2.TabIndex = 1;
            label2.Text = "Tên truy cập";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 13.8239994F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(200, 290);
            label3.Name = "label3";
            label3.Size = new Size(115, 32);
            label3.TabIndex = 2;
            label3.Text = "Mật khẩu";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(376, 218);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(163, 29);
            txtUsername.TabIndex = 3;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(376, 296);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(163, 29);
            txtPassword.TabIndex = 4;
            // 
            // cmdLogin
            // 
            cmdLogin.Font = new Font("Segoe UI", 13.8239994F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmdLogin.Location = new Point(226, 379);
            cmdLogin.Name = "cmdLogin";
            cmdLogin.Size = new Size(157, 47);
            cmdLogin.TabIndex = 5;
            cmdLogin.Text = "Đăng nhập";
            cmdLogin.UseVisualStyleBackColor = true;
            cmdLogin.Click += cmdLogin_Click;
            // 
            // cmdCan
            // 
            cmdCan.Font = new Font("Segoe UI", 13.8239994F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmdCan.Location = new Point(474, 379);
            cmdCan.Name = "cmdCan";
            cmdCan.Size = new Size(168, 47);
            cmdCan.TabIndex = 6;
            cmdCan.Text = "Hủy bỏ";
            cmdCan.UseVisualStyleBackColor = true;
            cmdCan.Click += cmdCan_Click;
            // 
            // Loginform
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(842, 499);
            Controls.Add(cmdCan);
            Controls.Add(cmdLogin);
            Controls.Add(txtPassword);
            Controls.Add(txtUsername);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Loginform";
            Text = "Loginform";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button cmdLogin;
        private Button cmdCan;
    }
}