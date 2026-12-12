using NeupauerPeterAus2.Models;
using NeupauerPeterAus2.UIModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace NeupauerPeterAus2.Managers
{
    public class UIManager
    {
        public List<KdGPSNode>? Models { get; set; } = [];
        private MainManager mainManager;
        public UIManager()
        {
            mainManager = new MainManager();

        }
        public List<BaseContainerUI> GetList()
        {
            return ConvertListToUIModels(Models);
        }
        private List<BaseContainerUI> ConvertListToUIModels(List<KdGPSNode>? list)
        {

            List<BaseContainerUI> newList = new List<BaseContainerUI>();
            foreach (var item in list)
            {
                newList.Add(new BaseContainerUI(item.BaseContainer));
            }
            return newList;
        }

        public bool GenerateWithParam(int numberParcels, int numberProperties, int percentage)
        {
            Models = mainManager.GenerateAndInsertItems(numberParcels, numberProperties, percentage);
            return true;
        }

        public bool FindItem(string gps, bool isParcel)
        {
            Models = mainManager.FindByGPS(gps, isParcel);
            if (Models.Count > 0)
                return true;
            else return false;
        }

        public bool FindAllItems(string gps1, string gps2)
        {
            Models = mainManager.FindAllByGPSs(gps1, gps2);
            if (Models.Count > 0)
                return true;
            else
            {
                return false;
            }
        }

        public bool FindToRemove(string gps, bool isParcel)
        {
            Models = mainManager.FindItemToRemove(gps, isParcel);
            if (Models.Count > 0)
                return true;
            else
            {
                return false;
            }
        }

        public bool Delete(int index)
        {
            return mainManager.Detele(index);
        }

        public void FindAll()
        {
            Models = mainManager.GetAllItems();
        }

        public void GetEverything()
        {
            Models = mainManager.GetEverything();
        }
        public void InsertOne(string gps1, string gps2, int number, string desc, bool isParcel)
        {
            mainManager.Insert(gps1, gps2, number, desc, isParcel);
        }

        public void Update(string gps1, string gps2, int number, string desc, bool isParcel, int index)
        {
            mainManager.Update(gps1, gps2, number, desc, isParcel, index);

        }

        public void Save(string filePath)
        {
            mainManager.Save(filePath);
        }

        public void Load(string filePath)
        {
            mainManager.Load(filePath);
        }
    }
}
