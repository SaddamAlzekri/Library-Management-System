using LIBMS.People;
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
using System.IO;

namespace LIBMS.BorrowingRecord
{
    public partial class frmShowborrowingRecord : Form
    {
        public int BorrowingID { get; set; }
        public int _PersonID { get; set; }
        public frmShowborrowingRecord(int BorrowingID)
        {
            InitializeComponent();
            this.BorrowingID = BorrowingID;
        }

        private void llEditPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmAddUpdatePerson frm = new frmAddUpdatePerson(_PersonID);
            frm.ShowDialog();

            //RefreshData Func
            LoadData();
        }

        private void _LoadPersonImage(string ImagePath)
        {
            if (ImagePath != "")
                if (File.Exists(ImagePath))
                    pbImagePersonal.ImageLocation = ImagePath;
                else
                    MessageBox.Show("Could not find this image: = " + ImagePath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void LoadData()
        {
            DataTable dtShowBorowingRecord = clsBorrowingRecords.ShowBorrowingRecord(BorrowingID);

            if(dtShowBorowingRecord != null)
            {
                DataRow row = dtShowBorowingRecord.Rows[0];

                _PersonID = int.Parse(row["PersonID"].ToString());
                lblBorrowingID.Text = row["BorrowingID"].ToString();
                lblMemberID.Text = row["MemberID"].ToString();
                lblName.Text = row["CustomerName"].ToString();
                lblTitlle.Text = row["Title"].ToString();
                lblBorrowDate.Text = row["BorrowDate"].ToString();
                lblDueReturnDate.Text = row["DueReturnDate"].ToString();
                lblActualReturnDate.Text = row["ActualReturnDate"].ToString();
                lblFineAmount.Text = row["FineAmount"].ToString();
                string ImagePath = row["ImagePath"].ToString();

                _LoadPersonImage(ImagePath);
            }
        }

        private void frmShowborrowingRecord_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }


    }
}
