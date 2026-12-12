using Sem2_Neupauer.Models;
using Sem2_Neupauer.UIModels;

namespace Sem2_Neupauer.Managers
{
    public class UIManager
    {
        private MainManager mainManager;
        private List<POI> models = new List<POI>();
        public string DataPath
        {
            get
            {
                return mainManager.DataPath;
            }
        }

        public UIManager(string dataPath)
        {
            mainManager = new MainManager(dataPath);
        }

        public List<POIUI> GetList()
        {
            List<POIUI> list = new List<POIUI>();
            foreach (POI poi in models)
            {
                list.Add(new POIUI(poi));
            }

            return list;
        }

        public void FindItem(double latitude, double longitude)
        {
            models = mainManager.FindByGPS(new GPSPosition(latitude, longitude));
        }

        public void FindByID(int id)
        {
            POI poi = mainManager.FindByID(id);
            models = new List<POI>();
            if (poi != null)
            {
                models.Add(poi);
            }
        }

        public void InsertOne(string name, string description, double latitude, double longitude)
        {
            POI poi = mainManager.Insert(name, description, new GPSPosition(latitude, longitude));
            models = mainManager.FindByGPS(poi.Position);
        }

        public void Update(int id, string name, string description)
        {
            POI poi = mainManager.Update(id, name, description);
            for (int i = 0; i < models.Count; i++)
            {
                if (models[i].Id == id)
                {
                    models[i] = poi;
                }
            }
        }

        public void Delete(int id)
        {
            if (!mainManager.Delete(id))
            {
                return;
            }

            for (int i = models.Count - 1; i >= 0; i--)
            {
                if (models[i].Id == id)
                {
                    models.RemoveAt(i);
                }
            }
        }

        public void GenerateWithParam(int number)
        {
            mainManager.GenerateAndInsertItems(number);
            models = new List<POI>();
        }

        public int Load(string filePath)
        {
            int count = mainManager.ImportCSV(filePath);
            models = new List<POI>();
            return count;
        }

        public void Save(string filePath)
        {
            mainManager.ExportCSV(filePath);
        }

        public List<string> GetAllFileContents()
        {
            return mainManager.GetAllFileContents();
        }

        public void Save()
        {
            mainManager.Save();
        }
    }
}
