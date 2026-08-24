namespace _2._0
{
    partial class FuzeMenu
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
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FuzeMenu));
            dataGridView1 = new DataGridView();
            fuzeID = new DataGridViewTextBoxColumn();
            isim = new DataGridViewTextBoxColumn();
            menzil = new DataGridViewTextBoxColumn();
            alan = new DataGridViewTextBoxColumn();
            stok = new DataGridViewTextBoxColumn();
            maliyet = new DataGridViewTextBoxColumn();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            ttxtID = new TextBox();
            txtMaliyet = new TextBox();
            txtStok = new TextBox();
            txtMenzil = new TextBox();
            txtIsim = new TextBox();
            txtAlan = new TextBox();
            listele = new Button();
            txtKaydet = new Button();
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
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { fuzeID, isim, menzil, alan, stok, maliyet });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(37, 37, 38);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.Gainsboro;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(40, 90, 60);
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle3;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.GridColor = Color.FromArgb(60, 60, 60);
            dataGridView1.Location = new Point(1, 1);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(777, 208);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellClick += dataGridView1_CellClick;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // fuzeID
            // 
            fuzeID.DataPropertyName = "FUZE_ID";
            fuzeID.HeaderText = "Füze ID";
            fuzeID.MinimumWidth = 6;
            fuzeID.Name = "fuzeID";
            // 
            // isim
            // 
            isim.DataPropertyName = "FUZE_ISIM";
            isim.HeaderText = "Füze İsmi";
            isim.MinimumWidth = 6;
            isim.Name = "isim";
            // 
            // menzil
            // 
            menzil.DataPropertyName = "FUZE_MENZIL";
            menzil.HeaderText = "Menzili";
            menzil.MinimumWidth = 6;
            menzil.Name = "menzil";
            // 
            // alan
            // 
            alan.DataPropertyName = "FUZE_ETKIALAN";
            alan.HeaderText = "Etki Alanı";
            alan.MinimumWidth = 6;
            alan.Name = "alan";
            // 
            // stok
            // 
            stok.DataPropertyName = "FUZE_STOK";
            stok.HeaderText = "Stok";
            stok.MinimumWidth = 6;
            stok.Name = "stok";
            // 
            // maliyet
            // 
            maliyet.DataPropertyName = "FUZE_MALIYET";
            dataGridViewCellStyle2.Format = "N2";
            maliyet.DefaultCellStyle = dataGridViewCellStyle2;
            maliyet.HeaderText = "Maliyet";
            maliyet.MinimumWidth = 6;
            maliyet.Name = "maliyet";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            label1.Location = new Point(109, 215);
            label1.Name = "label1";
            label1.Size = new Size(36, 25);
            label1.TabIndex = 1;
            label1.Text = "ID:";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            label2.Location = new Point(576, 289);
            label2.Name = "label2";
            label2.Size = new Size(81, 25);
            label2.TabIndex = 2;
            label2.Text = "Maliyet:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            label3.Location = new Point(71, 289);
            label3.Name = "label3";
            label3.Size = new Size(74, 25);
            label3.TabIndex = 3;
            label3.Text = "Menzil:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            label4.Location = new Point(93, 251);
            label4.Name = "label4";
            label4.Size = new Size(52, 25);
            label4.TabIndex = 4;
            label4.Text = "İsim:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            label5.Location = new Point(601, 254);
            label5.Name = "label5";
            label5.Size = new Size(56, 25);
            label5.TabIndex = 5;
            label5.Text = "Stok:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            label6.Location = new Point(517, 215);
            label6.Name = "label6";
            label6.Size = new Size(140, 25);
            label6.TabIndex = 6;
            label6.Text = "Etki alanı (km):";
            label6.Click += label6_Click;
            // 
            // ttxtID
            // 
            ttxtID.BackColor = SystemColors.Info;
            ttxtID.Location = new Point(151, 216);
            ttxtID.Name = "ttxtID";
            ttxtID.Size = new Size(104, 27);
            ttxtID.TabIndex = 8;
            // 
            // txtMaliyet
            // 
            txtMaliyet.BackColor = SystemColors.Info;
            txtMaliyet.Location = new Point(663, 290);
            txtMaliyet.Name = "txtMaliyet";
            txtMaliyet.Size = new Size(104, 27);
            txtMaliyet.TabIndex = 9;
            // 
            // txtStok
            // 
            txtStok.BackColor = SystemColors.Info;
            txtStok.Location = new Point(663, 252);
            txtStok.Name = "txtStok";
            txtStok.Size = new Size(104, 27);
            txtStok.TabIndex = 10;
            // 
            // txtMenzil
            // 
            txtMenzil.BackColor = SystemColors.Info;
            txtMenzil.Location = new Point(151, 290);
            txtMenzil.Name = "txtMenzil";
            txtMenzil.Size = new Size(104, 27);
            txtMenzil.TabIndex = 11;
            // 
            // txtIsim
            // 
            txtIsim.BackColor = SystemColors.Info;
            txtIsim.Location = new Point(151, 252);
            txtIsim.Name = "txtIsim";
            txtIsim.Size = new Size(104, 27);
            txtIsim.TabIndex = 12;
            // 
            // txtAlan
            // 
            txtAlan.BackColor = SystemColors.Info;
            txtAlan.Location = new Point(663, 216);
            txtAlan.Name = "txtAlan";
            txtAlan.Size = new Size(104, 27);
            txtAlan.TabIndex = 13;
            // 
            // listele
            // 
            listele.BackColor = Color.FromArgb(120, 134, 107);
            listele.FlatAppearance.BorderSize = 0;
            listele.FlatStyle = FlatStyle.Flat;
            listele.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            listele.ForeColor = Color.BlanchedAlmond;
            listele.Image = (Image)resources.GetObject("listele.Image");
            listele.ImageAlign = ContentAlignment.MiddleLeft;
            listele.Location = new Point(320, 234);
            listele.Name = "listele";
            listele.Size = new Size(171, 37);
            listele.TabIndex = 14;
            listele.Text = " Listeyi Yenile";
            listele.TextAlign = ContentAlignment.TopRight;
            listele.UseVisualStyleBackColor = false;
            listele.Click += listele_Click;
            // 
            // txtKaydet
            // 
            txtKaydet.BackColor = Color.FromArgb(120, 134, 107);
            txtKaydet.FlatAppearance.BorderSize = 0;
            txtKaydet.FlatStyle = FlatStyle.Flat;
            txtKaydet.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            txtKaydet.ForeColor = Color.BlanchedAlmond;
            txtKaydet.Image = (Image)resources.GetObject("txtKaydet.Image");
            txtKaydet.ImageAlign = ContentAlignment.MiddleLeft;
            txtKaydet.Location = new Point(320, 277);
            txtKaydet.Name = "txtKaydet";
            txtKaydet.Size = new Size(171, 37);
            txtKaydet.TabIndex = 15;
            txtKaydet.Text = "Kaydet";
            txtKaydet.UseVisualStyleBackColor = false;
            txtKaydet.Click += txtKaydet_Click;
            // 
            // FuzeMenu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoValidate = AutoValidate.EnablePreventFocusChange;
            BackColor = Color.FromArgb(60, 75, 60);
            ClientSize = new Size(779, 329);
            Controls.Add(txtKaydet);
            Controls.Add(listele);
            Controls.Add(txtAlan);
            Controls.Add(txtIsim);
            Controls.Add(txtMenzil);
            Controls.Add(txtStok);
            Controls.Add(txtMaliyet);
            Controls.Add(ttxtID);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dataGridView1);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FuzeMenu";
            Text = "FuzeMenu";
            Load += FuzeMenu_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox ttxtID;
        private TextBox txtMaliyet;
        private TextBox txtStok;
        private TextBox txtMenzil;
        private TextBox txtIsim;
        private TextBox txtAlan;
        private Button listele;
        private DataGridViewTextBoxColumn fuzeID;
        private DataGridViewTextBoxColumn isim;
        private DataGridViewTextBoxColumn menzil;
        private DataGridViewTextBoxColumn alan;
        private DataGridViewTextBoxColumn stok;
        private DataGridViewTextBoxColumn maliyet;
        private Button txtKaydet;
    }
}