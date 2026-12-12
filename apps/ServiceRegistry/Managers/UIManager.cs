using NeupauerPeterAUS.Models;
using NeupauerPeterAUS.UIModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.RightsManagement;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Markup.Localizer;
using System.Windows.Media.TextFormatting;

namespace NeupauerPeterAUS.Managers
{
    public class UIManager
    {
        private MainManager mainManager;
        private Customer? model;
        public UIManager()
        {
            mainManager = new MainManager();
            model = null;
        }


        private  List<CustomerUI> ConvertToCustomerUIModel(Customer customer)
        {
            List<CustomerUI> newList = new List<CustomerUI>(1);

            if (customer != null)
            {
                newList.Add(new CustomerUI(customer));
            }
            
            return newList;
        }
        public List<string> GetListHeap()
        {
            return mainManager.GetListOfHeapFile();
        }

        public List<string> GetListOfHashId()
        {
            return mainManager.GetListOfHashIdFile();
        }

        public List<string> GetListOfHashECV()
        {
            return mainManager.GetListOfHashECVFile();
        }
        public void GenereteData(int numberCustomers)
        {
            mainManager.GenerateAndInsertItems(numberCustomers);
        }

        public void FindByID(int id)
        {
            model = mainManager.FindByID(id);
        }

        public void FindByECV(string ecv)
        {
           model = mainManager.FindByECV(ecv);
        }

        public bool Add(string name, string surname, string ecv)
        {
            return mainManager.Add(name, surname, ecv);
        }

        public bool AddServiceById(int id, ServiceVisitUI serviceVisitUI)
        {
            ServiceVisit serviceVisit = new ServiceVisit(serviceVisitUI);
           return  mainManager.AddServiceById(id, serviceVisit);
        }

        public bool AddServiceByECV(string ecv, ServiceVisitUI serviceVisitUI)
        {
            ServiceVisit serviceVisit = new ServiceVisit(serviceVisitUI);
            return mainManager.AddServiceByEcv(ecv, serviceVisit);
        }

        public bool Update(CustomerUI customerui)
        {
          return  mainManager.Update(new Customer(customerui), customerui.ChangedECV, customerui.OldEcv);
        }
        public List<CustomerUI> GetList()
        {
            return ConvertToCustomerUIModel(model);
        }

        public void Load()
        {
            mainManager.Load();
        }

        public void Close()
        {
            mainManager.Close();
        }

        public void Save()
        {
            mainManager.Save();
        }

        public bool RemoveItemById(int id, int index)
        {
            return mainManager.RemoveItemById(id, index);
        }
        public bool RemoveItemByEcv(string ecv, int index)
        {
            return mainManager.RemoveItemByEcv(ecv, index);

        }
        public bool RemoveECV(string ecv)
        {
           return mainManager.RemoveByEcv(ecv);
        }

        public bool RemoveId(int id)
        {
           return mainManager.RemoveById(id);
        }
    }
}
