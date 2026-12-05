namespace MyModbusDemo
{
    partial class Form_AddDevice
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
            label_name = new Label();
            Txt_Name = new TextBox();
            label_slave = new Label();
            Nud_Slave = new NumericUpDown();
            label_points = new Label();
            Dgv_Points = new DataGridView();
            Col_PointName = new DataGridViewTextBoxColumn();
            Col_PointAddress = new DataGridViewTextBoxColumn();
            Col_PointType = new DataGridViewComboBoxColumn();
            Col_PointHighFirst = new DataGridViewCheckBoxColumn();
            Col_PointUnit = new DataGridViewTextBoxColumn();
            Col_PointHigh = new DataGridViewTextBoxColumn();
            Col_PointLow = new DataGridViewTextBoxColumn();
            Btn_Ok = new Button();
            Btn_Cancel = new Button();
            ((System.ComponentModel.ISupportInitialize)Nud_Slave).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Dgv_Points).BeginInit();
            SuspendLayout();
            // 
            // label_name
            // 
            label_name.AutoSize = true;
            label_name.Location = new Point(24, 28);
            label_name.Name = "label_name";
            label_name.Size = new Size(68, 20);
            label_name.TabIndex = 0;
            label_name.Text = "设备名：";
            // 
            // Txt_Name
            // 
            Txt_Name.Location = new Point(110, 24);
            Txt_Name.Name = "Txt_Name";
            Txt_Name.Size = new Size(240, 27);
            Txt_Name.TabIndex = 1;
            // 
            // label_slave
            // 
            label_slave.AutoSize = true;
            label_slave.Location = new Point(380, 28);
            label_slave.Name = "label_slave";
            label_slave.Size = new Size(68, 20);
            label_slave.TabIndex = 2;
            label_slave.Text = "从站号：";
            // 
            // Nud_Slave
            // 
            Nud_Slave.Location = new Point(450, 24);
            Nud_Slave.Maximum = new decimal(new int[] { 247, 0, 0, 0 });
            Nud_Slave.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            Nud_Slave.Name = "Nud_Slave";
            Nud_Slave.Size = new Size(90, 27);
            Nud_Slave.TabIndex = 3;
            Nud_Slave.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label_points
            // 
            label_points.AutoSize = true;
            label_points.Location = new Point(24, 68);
            label_points.Name = "label_points";
            label_points.Size = new Size(320, 20);
            label_points.TabIndex = 4;
            label_points.Text = "点位（最下面那行留空就是新增一行，选中行按 Delete 删除）：";
            // 
            // Dgv_Points
            // 
            Dgv_Points.AllowUserToAddRows = true;
            Dgv_Points.AllowUserToDeleteRows = true;
            Dgv_Points.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Dgv_Points.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Dgv_Points.Columns.AddRange(new DataGridViewColumn[] { Col_PointName, Col_PointAddress, Col_PointType, Col_PointHighFirst, Col_PointUnit, Col_PointHigh, Col_PointLow });
            Dgv_Points.Location = new Point(24, 96);
            Dgv_Points.Name = "Dgv_Points";
            Dgv_Points.RowHeadersVisible = false;
            Dgv_Points.RowTemplate.Height = 26;
            Dgv_Points.Size = new Size(672, 280);
            Dgv_Points.TabIndex = 5;
            // 
            // Col_PointName
            // 
            Col_PointName.FillWeight = 3F;
            Col_PointName.HeaderText = "点位";
            Col_PointName.Name = "Col_PointName";
            // 
            // Col_PointAddress
            // 
            Col_PointAddress.FillWeight = 1.2F;
            Col_PointAddress.HeaderText = "地址";
            Col_PointAddress.Name = "Col_PointAddress";
            // 
            // Col_PointType
            // 
            Col_PointType.FillWeight = 1.2F;
            Col_PointType.HeaderText = "类型";
            Col_PointType.Items.AddRange(new object[] { "Int", "Float" });
            Col_PointType.Name = "Col_PointType";
            // 
            // Col_PointHighFirst
            // 
            Col_PointHighFirst.FillWeight = 1.5F;
            Col_PointHighFirst.HeaderText = "高字在前";
            Col_PointHighFirst.Name = "Col_PointHighFirst";
            // 
            // Col_PointUnit
            // 
            Col_PointUnit.FillWeight = 1.2F;
            Col_PointUnit.HeaderText = "单位";
            Col_PointUnit.Name = "Col_PointUnit";
            // 
            // Col_PointHigh
            // 
            Col_PointHigh.FillWeight = 1.4F;
            Col_PointHigh.HeaderText = "上限";
            Col_PointHigh.Name = "Col_PointHigh";
            // 
            // Col_PointLow
            // 
            Col_PointLow.FillWeight = 1.4F;
            Col_PointLow.HeaderText = "下限";
            Col_PointLow.Name = "Col_PointLow";
            // 
            // Btn_Ok
            // 
            Btn_Ok.Location = new Point(24, 392);
            Btn_Ok.Name = "Btn_Ok";
            Btn_Ok.Size = new Size(92, 30);
            Btn_Ok.TabIndex = 6;
            Btn_Ok.Text = "添加";
            Btn_Ok.UseVisualStyleBackColor = true;
            Btn_Ok.Click += Btn_Ok_Click;
            // 
            // Btn_Cancel
            // 
            Btn_Cancel.Location = new Point(126, 392);
            Btn_Cancel.Name = "Btn_Cancel";
            Btn_Cancel.Size = new Size(92, 30);
            Btn_Cancel.TabIndex = 7;
            Btn_Cancel.Text = "取消";
            Btn_Cancel.UseVisualStyleBackColor = true;
            Btn_Cancel.Click += Btn_Cancel_Click;
            // 
            // Form_AddDevice
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(720, 440);
            Controls.Add(Btn_Cancel);
            Controls.Add(Btn_Ok);
            Controls.Add(Dgv_Points);
            Controls.Add(label_points);
            Controls.Add(Nud_Slave);
            Controls.Add(label_slave);
            Controls.Add(Txt_Name);
            Controls.Add(label_name);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form_AddDevice";
            StartPosition = FormStartPosition.CenterParent;
            Text = "添加设备";
            ((System.ComponentModel.ISupportInitialize)Nud_Slave).EndInit();
            ((System.ComponentModel.ISupportInitialize)Dgv_Points).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label_name;
        private TextBox Txt_Name;
        private Label label_slave;
        private NumericUpDown Nud_Slave;
        private Label label_points;
        private DataGridView Dgv_Points;
        private DataGridViewTextBoxColumn Col_PointName;
        private DataGridViewTextBoxColumn Col_PointAddress;
        private DataGridViewComboBoxColumn Col_PointType;
        private DataGridViewCheckBoxColumn Col_PointHighFirst;
        private DataGridViewTextBoxColumn Col_PointUnit;
        private DataGridViewTextBoxColumn Col_PointHigh;
        private DataGridViewTextBoxColumn Col_PointLow;
        private Button Btn_Ok;
        private Button Btn_Cancel;
    }
}
