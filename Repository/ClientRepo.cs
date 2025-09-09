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

        public Client GetClient(string id)
        {
            List<Client> functions = new List<Client>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@IndID", SqlDbType.VarChar, 20, id, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetClient", parms);

            if (dt.Rows.Count == 0)
                return null;

            return PopulateClientObj(dt.Rows[0]);

        }

        private static Client PopulateClientObj(DataRow row)
        {
            return new Client
            {
                IndividualId = GetStringOrSpace(row["IndividualId"]),
                LastName = GetStringOrSpace(row["LastName"]),
                FirstName = GetStringOrSpace(row["FirstName"]),
                Address = GetStringOrSpace(row["Address"]),
                TelHome = GetStringOrSpace(row["TelHome"]),
                TelCell = GetStringOrSpace(row["TelCell"]),
                TelAlt = GetStringOrSpace(row["TelAlt"]),
                ContactEmail = GetStringOrSpace(row["ContactEmail"]),
                NextofKin = GetStringOrSpace(row["NextofKin"]),
                TelNextOfKin = GetStringOrSpace(row["TelNextOfKin"]),
                TelNextOfKin2 = GetStringOrSpace(row["TelNextOfKin2"]),
                DoctorName = GetStringOrSpace(row["DoctorName"]),
                TelDoctor = GetStringOrSpace(row["TelDoctor"]),
                TelDoctor2 = GetStringOrSpace(row["TelDoctor2"]),
                SocialWrkName = GetStringOrSpace(row["SocialWrkName"]),
                TelSocialWrk = GetStringOrSpace(row["TelSocialWrk"]),
                TelSocialWrk2 = GetStringOrSpace(row["TelSocialWrk2"]),
                Comments = GetStringOrSpace(row["Comments"])
            };
        }
        
                  
        private static ServiceDetails PopulateServiceDetailObj(DataRow row)
        {
            return new ServiceDetails
            {
                IndividualId = row["IndividualId"]?.ToString()?.Trim() ?? string.Empty,
                ServiceId = row["ServiceId"]?.ToString()?.Trim() ?? string.Empty,
                RequisitionId = row["RequisitionId"]?.ToString()?.Trim() ?? string.Empty,
                StartDate = row["StartDate"] as DateTime? ?? DateTime.MinValue,
                EndDate = row["EndDate"] as DateTime? ?? DateTime.MinValue,
                ServiceUnits = row["ServiceUnits"]?.ToString()?.Trim() ?? string.Empty,
                WeeklyAmount = ParseDecimal(row["WeeklyAmount"]),
                ServiceRate = ParseDecimal(row["ServiceRate"]),
                RecreatMoney = ParseDecimal(row["RecreatMoney"]),
                ClientContribUnits = row["ClientContribUnits"]?.ToString()?.Trim() ?? string.Empty,
                ClientContribAmount = ParseDecimal(row["ClientContribAmount"]),
                MileageIndic = row["MileageIndic"]?.ToString()?.Trim() ?? string.Empty,
                PayeeId = row["PayeeId"]?.ToString()?.Trim() ?? string.Empty,
                Comments = row["Comments"]?.ToString()?.Trim() ?? string.Empty,
                Other1 = row["Other1"]?.ToString()?.Trim() ?? string.Empty,
                Other2 = row["Other2"]?.ToString()?.Trim() ?? string.Empty,
                ClientContribPayee = row["ClientContribPayee"]?.ToString()?.Trim() ?? string.Empty,
                OtherCostTransMedical = ParseDecimal(row["OtherCostTransMedical"]),
                OtherCostTransDaycare = ParseDecimal(row["OtherCostTransDaycare"]),
                OtherCostTransOther = ParseDecimal(row["OtherCostTransOther"]),
                OtherCostMeals = ParseDecimal(row["OtherCostMeals"]),
                OtherCostAdmin = ParseDecimal(row["OtherCostAdmin"]),
                OtherCostSundry = ParseDecimal(row["OtherCostSundry"]),
                OtherCostLodging = ParseDecimal(row["OtherCostLodging"]),
                OtherCostParking = ParseDecimal(row["OtherCostParking"]),
                StaffPaidMileage = ParseInt(row["StaffPaidMileage"])
            };
        }

        public ServiceDetails GetClientServiceDetail(string servID, string indID, string reqID)
        {
            List<ServiceDetails> functions = new List<ServiceDetails>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@ServID", SqlDbType.VarChar, 70, servID, ParameterDirection.Input),
                new ParmStruct("@IndID", SqlDbType.VarChar, 70, indID, ParameterDirection.Input),
                new ParmStruct("@ReqID", SqlDbType.VarChar, 70, reqID, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetServiceDetail", parms);

            if (dt.Rows.Count == 0)
                return null;

            return PopulateServiceDetailObj(dt.Rows[0]);

        }

        private static string GetStringOrSpace(object value)
        {
            return value?.ToString()?.Trim() ?? " ";
        }
        public List<ClientEntries> GetClientEntries(string id, string type)
        {
            List<ClientEntries> functions = new List<ClientEntries>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@IndID", SqlDbType.VarChar, 20, id, ParameterDirection.Input),
                new ParmStruct("@EntryType", SqlDbType.VarChar, 20, type, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetClientsEntries", parms);

            foreach (DataRow row in dt.Rows)
            {
                functions.Add(
                        new ClientEntries
                        {
                            IndividualId = row["IndividualId"]?.ToString()?.Trim() ?? string.Empty,
                            EntryType = row["EntryType"]?.ToString()?.Trim() ?? string.Empty,
                            EntryId = int.TryParse(row["EntryId"]?.ToString(), out int entryId) ? entryId : 0,
                            EntryDate = row["EntryDate"] as DateTime? ?? DateTime.MinValue,
                            EntryContent = row["EntryContent"]?.ToString()?.Trim() ?? string.Empty
                        }
                    );
            }
            return functions;
        }

        public List<ServiceDetails> GetClientServiceDetails(string id)
        {
            List<ServiceDetails> functions = new List<ServiceDetails>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@IndID", SqlDbType.VarChar, 20, id, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetClientServieDetails", parms);

            foreach (DataRow row in dt.Rows)
            {
                functions.Add(
                        new ServiceDetails
                        {
                            IndividualId = row["IndividualId"]?.ToString()?.Trim() ?? string.Empty,
                            ServiceId = row["ServiceId"]?.ToString()?.Trim() ?? string.Empty,
                            RequisitionId = row["RequisitionId"]?.ToString()?.Trim() ?? string.Empty,
                            StartDate = row["StartDate"] as DateTime? ?? DateTime.MinValue,
                            EndDate = row["EndDate"] as DateTime? ?? DateTime.MinValue,
                            ServiceUnits = row["ServiceUnits"]?.ToString()?.Trim() ?? string.Empty,
                            WeeklyAmount = ParseDecimal(row["WeeklyAmount"]),
                            ServiceRate = ParseDecimal(row["ServiceRate"]),
                            RecreatMoney = ParseDecimal(row["RecreatMoney"]),
                            ClientContribUnits = row["ClientContribUnits"]?.ToString()?.Trim() ?? string.Empty,
                            ClientContribAmount = ParseDecimal(row["ClientContribAmount"]),
                            MileageIndic = row["MileageIndic"]?.ToString()?.Trim() ?? string.Empty,
                            PayeeId = row["PayeeId"]?.ToString()?.Trim() ?? string.Empty,
                            Comments = row["Comments"]?.ToString()?.Trim() ?? string.Empty,
                            Other1 = row["Other1"]?.ToString()?.Trim() ?? string.Empty,
                            Other2 = row["Other2"]?.ToString()?.Trim() ?? string.Empty,
                            ClientContribPayee = row["ClientContribPayee"]?.ToString()?.Trim() ?? string.Empty,
                            OtherCostTransMedical = ParseDecimal(row["OtherCostTransMedical"]),
                            OtherCostTransDaycare = ParseDecimal(row["OtherCostTransDaycare"]),
                            OtherCostTransOther = ParseDecimal(row["OtherCostTransOther"]),
                            OtherCostMeals = ParseDecimal(row["OtherCostMeals"]),
                            OtherCostAdmin = ParseDecimal(row["OtherCostAdmin"]),
                            OtherCostSundry = ParseDecimal(row["OtherCostSundry"]),
                            OtherCostLodging = ParseDecimal(row["OtherCostLodging"]),
                            OtherCostParking = ParseDecimal(row["OtherCostParking"]),
                            StaffPaidMileage = ParseInt(row["StaffPaidMileage"])

                        }
                    );
            }
            return functions;
        }

        private static decimal ParseDecimal(object value)
        {
            return decimal.TryParse(value?.ToString(), out decimal result) ? result : 0;
        }

        private static int ParseInt(object value)
        {
            return int.TryParse(value?.ToString(), out int result) ? result : 0;
        }

        public bool EditClientProfile(Client info)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@IndividualId", SqlDbType.VarChar, 12, info.IndividualId, ParameterDirection.Input),
                new ParmStruct("@LastName", SqlDbType.VarChar, 20, info.LastName, ParameterDirection.Input),
                new ParmStruct("@FirstName", SqlDbType.VarChar, 20, info.FirstName, ParameterDirection.Input),
                new ParmStruct("@Address", SqlDbType.VarChar, 200, info.Address, ParameterDirection.Input),
                new ParmStruct("@TelHome", SqlDbType.VarChar, 12, info.TelHome, ParameterDirection.Input),
                new ParmStruct("@TelCell", SqlDbType.VarChar, 12, info.TelCell, ParameterDirection.Input),
                new ParmStruct("@TelAlt", SqlDbType.VarChar, 50, info.TelAlt, ParameterDirection.Input),
                new ParmStruct("@ContactEmail", SqlDbType.VarChar, 50, info.ContactEmail, ParameterDirection.Input),
                new ParmStruct("@NextofKin", SqlDbType.VarChar, 40, info.NextofKin, ParameterDirection.Input),
                new ParmStruct("@TelNextOfKin", SqlDbType.VarChar, 12, info.TelNextOfKin, ParameterDirection.Input),
                new ParmStruct("@TelNextOfKin2", SqlDbType.VarChar, 12, info.TelNextOfKin2, ParameterDirection.Input),
                new ParmStruct("@DoctorName", SqlDbType.VarChar, 50, info.DoctorName, ParameterDirection.Input),
                new ParmStruct("@TelDoctor", SqlDbType.VarChar, 12, info.TelDoctor, ParameterDirection.Input),
                new ParmStruct("@TelDoctor2", SqlDbType.VarChar, 12, info.TelDoctor2, ParameterDirection.Input),
                new ParmStruct("@SocialWrkName", SqlDbType.VarChar, 40, info.SocialWrkName, ParameterDirection.Input),
                new ParmStruct("@TelSocialWrk", SqlDbType.VarChar, 12, info.TelSocialWrk, ParameterDirection.Input),
                new ParmStruct("@TelSocialWrk2", SqlDbType.VarChar, 12, info.TelSocialWrk2, ParameterDirection.Input),
                new ParmStruct("@Comments", SqlDbType.VarChar, 250, info.Comments, ParameterDirection.Input)
            };

            return db.SendData("spEditClientProfile", parms) > 0;
        }

        public List<Payees> GetPayees()
        {
            List<Payees> functions = new List<Payees>();

            DataTable dt = db.GetData("spGetPayees");

            foreach (DataRow row in dt.Rows)
            {
                functions.Add(
                        new Payees
                        {
                            PayeeId = row["PayeeId"]?.ToString()?.Trim() ?? string.Empty,
                            PayeeName = row["PayeeName"]?.ToString()?.Trim() ?? string.Empty,
                            Address = row["Address"]?.ToString()?.Trim() ?? string.Empty,
                            PayeeInfo1 = row["PayeeInfo1"]?.ToString()?.Trim() ?? string.Empty,
                            PayeeInfo2 = row["PayeeInfo2"]?.ToString()?.Trim() ?? string.Empty
                        }
                    );
            }
            return functions;
        }

        
        public List<ServiceMaster> GetAllServiceMaster()
        {
            List<ServiceMaster> functions = new List<ServiceMaster>();

            DataTable dt = db.GetData("spGetAllServiceMaster");

            foreach (DataRow row in dt.Rows)
            {
                functions.Add(
                        new ServiceMaster
                        {
                            ServiceId = row["ServiceId"]?.ToString()?.Trim() ?? string.Empty,
                            ServiceName = row["ServiceName"]?.ToString()?.Trim() ?? string.Empty,
                            ServiceType = row["ServiceType"]?.ToString()?.Trim() ?? string.Empty,
                            ServiceUnits = row["ServiceUnits"]?.ToString()?.Trim() ?? string.Empty,
                            ServiceRate = ParseDecimal(row["ServiceRate"]),
                            ClientContribUnits = row["ClientContribUnits"]?.ToString()?.Trim() ?? string.Empty,
                            ClientContribRate = ParseDecimal(row["ClientContribRate"])
                        }
                    );
            }
            return functions;
        }
    }
}
