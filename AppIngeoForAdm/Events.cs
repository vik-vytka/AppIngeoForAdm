using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Ingeo;

namespace AppIngeoForAdm
{
    public partial class Main
    {
        //Вызывается при отпускании кнопки мыши !!! не работает
        public delegate void DlMapEditorsMouseUp(TIngeoMouseButton aButton, TIngeoShiftState aShift, int aX, int aY);
        public static event DlMapEditorsMouseUp EvtMapEditorsMouseUp;

        public void MapEditorsMouseUp(TIngeoMouseButton aButton, TIngeoShiftState aShift, int aX, int aY)
        {
            EvtMapEditorsMouseUp?.Invoke(aButton, aShift, aX, aY);
        }

        //Вызывается при нажатии на кнопку мыши
        public delegate void DlMapEditorsMouseDown(TIngeoMouseButton aButton, TIngeoShiftState aShift, int aX, int aY);
        public static event DlMapEditorsMouseDown EvtMapEditorsMouseDown;

        public void MapEditorsMouseDown(TIngeoMouseButton aButton, TIngeoShiftState aShift, int aX, int aY)
        {
            EvtMapEditorsMouseDown?.Invoke(aButton, aShift, aX, aY);
        }

        //Вызывается при перемещении указателя мыши
        public delegate void DlMapEditorsMouseMove(TIngeoShiftState aShift, int aX, int aY);
        public static event DlMapEditorsMouseMove EvtMapEditorsMouseMove;

        public void MapEditorsMouseMove(TIngeoShiftState aShift, int aX, int aY)
        {
            EvtMapEditorsMouseMove?.Invoke(aShift, aX, aY);
        }

        //Вызывается при включении режима редактирования для получения элементов подравнивания
        public delegate void DlMapEditorsAddGlues(double aX, double aY, double aRadius, IIngeoGlues aGlues);
        public static event DlMapEditorsAddGlues EvtMapEditorsAddGlues;

        public void MapEditors_AddGlues(double aX, double aY, double aRadius, object aGlues)
        {
            IIngeoGlues glues = aGlues as IIngeoGlues;
            EvtMapEditorsAddGlues?.Invoke(aX, aY, aRadius, glues);
        }

        //Вызывается после изменения набора выделенных объектов в окне карты
        public delegate void DlSelectionChangeComplete();
        public static event DlSelectionChangeComplete EvtSelectionChangeComplete;

        public void SelectionChangeComplete()
        {
            EvtSelectionChangeComplete?.Invoke();
        }

        //Вызывается после рисования содержимого базы данных
        public delegate void DlDbPaintPaintComplete(Ingeo.IIngeoPaintSurface aSurface);
        public static event DlDbPaintPaintComplete EvtDbPaintPaintComplete;

        public void DbPaintPaintComplete(object aSurface)
        {
            IIngeoPaintSurface surface = aSurface as IIngeoPaintSurface;
            EvtDbPaintPaintComplete?.Invoke(surface);
        }

        //Вызывается после рисования карты
        public delegate void DlMapWindowPaintComplete(IIngeoPaintSurface aSurface);
        public static event DlMapWindowPaintComplete EvtMapWindowPaintComplete;

        public void MapWindowPaintComplete(object aSurface)
        {
            IIngeoPaintSurface surface = aSurface as IIngeoPaintSurface;
            EvtMapWindowPaintComplete?.Invoke(surface);
        }

        //Вызывается для отображения редактором вспомогательных элементов
        public delegate void DlMapEditorsPaint(IIngeoPaintSurface aSurface);
        public static event DlMapEditorsPaint EvtMapEditorsPaint;

        public void MapEditorsPaint(object aSurface)
        {
            IIngeoPaintSurface surface = aSurface as IIngeoPaintSurface;
            EvtMapEditorsPaint?.Invoke(surface);
        }

        //Вызывается после рисования проекта
        public delegate void DlDbPaintProjectPaintComplete(IIngeoPaintSurface aSurface, string projectID);
        public static event DlDbPaintProjectPaintComplete EvtDbPaintProjectPaintComplete;

        public void DbPaintProjectPaintComplete(object aSurface, string projectID)
        {
            IIngeoPaintSurface surface = aSurface as IIngeoPaintSurface;
            EvtDbPaintProjectPaintComplete?.Invoke(surface, projectID);
        }

        //Вызывается после рисования карты
        public delegate void DlDbPaintMapPaintComplete(IIngeoPaintSurface aSurface, string mapID, bool aVisible);
        public static event DlDbPaintMapPaintComplete EvtDbPaintMapPaintComplete;

        public void DbDbPaintMapPaintComplete(object aSurface, string mapID, bool aVisible)
        {
            IIngeoPaintSurface surface = aSurface as IIngeoPaintSurface;
            EvtDbPaintMapPaintComplete?.Invoke(surface, mapID, aVisible);
        }

        //Вызывается после рисования слоя
        public delegate void DlDbPaintLayerPaintComplete(IIngeoPaintSurface aSurface, string layerID, bool aVisible);
        public static event DlDbPaintLayerPaintComplete EvtDbPaintLayerPaintComplete;

        public void DbPaintLayerPaintComplete(object aSurface, string layerID, bool aVisible)
        {
            IIngeoPaintSurface surface = aSurface as IIngeoPaintSurface;
            EvtDbPaintLayerPaintComplete?.Invoke(surface, layerID, aVisible);
        }

        //Вызывается после создания объекта
        public delegate void DlDBMapObjectsCreateComplete(string aMapObjectID, bool aMy);
        public static event DlDBMapObjectsCreateComplete EvtDBMapObjectsCreateComplete;

        public void DBMapObjectsCreateComplete(string aMapObjectID, bool aMy)
        {
            EvtDBMapObjectsCreateComplete?.Invoke(aMapObjectID, aMy);
        }

        //Вызывается после изменения активного слоя или карты
        public delegate void DlLayerActivateComplete();
        public static event DlLayerActivateComplete evtLayerActivateComplete;

        public void LayerActivateComplete()
        {
            evtLayerActivateComplete?.Invoke();
        }

        //Вызывается после рисования карты
        //Не работает
        public delegate void DlMapPaintComplete(IIngeoPaintSurface aSurface, string aMapID, bool aVisible);
        public static event DlMapPaintComplete evtMapPaintComplete;

        public void DbPaintMapPaintComplete(IIngeoPaintSurface aSurface, string aMapID, bool aVisible)
        {
            IIngeoPaintSurface surface = aSurface as IIngeoPaintSurface;
            evtMapPaintComplete?.Invoke(surface, aMapID, aVisible);
        }


        //Вызывается до рисования карты
        public delegate void DlMapWillPaint(IIngeoPaintSurface aSurface, string aMapID, bool aVisible);
        public static event DlMapWillPaint evtMapWillPaint;

        public void DbPaintMapWillPaint(object aSurface, string aMapID, bool aVisible)
        {
            IIngeoPaintSurface surface = aSurface as IIngeoPaintSurface;
            evtMapWillPaint?.Invoke(surface, aMapID, aVisible);
        }
    }
}
