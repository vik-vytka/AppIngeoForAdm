using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ingeo;

namespace AppIngeoForAdm.FindID
{
    interface InfoID
    {
        string GetID(string idObj);
        string GetName(string idObj);
    }

    //возвращаете ид и название карты по ид объекта
    class InfoMap : InfoID
    {
        private IIngeoApplication app;
        private IIngeoMapObjects mapobjects;

        public InfoMap()
        {
            IngeoApp ingeoApp = IngeoApp.getInstance();
            app = ingeoApp.app;
            mapobjects = app.ActiveDb.MapObjects;
        }

        //возвращаете ид карты по ид объекта
        public string GetID(string idObj)
        {
            IIngeoMapObject obj = mapobjects.GetObject(idObj);
            string mapID = app.ActiveDb.LayerFromID(obj.LayerID).Map.ID;
            return mapID;
        }

        //возвращаете название карты по ид объекта
        public string GetName(string idObj)
        {
            IIngeoMapObject obj = mapobjects.GetObject(idObj);
            string mapName = app.ActiveDb.LayerFromID(obj.LayerID).Map.Name;
            return mapName;
        }
    }

    //возвращаете ид и название слоя по ид объекта
    class InfoLayer : InfoID
    {
        private IIngeoApplication app;
        private IIngeoMapObjects mapobjects;

        public InfoLayer()
        {
            IngeoApp ingeoApp = IngeoApp.getInstance();
            app = ingeoApp.app;
            mapobjects = app.ActiveDb.MapObjects;
        }

        //возвращаете ид слоя по ид объекта
        public string GetID(string idObj)
        {
            IIngeoMapObject obj = mapobjects.GetObject(idObj);
            string layerID = obj.LayerID;
            return layerID;
        }

        //возвращаете название слоя по ид объекта
        public string GetName(string idObj)
        {
            IIngeoMapObject obj = mapobjects.GetObject(idObj);
            string layerName = app.ActiveDb.LayerFromID(obj.LayerID).Name;
            return layerName;
        }
    }
}
