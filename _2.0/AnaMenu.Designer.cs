namespace _2._0
{
    partial class AnaMenu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AnaMenu));
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            groupBox1 = new GroupBox();
            btnExit = new Button();
            label2 = new Label();
            label1 = new Label();
            BtnFuze = new Button();
            BtnRadar = new Button();
            label4 = new Label();
            FuzeAnaliz = new System.Windows.Forms.DataVisualization.Charting.Chart();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)FuzeAnaliz).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.DarkOliveGreen;
            groupBox1.Controls.Add(btnExit);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(BtnFuze);
            groupBox1.Controls.Add(BtnRadar);
            groupBox1.Location = new Point(0, -10);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(200, 459);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Enter += groupBox1_Enter;
            // 
            // btnExit
            // 
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnExit.ForeColor = SystemColors.ButtonHighlight;
            btnExit.Image = (Image)resources.GetObject("btnExit.Image");
            btnExit.ImageAlign = ContentAlignment.MiddleLeft;
            btnExit.Location = new Point(21, 244);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(154, 48);
            btnExit.TabIndex = 4;
            btnExit.Text = "      Çıkış";
            btnExit.TextAlign = ContentAlignment.MiddleRight;
            btnExit.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.ForeColor = SystemColors.ButtonHighlight;
            label2.Location = new Point(21, 39);
            label2.Name = "label2";
            label2.Size = new Size(164, 31);
            label2.TabIndex = 3;
            label2.Text = "Kontrol Menu";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(6, 70);
            label1.Name = "label1";
            label1.Size = new Size(185, 38);
            label1.TabIndex = 2;
            label1.Text = "______________";
            // 
            // BtnFuze
            // 
            BtnFuze.FlatAppearance.BorderSize = 0;
            BtnFuze.FlatStyle = FlatStyle.Flat;
            BtnFuze.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            BtnFuze.ForeColor = SystemColors.ButtonHighlight;
            BtnFuze.Image = (Image)resources.GetObject("BtnFuze.Image");
            BtnFuze.ImageAlign = ContentAlignment.MiddleLeft;
            BtnFuze.Location = new Point(21, 178);
            BtnFuze.Name = "BtnFuze";
            BtnFuze.Size = new Size(154, 48);
            BtnFuze.TabIndex = 1;
            BtnFuze.Text = "      Füze";
            BtnFuze.TextAlign = ContentAlignment.MiddleRight;
            BtnFuze.TextImageRelation = TextImageRelation.ImageBeforeText;
            BtnFuze.UseVisualStyleBackColor = true;
            BtnFuze.Click += BtnFuze_Click;
            // 
            // BtnRadar
            // 
            BtnRadar.FlatAppearance.BorderSize = 0;
            BtnRadar.FlatStyle = FlatStyle.Flat;
            BtnRadar.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            BtnRadar.ForeColor = SystemColors.ButtonHighlight;
            BtnRadar.Image = (Image)resources.GetObject("BtnRadar.Image");
            BtnRadar.ImageAlign = ContentAlignment.MiddleLeft;
            BtnRadar.Location = new Point(21, 124);
            BtnRadar.Name = "BtnRadar";
            BtnRadar.Size = new Size(154, 48);
            BtnRadar.TabIndex = 0;
            BtnRadar.Text = "      Radar";
            BtnRadar.TextAlign = ContentAlignment.MiddleRight;
            BtnRadar.TextImageRelation = TextImageRelation.ImageBeforeText;
            BtnRadar.UseVisualStyleBackColor = true;
            BtnRadar.Click += BtnRadar_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(261, 9);
            label4.Name = "label4";
            label4.Size = new Size(0, 20);
            label4.TabIndex = 3;
            // 
            // FuzeAnaliz
            // 
            FuzeAnaliz.BackColor = Color.FromArgb(120, 134, 107);
            FuzeAnaliz.BorderlineColor = Color.FromArgb(120, 134, 107);
            chartArea1.Name = "ChartArea1";
            FuzeAnaliz.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            FuzeAnaliz.Legends.Add(legend1);
            FuzeAnaliz.Location = new Point(197, 17);
            FuzeAnaliz.Name = "FuzeAnaliz";
            FuzeAnaliz.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.SeaGreen;
            series1.BackGradientStyle = System.Windows.Forms.DataVisualization.Charting.GradientStyle.LeftRight;
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Bar;
            series1.Color = Color.Red;
            series1.LabelBackColor = Color.Red;
            series1.LabelBorderColor = Color.Red;
            series1.Legend = "Legend1";
            series1.MarkerBorderColor = Color.FromArgb(192, 0, 0);
            series1.MarkerColor = Color.Red;
            series1.Name = "Füze Stok";
            FuzeAnaliz.Series.Add(series1);
            FuzeAnaliz.Size = new Size(488, 293);
            FuzeAnaliz.TabIndex = 1;
            FuzeAnaliz.Text = "chart1";
            FuzeAnaliz.Click += chart1_Click;
            // 
            // AnaMenu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(120, 134, 107);
            ClientSize = new Size(719, 322);
            Controls.Add(label4);
            Controls.Add(FuzeAnaliz);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "AnaMenu";
            Text = "AnaMenu";
            Load += AnaMenu_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)FuzeAnaliz).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private Button BtnRadar;
        private Button BtnFuze;
        private Label label1;
        private Label label2;
        private Label label4;
        private System.Windows.Forms.DataVisualization.Charting.Chart FuzeAnaliz;
        private Button btnExit;
    }
}