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
    }
}
