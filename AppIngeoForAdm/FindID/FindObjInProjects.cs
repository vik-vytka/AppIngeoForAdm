using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ingeo;

namespace AppIngeoForAdm.FindID
{
    //поиск проекта по ид объекта
    class FindObjInProjects
    {
        private IIngeoApplication app;
        private IIngeoMapObjects mapobjects;

        public FindObjInProjects()
        {
            IngeoApp ingeoApp = IngeoApp.getInstance();
            app = ingeoApp.app;
            mapobjects = app.ActiveDb.MapObjects;
        }

        //проверяет существование карты объекта в проекте по id объекта
        public bool ExistsObjInProject(string id, string projectID)
        {
            InfoMap infomap = new InfoMap();
            IIngeoProject proj = app.ActiveDb.ProjectFromID(projectID);
            return proj.Contents.Contains(infomap.GetID(id));
        }

        //проверяет существование карты в активном проекте по id объекта
        public bool ExistsObjInActiveProject(string id)
        {
            InfoMap infomap = new InfoMap();
            IIngeoMapView mapView = app.ActiveProjectView.FindMapView(infomap.GetID(id));
            return app.ActiveProjectView.Project.Contents.Contains(infomap.GetID(id));
        }

        //возвращает словарь проектов в которых есть карта
        public Dictionary<string, string> GetProjectIDs(string id)
        {
            Dictionary<string, string> result = new Dictionary<string, string>();
            InfoMap infomap = new InfoMap();
            foreach(IIngeoArea area in app.ActiveDb.Areas)
            {
                foreach(IIngeoProject project in area.Projects)
                {
                    if(ExistsObjInProject(id, project.ID))
                    {
                        result.Add(project.ID, project.Name);
                    }
                }
            }
            return result;
        }
    }
}
