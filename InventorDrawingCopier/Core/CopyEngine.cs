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

            // Step 2: Relink copied assemblies bottom-up (deepest first).
            // Each copied assembly is opened, and any occurrence that references an
            // original path that has a new copy is relinked via ReplacedBy.
            var copiedAssemblies = nodes
                .Where(n => n.IsSelected && n.CopiedFullPath != null && n.Kind == DocumentKind.Assembly)
                .OrderByDescending(n => n.Depth)
                .ToList();

            foreach (var asmNode in copiedAssemblies)
            {
                RelinkAssembly(asmNode.CopiedFullPath, pathMap);
            }

            // Step 3: Open all new files in Inventor visibly (shallowest first so
            // parents are open before Inventor tries to resolve their children).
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
                "Successfully copied " + count + " file(s) to:\n" + destinationFolder + "\n\n" +
                "Note: If the copied drawing still shows the original model, use\n" +
                "Manage → Replace Reference in Inventor to update the drawing.",
                "Copy Complete",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        /// <summary>
        /// Opens a copied assembly, iterates its direct occurrences, and calls
        /// ComponentOccurrence.ReplacedBy for any occurrence whose original path
        /// has a corresponding new copy in pathMap.
        /// Only direct occurrences are processed here — sub-assemblies are relinked
        /// separately when their own copied file is processed (bottom-up order).
        /// </summary>
        private void RelinkAssembly(string copiedAsmPath, Dictionary<string, string> pathMap)
        {
            bool wasAlreadyOpen = IsDocumentOpen(copiedAsmPath, out Document existingDoc);
            AssemblyDocument asmDoc = null;

            try
            {
                Document openedDoc = wasAlreadyOpen
                    ? existingDoc
                    : _app.Documents.Open(copiedAsmPath, false);

                asmDoc = (AssemblyDocument)openedDoc;

                foreach (ComponentOccurrence occurrence in asmDoc.ComponentDefinition.Occurrences)
                {
                    string currentRef;
                    try
                    {
                        currentRef = occurrence.ReferencedDocumentDescriptor.FullDocumentName;
                    }
                    catch
                    {
                        continue; // Virtual or proxy occurrence
                    }

                    if (!pathMap.TryGetValue(currentRef, out string newPath))
                        continue;

                    try
                    {
                        // Open the new copy so we can get its ComponentDefinition
                        bool newAlreadyOpen = IsDocumentOpen(newPath, out Document newExisting);
                        Document newDoc = newAlreadyOpen
                            ? newExisting
                            : _app.Documents.Open(newPath, false);

                        ComponentDefinition newDef = GetComponentDefinition(newDoc);
                        if (newDef != null)
                            occurrence.ReplacedBy(newDef, true, false);
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine(
                            "ReplacedBy failed " + currentRef + " -> " + newPath + ": " + ex.Message);
                    }
                }

                asmDoc.Save2(false);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("RelinkAssembly failed for " + copiedAsmPath + ": " + ex.Message);
            }
            finally
            {
                if (!wasAlreadyOpen && asmDoc != null)
                {
                    try { asmDoc.Close(SkipSave: false); } catch { }
                }
            }
        }

        private static ComponentDefinition GetComponentDefinition(Document doc)
        {
            switch (doc.DocumentType)
            {
                case DocumentTypeEnum.kAssemblyDocumentObject:
                    return ((AssemblyDocument)doc).ComponentDefinition;
                case DocumentTypeEnum.kPartDocumentObject:
                    return ((PartDocument)doc).ComponentDefinition;
                default:
                    return null;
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
