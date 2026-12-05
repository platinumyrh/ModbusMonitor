namespace MyModbusDemo
{
    partial class UserManagePage
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise false.</param>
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
            Dgv_Users = new DataGridView();
            Col_Id = new DataGridViewTextBoxColumn();
            Col_Username = new DataGridViewTextBoxColumn();
            Col_Role = new DataGridViewTextBoxColumn();
            Btn_SetAdmin = new Button();
            ((System.ComponentModel.ISupportInitialize)Dgv_Users).BeginInit();
            SuspendLayout();
            // 
            // Dgv_Users
            // 
            Dgv_Users.AllowUserToAddRows = false;
            Dgv_Users.AllowUserToDeleteRows = false;
            Dgv_Users.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Dgv_Users.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Dgv_Users.Columns.AddRange(new DataGridViewColumn[] { Col_Id, Col_Username, Col_Role });
            Dgv_Users.Location = new Point(20, 66);
            Dgv_Users.MultiSelect = false;
            Dgv_Users.Name = "Dgv_Users";
            Dgv_Users.ReadOnly = true;
            Dgv_Users.RowHeadersVisible = false;
            Dgv_Users.RowTemplate.Height = 26;
            Dgv_Users.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            Dgv_Users.Size = new Size(980, 618);
            Dgv_Users.TabIndex = 1;
            // 
            // Col_Id
            // 
            Col_Id.HeaderText = "Id";
            Col_Id.Name = "Col_Id";
            Col_Id.ReadOnly = true;
            Col_Id.Width = 80;
            // 
            // Col_Username
            // 
            Col_Username.HeaderText = "用户名";
            Col_Username.Name = "Col_Username";
            Col_Username.ReadOnly = true;
            Col_Username.Width = 240;
            // 
            // Col_Role
            // 
            Col_Role.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Col_Role.HeaderText = "权限";
            Col_Role.Name = "Col_Role";
            Col_Role.ReadOnly = true;
            // 
            // Btn_SetAdmin
            // 
            Btn_SetAdmin.Location = new Point(20, 20);
            Btn_SetAdmin.Name = "Btn_SetAdmin";
            Btn_SetAdmin.Size = new Size(120, 32);
            Btn_SetAdmin.TabIndex = 0;
            Btn_SetAdmin.Text = "设为管理员";
            Btn_SetAdmin.UseVisualStyleBackColor = true;
            Btn_SetAdmin.Click += Btn_SetAdmin_Click;
            // 
            // UserManagePage
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 244, 246);
            Controls.Add(Dgv_Users);
            Controls.Add(Btn_SetAdmin);
            Name = "UserManagePage";
            Size = new Size(1020, 704);
            ((System.ComponentModel.ISupportInitialize)Dgv_Users).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView Dgv_Users;
        private DataGridViewTextBoxColumn Col_Id;
        private DataGridViewTextBoxColumn Col_Username;
        private DataGridViewTextBoxColumn Col_Role;
        private Button Btn_SetAdmin;
    }
}
