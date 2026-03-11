using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ingeo;

namespace AppIngeoForAdm.FindID
{
    class FinderObject
    {
        private IIngeoApplication app;
        private IIngeoMapObjects mapobjects;
        public double Multiplier { get; set; }

        public FinderObject()
        {
            IngeoApp ingeoApp = IngeoApp.getInstance();
            app = ingeoApp.app;
            mapobjects = app.ActiveDb.MapObjects;
            Multiplier = 0.5;
        }

        //Находим объект по ид и приближаем к нему
        public void Find(string id, TIngeoNavigatorFitMode scale)
        {
            IIngeoNavigator navigator = app.MainWindow.MapWindow.Navigator;
            List<double> coords = GetCoords(id);
            navigator.FitWorldBounds(coords[0], coords[1], coords[2], coords[3], scale);
            OnVisibleObj(id);
        }

        private List<double> GetCoords(string id)
        {
            IIngeoMapObject obj = mapobjects.GetObject(id);
            double width = obj.X2 - obj.X1;
            double height = obj.Y2 - obj.Y1;
            double x1, x2, y1, y2;
            x1 = obj.X1 - width * Multiplier;
            x2 = obj.X2 + width * Multiplier;
            y1 = obj.Y1 - width * Multiplier;
            y2 = obj.Y2 + width * Multiplier;
            List<double> coords = new List<double>() { x1, y1, x2, y2 };
            return coords;
        }

        //включает карту, слой, стиль объекта
        private void OnVisibleObj(string id)
        {
            InfoID info = new InfoMap();
            IIngeoMapView map = app.ActiveProjectView.FindMapView(info.GetID(id));
            map.Visible = true;
            info = new InfoLayer();
            IIngeoLayerView layer = app.ActiveProjectView.FindLayerView(info.GetID(id));
            layer.Visible = true;
            IIngeoMapObject obj = mapobjects.GetObject(id);
            foreach(IIngeoShape shp in obj.Shapes)
            {
                IIngeoStyleView style = app.ActiveProjectView.FindStyleView(shp.StyleID);
                style.Visible = true;
            }
        }
    }
}
