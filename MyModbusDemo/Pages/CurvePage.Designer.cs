namespace MyModbusDemo
{
    partial class CurvePage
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
            Panel_Curve = new Panel();
            Lable_CurvePlaceholder = new Label();
            Panel_Curve.SuspendLayout();
            SuspendLayout();
            // 
            // Panel_Curve
            // 
            Panel_Curve.BackColor = Color.FromArgb(24, 30, 40);
            Panel_Curve.Controls.Add(Lable_CurvePlaceholder);
            Panel_Curve.Dock = DockStyle.Fill;
            Panel_Curve.Location = new Point(20, 20);
            Panel_Curve.Name = "Panel_Curve";
            Panel_Curve.Padding = new Padding(20);
            Panel_Curve.Size = new Size(980, 664);
            Panel_Curve.TabIndex = 0;
            // 
            // Lable_CurvePlaceholder
            // 
            Lable_CurvePlaceholder.Dock = DockStyle.Fill;
            Lable_CurvePlaceholder.Font = new Font("微软雅黑", 11F);
            Lable_CurvePlaceholder.ForeColor = Color.FromArgb(140, 150, 165);
            Lable_CurvePlaceholder.Location = new Point(20, 20);
            Lable_CurvePlaceholder.Name = "Lable_CurvePlaceholder";
            Lable_CurvePlaceholder.Size = new Size(940, 624);
            Lable_CurvePlaceholder.TabIndex = 0;
            Lable_CurvePlaceholder.Text = "历史曲线（待接入 ScottPlot）";
            Lable_CurvePlaceholder.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // CurvePage
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 244, 246);
            Controls.Add(Panel_Curve);
            Name = "CurvePage";
            Size = new Size(1020, 704);
            Panel_Curve.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel Panel_Curve;
        private Label Lable_CurvePlaceholder;
    }
}
