using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ingeo;

namespace AppIngeoForAdm.FindID
{
    //получае информацию об объекте по ид
    class InfoObj
    {
        private IIngeoApplication app;
        private IIngeoMapObjects mapobjects;
        public delegate void dMessage(string mes);
        public event dMessage alert;
        private InfoID informMap;
        private InfoID informLayer;
        public FindObjInProjects InfoProject { get; set; }

        public InfoObj(FindObjInProjects infoProject)
        {
            IngeoApp ingeoApp = IngeoApp.getInstance();
            app = ingeoApp.app;
            mapobjects = app.ActiveDb.MapObjects;
            informMap = new InfoMap();
            informLayer = new InfoLayer();
            InfoProject = new FindObjInProjects();
        }

        //получае информацию об объекте по ид
        public void GetInfo(string id, SemInfo sem)
        {
            if (mapobjects.IsObjectExists(id))
            {
                alert?.Invoke(GetInfoMap(id));
                if (!InfoProject.ExistsObjInActiveProject(id))
                {
                    alert?.Invoke($"Карта не найдена в активном проекте. Список проектов в которых находится карта:");
                    List<string> infoProjs = GetinfoProjects(id);
                    foreach(string line in infoProjs)
                    {
                        alert?.Invoke($"{line}");
                    }
                }
                List<string> data = sem?.GetSemObj(id);
                if(data.Count > 0)
                {
                    alert?.Invoke("Семантические данные:");
                    foreach(string line in data)
                    {
                        alert?.Invoke(line);
                    }
                }
            }
            else
            {
                alert?.Invoke($"Объект {id} не найден в базе данных");
            }
        }

        //получаем информацию о карте и слое объекта
        public string GetInfoMap(string id)
        {
            return $"Объект находится в карте {informMap.GetName(id)}, слое {informLayer.GetName(id)}";            
        }

        //получаем инфомрацию о проекте в которой находится карта
        public List<string> GetinfoProjects(string id)
        {
            List<string> result = new List<string>();
            Dictionary<string, string> projs = InfoProject.GetProjectIDs(id);
            if (projs.Count == 0)
            {
                result.Add($"Карта {informMap.GetName(id)} не добавлена в проекты");
            }
            else
            {
                result.Add($"Список проектов в которых присутствует карта:");
                int count = 0;
                foreach (KeyValuePair<string, string> keyvalue in projs)
                {
                    result.Add($"  {++count}. {keyvalue.Value}");
                }
            }
            return result;
        }
    }
}
