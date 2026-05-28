using System;
using System.Collections.Generic;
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

            foreach (Document doc in _openedByTraversal)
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
                bool isLibrary = IsContentCenterFile(fullPath);
                result.Add(new DocumentNode(fullPath, kind, depth) { IsSelected = !isLibrary });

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
                return;
            }

            if (string.IsNullOrEmpty(fullPath) || _visited.Contains(fullPath))
                return;

            _visited.Add(fullPath);

            DocumentKind kind = GetKindFromPath(fullPath);
            bool isLibrary = IsContentCenterFile(fullPath);
            result.Add(new DocumentNode(fullPath, kind, depth) { IsSelected = !isLibrary });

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
                        // Open returns Document; store before casting
                        Document openedDoc = _app.Documents.Open(fullPath, false);
                        _openedByTraversal.Add(openedDoc);
                        subAsm = (AssemblyDocument)openedDoc;
                    }

                    TraverseAssembly(subAsm, result, depth + 1);
                }
                catch { }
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
            string programFiles = System.Environment.GetFolderPath(System.Environment.SpecialFolder.ProgramFiles);
            string autodesk = System.IO.Path.Combine(programFiles, "Autodesk");
            return fullPath.StartsWith(autodesk, StringComparison.OrdinalIgnoreCase);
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
            string ext = System.IO.Path.GetExtension(path).ToLowerInvariant();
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
