using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LIBMS_Business;

namespace LIBMS.BorrowingRecord
{
    public partial class frmReturnTheBook : Form
    {
        float NumbersOfDays = 0;
        public DateTime DueReturnDate { get; set; }
        public int BorrowingID { get; set; }

        public frmReturnTheBook(int BorrowingID, DateTime DueReturnDate)
        {
            InitializeComponent();
            this.DueReturnDate = DueReturnDate;
            this.BorrowingID = BorrowingID;
        }

        private TimeSpan isBiggerthanDueReturnDate(DateTime date1, DateTime date2)
        {
            return date1 - date2;
        }

        private void frmReturnTheBook_Load(object sender, EventArgs e)
        {
            lblBorrowingId.Text = BorrowingID.ToString();

            DateTime date1 = dtpActualReturnDate.Value;
            DateTime date2 = DueReturnDate;

            dtpActualReturnDate.Enabled = false;

            TimeSpan diff = isBiggerthanDueReturnDate(date1, DueReturnDate);
            NumbersOfDays = diff.Days;

            if (date1.Date < date2.Date)
            {
                lblRemaining.Text = "Remaining Days is " + Math.Abs(diff.Days);
                txtFineAmount.Enabled = false;
            }
            else if (diff.Days == 0)
            {
                lblRemaining.Text = "This day is Last day for borrowing.";
                txtFineAmount.Enabled = false;
            }
            else
            {
                lblRemaining.Text = "Delay Days is " + Math.Abs(diff.Days);
                txtFineAmount.Enabled = true;
            }

        }

        private void txtFineAmount_MouseLeave(object sender, EventArgs e)
        {
            lblFineAmount.Text = Math.Abs(float.Parse(txtFineAmount.Text) * NumbersOfDays).ToString();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            clsBorrowingRecords _clsBorrowingRecords = new clsBorrowingRecords();

            _clsBorrowingRecords.BorrowingID = BorrowingID;
            _clsBorrowingRecords.ActualReturnDate = dtpActualReturnDate.Value;
            _clsBorrowingRecords.FineAmount = decimal.Parse(lblFineAmount.Text);

            if(_clsBorrowingRecords.UpdateReturnBorrowBook())
            {
                MessageBox.Show("The operation is SuccessFully. :-)", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}




