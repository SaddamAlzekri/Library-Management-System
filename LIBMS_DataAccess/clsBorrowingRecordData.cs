using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LIBMS_DataAccess
{
    public class clsBorrowingRecordData
    {
        static clsGenericDataAccessMethods GenericMethods = new clsGenericDataAccessMethods();

        public static DataTable GetAllBorrowingRecord()
        {
            DataTable dtGetAllBorrowingRecord = GenericMethods.ExecuteGetData("sp_GetAllBorrowingRecord");

            return dtGetAllBorrowingRecord;
        }

        public static bool GetBorrowDateByBorrowingID(int BorrowingID, ref int MemberID, ref int BookID, ref DateTime BorrowDate, ref DateTime DueReturnDate)
        {
            bool isFound = false;
            SqlParameter[] ParameterList = new SqlParameter[1];

            ParameterList[0] = new SqlParameter("@BorrowingID", BorrowingID);

            DataTable dtGetBorrowDateByBorrowingID = GenericMethods.ExecuteGetData("sp_GetBorrowDateByBorrowingID", ParameterList);

            if (dtGetBorrowDateByBorrowingID.Rows.Count > 0)
            {
                DataRow row = dtGetBorrowDateByBorrowingID.Rows[0];

                MemberID = (int)row[0];
                BookID = (int)row[1];
                BorrowDate = (DateTime)row[2];
                DueReturnDate = (DateTime)row[3];

                isFound = true;
            }
            return isFound;
        }

        public static int AddBorrowingRecord(int MemberID, int BookID, DateTime BorrowDate, DateTime DueReturnDate)
        {
            SqlParameter[] ParameterList = new SqlParameter[4];

            ParameterList[0] = new SqlParameter("@MemberID", MemberID);
            ParameterList[1] = new SqlParameter("@BookID", BookID);
            ParameterList[2] = new SqlParameter("@BorrowDate", BorrowDate);
            ParameterList[3] = new SqlParameter("@DueReturnDate", DueReturnDate);

            return GenericMethods.ExecuteInsert("sp_AddBorrowingRecord", ParameterList);
        }

        public static bool UpdateBorrowDate(int BorrowingID, int MemberID, int BookID, DateTime BorrowDate, DateTime DueReturnDate)
        {
            SqlParameter[] ParameterList = new SqlParameter[5];

            ParameterList[0] = new SqlParameter("@BorrowingID", BorrowingID);
            ParameterList[1] = new SqlParameter("@MemberID", MemberID);
            ParameterList[2] = new SqlParameter("@BookID", BookID);
            ParameterList[3] = new SqlParameter("@BorrowDate", BorrowDate);
            ParameterList[4] = new SqlParameter("@DueReturnDate", DueReturnDate);

            return GenericMethods.ExecuteUpdate("sp_UpdateBorrowDate", ParameterList);

        }


        public static bool UpdateReturnBorrowBook(int BorrowingID, DateTime ActualReturnDate, decimal FineAmount)
        {
            SqlParameter[] ParameterList = new SqlParameter[3];

            ParameterList[0] = new SqlParameter("@BorrowingID", BorrowingID);
            ParameterList[1] = new SqlParameter("@ActualReturnDate", ActualReturnDate);
            ParameterList[2] = new SqlParameter("@FineAmount", FineAmount);

            return GenericMethods.ExecuteUpdate("sp_UpdateReturnBorrowBook", ParameterList);

        }

        public static DataTable ShowBorrowingRecord(int BorrowingID)
        {
            SqlParameter[] ParameterList = new SqlParameter[1];

            ParameterList[0] = new SqlParameter("@BorrowingID", BorrowingID);
            DataTable dtShowBorrowingRecord = GenericMethods.ExecuteGetData("sp_ShowBorrowingRecord", ParameterList);

            return dtShowBorrowingRecord;
        }
    }
}
