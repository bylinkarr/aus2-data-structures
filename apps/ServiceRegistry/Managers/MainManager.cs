using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NeupauerPeterAUS.Models;
using HeapFile;
using NeupauerPeterAUS.Hash;
using System.Xml.Linq;
using NeupauerPeterAUS.UIModels;

namespace NeupauerPeterAUS.Managers
{
    public class MainManager
    {
        private HeapFile<Customer> heapCustomers;
        private ExtentibleHash<CustomerID> hashCustomerIDs;
        private ExtentibleHash<CustomerECV> hashCustomerECVs;
        private GeneratorManager generatorManager;


        public MainManager(string dataPath = null)
        {
            dataPath ??= System.IO.Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.LocalApplicationData), "AUS2", "ServiceRegistry");
            System.IO.Directory.CreateDirectory(dataPath);
            generatorManager = new GeneratorManager(System.IO.Path.Combine(dataPath, "GenId.bin"));
            Customer customer = new Customer("0", "0", 0, "0", generatorManager.GetBasicServiceVisit());
            heapCustomers = new HeapFile<Customer>(System.IO.Path.Combine(dataPath, "heapFile.bin"), System.IO.Path.Combine(dataPath, "heapFileManagment.bin"), 6000, customer);
            CustomerID customerId = new CustomerID(-1, 0);
            CustomerECV customerECV = new CustomerECV(-1, "0");
            hashCustomerIDs = new ExtentibleHash<CustomerID>(System.IO.Path.Combine(dataPath, "hashFileCustomerId.bin"), System.IO.Path.Combine(dataPath, "hashFileCustomerIdCor.bin"), 58, customerId);
            hashCustomerECVs = new ExtentibleHash<CustomerECV>(System.IO.Path.Combine(dataPath, "hashFileCustomerECV.bin"), System.IO.Path.Combine(dataPath, "hashFileCustomerECVCor.bin"), 100, customerECV);
            Load();
        }

        public void GenerateAndInsertItems(int numberCustomers)
        {
            List<Customer> customers = generatorManager.GetListOfCustomers(numberCustomers);

            foreach (Customer customer in customers)
            {
                int adress = heapCustomers.Insert(customer);
                hashCustomerECVs.Insert(new CustomerECV(adress, customer.ECV));
                hashCustomerIDs.Insert(new CustomerID(adress, customer.Id));
            }

        }

        public List<string> GetListOfHeapFile()
        {
            return heapCustomers.GetString();
        }

        public List<string> GetListOfHashIdFile()
        {
            return hashCustomerIDs.GetString();
        }

        public List<string> GetListOfHashECVFile()
        {
            return hashCustomerECVs.GetString();
        }

        public Customer FindByID(int id)
        {
            CustomerID hashCustomerID = new CustomerID(-1, id);
            if (hashCustomerIDs.Find(ref hashCustomerID))
            {
                Customer customer = new Customer("0", "0", id, "0", generatorManager.GetBasicServiceVisit());
                if (heapCustomers.Find(hashCustomerID.Adress, ref customer))
                {
                    return customer;
                }
            }
            return null;
        }

        public Customer? FindByECV(string ecv)
        {
            CustomerECV hashCustomerECV = new CustomerECV(-1, ecv);
            if (hashCustomerECVs.Find(ref hashCustomerECV))
            {
                Customer customer = new Customer("0", "0", 0, ecv, generatorManager.GetBasicServiceVisit());
                if (heapCustomers.Find(hashCustomerECV.Adress, ref customer))
                {
                    return customer;
                }
            }
            return null;

        }

        public bool Add(string name, string surname, string ecv)
        {
            CustomerECV hashCustomerECV = new CustomerECV(-1, ecv);

            if (!hashCustomerECVs.Find(ref hashCustomerECV))
            {
                Customer customer = new Customer(name, surname, generatorManager.IdCounter, ecv, generatorManager.GetBasicServiceVisit());
                int adress = heapCustomers.Insert(customer);
                hashCustomerECV.Adress = adress;
                CustomerID customerID = new CustomerID(adress, generatorManager.IdCounter);
                generatorManager.IdCounter++;
                hashCustomerECVs.Insert(hashCustomerECV);
                hashCustomerIDs.Insert(customerID);
                return true;
            }
            return false;
        }

        public bool AddServiceByEcv(string ecv, ServiceVisit serviceVisit)
        {
            CustomerECV hashCustomerECV = new CustomerECV(-1, ecv);
            if (hashCustomerECVs.Find(ref hashCustomerECV))
            {
                Customer customer = new Customer("0", "0", 0, ecv, generatorManager.GetBasicServiceVisit());
                if (heapCustomers.Find(hashCustomerECV.Adress, ref customer))
                {
                    if (customer.ValidCount < 5)
                    {
                        customer.ServiceVisit[customer.ValidCount] = serviceVisit;
                        customer.ValidCount++;
                        if (heapCustomers.Update(hashCustomerECV.Adress, customer))
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        public bool AddServiceById(int id, ServiceVisit serviceVisit)
        {
            CustomerID hashCustomerID = new CustomerID(-1, id);
            if (hashCustomerIDs.Find(ref hashCustomerID))
            {
                Customer customer = new Customer("0", "0", id, "0", generatorManager.GetBasicServiceVisit());
                if (heapCustomers.Find(hashCustomerID.Adress, ref customer))
                {
                    if (customer.ValidCount < 5)
                    {
                        customer.ServiceVisit[customer.ValidCount] = serviceVisit;
                        customer.ValidCount++;
                        if (heapCustomers.Update(hashCustomerID.Adress, customer))
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        public bool Update(Customer customer, bool changedEcv, string oldEcv)
        {
            CustomerECV hashCustomerECV = new CustomerECV(-1, changedEcv ? oldEcv : customer.ECV);
            if (hashCustomerECVs.Find(ref hashCustomerECV))
            {
                if (!changedEcv)
                {
                    if (heapCustomers.Update(hashCustomerECV.Adress, customer))
                    {
                        return true;
                    }
                }
                else
                {
                    Customer customer2 = new Customer("0", "0", customer.Id, oldEcv == "" ? customer.ECV : oldEcv, generatorManager.GetBasicServiceVisit());
                    CustomerID hashCustomerID = new CustomerID(-1, customer.Id);
                    if (hashCustomerIDs.Remove(hashCustomerID) && hashCustomerECVs.Remove(hashCustomerECV))
                    {
                        if (heapCustomers.Remove(hashCustomerECV.Adress, customer2) >= 0)
                        {
                            int adress = heapCustomers.Insert(customer);
                            hashCustomerECV.Adress = adress;
                            hashCustomerECV.ECV = customer.ECV;
                            hashCustomerID.Adress = adress;
                            hashCustomerID.Id = customer.Id;
                            generatorManager.IdCounter++;
                            hashCustomerECVs.Insert(hashCustomerECV);
                            hashCustomerIDs.Insert(hashCustomerID);
                            return true;
                        }
                        return false;

                    }
                    return false;
                }
            }
            return false;
        }

        public void Close()
        {
            hashCustomerIDs.Close();
            hashCustomerECVs.Close();
            heapCustomers.Close();
            generatorManager.Close();
        }

        public void Load()
        {
            hashCustomerIDs.LoadCor();
            hashCustomerECVs.LoadCor();
            generatorManager.Load();
        }

        public void Save()
        {
            hashCustomerIDs.SaveCor();
            hashCustomerECVs.SaveCor();
            generatorManager.Save();
            heapCustomers.Save();

        }

        public bool RemoveItemById(int id, int index)
        {
            CustomerID hashCustomerID = new CustomerID(-1, id);
            if (hashCustomerIDs.Find(ref hashCustomerID))
            {
                Customer customer = new Customer("0", "0", id, "0", generatorManager.GetBasicServiceVisit());
                if (heapCustomers.Find(hashCustomerID.Adress, ref customer))
                {
                    if (index < 0 || index >= customer.ValidCount) return false;
                    customer.ValidCount--;
                    customer.ServiceVisit[index] = customer.ServiceVisit[customer.ValidCount];
                    heapCustomers.Update(hashCustomerID.Adress, customer);
                    return true;
                }
            }
            return false;
        }

        public bool RemoveItemByEcv(string ecv, int index)
        {
            CustomerECV hashCustomerEcv = new CustomerECV(-1, ecv);
            if (hashCustomerECVs.Find(ref hashCustomerEcv))
            {
                Customer customer = new Customer("0", "0", 0, ecv, generatorManager.GetBasicServiceVisit());
                if (heapCustomers.Find(hashCustomerEcv.Adress, ref customer))
                {
                    if (index < 0 || index >= customer.ValidCount) return false;
                    customer.ValidCount--;
                    customer.ServiceVisit[index] = customer.ServiceVisit[customer.ValidCount];
                    heapCustomers.Update(hashCustomerEcv.Adress, customer);
                    return true;
                }
            }
            return false;
        }
        public bool RemoveByEcv(string ecv)
        {
            CustomerECV hashCustomerECV = new CustomerECV(-1, ecv);
            if (hashCustomerECVs.Find(ref hashCustomerECV))
            {
                hashCustomerECVs.Remove(hashCustomerECV);
                Customer customer = new Customer("0", "0", 0, ecv, generatorManager.GetBasicServiceVisit());
                if (heapCustomers.Find(hashCustomerECV.Adress, ref customer))
                {
                    heapCustomers.Remove(hashCustomerECV.Adress, customer);
                    CustomerID hashCustomerID = new CustomerID(-1, customer.Id);
                    hashCustomerIDs.Remove(hashCustomerID);
                    return true;

                }

            }
            return false;

        }

        public bool RemoveById(int id)
        {
            CustomerID hashCustomerID = new CustomerID(-1, id);
            if (hashCustomerIDs.Find(ref hashCustomerID))
            {
                hashCustomerIDs.Remove(hashCustomerID);
                Customer customer = new Customer("0", "0", id, "0", generatorManager.GetBasicServiceVisit());
                if (heapCustomers.Find(hashCustomerID.Adress, ref customer))
                {
                    heapCustomers.Remove(hashCustomerID.Adress, customer);
                    CustomerECV hashCustomerECV = new CustomerECV(-1, customer.ECV);
                    hashCustomerECVs.Remove(hashCustomerECV);
                    return true;
                }
            }
            return false;
        }
    }
}
