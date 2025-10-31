namespace WFPraktikum1 {
    partial class HalLogin {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            label4 = new Label();
            BtnLogin = new Button();
            label3 = new Label();
            TBPassword = new TextBox();
            label2 = new Label();
            TBUsername = new TextBox();
            label1 = new Label();
            SuspendLayout();
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(390, 268);
            label4.Name = "label4";
            label4.Size = new Size(38, 15);
            label4.TabIndex = 13;
            label4.Text = "label4";
            // 
            // BtnLogin
            // 
            BtnLogin.Anchor = AnchorStyles.Top;
            BtnLogin.BackColor = Color.MediumAquamarine;
            BtnLogin.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BtnLogin.ForeColor = SystemColors.ControlText;
            BtnLogin.Location = new Point(353, 213);
            BtnLogin.Name = "BtnLogin";
            BtnLogin.Size = new Size(108, 36);
            BtnLogin.TabIndex = 12;
            BtnLogin.Text = "Login";
            BtnLogin.UseVisualStyleBackColor = false;
            BtnLogin.Click += BtnLogin_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(191, 144);
            label3.Name = "label3";
            label3.Size = new Size(57, 15);
            label3.TabIndex = 11;
            label3.Text = "Password";
            // 
            // TBPassword
            // 
            TBPassword.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            TBPassword.Location = new Point(191, 162);
            TBPassword.Name = "TBPassword";
            TBPassword.Size = new Size(430, 23);
            TBPassword.TabIndex = 10;
            TBPassword.UseSystemPasswordChar = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(191, 87);
            label2.Name = "label2";
            label2.Size = new Size(60, 15);
            label2.TabIndex = 9;
            label2.Text = "Username";
            // 
            // TBUsername
            // 
            TBUsername.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            TBUsername.Location = new Point(191, 105);
            TBUsername.Name = "TBUsername";
            TBUsername.Size = new Size(430, 23);
            TBUsername.TabIndex = 8;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            label1.AutoSize = true;
            label1.Font = new Font("Poppins", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(321, 34);
            label1.Name = "label1";
            label1.Size = new Size(174, 37);
            label1.TabIndex = 7;
            label1.Text = "Halaman Login";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // HalLogin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label4);
            Controls.Add(BtnLogin);
            Controls.Add(label3);
            Controls.Add(TBPassword);
            Controls.Add(label2);
            Controls.Add(TBUsername);
            Controls.Add(label1);
            Name = "HalLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "HalLogin";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label4;
        private Button BtnLogin;
        private Label label3;
        private TextBox TBPassword;
        private Label label2;
        private TextBox TBUsername;
        private Label label1;
    }
}