namespace MyModbusDemo
{
    partial class Form_AddPoint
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
            label_address = new Label();
            Txt_Address = new TextBox();
            label_type = new Label();
            Cmb_Type = new ComboBox();
            label_unit = new Label();
            Txt_Unit = new TextBox();
            label_high = new Label();
            Txt_High = new TextBox();
            label_low = new Label();
            Txt_Low = new TextBox();
            Chk_HighFirst = new CheckBox();
            Btn_Ok = new Button();
            Btn_Cancel = new Button();
            SuspendLayout();
            //
            // label_name
            //
            label_name.AutoSize = true;
            label_name.Location = new Point(24, 28);
            label_name.Name = "label_name";
            label_name.Size = new Size(68, 20);
            label_name.TabIndex = 0;
            label_name.Text = "点位名：";
            //
            // Txt_Name
            //
            Txt_Name.Location = new Point(110, 24);
            Txt_Name.Name = "Txt_Name";
            Txt_Name.Size = new Size(200, 27);
            Txt_Name.TabIndex = 1;
            //
            // label_address
            //
            label_address.AutoSize = true;
            label_address.Location = new Point(340, 28);
            label_address.Name = "label_address";
            label_address.Size = new Size(48, 20);
            label_address.TabIndex = 2;
            label_address.Text = "地址：";
            //
            // Txt_Address
            //
            Txt_Address.Location = new Point(400, 24);
            Txt_Address.Name = "Txt_Address";
            Txt_Address.Size = new Size(120, 27);
            Txt_Address.TabIndex = 3;
            //
            // label_type
            //
            label_type.AutoSize = true;
            label_type.Location = new Point(24, 68);
            label_type.Name = "label_type";
            label_type.Size = new Size(48, 20);
            label_type.TabIndex = 4;
            label_type.Text = "类型：";
            //
            // Cmb_Type
            //
            Cmb_Type.DropDownStyle = ComboBoxStyle.DropDownList;
            Cmb_Type.FormattingEnabled = true;
            Cmb_Type.Items.AddRange(new object[] { "Int", "Float" });
            Cmb_Type.Location = new Point(110, 64);
            Cmb_Type.Name = "Cmb_Type";
            Cmb_Type.Size = new Size(120, 28);
            Cmb_Type.TabIndex = 5;
            //
            // label_unit
            //
            label_unit.AutoSize = true;
            label_unit.Location = new Point(340, 68);
            label_unit.Name = "label_unit";
            label_unit.Size = new Size(48, 20);
            label_unit.TabIndex = 6;
            label_unit.Text = "单位：";
            //
            // Txt_Unit
            //
            Txt_Unit.Location = new Point(400, 64);
            Txt_Unit.Name = "Txt_Unit";
            Txt_Unit.Size = new Size(120, 27);
            Txt_Unit.TabIndex = 7;
            //
            // label_high
            //
            label_high.AutoSize = true;
            label_high.Location = new Point(24, 108);
            label_high.Name = "label_high";
            label_high.Size = new Size(48, 20);
            label_high.TabIndex = 8;
            label_high.Text = "上限：";
            //
            // Txt_High
            //
            Txt_High.Location = new Point(110, 104);
            Txt_High.Name = "Txt_High";
            Txt_High.Size = new Size(120, 27);
            Txt_High.TabIndex = 9;
            //
            // label_low
            //
            label_low.AutoSize = true;
            label_low.Location = new Point(340, 108);
            label_low.Name = "label_low";
            label_low.Size = new Size(48, 20);
            label_low.TabIndex = 10;
            label_low.Text = "下限：";
            //
            // Txt_Low
            //
            Txt_Low.Location = new Point(400, 104);
            Txt_Low.Name = "Txt_Low";
            Txt_Low.Size = new Size(120, 27);
            Txt_Low.TabIndex = 11;
            //
            // Chk_HighFirst
            //
            Chk_HighFirst.AutoSize = true;
            Chk_HighFirst.Checked = true;
            Chk_HighFirst.CheckState = CheckState.Checked;
            Chk_HighFirst.Location = new Point(110, 144);
            Chk_HighFirst.Name = "Chk_HighFirst";
            Chk_HighFirst.Size = new Size(200, 24);
            Chk_HighFirst.TabIndex = 12;
            Chk_HighFirst.Text = "高字在前（只对 Float 有用）";
            Chk_HighFirst.UseVisualStyleBackColor = true;
            //
            // Btn_Ok
            //
            Btn_Ok.Location = new Point(24, 184);
            Btn_Ok.Name = "Btn_Ok";
            Btn_Ok.Size = new Size(92, 30);
            Btn_Ok.TabIndex = 13;
            Btn_Ok.Text = "添加";
            Btn_Ok.UseVisualStyleBackColor = true;
            Btn_Ok.Click += Btn_Ok_Click;
            //
            // Btn_Cancel
            //
            Btn_Cancel.Location = new Point(126, 184);
            Btn_Cancel.Name = "Btn_Cancel";
            Btn_Cancel.Size = new Size(92, 30);
            Btn_Cancel.TabIndex = 14;
            Btn_Cancel.Text = "取消";
            Btn_Cancel.UseVisualStyleBackColor = true;
            Btn_Cancel.Click += Btn_Cancel_Click;
            //
            // Form_AddPoint
            //
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(544, 232);
            Controls.Add(Btn_Cancel);
            Controls.Add(Btn_Ok);
            Controls.Add(Chk_HighFirst);
            Controls.Add(Txt_Low);
            Controls.Add(label_low);
            Controls.Add(Txt_High);
            Controls.Add(label_high);
            Controls.Add(Txt_Unit);
            Controls.Add(label_unit);
            Controls.Add(Cmb_Type);
            Controls.Add(label_type);
            Controls.Add(Txt_Address);
            Controls.Add(label_address);
            Controls.Add(Txt_Name);
            Controls.Add(label_name);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form_AddPoint";
            StartPosition = FormStartPosition.CenterParent;
            Text = "添加点位";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label_name;
        private TextBox Txt_Name;
        private Label label_address;
        private TextBox Txt_Address;
        private Label label_type;
        private ComboBox Cmb_Type;
        private Label label_unit;
        private TextBox Txt_Unit;
        private Label label_high;
        private TextBox Txt_High;
        private Label label_low;
        private TextBox Txt_Low;
        private CheckBox Chk_HighFirst;
        private Button Btn_Ok;
        private Button Btn_Cancel;
    }
}
