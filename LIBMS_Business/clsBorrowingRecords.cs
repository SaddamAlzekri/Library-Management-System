using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LIBMS_Business;
using System.Data;
using LIBMS_DataAccess;
namespace LIBMS_Business
{
    public class clsBorrowingRecords
    {

        public enum enMode { AddNew = 0, Update = 1 }
        private enMode Mode = enMode.AddNew;

        public int BorrowingID {get; set;}
        public int MemberID {get; set;}
        public int BookID {get; set;}
        public DateTime BorrowDate {get; set;}
        public DateTime DueReturnDate { get; set; }
        public DateTime ActualReturnDate { get; set; }
        public decimal FineAmount {get; set;}

        public clsBorrowingRecords()
        {
            BorrowingID = -1;
            MemberID = -1;
            BookID = -1;
            BorrowDate = DateTime.Now;
            DueReturnDate = BorrowDate.AddDays(2);
            ActualReturnDate = DateTime.MinValue;
            FineAmount = 0;

            Mode = enMode.AddNew;
        }

        private clsBorrowingRecords(int BorrowingID, int MemberID, int BookID, DateTime BorrowDate, DateTime DueReturnDate)
        {
            this.BorrowingID = BorrowingID;
            this.MemberID = MemberID;
            this.BookID = BookID;
            this.BorrowDate = BorrowDate;
            this.DueReturnDate = DueReturnDate;

            Mode = enMode.Update;
        }

        public static DataTable GetAllBorrowingRecord()
        {
            return clsBorrowingRecordData.GetAllBorrowingRecord();
        }

        private bool AddBorrowingRecord()
        {
            this.BorrowingID = clsBorrowingRecordData.AddBorrowingRecord(this.MemberID, this.BookID, this.BorrowDate, this.DueReturnDate);
            return (this.BorrowingID > 0);
        }

        private bool UpdateBorrowDate()
        {
            return clsBorrowingRecordData.UpdateBorrowDate(this.BorrowingID, this.MemberID, this.BookID, this.BorrowDate, this.DueReturnDate);
        }

        public bool UpdateReturnBorrowBook()
        {
            return clsBorrowingRecordData.UpdateReturnBorrowBook(this.BorrowingID, this.ActualReturnDate, this.FineAmount);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (AddBorrowingRecord())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case enMode.Update:
                    return UpdateBorrowDate();
            }
            return false;
        }

        public clsBorrowingRecords GetBorrowDateByBorrowingID(int BorrowingID)
        {
            int MemberID = -1, BookID = -1;
            DateTime BorrowDate = DateTime.Now, DueReturnDate = BorrowDate.AddDays(2);

            bool isFound = clsBorrowingRecordData.GetBorrowDateByBorrowingID(BorrowingID, ref MemberID, ref BookID, ref BorrowDate, ref DueReturnDate);

            if (isFound)
            {
                return new clsBorrowingRecords(BorrowingID, MemberID, BookID, BorrowDate, DueReturnDate);
            }
            else
            {
                return null;
            }
        }

        public static DataTable ShowBorrowingRecord(int BorrowingID)
        {
            return clsBorrowingRecordData.ShowBorrowingRecord(BorrowingID);
        }

    }
}
