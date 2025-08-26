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
    public class StaffService
    {
        private readonly StaffRepo repo;

        public StaffService()
        {
            repo = new StaffRepo();
        }

        public List<Staff> GetStaffs()
        {
            return repo.GetStaffs();
        }
    }
}
