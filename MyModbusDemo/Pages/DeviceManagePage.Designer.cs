namespace MyModbusDemo
{
    partial class DeviceManagePage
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

        #region Component Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Lable_Placeholder = new Label();
            SuspendLayout();
            // 
            // Lable_Placeholder
            // 
            Lable_Placeholder.Dock = DockStyle.Fill;
            Lable_Placeholder.Font = new Font("微软雅黑", 11F);
            Lable_Placeholder.ForeColor = Color.FromArgb(148, 163, 184);
            Lable_Placeholder.Location = new Point(0, 0);
            Lable_Placeholder.Name = "Lable_Placeholder";
            Lable_Placeholder.Size = new Size(1020, 704);
            Lable_Placeholder.TabIndex = 0;
            Lable_Placeholder.Text = "设备管理（待实现）";
            Lable_Placeholder.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // DeviceManagePage
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 244, 246);
            Controls.Add(Lable_Placeholder);
            Name = "DeviceManagePage";
            Size = new Size(1020, 704);
            ResumeLayout(false);
        }

        #endregion

        private Label Lable_Placeholder;
    }
}
