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
    public partial class frmMembersList : Form
    {
        public delegate void DataBackEventHandler(object sender, int MemberShipID);
        public event DataBackEventHandler DataBack;

        DataTable _dtMemberList = new DataTable();
        public frmMembersList()
        {
            InitializeComponent();
        }

        private void LoadData()
        {
            _dtMemberList = clsMembers.GetAllMembers();

            _dtMemberList = _dtMemberList.DefaultView.ToTable(false, "MemberShipID", "PersonID",
                                           "PackageID", "FullName", "PackageName", "Description",
                                           "PackagePrice", "DurationMonths",
                                           "StartDate", "EndDate", "IsActive");

            if (_dtMemberList != null && _dtMemberList.Rows.Count > 0)
            {
                dgvMemberList.DataSource = _dtMemberList;
                lblRecordsCount.Text = (dgvMemberList.Rows.Count - 1).ToString();
                dgvMemberList.AllowUserToAddRows = false;

                dgvMemberList.Columns[0].HeaderText = "MemberShipID";
                dgvMemberList.Columns[0].Width = 55;

                dgvMemberList.Columns[1].HeaderText = "PersonID";
                dgvMemberList.Columns[1].Width = 50;

                dgvMemberList.Columns[2].HeaderText = "PackageID";
                dgvMemberList.Columns[2].Width = 55;

                dgvMemberList.Columns[3].HeaderText = "FullName";
                dgvMemberList.Columns[3].Width = 120;

                dgvMemberList.Columns[4].HeaderText = "PackageName";
                dgvMemberList.Columns[4].Width = 70;

                dgvMemberList.Columns[5].HeaderText = "Description";
                dgvMemberList.Columns[5].Width = 60;

                dgvMemberList.Columns[6].HeaderText = "PackagePrice";
                dgvMemberList.Columns[6].Width = 60;

                dgvMemberList.Columns[7].HeaderText = "DurationMonths";
                dgvMemberList.Columns[7].Width = 65;

                dgvMemberList.Columns[8].HeaderText = "StartDate";
                dgvMemberList.Columns[8].Width = 80;

                dgvMemberList.Columns[9].HeaderText = "EndDate";
                dgvMemberList.Columns[9].Width = 80;

                dgvMemberList.Columns[10].HeaderText = "IsActive";
                dgvMemberList.Columns[10].Width = 80;
            }
            cbFilterBy.SelectedIndex = 0;
        }

        private void frmMembersList_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";

            switch (cbFilterBy.Text)
            {
                case "MemberShip ID":
                    FilterColumn = "MemberShipID";
                    break;

                case "Person ID":
                    FilterColumn = "PersonID";
                    break;

                case "Package ID":
                    FilterColumn = "PackageID";
                    break;

                case "Full Name":
                    FilterColumn = "FullName";
                    break;

                case "Package Name":
                    FilterColumn = "PackageName";
                    break;

                case "Package Price":
                    FilterColumn = "PackagePrice";
                    break;

                case "Duration Months":
                    FilterColumn = "DurationMonths";
                    break;
                default:
                    FilterColumn = "None";
                    break;
            }

            if (txtFilterValue.Text.Trim() == "" || cbFilterBy.Text == "None")
            {
                _dtMemberList.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvMemberList.Rows.Count.ToString();
            }

            if (FilterColumn == "MemberShipID" || FilterColumn == "PersonID" || FilterColumn == "PackageID" || FilterColumn == "PackagePrice" || FilterColumn == "DurationMonths")
            {
                if (!string.IsNullOrEmpty(txtFilterValue.Text))
                {
                    _dtMemberList.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
                }
            }
            else
                _dtMemberList.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());

            lblRecordsCount.Text = dgvMemberList.Rows.Count.ToString();
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterValue.Visible = (cbFilterBy.Text != "None");

            if (txtFilterValue.Visible)
            {
                txtFilterValue.Text = "";
                txtFilterValue.Focus();
            }
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text == "MemberShip ID" || cbFilterBy.Text == "Person ID" || cbFilterBy.Text == "Package ID" || cbFilterBy.Text == "Package Price" || cbFilterBy.Text == "Duration Months")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void btnChose_Click(object sender, EventArgs e)
        {
            int MemberShipID = int.Parse(dgvMemberList.CurrentRow.Cells[0].Value.ToString());

            if (DataBack != null)
            {
                DataBack.Invoke(this, MemberShipID);
            }

            this.Close();
        }
    }
}
