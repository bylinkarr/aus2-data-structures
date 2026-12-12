using Sem1_Neupauer.Models;
using Sem1_Neupauer.UIModels;
using System.Collections.Generic;

namespace Sem1_Neupauer.Managers
{
    public class UIManager
    {
        private MainManager mainManager;
        private List<POI> models = new List<POI>();

        public UIManager()
        {
            mainManager = new MainManager();
        }

        public void InitializeTree(TreeType treeType)
        {
            mainManager.InitializeTree(treeType);
        }

        public List<POIUI> GetList()
        {
            return ConvertListToUIModels(models);
        }

        private List<POIUI> ConvertListToUIModels(List<POI> list)
        {
            List<POIUI> newList = new List<POIUI>();
            int counter = 1;
            foreach (POI item in list)
            {
                POIUI uiModel = new POIUI(item);
                uiModel.RowNumber = counter;
                newList.Add(uiModel);
                counter++;
            }

            return newList;
        }

        public void FindAll()
        {
            models = mainManager.GetAllItems();
        }

        public void GenerateWithParam(int number)
        {
            models = mainManager.GenerateAndInsertItems(number);
        }

        public bool FindItem(double latitude, double longitude)
        {
            GPSPosition position = new GPSPosition(latitude, longitude);
            models = mainManager.FindByGPS(position);
            if (models.Count > 0)
            {
                return true;
            }
            else return false;
        }

        public bool FindInRadius(double latitude, double longitude, double radius)
        {
            GPSPosition position = new GPSPosition(latitude, longitude);
            models = mainManager.FindInRadius(position, radius);
            if (models.Count > 0)
            {
                return true;
            }
            else return false;
        }

        public bool FindByName(string name, double latitude1, double longitude1, double latitude2, double longitude2)
        {
            GPSPosition position1 = new GPSPosition(latitude1, longitude1);
            GPSPosition position2 = new GPSPosition(latitude2, longitude2);
            models = mainManager.FindByName(name, position1, position2);
            if (models.Count > 0)
            {
                return true;
            }
            else return false;
        }

        public void InsertOne(string name, string description, string address, double latitude, double longitude)
        {
            GPSPosition position = new GPSPosition(latitude, longitude);
            mainManager.Insert(name, description, address, position);
            FindAll();
        }

        public void Update(string name, string description, string address, double latitude, double longitude, int index)
        {
            GPSPosition position = new GPSPosition(latitude, longitude);
            mainManager.Update(name, description, address, position, index);
            FindAll();
        }

        public void Delete(int index)
        {
            mainManager.Delete(index);
            FindAll();
        }

        public void Save(string filePath)
        {
            mainManager.Save(filePath);
        }

        public void Load(string filePath)
        {
            mainManager.Load(filePath);
            FindAll();
        }
    }
}
