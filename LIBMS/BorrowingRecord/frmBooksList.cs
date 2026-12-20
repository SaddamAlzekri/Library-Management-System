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
    public partial class frmBooksList : Form
    {
        public delegate void DataBackEventHandler(object sender, int BookID);
        public event DataBackEventHandler DataBack;

        DataTable _dtBookList = new DataTable();
        public frmBooksList()
        {
            InitializeComponent();
        }

        private void frmBooksList_Load(object sender, EventArgs e)
        {
            _dtBookList = clsBook.GetAllBooks();
            dgvBookList.DataSource = _dtBookList;

            lblRecordsCount.Text = _dtBookList.Rows.Count.ToString();
            dgvBookList.AllowUserToAddRows = false;
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
              string FilterColumn = "";
            
            switch (cbFilterBy.Text)
            {
                case "BookID":
                    FilterColumn = "BookID";
                    break;

                case "ISBN":
                    FilterColumn = "ISBN";
                    break;

                case "Title":
                    FilterColumn = "Title";
                    break;

                default:
                    FilterColumn = "None";
                    break;
            }

            if (txtFilterValue.Text.Trim() == "" || cbFilterBy.Text == "None")
            {
                _dtBookList.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvBookList.Rows.Count.ToString();
            }

            if (FilterColumn == "BookID" || FilterColumn == "Price")
            {
                if (!string.IsNullOrEmpty(txtFilterValue.Text))
                {
                    _dtBookList.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
                }
            }
            else
                _dtBookList.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());

            lblRecordsCount.Text = dgvBookList.Rows.Count.ToString();
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text == "BookID")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void btnChose_Click(object sender, EventArgs e)
        {
            int BookID = int.Parse(dgvBookList.CurrentRow.Cells[2].Value.ToString());

            if (DataBack != null)
            {
                DataBack.Invoke(this, BookID);
            }

            this.Close();
        }


    }
}
