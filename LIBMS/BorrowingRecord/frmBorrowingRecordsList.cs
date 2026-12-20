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
    public partial class frmBorrowingRecordsList : Form
    {
        DataTable _dtBorrowingRecords = new DataTable();
        public frmBorrowingRecordsList()
        {
            InitializeComponent();
        }

        private void _RefreshPeoplList()
        {
            _dtBorrowingRecords = clsBorrowingRecords.GetAllBorrowingRecord();

            if (_dtBorrowingRecords != null && _dtBorrowingRecords.Rows.Count > 0)
            {
                dgvBorrowingRecords.DataSource = _dtBorrowingRecords;
                lblRecordsCount.Text = dgvBorrowingRecords.Rows.Count.ToString();
                dgvBorrowingRecords.AllowUserToAddRows = false;
            }

            cbFilterBy.SelectedIndex = 0;
        }

        private void frmBorrowingRecordsList_Load(object sender, EventArgs e)
        {
            _RefreshPeoplList();
        }
        




        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";

            switch (cbFilterBy.Text)
            {
                case "Borrowing ID":
                    FilterColumn = "BorrowingID";
                    break;

                case "Member ID":
                    FilterColumn = "MemberID";
                    break;

                case "Customer Name":
                    FilterColumn = "CustomerName";
                    break;

                case "Title":
                    FilterColumn = "Title";
                    break;

                case "Fine Amount":
                    FilterColumn = "FineAmount";
                    break;

                default:
                    FilterColumn = "None";
                    break;
            }

            if (txtFilterValue.Text.Trim() == "" || cbFilterBy.Text == "None")
            {
                _dtBorrowingRecords.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvBorrowingRecords.Rows.Count.ToString();
            }

            if (FilterColumn == "BorrowingID" || FilterColumn == "MemberID" || FilterColumn == "FineAmount")
            {
                if (!string.IsNullOrEmpty(txtFilterValue.Text))
                {
                    _dtBorrowingRecords.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
                }
            }
            else
                _dtBorrowingRecords.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());

            lblRecordsCount.Text = dgvBorrowingRecords.Rows.Count.ToString();
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text == "Borrowing ID" || cbFilterBy.Text == "Member ID" || cbFilterBy.Text == "Fine Amount")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void tsmShowDetails_Click(object sender, EventArgs e)
        {
            frmAddUpdateBorrowingRecords frm = new frmAddUpdateBorrowingRecords(frmAddUpdateBorrowingRecords.enMode.AddNew);
            frm.ShowDialog();
            _RefreshPeoplList();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int BorrowingId = (int)dgvBorrowingRecords.CurrentRow.Cells[0].Value;

            frmAddUpdateBorrowingRecords frm = new frmAddUpdateBorrowingRecords(frmAddUpdateBorrowingRecords.enMode.Update, BorrowingId);
            frm.ShowDialog();
            _RefreshPeoplList();
        }

        private void dgvBorrowingRecords_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.Value == DBNull.Value && e.ColumnIndex >= 0 && e.RowIndex >= 0)
            {
                e.Value = "NULL";
                dgvBorrowingRecords.Rows[e.RowIndex].Cells[e.ColumnIndex].Style.BackColor = Color.FromArgb(235, 182, 193);
            }
        }

        private void returnTheBookToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string cellValidation = dgvBorrowingRecords.CurrentRow.Cells[6].FormattedValue.ToString();
            if(cellValidation == "NULL")
            {
                int BorrowingID = (int)dgvBorrowingRecords.CurrentRow.Cells[0].Value;
                DateTime DueReturnDate = (DateTime)dgvBorrowingRecords.CurrentRow.Cells[5].Value;

                frmReturnTheBook frm = new frmReturnTheBook(BorrowingID, DueReturnDate);
                frm.ShowDialog();
                _RefreshPeoplList();
            }else
            {
                MessageBox.Show("This book is returned.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
        }

        private void showBookInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int BorrowID = (int)dgvBorrowingRecords.CurrentRow.Cells[0].Value;

            frmShowborrowingRecord frm = new frmShowborrowingRecord(BorrowID);
            frm.ShowDialog();
        }

    }
}
