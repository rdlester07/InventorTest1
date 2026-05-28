using System;
using System.Collections.Generic;
using System.IO;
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
            Directory.CreateDirectory(destinationFolder);

            var pathMap = BuildPathMap(nodes, destinationFolder);

            // Step 1: Raw file copy for all selected nodes
            foreach (var node in nodes.Where(n => n.IsSelected))
            {
                string destPath = pathMap[node.OriginalFullPath];

                if (File.Exists(destPath))
                {
                    var answer = MessageBox.Show(
                        $"File already exists:\n{destPath}\n\nOverwrite?",
                        "File Exists",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (answer != DialogResult.Yes)
                        continue;
                }

                File.Copy(node.OriginalFullPath, destPath, overwrite: true);
                node.CopiedFullPath = destPath;
            }

            // Step 2: Relink assemblies bottom-up (deepest first)
            var copiedAssemblies = nodes
                .Where(n => n.IsSelected && n.Kind == DocumentKind.Assembly && n.CopiedFullPath != null)
                .OrderByDescending(n => n.Depth)
                .ToList();

            foreach (var asmNode in copiedAssemblies)
            {
                RelinkAssembly(asmNode.CopiedFullPath, pathMap);
            }

            // Step 3: Relink the copied drawing
            var drawingNode = nodes.FirstOrDefault(n => n.Kind == DocumentKind.Drawing && n.IsSelected && n.CopiedFullPath != null);
            if (drawingNode != null)
            {
                RelinkDrawing(drawingNode.CopiedFullPath, pathMap);
            }

            // Step 4: Open all new files in Inventor (shallowest first so parents open before children)
            var filesToOpen = nodes
                .Where(n => n.IsSelected && n.CopiedFullPath != null)
                .OrderBy(n => n.Depth)
                .ToList();

            foreach (var node in filesToOpen)
            {
                try
                {
                    if (!IsDocumentOpen(node.CopiedFullPath, out _))
                    {
                        _app.Documents.Open(node.CopiedFullPath, true);
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Could not open {node.CopiedFullPath}: {ex.Message}");
                }
            }

            int copiedCount = nodes.Count(n => n.IsSelected && n.CopiedFullPath != null);
            MessageBox.Show(
                $"Successfully copied {copiedCount} file(s) to:\n{destinationFolder}",
                "Copy Complete",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private Dictionary<string, string> BuildPathMap(List<DocumentNode> nodes, string destinationFolder)
        {
            var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var node in nodes.Where(n => n.IsSelected))
            {
                string newFileName = node.NewName + node.Extension;
                string destPath = Path.Combine(destinationFolder, newFileName);
                map[node.OriginalFullPath] = destPath;
            }
            return map;
        }

        private void RelinkAssembly(string copiedAsmPath, Dictionary<string, string> pathMap)
        {
            bool wasAlreadyOpen = IsDocumentOpen(copiedAsmPath, out Document existingDoc);
            AssemblyDocument asmDoc = null;

            try
            {
                asmDoc = wasAlreadyOpen
                    ? (AssemblyDocument)existingDoc
                    : (AssemblyDocument)_app.Documents.Open(copiedAsmPath, false);

                RelinkOccurrences(asmDoc.ComponentDefinition.Occurrences, pathMap);
                asmDoc.Save2(false);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"RelinkAssembly failed for {copiedAsmPath}: {ex.Message}");
            }
            finally
            {
                if (!wasAlreadyOpen && asmDoc != null)
                {
                    try { asmDoc.Close(SkipSave: false); } catch { }
                }
            }
        }

        private void RelinkOccurrences(ComponentOccurrences occurrences, Dictionary<string, string> pathMap)
        {
            foreach (ComponentOccurrence occurrence in occurrences)
            {
                string currentRefPath;
                try
                {
                    currentRefPath = occurrence.ReferencedDocumentDescriptor.FullDocumentName;
                }
                catch
                {
                    continue; // Virtual or proxy occurrence
                }

                if (pathMap.TryGetValue(currentRefPath, out string newPath))
                {
                    try
                    {
                        occurrence.ReferencedDocumentDescriptor.ReplaceReference(newPath);
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"ReplaceReference failed {currentRefPath} -> {newPath}: {ex.Message}");
                    }
                }

                // Recurse into sub-assembly occurrences
                if (occurrence.DefinitionDocumentType == DocumentTypeEnum.kAssemblyDocumentObject)
                {
                    try
                    {
                        RelinkOccurrences(occurrence.SubOccurrences, pathMap);
                    }
                    catch { }
                }
            }
        }

        private void RelinkDrawing(string copiedDrawingPath, Dictionary<string, string> pathMap)
        {
            bool wasAlreadyOpen = IsDocumentOpen(copiedDrawingPath, out Document existingDoc);
            DrawingDocument drawDoc = null;

            try
            {
                drawDoc = wasAlreadyOpen
                    ? (DrawingDocument)existingDoc
                    : (DrawingDocument)_app.Documents.Open(copiedDrawingPath, false);

                // Collect references to replace first to avoid modifying collection while iterating
                var toReplace = new List<(Document refDoc, string newPath)>();
                foreach (Document refDoc in drawDoc.ReferencedDocuments)
                {
                    if (pathMap.TryGetValue(refDoc.FullFileName, out string newPath))
                    {
                        toReplace.Add((refDoc, newPath));
                    }
                }

                foreach (var (refDoc, newPath) in toReplace)
                {
                    try
                    {
                        drawDoc.ReferencedDocuments.Replace(refDoc, newPath, true);
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Drawing replace ref failed {refDoc.FullFileName}: {ex.Message}");
                    }
                }

                drawDoc.Save2(false);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"RelinkDrawing failed for {copiedDrawingPath}: {ex.Message}");
            }
            finally
            {
                if (!wasAlreadyOpen && drawDoc != null)
                {
                    try { drawDoc.Close(SkipSave: false); } catch { }
                }
            }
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
