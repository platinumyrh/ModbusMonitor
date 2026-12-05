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
            Panel_Left = new Panel();
            Clb_Points = new CheckedListBox();
            Btn_ResetView = new Button();
            Chk_ShowDeleted = new CheckBox();
            Lable_Points = new Label();
            Panel_Curve = new Panel();
            Plot_Curve = new ScottPlot.WinForms.FormsPlot();
            Panel_Left.SuspendLayout();
            Panel_Curve.SuspendLayout();
            SuspendLayout();
            // 
            // Panel_Left
            // 
            Panel_Left.BackColor = Color.White;
            Panel_Left.Controls.Add(Clb_Points);
            Panel_Left.Controls.Add(Btn_ResetView);
            Panel_Left.Controls.Add(Chk_ShowDeleted);
            Panel_Left.Controls.Add(Lable_Points);
            Panel_Left.Dock = DockStyle.Left;
            Panel_Left.Location = new Point(0, 0);
            Panel_Left.Name = "Panel_Left";
            Panel_Left.Padding = new Padding(12);
            Panel_Left.Size = new Size(260, 704);
            Panel_Left.TabIndex = 1;
            // 
            // Clb_Points
            // 
            Clb_Points.CheckOnClick = true;
            Clb_Points.Dock = DockStyle.Fill;
            Clb_Points.FormattingEnabled = true;
            Clb_Points.IntegralHeight = false;
            Clb_Points.Location = new Point(12, 40);
            Clb_Points.Name = "Clb_Points";
            Clb_Points.Size = new Size(236, 594);
            Clb_Points.TabIndex = 1;
            // 
            // Btn_ResetView
            // 
            Btn_ResetView.Dock = DockStyle.Bottom;
            Btn_ResetView.Location = new Point(12, 634);
            Btn_ResetView.Name = "Btn_ResetView";
            Btn_ResetView.Size = new Size(236, 34);
            Btn_ResetView.TabIndex = 3;
            Btn_ResetView.Text = "回位";
            Btn_ResetView.UseVisualStyleBackColor = true;
            Btn_ResetView.Click += Btn_ResetView_Click;
            // 
            // Chk_ShowDeleted
            // 
            Chk_ShowDeleted.Dock = DockStyle.Bottom;
            Chk_ShowDeleted.Location = new Point(12, 668);
            Chk_ShowDeleted.Name = "Chk_ShowDeleted";
            Chk_ShowDeleted.Size = new Size(236, 24);
            Chk_ShowDeleted.TabIndex = 2;
            Chk_ShowDeleted.Text = "显示已删除的点位";
            Chk_ShowDeleted.UseVisualStyleBackColor = true;
            Chk_ShowDeleted.CheckedChanged += Chk_ShowDeleted_CheckedChanged;
            // 
            // Lable_Points
            // 
            Lable_Points.Dock = DockStyle.Top;
            Lable_Points.Location = new Point(12, 12);
            Lable_Points.Name = "Lable_Points";
            Lable_Points.Size = new Size(236, 28);
            Lable_Points.TabIndex = 0;
            Lable_Points.Text = "点位（只能勾选相同单位的）";
            Lable_Points.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // Panel_Curve
            // 
            Panel_Curve.BackColor = Color.White;
            Panel_Curve.Controls.Add(Plot_Curve);
            Panel_Curve.Dock = DockStyle.Fill;
            Panel_Curve.Location = new Point(260, 0);
            Panel_Curve.Name = "Panel_Curve";
            Panel_Curve.Padding = new Padding(12);
            Panel_Curve.Size = new Size(760, 704);
            Panel_Curve.TabIndex = 0;
            // 
            // Plot_Curve
            // 
            Plot_Curve.Dock = DockStyle.Fill;
            Plot_Curve.Location = new Point(12, 12);
            Plot_Curve.Name = "Plot_Curve";
            Plot_Curve.Size = new Size(736, 680);
            Plot_Curve.TabIndex = 0;
            // 
            // CurvePage
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 244, 246);
            Controls.Add(Panel_Curve);
            Controls.Add(Panel_Left);
            Name = "CurvePage";
            Size = new Size(1020, 704);
            Panel_Left.ResumeLayout(false);
            Panel_Curve.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel Panel_Left;
        private CheckedListBox Clb_Points;
        private Button Btn_ResetView;
        private CheckBox Chk_ShowDeleted;
        private Label Lable_Points;
        private Panel Panel_Curve;
        private ScottPlot.WinForms.FormsPlot Plot_Curve;
    }
}
