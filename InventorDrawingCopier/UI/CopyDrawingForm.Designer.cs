namespace InventorDrawingCopier.UI
{
    partial class CopyDrawingForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblDrawingPath;
        private System.Windows.Forms.Panel pnlDestination;
        private System.Windows.Forms.Label lblDestLabel;
        private System.Windows.Forms.TextBox txtDestinationFolder;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.DataGridView dgvFiles;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colCheck;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKind;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrigPath;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNewName;
        private System.Windows.Forms.Panel pnlButtons;
        private System.Windows.Forms.Label lblNote;
        private System.Windows.Forms.Button btnSelectAll;
        private System.Windows.Forms.Button btnSelectNone;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnCopy;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblDrawingPath       = new System.Windows.Forms.Label();
            this.pnlDestination       = new System.Windows.Forms.Panel();
            this.lblDestLabel         = new System.Windows.Forms.Label();
            this.txtDestinationFolder = new System.Windows.Forms.TextBox();
            this.btnBrowse            = new System.Windows.Forms.Button();
            this.dgvFiles             = new System.Windows.Forms.DataGridView();
            this.colCheck             = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colKind              = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOrigPath          = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNewName           = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlButtons           = new System.Windows.Forms.Panel();
            this.lblNote              = new System.Windows.Forms.Label();
            this.btnSelectAll         = new System.Windows.Forms.Button();
            this.btnSelectNone        = new System.Windows.Forms.Button();
            this.btnCancel            = new System.Windows.Forms.Button();
            this.btnCopy              = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgvFiles)).BeginInit();
            this.pnlDestination.SuspendLayout();
            this.pnlButtons.SuspendLayout();
            this.SuspendLayout();

            // ── Form ──────────────────────────────────────────────────────────
            this.Text          = "Copy Drawing Files";
            this.Size          = new System.Drawing.Size(960, 600);
            this.MinimumSize   = new System.Drawing.Size(700, 400);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Font          = new System.Drawing.Font("Segoe UI", 9F);

            // ── lblDrawingPath — docked Top ───────────────────────────────────
            this.lblDrawingPath.Dock    = System.Windows.Forms.DockStyle.Top;
            this.lblDrawingPath.Height  = 28;
            this.lblDrawingPath.Padding = new System.Windows.Forms.Padding(8, 6, 0, 0);
            this.lblDrawingPath.Font    = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDrawingPath.Text    = "Drawing: ";

            // ── pnlDestination — docked Top ───────────────────────────────────
            this.pnlDestination.Dock    = System.Windows.Forms.DockStyle.Top;
            this.pnlDestination.Height  = 36;
            this.pnlDestination.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);

            this.lblDestLabel.Text     = "Destination Folder:";
            this.lblDestLabel.AutoSize = true;
            this.lblDestLabel.Location = new System.Drawing.Point(0, 8);

            this.btnBrowse.Text     = "Browse…";
            this.btnBrowse.Width    = 80;
            this.btnBrowse.Height   = 24;
            this.btnBrowse.Anchor   = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnBrowse.Click   += new System.EventHandler(this.btnBrowse_Click);

            this.txtDestinationFolder.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right;
            this.txtDestinationFolder.Height = 24;

            this.pnlDestination.Controls.Add(this.lblDestLabel);
            this.pnlDestination.Controls.Add(this.txtDestinationFolder);
            this.pnlDestination.Controls.Add(this.btnBrowse);

            // ── pnlButtons — docked Bottom ────────────────────────────────────
            this.pnlButtons.Dock      = System.Windows.Forms.DockStyle.Bottom;
            this.pnlButtons.Height    = 80;
            this.pnlButtons.Padding   = new System.Windows.Forms.Padding(8, 6, 8, 8);
            this.pnlButtons.BackColor = System.Drawing.SystemColors.Control;

            this.lblNote.Text      = "Tip: Unchecked files are not copied — assembly references to them keep pointing to the originals.";
            this.lblNote.Font      = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Italic);
            this.lblNote.ForeColor = System.Drawing.Color.DimGray;
            this.lblNote.AutoSize  = false;
            this.lblNote.Anchor    =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right;
            this.lblNote.Height    = 18;

            this.btnSelectAll.Text    = "Select All";
            this.btnSelectAll.Width   = 90;
            this.btnSelectAll.Height  = 30;
            this.btnSelectAll.Anchor  = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnSelectAll.Click  += new System.EventHandler(this.btnSelectAll_Click);

            this.btnSelectNone.Text   = "Select None";
            this.btnSelectNone.Width  = 90;
            this.btnSelectNone.Height = 30;
            this.btnSelectNone.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnSelectNone.Click += new System.EventHandler(this.btnSelectNone_Click);

            this.btnCopy.Text             = "Copy Files";
            this.btnCopy.Width            = 110;
            this.btnCopy.Height           = 30;
            this.btnCopy.Anchor           = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.btnCopy.BackColor        = System.Drawing.Color.SteelBlue;
            this.btnCopy.ForeColor        = System.Drawing.Color.White;
            this.btnCopy.Font             = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCopy.FlatStyle        = System.Windows.Forms.FlatStyle.Flat;
            this.btnCopy.UseVisualStyleBackColor = false;
            this.btnCopy.Click           += new System.EventHandler(this.btnCopy_Click);

            this.btnCancel.Text           = "Cancel";
            this.btnCancel.Width          = 90;
            this.btnCancel.Height         = 30;
            this.btnCancel.Anchor         = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.btnCancel.DialogResult   = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Click         += new System.EventHandler(this.btnCancel_Click);

            this.pnlButtons.Controls.Add(this.lblNote);
            this.pnlButtons.Controls.Add(this.btnSelectAll);
            this.pnlButtons.Controls.Add(this.btnSelectNone);
            this.pnlButtons.Controls.Add(this.btnCancel);
            this.pnlButtons.Controls.Add(this.btnCopy);

            // ── dgvFiles — fills remaining space ─────────────────────────────
            this.colCheck.HeaderText = "Copy?";
            this.colCheck.Width      = 50;
            this.colCheck.ReadOnly   = false;
            this.colCheck.Name       = "colCheck";

            this.colKind.HeaderText  = "Type";
            this.colKind.Width       = 80;
            this.colKind.ReadOnly    = true;
            this.colKind.Name        = "colKind";

            this.colOrigPath.HeaderText = "Original File";
            this.colOrigPath.Width      = 380;
            this.colOrigPath.ReadOnly   = true;
            this.colOrigPath.Name       = "colOrigPath";

            this.colNewName.HeaderText   = "New Name (without extension)";
            this.colNewName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colNewName.ReadOnly     = false;
            this.colNewName.Name         = "colNewName";

            this.dgvFiles.Dock                  = System.Windows.Forms.DockStyle.Fill;
            this.dgvFiles.AllowUserToAddRows    = false;
            this.dgvFiles.AllowUserToDeleteRows = false;
            this.dgvFiles.RowHeadersVisible     = false;
            this.dgvFiles.SelectionMode         = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFiles.MultiSelect           = true;
            this.dgvFiles.EditMode              = System.Windows.Forms.DataGridViewEditMode.EditOnKeystrokeOrF2;
            this.dgvFiles.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.AliceBlue;
            this.dgvFiles.Columns.Add(this.colCheck);
            this.dgvFiles.Columns.Add(this.colKind);
            this.dgvFiles.Columns.Add(this.colOrigPath);
            this.dgvFiles.Columns.Add(this.colNewName);

            // Add controls — docked Bottom/Top must be added before Fill
            this.Controls.Add(this.dgvFiles);
            this.Controls.Add(this.pnlDestination);
            this.Controls.Add(this.lblDrawingPath);
            this.Controls.Add(this.pnlButtons);

            this.AcceptButton = this.btnCopy;
            this.CancelButton = this.btnCancel;

            ((System.ComponentModel.ISupportInitialize)(this.dgvFiles)).EndInit();
            this.pnlDestination.ResumeLayout(false);
            this.pnlDestination.PerformLayout();
            this.pnlButtons.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        // Called after InitializeComponent to finish layout that depends on actual sizes
        private void LayoutBottomButtons()
        {
            int pad  = 8;
            int btnH = 30;
            int btnY = pnlButtons.ClientSize.Height - btnH - pad;

            // Left side
            btnSelectAll.Location  = new System.Drawing.Point(pad, btnY);
            btnSelectNone.Location = new System.Drawing.Point(pad + btnSelectAll.Width + 8, btnY);

            // Right side
            btnCopy.Location   = new System.Drawing.Point(pnlButtons.ClientSize.Width - pad - btnCopy.Width, btnY);
            btnCancel.Location = new System.Drawing.Point(btnCopy.Left - 8 - btnCancel.Width, btnY);

            // Note label below top padding, full width
            lblNote.Location = new System.Drawing.Point(pad, pad);
            lblNote.Width    = pnlButtons.ClientSize.Width - pad * 2;

            // Destination row
            int destY   = (pnlDestination.ClientSize.Height - txtDestinationFolder.Height) / 2;
            int labelW  = lblDestLabel.PreferredWidth + 8;
            lblDestLabel.Location         = new System.Drawing.Point(0, destY + 2);
            btnBrowse.Location            = new System.Drawing.Point(pnlDestination.ClientSize.Width - pad - btnBrowse.Width, destY);
            txtDestinationFolder.Location = new System.Drawing.Point(labelW, destY);
            txtDestinationFolder.Width    = btnBrowse.Left - labelW - 4;
        }
    }
}
