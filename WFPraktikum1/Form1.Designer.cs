namespace WFPraktikum1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            label1 = new Label();
            TBUsername = new TextBox();
            label2 = new Label();
            label3 = new Label();
            TBPassword = new TextBox();
            BtnRegister = new Button();
            label4 = new Label();
            label5 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            label1.AutoSize = true;
            label1.Font = new Font("Poppins", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(299, 25);
            label1.Name = "label1";
            label1.Size = new Size(205, 37);
            label1.TabIndex = 0;
            label1.Text = "Halaman Register";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // TBUsername
            // 
            TBUsername.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            TBUsername.Location = new Point(188, 95);
            TBUsername.Name = "TBUsername";
            TBUsername.Size = new Size(430, 23);
            TBUsername.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(188, 77);
            label2.Name = "label2";
            label2.Size = new Size(60, 15);
            label2.TabIndex = 2;
            label2.Text = "Username";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(188, 134);
            label3.Name = "label3";
            label3.Size = new Size(57, 15);
            label3.TabIndex = 4;
            label3.Text = "Password";
            // 
            // TBPassword
            // 
            TBPassword.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            TBPassword.Location = new Point(188, 152);
            TBPassword.Name = "TBPassword";
            TBPassword.Size = new Size(430, 23);
            TBPassword.TabIndex = 3;
            // 
            // BtnRegister
            // 
            BtnRegister.Anchor = AnchorStyles.Top;
            BtnRegister.BackColor = Color.MediumAquamarine;
            BtnRegister.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BtnRegister.ForeColor = SystemColors.ControlText;
            BtnRegister.Location = new Point(350, 203);
            BtnRegister.Name = "BtnRegister";
            BtnRegister.Size = new Size(108, 36);
            BtnRegister.TabIndex = 5;
            BtnRegister.Text = "Register";
            BtnRegister.UseVisualStyleBackColor = false;
            BtnRegister.Click += BtnRegister_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(387, 258);
            label4.Name = "label4";
            label4.Size = new Size(38, 15);
            label4.TabIndex = 6;
            label4.Text = "label4";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(58, 307);
            label5.Name = "label5";
            label5.Size = new Size(91, 15);
            label5.TabIndex = 7;
            label5.Text = "Koneksi DB ENV";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 374);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(BtnRegister);
            Controls.Add(label3);
            Controls.Add(TBPassword);
            Controls.Add(label2);
            Controls.Add(TBUsername);
            Controls.Add(label1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox TBUsername;
        private Label label2;
        private Label label3;
        private TextBox TBPassword;
        private Button BtnRegister;
        private Label label4;
        private Label label5;
    }
}
