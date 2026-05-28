using System;
using System.Windows.Forms;
using Inventor;
using InventorDrawingCopier.Core;
using InventorDrawingCopier.UI;

namespace InventorDrawingCopier.Commands
{
    public class CopyDrawingCommand
    {
        private readonly Inventor.Application _app;
        private ButtonDefinition _buttonDef;

        private const string ClientId         = "{FDE638E9-B07C-409D-8A89-57BCB9D3DDD2}";
        private const string ButtonInternalName = "InventorDrawingCopier_CopyDrawing";
        private const string PanelInternalName  = "InventorDrawingCopier_Panel";

        public CopyDrawingCommand(Inventor.Application app)
        {
            _app = app;
        }

        public void AddToRibbon()
        {
            ControlDefinitions ctrlDefs = _app.CommandManager.ControlDefinitions;

            _buttonDef = ctrlDefs.AddButtonDefinition(
                "Copy Drawing",
                ButtonInternalName,
                CommandTypesEnum.kNonShapeEditCmdType,
                ClientId,
                "Copy drawing and all referenced parts/assemblies to a new location",
                "Copy Drawing\nCopies this drawing and all referenced files to a new folder, relinking internal references.",
                null,
                null,
                ButtonDisplayEnum.kDisplayTextInLearningPanel);

            _buttonDef.OnExecute += ButtonDef_OnExecute;

            // Place the button in the Drawing ribbon → Manage tab
            Ribbon drawingRibbon = _app.UserInterfaceManager.Ribbons["Drawing"];
            RibbonTab manageTab;

            try
            {
                manageTab = drawingRibbon.RibbonTabs["id_TabDrawingManage"];
            }
            catch
            {
                // Fall back to the first available tab if Manage tab ID differs
                manageTab = drawingRibbon.RibbonTabs[1];
            }

            RibbonPanel panel;
            try
            {
                panel = manageTab.RibbonPanels.Add("File Utilities", PanelInternalName, ClientId, "", false);
            }
            catch
            {
                // Panel already exists from a previous session load
                panel = manageTab.RibbonPanels[PanelInternalName];
            }

            panel.CommandControls.AddButton(_buttonDef, true);
        }

        private void ButtonDef_OnExecute(NameValueMap context)
        {
            try
            {
                Execute();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred in Drawing Copier:\n\n" + ex.Message,
                    "Drawing Copier Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void Execute()
        {
            Document activeDoc = _app.ActiveDocument;

            if (activeDoc == null)
            {
                MessageBox.Show("No document is currently active.", "Drawing Copier",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (activeDoc.DocumentType != DocumentTypeEnum.kDrawingDocumentObject)
            {
                MessageBox.Show(
                    "Please activate a drawing (.idw or .dwg) before running this command.",
                    "Drawing Copier",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            DrawingDocument drawing = (DrawingDocument)activeDoc;

            var traverser = new DocumentTraverser(_app);
            var nodes = traverser.Traverse(drawing);

            using (var form = new CopyDrawingForm(nodes, drawing.FullFileName))
            {
                if (form.ShowDialog() != DialogResult.OK)
                    return;

                var engine = new CopyEngine(_app);
                engine.CopyAndRelink(nodes, drawing, form.DestinationFolder);
            }
        }

        public void Deactivate()
        {
            if (_buttonDef != null)
                _buttonDef.OnExecute -= ButtonDef_OnExecute;
        }
    }
}
