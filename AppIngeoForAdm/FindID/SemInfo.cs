using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ingeo;

namespace AppIngeoForAdm.FindID
{
    class SemInfo
    {
        private IIngeoApplication app;
        private IIngeoMapObjects mapobjects;

        public SemInfo()
        {
            IngeoApp ingeoApp = IngeoApp.getInstance();
            app = ingeoApp.app;
            mapobjects = app.ActiveDb.MapObjects;
        }

        public List<string> GetSemObj(string id)
        {
            List<string> result = new List<string>();
            IIngeoMapObject obj = mapobjects.GetObject(id);
            IIngeoSemData sd = obj.SemData;
            int count = 0;
            foreach(IIngeoSemTable tab in GetTable(id))
            {
                List<string> recs = new List<string>();
                if (tab.LinkType == 0)
                {
                    foreach (IIngeoSemFieldInfo fi in GetFields(tab))
                    {
                        string value = sd.GetDisplayText(tab.Name, fi.FieldName)?.Trim();
                        if (value != "" && value != null)
                        {
                            recs.Add($"  {fi.Caption}: {value}");
                        }
                    }
                }
                else
                {
                    int countRec = 0;
                    for (int i = 0; i < sd.GetRecCount(tab.Name); i++)
                    {
                        List<string> rec = new List<string>();
                        foreach (IIngeoSemFieldInfo fi in GetFields(tab))
                        {
                            string value = sd.GetDisplayText(tab.Name, fi.FieldName, i)?.Trim();
                            if (value != "" && value != null)
                            {
                                rec.Add($"  {fi.Caption}: {value}");
                            }
                        }
                        if(rec.Count > 0)
                        {
                            recs.Add($" Запись {++countRec}:");
                            recs.AddRange(rec);
                        }
                    }
                }
                if(recs.Count > 0)
                {
                    result.Add($"Таблица {++count}: {tab.Name}");
                    result.AddRange(recs);
                }
            }
            return result;
        }

        private List<IIngeoSemTable> GetTable(string id)
        {
            List<IIngeoSemTable> result = new List<IIngeoSemTable>();
            InfoID infoLayer = new InfoLayer();
            IIngeoLayer layer = app.ActiveDb.LayerFromID(infoLayer.GetID(id));
            foreach(IIngeoSemTable tab in layer.SemTables)
            {
                result.Add(tab);
            }
            return result;
        }

        private List<IIngeoSemFieldInfo> GetFields(IIngeoSemTable tab)
        {
            List<IIngeoSemFieldInfo> result = new List<IIngeoSemFieldInfo>();
            int number = tab.LinkType == 0 ? 1 : 2;
            for (int i = number; i< tab.FieldInfos.Count; i++)
            {
                IIngeoSemFieldInfo fi = tab.FieldInfos[i];
                result.Add(fi);
            }
            return result;
        }
    }
}
