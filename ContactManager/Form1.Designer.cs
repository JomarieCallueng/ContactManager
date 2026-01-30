
namespace ContactsManager
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            txtFullName = new TextBox();
            txtEmail = new TextBox();
            mtbPhone = new MaskedTextBox();
            cmbGender = new ComboBox();
            dtpBirthDate = new DateTimePicker();
            btnAddContact = new Button();
            btnUpdateContact = new Button();
            btnRemoveSelected = new Button();
            btnClearAll = new Button();
            chkConfirmDelete = new CheckBox();
            btnExportCsv = new Button();
            cmbFilterGender = new ComboBox();
            txtSearch = new TextBox();
            btnApplyFilter = new Button();
            btnResetFilter = new Button();
            dgContacts = new DataGridView();
            statusStrip1 = new StatusStrip();
            lblStatus = new ToolStripStatusLabel();
            lblCounts = new ToolStripStatusLabel();
            errorProvider = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)dgContacts).BeginInit();
            statusStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
            SuspendLayout();
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(27, 12);
            txtFullName.Name = "txtFullName";
            txtFullName.PlaceholderText = "Full Name";
            txtFullName.Size = new Size(220, 23);
            txtFullName.TabIndex = 0;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(27, 41);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "Email";
            txtEmail.Size = new Size(220, 23);
            txtEmail.TabIndex = 1;
            // 
            // mtbPhone
            // 
            mtbPhone.Location = new Point(27, 72);
            mtbPhone.Mask = "00000000000";
            mtbPhone.Name = "mtbPhone";
            mtbPhone.Size = new Size(220, 23);
            mtbPhone.TabIndex = 2;
            // 
            // cmbGender
            // 
            cmbGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGender.Location = new Point(27, 113);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(220, 23);
            cmbGender.TabIndex = 3;
            // 
            // dtpBirthDate
            // 
            dtpBirthDate.Format = DateTimePickerFormat.Short;
            dtpBirthDate.Location = new Point(27, 153);
            dtpBirthDate.Name = "dtpBirthDate";
            dtpBirthDate.Size = new Size(220, 23);
            dtpBirthDate.TabIndex = 4;
            // 
            // btnAddContact
            // 
            btnAddContact.Location = new Point(27, 182);
            btnAddContact.Name = "btnAddContact";
            btnAddContact.Size = new Size(105, 30);
            btnAddContact.TabIndex = 5;
            btnAddContact.Text = "Add Contact";
            // 
            // btnUpdateContact
            // 
            btnUpdateContact.Location = new Point(142, 182);
            btnUpdateContact.Name = "btnUpdateContact";
            btnUpdateContact.Size = new Size(105, 30);
            btnUpdateContact.TabIndex = 6;
            btnUpdateContact.Text = "Update Selected";
            // 
            // btnRemoveSelected
            // 
            btnRemoveSelected.Location = new Point(27, 218);
            btnRemoveSelected.Name = "btnRemoveSelected";
            btnRemoveSelected.Size = new Size(105, 30);
            btnRemoveSelected.TabIndex = 7;
            btnRemoveSelected.Text = "Remove Selected";
            // 
            // btnClearAll
            // 
            btnClearAll.Location = new Point(142, 218);
            btnClearAll.Name = "btnClearAll";
            btnClearAll.Size = new Size(105, 30);
            btnClearAll.TabIndex = 9;
            btnClearAll.Text = "Clear All";
            // 
            // chkConfirmDelete
            // 
            chkConfirmDelete.Location = new Point(27, 263);
            chkConfirmDelete.Name = "chkConfirmDelete";
            chkConfirmDelete.Size = new Size(104, 24);
            chkConfirmDelete.TabIndex = 8;
            chkConfirmDelete.Text = "Confirm before deletion";
            // 
            // btnExportCsv
            // 
            btnExportCsv.Location = new Point(27, 293);
            btnExportCsv.Name = "btnExportCsv";
            btnExportCsv.Size = new Size(220, 30);
            btnExportCsv.TabIndex = 10;
            btnExportCsv.Text = "Export Visible to CSV";
            // 
            // cmbFilterGender
            // 
            cmbFilterGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilterGender.Location = new Point(321, 31);
            cmbFilterGender.Name = "cmbFilterGender";
            cmbFilterGender.Size = new Size(200, 23);
            cmbFilterGender.TabIndex = 11;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(553, 31);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search by Name or Email...";
            txtSearch.Size = new Size(200, 23);
            txtSearch.TabIndex = 12;
            // 
            // btnApplyFilter
            // 
            btnApplyFilter.Location = new Point(321, 70);
            btnApplyFilter.Name = "btnApplyFilter";
            btnApplyFilter.Size = new Size(201, 25);
            btnApplyFilter.TabIndex = 13;
            btnApplyFilter.Text = "Apply Filter";
            // 
            // btnResetFilter
            // 
            btnResetFilter.Location = new Point(553, 70);
            btnResetFilter.Name = "btnResetFilter";
            btnResetFilter.Size = new Size(200, 25);
            btnResetFilter.TabIndex = 14;
            btnResetFilter.Text = "Reset Filter";
            // 
            // dgContacts
            // 
            dgContacts.AllowUserToAddRows = false;
            dgContacts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgContacts.Location = new Point(296, 113);
            dgContacts.Name = "dgContacts";
            dgContacts.ReadOnly = true;
            dgContacts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgContacts.Size = new Size(481, 222);
            dgContacts.TabIndex = 15;
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblStatus, lblCounts });
            statusStrip1.Location = new Point(0, 338);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(800, 22);
            statusStrip1.TabIndex = 16;
            // 
            // lblStatus
            // 
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(39, 17);
            lblStatus.Text = "Ready";
            // 
            // lblCounts
            // 
            lblCounts.Name = "lblCounts";
            lblCounts.Size = new Size(101, 17);
            lblCounts.Text = "Visible: 0 / Total: 0";
            // 
            // errorProvider
            // 
            errorProvider.ContainerControl = this;
            // 
            // Form1
            // 
            ClientSize = new Size(800, 360);
            Controls.Add(txtFullName);
            Controls.Add(txtEmail);
            Controls.Add(mtbPhone);
            Controls.Add(cmbGender);
            Controls.Add(dtpBirthDate);
            Controls.Add(btnAddContact);
            Controls.Add(btnUpdateContact);
            Controls.Add(btnRemoveSelected);
            Controls.Add(chkConfirmDelete);
            Controls.Add(btnClearAll);
            Controls.Add(btnExportCsv);
            Controls.Add(cmbFilterGender);
            Controls.Add(txtSearch);
            Controls.Add(btnApplyFilter);
            Controls.Add(btnResetFilter);
            Controls.Add(dgContacts);
            Controls.Add(statusStrip1);
            Name = "Form1";
            Text = "Contacts Manager";
            ((System.ComponentModel.ISupportInitialize)dgContacts).EndInit();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.MaskedTextBox mtbPhone;
        private System.Windows.Forms.ComboBox cmbGender;
        private System.Windows.Forms.DateTimePicker dtpBirthDate;
        private System.Windows.Forms.Button btnAddContact;
        private System.Windows.Forms.Button btnUpdateContact;
        private System.Windows.Forms.Button btnRemoveSelected;
        private System.Windows.Forms.Button btnClearAll;
        private System.Windows.Forms.CheckBox chkConfirmDelete;
        private System.Windows.Forms.Button btnExportCsv;
        private System.Windows.Forms.ComboBox cmbFilterGender;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnApplyFilter;
        private System.Windows.Forms.Button btnResetFilter;
        private System.Windows.Forms.DataGridView dgContacts;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
        private System.Windows.Forms.ToolStripStatusLabel lblCounts;
        private System.Windows.Forms.ErrorProvider errorProvider;
    }
}
