using System;
using System.Collections.Generic;
using System.IO;
using Inventor;

namespace InventorDrawingCopier.Core
{
    public class DocumentTraverser
    {
        private readonly Inventor.Application _app;
        private readonly HashSet<string> _visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private readonly List<Document> _openedByTraversal = new List<Document>();

        public DocumentTraverser(Inventor.Application app)
        {
            _app = app;
        }

        public List<DocumentNode> Traverse(DrawingDocument drawing)
        {
            _visited.Clear();
            _openedByTraversal.Clear();
            var result = new List<DocumentNode>();

            var drawingNode = new DocumentNode(drawing.FullFileName, DocumentKind.Drawing, depth: 0);
            result.Add(drawingNode);
            _visited.Add(drawing.FullFileName);

            TraverseReferencedDocuments(drawing.ReferencedDocuments, result, depth: 1);

            // Close any documents we silently opened during traversal
            foreach (var doc in _openedByTraversal)
            {
                try { doc.Close(SkipSave: true); } catch { }
            }

            return result;
        }

        private void TraverseReferencedDocuments(DocumentsEnumerator referencedDocs, List<DocumentNode> result, int depth)
        {
            foreach (Document doc in referencedDocs)
            {
                string fullPath = doc.FullFileName;
                if (_visited.Contains(fullPath))
                    continue;

                _visited.Add(fullPath);

                DocumentKind kind = GetDocumentKind(doc);
                // Auto-uncheck standard Content Center library parts
                bool isLibraryPart = IsContentCenterFile(fullPath);
                var node = new DocumentNode(fullPath, kind, depth) { IsSelected = !isLibraryPart };
                result.Add(node);

                if (doc.DocumentType == DocumentTypeEnum.kAssemblyDocumentObject)
                {
                    TraverseAssembly((AssemblyDocument)doc, result, depth + 1);
                }
            }
        }

        private void TraverseAssembly(AssemblyDocument asmDoc, List<DocumentNode> result, int depth)
        {
            foreach (ComponentOccurrence occurrence in asmDoc.ComponentDefinition.Occurrences)
            {
                TraverseOccurrence(occurrence, result, depth);
            }
        }

        private void TraverseOccurrence(ComponentOccurrence occurrence, List<DocumentNode> result, int depth)
        {
            string fullPath;
            try
            {
                fullPath = occurrence.ReferencedDocumentDescriptor.FullDocumentName;
            }
            catch
            {
                return; // Virtual or proxy occurrence — skip
            }

            if (string.IsNullOrEmpty(fullPath) || _visited.Contains(fullPath))
                return;

            _visited.Add(fullPath);

            DocumentKind kind = GetKindFromPath(fullPath);
            bool isLibraryPart = IsContentCenterFile(fullPath);
            var node = new DocumentNode(fullPath, kind, depth) { IsSelected = !isLibraryPart };
            result.Add(node);

            if (occurrence.DefinitionDocumentType == DocumentTypeEnum.kAssemblyDocumentObject)
            {
                AssemblyDocument subAsm = null;
                bool alreadyOpen = IsDocumentOpen(fullPath, out Document existingDoc);

                try
                {
                    if (alreadyOpen)
                    {
                        subAsm = (AssemblyDocument)existingDoc;
                    }
                    else
                    {
                        subAsm = (AssemblyDocument)_app.Documents.Open(fullPath, false);
                        _openedByTraversal.Add(subAsm);
                    }

                    TraverseAssembly(subAsm, result, depth + 1);
                }
                catch
                {
                    // If we can't open the sub-assembly, skip its children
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

        private static bool IsContentCenterFile(string fullPath)
        {
            string programFiles = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
            string contentCenterPath = Path.Combine(programFiles, "Autodesk");
            return fullPath.StartsWith(contentCenterPath, StringComparison.OrdinalIgnoreCase);
        }

        private static DocumentKind GetDocumentKind(Document doc)
        {
            switch (doc.DocumentType)
            {
                case DocumentTypeEnum.kAssemblyDocumentObject: return DocumentKind.Assembly;
                case DocumentTypeEnum.kPartDocumentObject:     return DocumentKind.Part;
                case DocumentTypeEnum.kDrawingDocumentObject:  return DocumentKind.Drawing;
                default:                                        return DocumentKind.Part;
            }
        }

        private static DocumentKind GetKindFromPath(string path)
        {
            string ext = Path.GetExtension(path).ToLowerInvariant();
            switch (ext)
            {
                case ".iam": return DocumentKind.Assembly;
                case ".idw":
                case ".dwg": return DocumentKind.Drawing;
                default:     return DocumentKind.Part;
            }
        }
    }
}
