using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using InventorDrawingCopier.Core;

namespace InventorDrawingCopier.UI
{
    public partial class CopyDrawingForm : Form
    {
        private readonly List<DocumentNode> _nodes;

        private const int ColCheck    = 0;
        private const int ColKind     = 1;
        private const int ColOrigPath = 2;
        private const int ColNewName  = 3;

        public string DestinationFolder { get; private set; }

        public CopyDrawingForm(List<DocumentNode> nodes, string drawingPath)
        {
            _nodes = nodes;
            InitializeComponent();
            LayoutBottomButtons();

            lblDrawingPath.Text           = "Drawing: " + drawingPath;
            txtDestinationFolder.Text     = System.IO.Path.GetDirectoryName(drawingPath) + "_Copy";

            this.Resize += (s, e) => LayoutBottomButtons();

            PopulateGrid();
        }

        private void PopulateGrid()
        {
            dgvFiles.Rows.Clear();

            foreach (var node in _nodes)
            {
                string indent = node.Depth == 0
                    ? ""
                    : new string(' ', node.Depth * 4) + "└─ ";

                string displayPath = indent + node.OriginalFileName + node.Extension;

                string kindLabel;
                switch (node.Kind)
                {
                    case DocumentKind.Drawing:  kindLabel = "Drawing";  break;
                    case DocumentKind.Assembly: kindLabel = "Assembly"; break;
                    default:                    kindLabel = "Part";     break;
                }

                int rowIndex = dgvFiles.Rows.Add(node.IsSelected, kindLabel, displayPath, node.NewName);
                dgvFiles.Rows[rowIndex].Tag = node;
            }
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (var dialog = new FolderBrowserDialog())
            {
                dialog.Description      = "Select destination folder for copied files";
                dialog.SelectedPath     = txtDestinationFolder.Text;
                dialog.ShowNewFolderButton = true;

                if (dialog.ShowDialog() == DialogResult.OK)
                    txtDestinationFolder.Text = dialog.SelectedPath;
            }
        }

        private void btnSelectAll_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dgvFiles.Rows)
                row.Cells[ColCheck].Value = true;
        }

        private void btnSelectNone_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dgvFiles.Rows)
                row.Cells[ColCheck].Value = false;
        }

        private void btnCopy_Click(object sender, EventArgs e)
        {
            string dest = txtDestinationFolder.Text.Trim();
            if (string.IsNullOrWhiteSpace(dest))
            {
                MessageBox.Show("Please specify a destination folder.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Sync grid values back to nodes
            foreach (DataGridViewRow row in dgvFiles.Rows)
            {
                var node = (DocumentNode)row.Tag;
                node.IsSelected = (bool)(row.Cells[ColCheck].Value ?? false);
                node.NewName    = row.Cells[ColNewName].Value?.ToString() ?? node.OriginalFileName;
            }

            // Warn if drawing itself is unchecked
            var drawingNode = _nodes.FirstOrDefault(n => n.Kind == DocumentKind.Drawing);
            if (drawingNode != null && !drawingNode.IsSelected)
            {
                var answer = MessageBox.Show(
                    "The drawing file is not selected for copying. Include it?",
                    "Include Drawing?",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (answer == DialogResult.Yes)
                {
                    drawingNode.IsSelected = true;
                    foreach (DataGridViewRow row in dgvFiles.Rows)
                    {
                        if (row.Tag == drawingNode)
                            row.Cells[ColCheck].Value = true;
                    }
                }
            }

            // Validate new names
            foreach (var node in _nodes.Where(n => n.IsSelected))
            {
                if (string.IsNullOrWhiteSpace(node.NewName))
                {
                    MessageBox.Show("New name for '" + node.OriginalFileName + "' cannot be empty.",
                        "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (node.NewName.IndexOfAny(System.IO.Path.GetInvalidFileNameChars()) >= 0)
                {
                    MessageBox.Show("New name '" + node.NewName + "' contains invalid characters.",
                        "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            DestinationFolder = dest;
            DialogResult      = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
