using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ingeo;
using IngeoUtils.IngeoConvert;

namespace AppIngeoForAdm.FindID
{
    //возвращает ид объекта
    class CopyerID
    {
        private IIngeoApplication app;
        public delegate void dMessage(string mes);
        public event dMessage alert;

        public CopyerID()
        {
            IngeoApp ingeoApp = IngeoApp.getInstance();
            app = ingeoApp.app;
        }

        //возвращает guid выделенного объекта
        public string GetGUID()
        {
            string id = null;
            if (app.Selection.Count > 0)
            {
                id = IngeoConverter.LocaltoGlobal(app.Selection.IDs[0], app.ActiveDb);
            }
            else
            {
                alert.Invoke("Нет выделенного объекта");
            }
            return id;
        }

        //возвращает id выделенного объекта
        public string GetID()
        {
            string id = null;
            if (app.Selection.Count > 0)
            {
                id = app.Selection.IDs[0];
            }
            else
            {
                alert.Invoke("Нет выделенного объекта");
            }
            return id;
        }

        //возвращает и проверяет ид объекта из строки (ид, guid)
        public string GetIDFromString(string _id)
        {
            string id = _id.Trim();
            if (IngeoConverter.IsGlobalID(id))
            {
                id = IngeoConverter.GlobaltoLocal(id, app.ActiveDb);
            }
            else
            {
                if (!IngeoConverter.IsLocalID(id))
                {
                    alert?.Invoke($"Некорректный ID: {id} ");
                    id = null;
                }
            }
            return id;
        }
    }
}
