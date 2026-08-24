namespace _2._0
{
    partial class Admin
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
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Admin));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            TxtPass = new TextBox();
            TxtId = new TextBox();
            bnLogin = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            resources.ApplyResources(label1, "label1");
            label1.ForeColor = SystemColors.ActiveBorder;
            label1.Name = "label1";
            // 
            // label2
            // 
            resources.ApplyResources(label2, "label2");
            label2.ForeColor = SystemColors.ActiveBorder;
            label2.Name = "label2";
            // 
            // label3
            // 
            resources.ApplyResources(label3, "label3");
            label3.ForeColor = Color.White;
            label3.Name = "label3";
            // 
            // TxtPass
            // 
            resources.ApplyResources(TxtPass, "TxtPass");
            TxtPass.BackColor = Color.FromArgb(45, 45, 48);
            TxtPass.BorderStyle = BorderStyle.FixedSingle;
            TxtPass.Cursor = Cursors.IBeam;
            TxtPass.ForeColor = Color.White;
            TxtPass.Name = "TxtPass";
            // 
            // TxtId
            // 
            resources.ApplyResources(TxtId, "TxtId");
            TxtId.BackColor = Color.FromArgb(45, 45, 48);
            TxtId.BorderStyle = BorderStyle.FixedSingle;
            TxtId.Cursor = Cursors.IBeam;
            TxtId.ForeColor = Color.White;
            TxtId.Name = "TxtId";
            TxtId.TextChanged += TxtId_TextChanged;
            // 
            // bnLogin
            // 
            resources.ApplyResources(bnLogin, "bnLogin");
            bnLogin.Cursor = Cursors.Hand;
            bnLogin.FlatAppearance.BorderColor = Color.FromArgb(100, 200, 100);
            bnLogin.FlatAppearance.BorderSize = 2;
            bnLogin.FlatAppearance.MouseDownBackColor = Color.FromArgb(70, 150, 70);
            bnLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(100, 200, 100);
            bnLogin.ForeColor = Color.FromArgb(100, 200, 100);
            bnLogin.Name = "bnLogin";
            bnLogin.UseVisualStyleBackColor = true;
            bnLogin.Click += bnLogin_Click;
            // 
            // Admin
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 33, 36);
            Controls.Add(bnLogin);
            Controls.Add(TxtId);
            Controls.Add(TxtPass);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "Admin";
            Load += Admin_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox textBox1;
        private TextBox TxtPass;
        private TextBox TxtId;
        private Button bnLogin;
    }
}
