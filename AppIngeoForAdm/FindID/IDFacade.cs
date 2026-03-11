using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using IngeoUtils.IngeoConvert;
using Ingeo;

namespace AppIngeoForAdm.FindID
{
    class IDFacade
    {
        private IIngeoApplication app;
        public delegate void dMessage (string mes);
        public event dMessage alert;
        private CopyerID copier;
        private InfoObj informer;
        FinderObject finder;
        FindObjInProjects checkProj;

        public IDFacade()
        {
            IngeoApp ingeoApp = IngeoApp.getInstance();
            app = ingeoApp.app;
            copier = new CopyerID();
            copier.alert += Message;
            informer = new InfoObj(checkProj);
            informer.alert += Message;
            finder = new FinderObject();
            checkProj = new FindObjInProjects();
        }

        public void Message(string mes)
        {
            alert?.Invoke(mes);
        }

        //получаем guid выделенного объекта и копируем в буфер обмена
        public void CopyGUID()
        {
            string id = copier.GetGUID();
            if (id != null)
            {
                Clipboard.SetText(id);
                alert?.Invoke($"GUID объекта {id} скопирован в буфер обмена");
            }
        }

        //получаем guid выделенного объекта и копируем в буфер обмена
        public void CopyID()
        {
            string id = copier.GetID();
            if (id != null)
            {
                Clipboard.SetText(id);
                alert?.Invoke($"ID объекта {id} скопирован в буфер обмена");
            }
        }

        //получаем информацию о объекте с указанным ид
        public void GetInfoObj(string id)
        {
            id = copier.GetIDFromString(id);
            if (id != null && app.ActiveDb.MapObjects.IsObjectExists(id))
            {
                InfoID infoLayer = new InfoLayer();
                IIngeoLayer layer = app.ActiveDb.LayerFromID(infoLayer.GetID(id));
                if (layer.SemTables.Count > 0)
                {
                    informer.GetInfo(id, new SemInfo());
                }
                else
                {
                    informer.GetInfo(id, null);
                }
            }
        }

        //перемещает окно карты к выделенному объекту
        public void FindObj(string id)
        {
            id = copier.GetIDFromString(id);
            if (id != null)
            {
                if (app.ActiveDb.MapObjects.IsObjectExists(id))
                {
                    InfoMap infoMap = new InfoMap();
                    InfoLayer infoLayer = new InfoLayer();
                    if (checkProj.ExistsObjInActiveProject(id))
                    {
                        app.Selection.SelectAlone(id, 0);
                        finder.Find(id, TIngeoNavigatorFitMode.infitAlwaysScale);
                        alert?.Invoke($"Объект {id} найден в карте {infoMap.GetName(id)}, слое {infoLayer.GetName(id)}. Запись создана в {DateTime.Now.ToString("HH:mm:ss")}");
                    }
                    else
                    {
                        alert?.Invoke($"Карта объекта {infoMap.GetName(id)} не найдена в активном проекте. Список проектов в которых находится карта:");
                        List<string> infoProjs = informer.GetinfoProjects(id);
                        foreach (string line in infoProjs)
                        {
                            alert?.Invoke($"{line}");
                        }
                    }
                }
                else
                {
                    alert?.Invoke($"Обьект не найден в базе");
                }
            }
        }
    }
}
