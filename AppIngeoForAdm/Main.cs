using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;
using Ingeo;

namespace AppIngeoForAdm
{
    [ComVisible(true)]
    public partial class Main
    {
        private IngeoApp ingeoApp;

        public void Init(IIngeoApplication FApplication)
        {
            ingeoApp = IngeoApp.getInstance();
            ingeoApp.app = FApplication;
        }

        public void Done()
        {
            ingeoApp = null;
        }

        //создание набора видимости pvcx
        public void CreateSetVisible()
        {
            VisibleSet.VisibleSetForm form = new VisibleSet.VisibleSetForm();
            form.Show();
        }
    }
}
