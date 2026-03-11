using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ingeo;

namespace AppIngeoForAdm
{
    class IngeoApp
    {
        public IIngeoApplication app { get; set; }
        private static IngeoApp instance;
        private static object syncRoot = new Object();

        private IngeoApp() {}

        public static IngeoApp getInstance()
        {
            if (instance == null)
            {
                lock (syncRoot)
                {
                    if (instance == null)
                    {
                        instance = new IngeoApp();
                    }
                }
            }
            return instance;
        }

        public void Done()
        {
            instance = null;
        }
    }
}
