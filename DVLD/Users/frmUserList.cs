using DVLD_Buisness;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.Users
{
    public partial class frmUserList: Form
    {
        private DataTable _dtUsers;
        public frmUserList()
        {
            InitializeComponent();
        }

        private void frmUserList_Load(object sender, EventArgs e)
        {
            _dtUsers = clsUser.GetAllUsers();
            dgvUserList.DataSource = _dtUsers;
            lblCountRows.Text = dgvUserList.Rows.Count.ToString();
            cbFilter.SelectedIndex = 0;

            if (dgvUserList.Rows.Count > 0)
            {
                dgvUserList.Columns[0].HeaderText = "User ID";
                dgvUserList.Columns[0].Width = 110;

                dgvUserList.Columns[1].HeaderText = "Person ID";
                dgvUserList.Columns[1].Width = 110;

                dgvUserList.Columns[2].HeaderText = "Full Name";
                dgvUserList.Columns[2].Width = 350;

                dgvUserList.Columns[3].HeaderText = "UserName";
                dgvUserList.Columns[3].Width = 120;

                dgvUserList.Columns[4].HeaderText = "IS Active";
                dgvUserList.Columns[4].Width = 110;

            }
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {

            string FilterColumn = "";
            switch (cbFilter.Text)
            {
                case "Person ID":
                    FilterColumn = "PersonID";
                    break;
                case "User ID":
                    FilterColumn = "UserID";
                    break;
                case "Full Name":
                    FilterColumn = "FullName";
                    break;
                case "UserName":
                    FilterColumn = "UserName";
                    break;
                default:
                    FilterColumn = "None";
                    break;

            }
            if (txtFilterValue.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtUsers.DefaultView.RowFilter = "";
                lblCountRows.Text = dgvUserList.Rows.Count.ToString();
                return;
            }


            if (FilterColumn == "PersonID" || FilterColumn == "UserID")
                _dtUsers.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
            else
                _dtUsers.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());

            lblCountRows.Text = dgvUserList.Rows.Count.ToString();
        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterValue.Visible = (cbFilter.Text != "None");
            cbIsActive.Visible = (cbFilter.Text == "Is Active");

            if (txtFilterValue.Visible)
            {
                cbIsActive.Visible = false;
                txtFilterValue.Text = "";
                txtFilterValue.Focus();
            }

            if(cbIsActive.Visible)
            {
                txtFilterValue.Visible = false;
                cbIsActive.Focus();
                cbIsActive.SelectedIndex = 0;

            }
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilter.Text == "Person ID" || cbFilter.Text == "User ID")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void cbIsActive_SelectedIndexChanged(object sender, EventArgs e)
        {
            /* switch(cbIsActive.Text)
             {
                 case "All":

                     dgvUserList.DataSource = _dtUsers;
                     lblCountRows.Text = dgvUserList.Rows.Count.ToString();
                     break;
                 case "Yes":
                     _dtUsers.DefaultView.RowFilter = string.Format("[{0}] = {1}", "IsActive", 1);
                     lblCountRows.Text = dgvUserList.Rows.Count.ToString();
                     break;
                 case "No":
                     _dtUsers.DefaultView.RowFilter = string.Format("[{0}] = {1}", "IsActive", 0);
                     lblCountRows.Text = dgvUserList.Rows.Count.ToString();
                     break;


             }*/

            string FilterValue = cbIsActive.Text;

            switch (cbIsActive.Text)
            {
                case "All":
                    break;
                case "Yes":
                    FilterValue = "1";
                    break;
                case "No":
                    FilterValue = "0";
                    break;
            }

            if (FilterValue == "All")
                _dtUsers.DefaultView.RowFilter = "";
            else
                _dtUsers.DefaultView.RowFilter = string.Format("[{0}] = {1}", "IsActive", FilterValue);

            lblCountRows.Text = dgvUserList.Rows.Count.ToString();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void showDitailesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmUserDetails UsreInfo = new frmUserDetails((int)dgvUserList.CurrentRow.Cells[0].Value);
            UsreInfo.ShowDialog();
        }

        private void btnAddNewUser_Click(object sender, EventArgs e)
        {
            frmAddEditUser AddEdit = new frmAddEditUser();
            AddEdit.ShowDialog();
            frmUserList_Load(null,null);

        }

        private void addNewUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddEditUser AddEdit = new frmAddEditUser();
            AddEdit.ShowDialog();
            frmUserList_Load(null, null);
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddEditUser AddEdit = new frmAddEditUser((int)dgvUserList.CurrentRow.Cells[0].Value);
            AddEdit.ShowDialog();
            frmUserList_Load(null, null);
        }

        private void dgvUserList_DoubleClick(object sender, EventArgs e)
        {
            frmUserDetails UsreInfo = new frmUserDetails((int)dgvUserList.CurrentRow.Cells[0].Value);
            UsreInfo.ShowDialog();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int UserID = (int)dgvUserList.CurrentRow.Cells[0].Value;
            if(clsUser.Delete(UserID))
            {
                MessageBox.Show("User has been deleted successfully", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                frmUserList_Load(null, null);
            }
            else
                MessageBox.Show("User is not delted due to data connected to it.", "Faild", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }

        private void chaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmChangePassowrd UsreInfo = new frmChangePassowrd((int)dgvUserList.CurrentRow.Cells[0].Value);
            UsreInfo.ShowDialog();
        }

        private void phoneCallToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This Feature Is Not Implemented Yet!", "Not Ready!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

        }

        private void sendEmailToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This Feature Is Not Implemented Yet!", "Not Ready!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

        }
    }
}
