namespace WinForms.CategorySummaryDetail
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
        private void InitializeComponent()
        {
            dgvCategorySale = new DataGridView();
            dgvCategorySaleDetail = new DataGridView();
            label1 = new Label();
            cboCountry = new ComboBox();
            label2 = new Label();
            cboCity = new ComboBox();
            btnShow = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvCategorySale).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvCategorySaleDetail).BeginInit();
            SuspendLayout();
            // 
            // dgvCategorySale
            // 
            dgvCategorySale.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvCategorySale.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCategorySale.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCategorySale.Location = new Point(13, 59);
            dgvCategorySale.Margin = new Padding(4, 3, 4, 3);
            dgvCategorySale.Name = "dgvCategorySale";
            dgvCategorySale.Size = new Size(763, 273);
            dgvCategorySale.TabIndex = 0;
            dgvCategorySale.CellClick += dgvCategorySale_CellClick;
            // 
            // dgvCategorySaleDetail
            // 
            dgvCategorySaleDetail.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCategorySaleDetail.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCategorySaleDetail.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCategorySaleDetail.Location = new Point(13, 350);
            dgvCategorySaleDetail.Margin = new Padding(4, 3, 4, 3);
            dgvCategorySaleDetail.Name = "dgvCategorySaleDetail";
            dgvCategorySaleDetail.Size = new Size(763, 290);
            dgvCategorySaleDetail.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(13, 20);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(135, 21);
            label1.TabIndex = 2;
            label1.Text = "ประเทศที่ตั้งของลูกค้า";
            // 
            // cboCountry
            // 
            cboCountry.FormattingEnabled = true;
            cboCountry.Location = new Point(159, 17);
            cboCountry.Name = "cboCountry";
            cboCountry.Size = new Size(159, 29);
            cboCountry.TabIndex = 3;
            cboCountry.SelectedValueChanged += cboCountry_SelectedValueChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(333, 20);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(119, 21);
            label2.TabIndex = 4;
            label2.Text = "เมืองที่ตั้งของลูกค้า";
            // 
            // cboCity
            // 
            cboCity.FormattingEnabled = true;
            cboCity.Location = new Point(464, 17);
            cboCity.Name = "cboCity";
            cboCity.Size = new Size(184, 29);
            cboCity.TabIndex = 5;
            // 
            // btnShow
            // 
            btnShow.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnShow.Location = new Point(671, 17);
            btnShow.Name = "btnShow";
            btnShow.Size = new Size(68, 29);
            btnShow.TabIndex = 6;
            btnShow.Text = "แสดง";
            btnShow.UseVisualStyleBackColor = true;
            btnShow.Click += btnShow_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(788, 652);
            Controls.Add(btnShow);
            Controls.Add(cboCity);
            Controls.Add(label2);
            Controls.Add(cboCountry);
            Controls.Add(label1);
            Controls.Add(dgvCategorySaleDetail);
            Controls.Add(dgvCategorySale);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCategorySale).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvCategorySaleDetail).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvCategorySale;
        private DataGridView dgvCategorySaleDetail;
        private Label label1;
        private ComboBox cboCountry;
        private Label label2;
        private ComboBox cboCity;
        private Button btnShow;
    }
}
