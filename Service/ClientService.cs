using Model;
using Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class ClientService
    {
        private readonly ClientRepo repo;

        public ClientService()
        {
            repo = new ClientRepo();
        }

        public List<Client> GetClients()
        {
            return repo.GetClients();
        }

        public Client GetClient(string id)
        {
            return repo.GetClient(id);
        }

        public ServiceDetails GetClientServiceDetail(string servID, string indID, string reqID)
        {
            return repo.GetClientServiceDetail(servID, indID, reqID);
        }
        

        public List<ClientEntries> GetClientEntries(string id, string type)
        {
            return repo.GetClientEntries(id, type);
        }

        public List<Payees> GetPayees()
        {
            return repo.GetPayees();
        }
        
        public List<ServiceMaster> GetAllServiceMaster()
        {
            return repo.GetAllServiceMaster();
        }
        public List<ServiceDetails> GetClientServiceDetails(string id)
        {
            return repo.GetClientServiceDetails(id);
        }

        public bool EditClientProfile(Client info)
        {
            return repo.EditClientProfile(info);
        }
    }
}
