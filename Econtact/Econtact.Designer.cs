namespace Econtact
{
    partial class Econtact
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Econtact));
            lblContactID = new Label();
            lblFirstName = new Label();
            lblGender = new Label();
            lblLastName = new Label();
            lblContactNumber = new Label();
            lblAddress = new Label();
            txtboxContactID = new TextBox();
            txtboxAddress = new TextBox();
            txtboxContactNumber = new TextBox();
            txtboxLastName = new TextBox();
            txtboxFirstName = new TextBox();
            cmbGender = new ComboBox();
            dgvContactList = new DataGridView();
            lblSearch = new Label();
            txtboxSearch = new TextBox();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnClear = new Button();
            btnDelete = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvContactList).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // lblContactID
            // 
            lblContactID.AutoSize = true;
            lblContactID.BackColor = Color.Transparent;
            lblContactID.Font = new Font("Segoe UI", 12.2264156F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblContactID.Location = new Point(125, 184);
            lblContactID.Name = "lblContactID";
            lblContactID.Size = new Size(96, 25);
            lblContactID.TabIndex = 0;
            lblContactID.Text = "Contact ID";
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.BackColor = Color.Transparent;
            lblFirstName.Font = new Font("Segoe UI", 12.2264156F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFirstName.Location = new Point(125, 229);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(97, 25);
            lblFirstName.TabIndex = 4;
            lblFirstName.Text = "First Name";
            // 
            // lblGender
            // 
            lblGender.AutoSize = true;
            lblGender.BackColor = Color.Transparent;
            lblGender.Font = new Font("Segoe UI", 12.2264156F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblGender.Location = new Point(127, 578);
            lblGender.Name = "lblGender";
            lblGender.Size = new Size(69, 25);
            lblGender.TabIndex = 5;
            lblGender.Text = "Gender";
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = true;
            lblLastName.BackColor = Color.Transparent;
            lblLastName.Font = new Font("Segoe UI", 12.2264156F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLastName.Location = new Point(127, 278);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(95, 25);
            lblLastName.TabIndex = 6;
            lblLastName.Text = "Last Name";
            // 
            // lblContactNumber
            // 
            lblContactNumber.AutoSize = true;
            lblContactNumber.BackColor = Color.Transparent;
            lblContactNumber.Font = new Font("Segoe UI", 12.2264156F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblContactNumber.Location = new Point(125, 324);
            lblContactNumber.Name = "lblContactNumber";
            lblContactNumber.Size = new Size(106, 25);
            lblContactNumber.TabIndex = 7;
            lblContactNumber.Text = "Contact No.";
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.BackColor = Color.Transparent;
            lblAddress.Font = new Font("Segoe UI", 12.2264156F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAddress.Location = new Point(125, 381);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(77, 25);
            lblAddress.TabIndex = 8;
            lblAddress.Text = "Address";
            lblAddress.Click += label8_Click;
            // 
            // txtboxContactID
            // 
            txtboxContactID.Font = new Font("Segoe UI", 12.2264156F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtboxContactID.Location = new Point(267, 181);
            txtboxContactID.Name = "txtboxContactID";
            txtboxContactID.ReadOnly = true;
            txtboxContactID.Size = new Size(320, 31);
            txtboxContactID.TabIndex = 9;
            // 
            // txtboxAddress
            // 
            txtboxAddress.Font = new Font("Segoe UI", 12.2264156F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtboxAddress.Location = new Point(267, 367);
            txtboxAddress.Multiline = true;
            txtboxAddress.Name = "txtboxAddress";
            txtboxAddress.Size = new Size(320, 167);
            txtboxAddress.TabIndex = 11;
            // 
            // txtboxContactNumber
            // 
            txtboxContactNumber.Font = new Font("Segoe UI", 12.2264156F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtboxContactNumber.Location = new Point(267, 321);
            txtboxContactNumber.Name = "txtboxContactNumber";
            txtboxContactNumber.Size = new Size(320, 31);
            txtboxContactNumber.TabIndex = 12;
            // 
            // txtboxLastName
            // 
            txtboxLastName.Font = new Font("Segoe UI", 12.2264156F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtboxLastName.Location = new Point(267, 275);
            txtboxLastName.Name = "txtboxLastName";
            txtboxLastName.Size = new Size(320, 31);
            txtboxLastName.TabIndex = 13;
            // 
            // txtboxFirstName
            // 
            txtboxFirstName.Font = new Font("Segoe UI", 12.2264156F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtboxFirstName.Location = new Point(267, 226);
            txtboxFirstName.Name = "txtboxFirstName";
            txtboxFirstName.Size = new Size(320, 31);
            txtboxFirstName.TabIndex = 14;
            // 
            // cmbGender
            // 
            cmbGender.Font = new Font("Segoe UI", 12.2264156F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbGender.FormattingEnabled = true;
            cmbGender.Items.AddRange(new object[] { "Male", "Female" });
            cmbGender.Location = new Point(267, 575);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(320, 33);
            cmbGender.TabIndex = 15;
            // 
            // dgvContactList
            // 
            dgvContactList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvContactList.Location = new Point(657, 226);
            dgvContactList.Name = "dgvContactList";
            dgvContactList.RowHeadersWidth = 45;
            dgvContactList.Size = new Size(585, 382);
            dgvContactList.TabIndex = 16;
            dgvContactList.RowHeaderMouseClick += dgvContactList_RowHeaderMouseClick;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.BackColor = Color.Transparent;
            lblSearch.Font = new Font("Segoe UI", 12.2264156F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSearch.ImageAlign = ContentAlignment.MiddleLeft;
            lblSearch.Location = new Point(657, 184);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(64, 25);
            lblSearch.TabIndex = 17;
            lblSearch.Text = "Search";
            // 
            // txtboxSearch
            // 
            txtboxSearch.Font = new Font("Segoe UI", 12.2264156F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtboxSearch.Location = new Point(727, 181);
            txtboxSearch.Name = "txtboxSearch";
            txtboxSearch.Size = new Size(512, 31);
            txtboxSearch.TabIndex = 18;
            txtboxSearch.TextChanged += txtboxSearch_TextChanged;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(552, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(283, 125);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 19;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(1288, 12);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(81, 55);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 20;
            pictureBox2.TabStop = false;
            pictureBox2.Click += pictureBox2_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.SpringGreen;
            btnAdd.Font = new Font("Segoe UI", 12.2264156F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAdd.Location = new Point(353, 711);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(125, 49);
            btnAdd.TabIndex = 21;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.DeepSkyBlue;
            btnUpdate.Font = new Font("Segoe UI", 12.2264156F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnUpdate.Location = new Point(527, 711);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(125, 49);
            btnUpdate.TabIndex = 22;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.Yellow;
            btnClear.Font = new Font("Segoe UI", 12.2264156F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnClear.Location = new Point(846, 711);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(125, 49);
            btnClear.TabIndex = 24;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Crimson;
            btnDelete.Font = new Font("Segoe UI", 12.2264156F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDelete.Location = new Point(685, 711);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(125, 49);
            btnDelete.TabIndex = 23;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // Econtact
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1381, 827);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Controls.Add(txtboxSearch);
            Controls.Add(lblSearch);
            Controls.Add(dgvContactList);
            Controls.Add(cmbGender);
            Controls.Add(txtboxFirstName);
            Controls.Add(txtboxLastName);
            Controls.Add(txtboxContactNumber);
            Controls.Add(txtboxAddress);
            Controls.Add(txtboxContactID);
            Controls.Add(lblAddress);
            Controls.Add(lblContactNumber);
            Controls.Add(lblLastName);
            Controls.Add(lblGender);
            Controls.Add(lblFirstName);
            Controls.Add(lblContactID);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Econtact";
            Text = "Form1";
            Load += Econtact_Load;
            ((System.ComponentModel.ISupportInitialize)dgvContactList).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblContactID;
        private Label lblFirstName;
        private Label lblGender;
        private Label lblLastName;
        private Label lblContactNumber;
        private Label lblAddress;
        private TextBox txtboxContactID;
        private TextBox txtboxAddress;
        private TextBox txtboxContactNumber;
        private TextBox txtboxLastName;
        private TextBox txtboxFirstName;
        private ComboBox cmbGender;
        private DataGridView dgvContactList;
        private Label lblSearch;
        private TextBox txtboxSearch;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnClear;
        private Button btnDelete;
    }
}
