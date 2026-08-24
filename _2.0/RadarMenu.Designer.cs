namespace _2._0
{
    partial class RadarMenu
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RadarMenu));
            dataGridView1 = new DataGridView();
            rdrID = new DataGridViewTextBoxColumn();
            isim = new DataGridViewTextBoxColumn();
            menzil = new DataGridViewTextBoxColumn();
            cmbFuze = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            txtID = new TextBox();
            btnImha = new Button();
            button2 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Color.FromArgb(30, 30, 30);
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(45, 45, 48);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { rdrID, isim, menzil });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(37, 37, 38);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.Gainsboro;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(40, 90, 60);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.GridColor = Color.FromArgb(60, 60, 60);
            dataGridView1.Location = new Point(-1, -1);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(482, 265);
            dataGridView1.TabIndex = 1;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // rdrID
            // 
            rdrID.DataPropertyName = "ID";
            rdrID.FillWeight = 48.12835F;
            rdrID.HeaderText = "ID";
            rdrID.MinimumWidth = 6;
            rdrID.Name = "rdrID";
            // 
            // isim
            // 
            isim.DataPropertyName = "RDR_Isim";
            isim.FillWeight = 113.744446F;
            isim.HeaderText = "Tespit Edilen İsim";
            isim.MinimumWidth = 6;
            isim.Name = "isim";
            // 
            // menzil
            // 
            menzil.DataPropertyName = "RDR_Mesafe";
            menzil.FillWeight = 138.127228F;
            menzil.HeaderText = "Uzaklık (km)";
            menzil.MinimumWidth = 6;
            menzil.Name = "menzil";
            // 
            // cmbFuze
            // 
            cmbFuze.BackColor = Color.FromArgb(37, 37, 38);
            cmbFuze.ForeColor = Color.Gainsboro;
            cmbFuze.FormattingEnabled = true;
            cmbFuze.Location = new Point(644, 68);
            cmbFuze.Name = "cmbFuze";
            cmbFuze.Size = new Size(125, 28);
            cmbFuze.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.ForeColor = Color.White;
            label1.Location = new Point(550, 67);
            label1.Name = "label1";
            label1.Size = new Size(88, 25);
            label1.TabIndex = 3;
            label1.Text = "Füze seç:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.ForeColor = Color.White;
            label2.Location = new Point(487, 23);
            label2.Name = "label2";
            label2.Size = new Size(151, 25);
            label2.TabIndex = 4;
            label2.Text = "Seçilen radar ID:";
            // 
            // txtID
            // 
            txtID.BackColor = Color.FromArgb(37, 37, 38);
            txtID.BorderStyle = BorderStyle.FixedSingle;
            txtID.ForeColor = Color.Gainsboro;
            txtID.Location = new Point(644, 21);
            txtID.Name = "txtID";
            txtID.Size = new Size(125, 27);
            txtID.TabIndex = 5;
            // 
            // btnImha
            // 
            btnImha.BackColor = Color.Firebrick;
            btnImha.FlatAppearance.BorderSize = 0;
            btnImha.FlatStyle = FlatStyle.Flat;
            btnImha.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnImha.ForeColor = Color.White;
            btnImha.Location = new Point(559, 127);
            btnImha.Name = "btnImha";
            btnImha.Size = new Size(158, 42);
            btnImha.TabIndex = 6;
            btnImha.Text = "İmha Et";
            btnImha.UseVisualStyleBackColor = false;
            btnImha.Click += btnImha_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.Firebrick;
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button2.ForeColor = Color.White;
            button2.Location = new Point(541, 175);
            button2.Name = "button2";
            button2.Size = new Size(192, 38);
            button2.TabIndex = 7;
            button2.Text = "Optimize İmha Et";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // RadarMenu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(60, 75, 60);
            ClientSize = new Size(773, 264);
            Controls.Add(button2);
            Controls.Add(btnImha);
            Controls.Add(txtID);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cmbFuze);
            Controls.Add(dataGridView1);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "RadarMenu";
            Text = "RadarMenu";
            Load += RadarMenu_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn rdrID;
        private DataGridViewTextBoxColumn isim;
        private DataGridViewTextBoxColumn menzil;
        private ComboBox cmbFuze;
        private Label label1;
        private Label label2;
        private TextBox txtID;
        private Button btnImha;
        private Button button2;
    }
}