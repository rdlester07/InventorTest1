using System.IO;

namespace InventorDrawingCopier.Core
{
    public enum DocumentKind
    {
        Drawing,
        Assembly,
        Part
    }

    public class DocumentNode
    {
        public string OriginalFullPath { get; set; }
        public string OriginalFileName => Path.GetFileNameWithoutExtension(OriginalFullPath);
        public string Extension => Path.GetExtension(OriginalFullPath);
        public string NewName { get; set; }
        public bool IsSelected { get; set; } = true;
        public DocumentKind Kind { get; set; }
        public int Depth { get; set; }
        public string CopiedFullPath { get; set; }

        public DocumentNode(string originalFullPath, DocumentKind kind, int depth = 0)
        {
            OriginalFullPath = originalFullPath;
            Kind = kind;
            Depth = depth;
            NewName = OriginalFileName;
        }
    }
}
