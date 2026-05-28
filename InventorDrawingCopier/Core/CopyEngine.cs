using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Inventor;

namespace InventorDrawingCopier.Core
{
    public class CopyEngine
    {
        private readonly Inventor.Application _app;

        public CopyEngine(Inventor.Application app)
        {
            _app = app;
        }

        public void CopyAndRelink(List<DocumentNode> nodes, DrawingDocument originalDrawing, string destinationFolder)
        {
            System.IO.Directory.CreateDirectory(destinationFolder);

            var pathMap = BuildPathMap(nodes, destinationFolder);

            // Step 1: Copy all selected files to the destination folder
            var copied = new List<DocumentNode>();
            foreach (var node in nodes.Where(n => n.IsSelected))
            {
                string destPath = pathMap[node.OriginalFullPath];

                if (System.IO.File.Exists(destPath))
                {
                    var answer = MessageBox.Show(
                        "File already exists:\n" + destPath + "\n\nOverwrite?",
                        "File Exists",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (answer != DialogResult.Yes)
                        continue;
                }

                System.IO.File.Copy(node.OriginalFullPath, destPath, overwrite: true);
                node.CopiedFullPath = destPath;
                copied.Add(node);
            }

            // Detect whether any files were renamed (name changed, not just relocated).
            // When names are preserved, Inventor's own file resolution finds the copies
            // automatically because it searches the assembly's directory on open.
            bool anyRenamed = copied.Any(n =>
                !string.Equals(n.NewName, n.OriginalFileName, StringComparison.OrdinalIgnoreCase));

            // Step 2: Open all copied files in Inventor, shallowest (parents) first.
            // Parents must be open before children so Inventor can resolve sub-references
            // as it loads the parent documents.
            var filesToOpen = copied
                .OrderBy(n => n.Depth)
                .ToList();

            foreach (var node in filesToOpen)
            {
                try
                {
                    if (!IsDocumentOpen(node.CopiedFullPath, out _))
                        _app.Documents.Open(node.CopiedFullPath, true);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine(
                        "Could not open " + node.CopiedFullPath + ": " + ex.Message);
                }
            }

            // Step 3: Report results
            string message = "Successfully copied " + copied.Count + " file(s) to:\n" + destinationFolder;

            if (anyRenamed)
            {
                message +=
                    "\n\n⚠ Some files were renamed. Assembly references to renamed files " +
                    "still point to the originals.\n\n" +
                    "To relink renamed references:\n" +
                    "  1. Open the copied assembly in Inventor\n" +
                    "  2. Go to Manage → Find Missing Files, or right-click the assembly\n" +
                    "     and choose Replace Reference to select the renamed copies.";
            }

            MessageBox.Show(message, "Copy Complete", MessageBoxButtons.OK,
                anyRenamed ? MessageBoxIcon.Warning : MessageBoxIcon.Information);
        }

        private Dictionary<string, string> BuildPathMap(List<DocumentNode> nodes, string destinationFolder)
        {
            var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var node in nodes.Where(n => n.IsSelected))
            {
                string newFileName = node.NewName + node.Extension;
                string destPath = System.IO.Path.Combine(destinationFolder, newFileName);
                map[node.OriginalFullPath] = destPath;
            }
            return map;
        }

        private bool IsDocumentOpen(string fullPath, out Document document)
        {
            foreach (Document doc in _app.Documents)
            {
                if (string.Equals(doc.FullFileName, fullPath, StringComparison.OrdinalIgnoreCase))
                {
                    document = doc;
                    return true;
                }
            }
            document = null;
            return false;
        }
    }
}
