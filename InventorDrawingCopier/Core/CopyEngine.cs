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

            // Step 1: Raw file copy for all selected nodes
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
            }

            // Step 2: Relink each copied document via ReferencedFileDescriptors.
            // Process deepest nodes first so child assemblies are relinked before parents.
            var selectedCopied = nodes
                .Where(n => n.IsSelected && n.CopiedFullPath != null)
                .OrderByDescending(n => n.Depth)
                .ToList();

            foreach (var node in selectedCopied)
            {
                RelinkDocument(node.CopiedFullPath, pathMap);
            }

            // Step 3: Open all new files in Inventor visibly (shallowest first)
            var filesToOpen = nodes
                .Where(n => n.IsSelected && n.CopiedFullPath != null)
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
                    System.Diagnostics.Debug.WriteLine("Could not open " + node.CopiedFullPath + ": " + ex.Message);
                }
            }

            int count = nodes.Count(n => n.IsSelected && n.CopiedFullPath != null);
            MessageBox.Show(
                "Successfully copied " + count + " file(s) to:\n" + destinationFolder,
                "Copy Complete",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        /// <summary>
        /// Updates all file references inside a copied document using the Inventor
        /// ReferencedFileDescriptors API, which works uniformly for .ipt, .iam, and .idw/.dwg.
        /// </summary>
        private void RelinkDocument(string copiedDocPath, Dictionary<string, string> pathMap)
        {
            bool wasAlreadyOpen = IsDocumentOpen(copiedDocPath, out Document existingDoc);
            Document doc = null;

            try
            {
                doc = wasAlreadyOpen
                    ? existingDoc
                    : _app.Documents.Open(copiedDocPath, false);

                // ReferencedFileDescriptors is the correct Inventor API for changing
                // file-level references in any document type (assembly, part, drawing).
                foreach (ReferencedFileDescriptor refFile in doc.File.ReferencedFileDescriptors)
                {
                    string origRef = refFile.FullFileName;
                    if (pathMap.TryGetValue(origRef, out string newPath))
                    {
                        try
                        {
                            refFile.ReplaceReference(newPath);
                        }
                        catch (Exception ex)
                        {
                            System.Diagnostics.Debug.WriteLine(
                                "ReplaceReference failed " + origRef + " -> " + newPath + ": " + ex.Message);
                        }
                    }
                }

                doc.Save2(false);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("RelinkDocument failed for " + copiedDocPath + ": " + ex.Message);
            }
            finally
            {
                if (!wasAlreadyOpen && doc != null)
                {
                    try { doc.Close(SkipSave: false); } catch { }
                }
            }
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
