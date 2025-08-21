using Model;
using Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class LookupsService
    {
        private LookupsRepo repo;

        public LookupsService()
        {
            repo = new LookupsRepo();
        }


    }
}
