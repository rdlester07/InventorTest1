namespace InventorDrawingCopier.UI
{
    partial class CopyDrawingForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblDrawingPath;
        private System.Windows.Forms.Label lblDestination;
        private System.Windows.Forms.TextBox txtDestinationFolder;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.DataGridView dgvFiles;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colCheck;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKind;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrigPath;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNewName;
        private System.Windows.Forms.Label lblNote;
        private System.Windows.Forms.Button btnSelectAll;
        private System.Windows.Forms.Button btnSelectNone;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnCopy;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Panel pnlTop;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblDrawingPath = new System.Windows.Forms.Label();
            this.lblDestination = new System.Windows.Forms.Label();
            this.txtDestinationFolder = new System.Windows.Forms.TextBox();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.dgvFiles = new System.Windows.Forms.DataGridView();
            this.colCheck = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colKind = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOrigPath = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNewName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblNote = new System.Windows.Forms.Label();
            this.btnSelectAll = new System.Windows.Forms.Button();
            this.btnSelectNone = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnCopy = new System.Windows.Forms.Button();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.pnlTop = new System.Windows.Forms.Panel();

            ((System.ComponentModel.ISupportInitialize)(this.dgvFiles)).BeginInit();
            this.pnlBottom.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.SuspendLayout();

            // Form
            this.Text = "Copy Drawing Files";
            this.Size = new System.Drawing.Size(960, 620);
            this.MinimumSize = new System.Drawing.Size(800, 500);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Font = new System.Drawing.Font("Segoe UI", 9F);

            // pnlTop
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Height = 80;
            this.pnlTop.Padding = new System.Windows.Forms.Padding(8);

            // lblDrawingPath
            this.lblDrawingPath.AutoSize = false;
            this.lblDrawingPath.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDrawingPath.Height = 22;
            this.lblDrawingPath.Text = "Drawing: ";
            this.lblDrawingPath.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

            // lblDestination
            this.lblDestination.AutoSize = true;
            this.lblDestination.Text = "Destination Folder:";
            this.lblDestination.Location = new System.Drawing.Point(8, 30);

            // txtDestinationFolder
            this.txtDestinationFolder.Location = new System.Drawing.Point(130, 27);
            this.txtDestinationFolder.Width = 650;
            this.txtDestinationFolder.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Top;

            // btnBrowse
            this.btnBrowse.Text = "Browse...";
            this.btnBrowse.Location = new System.Drawing.Point(790, 25);
            this.btnBrowse.Width = 80;
            this.btnBrowse.Anchor = System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Top;
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);

            this.pnlTop.Controls.Add(this.lblDrawingPath);
            this.pnlTop.Controls.Add(this.lblDestination);
            this.pnlTop.Controls.Add(this.txtDestinationFolder);
            this.pnlTop.Controls.Add(this.btnBrowse);

            // dgvFiles columns
            this.colCheck.HeaderText = "Copy?";
            this.colCheck.Width = 50;
            this.colCheck.ReadOnly = false;
            this.colCheck.Name = "colCheck";

            this.colKind.HeaderText = "Type";
            this.colKind.Width = 80;
            this.colKind.ReadOnly = true;
            this.colKind.Name = "colKind";

            this.colOrigPath.HeaderText = "Original File";
            this.colOrigPath.Width = 420;
            this.colOrigPath.ReadOnly = true;
            this.colOrigPath.Name = "colOrigPath";

            this.colNewName.HeaderText = "New Name (without extension)";
            this.colNewName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colNewName.ReadOnly = false;
            this.colNewName.Name = "colNewName";

            // dgvFiles
            this.dgvFiles.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvFiles.AllowUserToAddRows = false;
            this.dgvFiles.AllowUserToDeleteRows = false;
            this.dgvFiles.RowHeadersVisible = false;
            this.dgvFiles.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFiles.MultiSelect = true;
            this.dgvFiles.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnKeystrokeOrF2;
            this.dgvFiles.Columns.Add(this.colCheck);
            this.dgvFiles.Columns.Add(this.colKind);
            this.dgvFiles.Columns.Add(this.colOrigPath);
            this.dgvFiles.Columns.Add(this.colNewName);
            this.dgvFiles.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.AliceBlue;

            // pnlBottom
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Height = 80;
            this.pnlBottom.Padding = new System.Windows.Forms.Padding(8);

            // lblNote
            this.lblNote.Text = "Note: Unchecked files will NOT be copied. Assembly references to unchecked files will continue pointing to their original locations.";
            this.lblNote.Location = new System.Drawing.Point(8, 6);
            this.lblNote.AutoSize = false;
            this.lblNote.Width = 700;
            this.lblNote.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic);
            this.lblNote.ForeColor = System.Drawing.Color.DimGray;

            // btnSelectAll
            this.btnSelectAll.Text = "Select All";
            this.btnSelectAll.Location = new System.Drawing.Point(8, 44);
            this.btnSelectAll.Width = 90;
            this.btnSelectAll.Click += new System.EventHandler(this.btnSelectAll_Click);

            // btnSelectNone
            this.btnSelectNone.Text = "Select None";
            this.btnSelectNone.Location = new System.Drawing.Point(106, 44);
            this.btnSelectNone.Width = 90;
            this.btnSelectNone.Click += new System.EventHandler(this.btnSelectNone_Click);

            // btnCancel
            this.btnCancel.Text = "Cancel";
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom;
            this.btnCancel.Location = new System.Drawing.Point(760, 44);
            this.btnCancel.Width = 80;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            // btnCopy
            this.btnCopy.Text = "Copy Files";
            this.btnCopy.Anchor = System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom;
            this.btnCopy.Location = new System.Drawing.Point(848, 44);
            this.btnCopy.Width = 88;
            this.btnCopy.BackColor = System.Drawing.Color.SteelBlue;
            this.btnCopy.ForeColor = System.Drawing.Color.White;
            this.btnCopy.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCopy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCopy.Click += new System.EventHandler(this.btnCopy_Click);

            this.pnlBottom.Controls.Add(this.lblNote);
            this.pnlBottom.Controls.Add(this.btnSelectAll);
            this.pnlBottom.Controls.Add(this.btnSelectNone);
            this.pnlBottom.Controls.Add(this.btnCancel);
            this.pnlBottom.Controls.Add(this.btnCopy);

            // Add to form
            this.Controls.Add(this.dgvFiles);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.pnlBottom);
            this.AcceptButton = this.btnCopy;
            this.CancelButton = this.btnCancel;

            ((System.ComponentModel.ISupportInitialize)(this.dgvFiles)).EndInit();
            this.pnlBottom.ResumeLayout(false);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
