using DAL;
using Model;
using System;
using System.Collections.Generic;
using System.Data;
using Types;

namespace Repository
{
    public class ClientRepo
    {
        private readonly DataAccess db;

        public ClientRepo()
        {
            db = new DataAccess();
        }

        public List<Client> GetClients()
        {
            List<Client> functions = new List<Client>();

            DataTable dt = db.GetData("spGetClients");

            foreach (DataRow row in dt.Rows)
            {
                functions.Add(
                        new Client
                        {
                            IndividualId = row["IndividualId"]?.ToString()?.Trim() ?? string.Empty,
                            LastName = row["LastName"]?.ToString()?.Trim() ?? string.Empty,
                            FirstName = row["FirstName"]?.ToString()?.Trim() ?? string.Empty,
                            Address = row["Address"]?.ToString()?.Trim() ?? string.Empty,
                            TelHome = row["TelHome"]?.ToString()?.Trim() ?? string.Empty,
                            TelCell = row["TelCell"]?.ToString()?.Trim() ?? string.Empty,
                            TelAlt = row["TelAlt"]?.ToString()?.Trim() ?? string.Empty,
                            ContactEmail = row["ContactEmail"]?.ToString()?.Trim() ?? string.Empty,
                            NextofKin = row["NextofKin"]?.ToString()?.Trim() ?? string.Empty,
                            TelNextOfKin = row["TelNextOfKin"]?.ToString()?.Trim() ?? string.Empty,
                            TelNextOfKin2 = row["TelNextOfKin2"]?.ToString()?.Trim() ?? string.Empty,
                            DoctorName = row["DoctorName"]?.ToString()?.Trim() ?? string.Empty,
                            TelDoctor = row["TelDoctor"]?.ToString()?.Trim() ?? string.Empty,
                            TelDoctor2 = row["TelDoctor2"]?.ToString()?.Trim() ?? string.Empty,
                            SocialWrkName = row["SocialWrkName"]?.ToString()?.Trim() ?? string.Empty,
                            TelSocialWrk = row["TelSocialWrk"]?.ToString()?.Trim() ?? string.Empty,
                            TelSocialWrk2 = row["TelSocialWrk2"]?.ToString()?.Trim() ?? string.Empty,
                            Comments = row["Comments"]?.ToString()?.Trim() ?? string.Empty
                        }
                    );
            }
            return functions;
        }

    }
}
