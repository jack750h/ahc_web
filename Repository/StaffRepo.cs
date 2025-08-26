using DAL;
using Model;
using System;
using System.Collections.Generic;
using System.Data;
using Types;

namespace Repository
{
    public class StaffRepo
    {
        private readonly DataAccess db;

        public StaffRepo()
        {
            db = new DataAccess();
        }

        public List<Staff> GetStaffs()
        {
            List<Staff> functions = new List<Staff>();

            DataTable dt = db.GetData("spGetStaffs");

            foreach (DataRow row in dt.Rows)
            {
                functions.Add(
                        new Staff
                        {
                            StaffId = row["StaffId"]?.ToString()?.Trim() ?? string.Empty,
                            LastName = row["LastName"]?.ToString()?.Trim() ?? string.Empty,
                            FirstName = row["FirstName"]?.ToString()?.Trim() ?? string.Empty,
                            Address = row["Address"]?.ToString()?.Trim() ?? string.Empty,
                            TelHome = row["TelHome"]?.ToString()?.Trim() ?? string.Empty,
                            TelCell = row["TelCell"]?.ToString()?.Trim() ?? string.Empty,
                            TelAlt = row["TelAlt"]?.ToString()?.Trim() ?? string.Empty,
                            SIN = row["SIN"]?.ToString()?.Trim() ?? string.Empty,
                            DateofBirth = row["DateofBirth"]?.ToString()?.Trim() ?? string.Empty,
                            EmplStartDate = row["EmplStartDate"]?.ToString()?.Trim() ?? string.Empty,
                            EmplEndDate = row["EmplEndDate"]?.ToString()?.Trim() ?? string.Empty,
                            PayrollNumber = row["PayrollNumber"]?.ToString()?.Trim() ?? string.Empty,
                            ContactEmail = row["ContactEmail"]?.ToString()?.Trim() ?? string.Empty,
                            HourlyPay1 = row["HourlyPay1"]?.ToString()?.Trim() ?? string.Empty,
                            HourlyPay2 = row["HourlyPay2"]?.ToString()?.Trim() ?? string.Empty,
                            HourlyPay3 = row["HourlyPay3"]?.ToString()?.Trim() ?? string.Empty,
                            Comment = row["Comment"]?.ToString()?.Trim() ?? string.Empty,
                            ServiceGroupId = row["ServiceGroupId"]?.ToString()?.Trim() ?? string.Empty
                        }
                    );
            }
            return functions;
        }

    }
}
