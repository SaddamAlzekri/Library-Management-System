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
    public partial class frmAddUpdateBorrowingRecords : Form
    {
        public enum enMode { AddNew = 0, Update = 1 }
        private enMode Mode = enMode.AddNew;

        public int BorrowingId { get; set; }

        clsBorrowingRecords _clsBorrowingRecords = new clsBorrowingRecords();
        public frmAddUpdateBorrowingRecords(enMode frmMode)
        {
            InitializeComponent();
            Mode = frmMode;
        }

        public frmAddUpdateBorrowingRecords(enMode frmMode, int BorrowingId)
        {
            InitializeComponent();
            Mode = frmMode;
            this.BorrowingId = BorrowingId;
        }

        private void Frm_DataBackFromBookID(object sender, int BookID)
        {
            lblBookID.Text = BookID.ToString();
        }

        private void Frm_DataBackFromMemberShipID(object sender, int MemberShipID)
        {
            lblMemberID.Text = MemberShipID.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmBooksList frm = new frmBooksList();
            frm.DataBack += Frm_DataBackFromBookID;
            frm.ShowDialog();
        }

        private void lblGitReturnInfo_Click(object sender, EventArgs e)
        {
            frmMembersList frm = new frmMembersList();
            frm.DataBack += Frm_DataBackFromMemberShipID;
            frm.ShowDialog();
        }
        private void LoadData()
        {
            _clsBorrowingRecords = _clsBorrowingRecords.GetBorrowDateByBorrowingID(BorrowingId);

            lblBookID.Text = _clsBorrowingRecords.BookID.ToString();
            lblMemberID.Text = _clsBorrowingRecords.MemberID.ToString();

            dtpBorrowDate.Value = _clsBorrowingRecords.BorrowDate;
            dtDueReturnDate.Value = _clsBorrowingRecords.DueReturnDate;
        }

        private void initializeFrm()
        {
            if(Mode == enMode.AddNew)
            {
                DateTime dtTime = DateTime.Now;
                dtDueReturnDate.Value = dtTime.AddDays(7);
                dtpBorrowDate.MinDate = dtTime;
                dtDueReturnDate.MinDate = dtTime;
            }else
            {
                lblTitle.Text = "Update Borrow Record";
                //lblGitReturnInfo.Enabled = false;
                //button1.Enabled = false;
                //dtpBorrowDate.Enabled = false;
                //dtDueReturnDate.Enabled = false;
            }

        }

        private void frmAddUpdateBorrowingRecords_Load(object sender, EventArgs e)
        {
            initializeFrm();

            if (Mode == enMode.Update)
                LoadData();
        }

        private bool validation()
        {
            if (lblBookID.Text == "#ID" || lblMemberID.Text == "#ID")
                return false;

            return true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if(!validation())
            {
                MessageBox.Show("Please, Enter the data before Save.", "Warring", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (Mode == enMode.Update)
            {
                _clsBorrowingRecords.BorrowingID = BorrowingId;
            }

            _clsBorrowingRecords.MemberID = int.Parse(lblMemberID.Text);
            _clsBorrowingRecords.BookID = int.Parse(lblBookID.Text);
            _clsBorrowingRecords.BorrowDate = dtpBorrowDate.Value;
            _clsBorrowingRecords.DueReturnDate = dtDueReturnDate.Value;

            if(_clsBorrowingRecords.Save())
            {
                if (Mode == enMode.AddNew)
                    lblBorrowingId.Text = _clsBorrowingRecords.BorrowingID.ToString();

                MessageBox.Show("The operation is SuccessFully. :-)", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
