using System;
using System.Runtime.InteropServices;
using Inventor;
using InventorDrawingCopier.Commands;

namespace InventorDrawingCopier.AddIn
{
    [GuidAttribute("FDE638E9-B07C-409D-8A89-57BCB9D3DDD2")]
    [ComVisible(true)]
    public class StandardAddInServer : Inventor.ApplicationAddInServer
    {
        private Inventor.Application _inventorApp;
        private CopyDrawingCommand _copyDrawingCommand;

        public void Activate(Inventor.ApplicationAddInSite addInSiteObject, bool firstTime)
        {
            _inventorApp = addInSiteObject.Application;
            _copyDrawingCommand = new CopyDrawingCommand(_inventorApp);

            if (firstTime)
            {
                _copyDrawingCommand.AddToRibbon();
            }
        }

        public void Deactivate()
        {
            _copyDrawingCommand?.Deactivate();
            _copyDrawingCommand = null;

            Marshal.ReleaseComObject(_inventorApp);
            _inventorApp = null;

            GC.Collect();
            GC.WaitForPendingFinalizers();
        }

        public void ExecuteCommand(int commandID) { }

        public object Automation => null;
    }
}
