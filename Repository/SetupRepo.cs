using DAL;
using Model;
using System;
using System.Collections.Generic;
using System.Data;
using Types;

namespace Repository
{
    public class SetupRepo
    {
        private readonly DataAccess db;

        public SetupRepo()
        {
            db = new DataAccess();
        }



    }
}
