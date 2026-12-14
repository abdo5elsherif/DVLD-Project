using DVLD.Properties;
using DVLD_Buisness;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Contracts;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.People
{
    public partial class frmAddUpdatePerson: Form
    {
        // Declare a delegate
        public delegate void DataBackEventHandler(object sender, int PersonID);
        // Declare an event using the delegate
        public event DataBackEventHandler DataBack;

        private enum enMode { AddNew = 0 ,Update = 1 };
        private enMode _Mode;
        private int _PersonID;
        clsPerson _Person;

        public frmAddUpdatePerson(int PersonID)
        {
            InitializeComponent();

            _Mode = enMode.Update;
            _PersonID = PersonID;

             //   MessageBox.Show(_PersonID.ToString());
        }

        public frmAddUpdatePerson()
        {
            InitializeComponent();

                _Mode = enMode.AddNew;
            //   MessageBox.Show(_PersonID.ToString());
        }

        private void _FillCountriesInComboBox()
        {
            DataTable dtContries = clsCountry.GetAllCountries();

            foreach (DataRow dr in dtContries.Rows)
            {
                comboBox1.Items.Add(dr["CountryName"]);
            }
        }
        private void _ResetDefultValues()
        {
            _FillCountriesInComboBox();

            if (_Mode == enMode.AddNew)
            {
                lblAdd_Edit.Text = "Add New Person";
                _Person = new clsPerson();
            }
            else
            {
                lblAdd_Edit.Text = "Update Person";
            }

            if (rbMale.Checked)
                pbImage.Image = Resources.Male_512;
            else
                pbImage.Image = Resources.Female_512;

            llRemoveImage.Visible = (pbImage.ImageLocation != null);

            dateTimePicker1.MaxDate = DateTime.Now.AddYears(-18);
            dateTimePicker1.Value = dateTimePicker1.MaxDate;

            //should not allow adding age more than 100 years
            dateTimePicker1.MinDate = DateTime.Now.AddYears(-100);

            comboBox1.SelectedIndex = comboBox1.FindString("Egypt");

            txtEmail.Text = "";
            txtFirstName.Text = "";
            txtLastName.Text = "";
            txtSecondName.Text = "";
            txtThirdName.Text = "";
            txtNationalNo.Text = "";
            txtPhone.Text = "";
            txtAddress.Text = "";   
            rbMale.Checked = true;
        }
        private void _LoadData()
        {

            _Person = clsPerson.Find(_PersonID);

            if (_Person == null)
            {
                MessageBox.Show("No Person with ID = " + _PersonID, "Person Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();
                return;
                }


                lblPirsonID.Text = _PersonID.ToString();
                txtAddress.Text = _Person.Address;
                txtEmail.Text = _Person.Email;
                txtFirstName.Text = _Person.FirstName;
                txtSecondName.Text = _Person.SecondName;
            txtThirdName.Text = _Person.ThirdName;
            txtLastName.Text = _Person.LastName;
            dateTimePicker1.Value = _Person.DateOfBirth;
            txtNationalNo.Text = _Person.NationalNumber;
            txtPhone.Text = _Person.Phone;
            if (_Person.Gender == 0)
                rbFemale.Checked = true;
            else
                rbMale.Checked = true;

            comboBox1.SelectedIndex =  comboBox1.FindString(_Person.CountryInfo.CountryName);

            if(_Person.ImagePath != "" )
                pbImage.ImageLocation = _Person.ImagePath;

            llRemoveImage.Visible = (_Person.ImagePath != "");
        }
        private void frmAddUpdatePerson_Load(object sender, EventArgs e)
        {
            _ResetDefultValues();
            if (_Mode == enMode.Update)
                _LoadData();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtLastName_TextChanged(object sender, EventArgs e)
        {

        }

        private void rbMale_CheckedChanged(object sender, EventArgs e)  
        {
            if (pbImage.ImageLocation == null)
                pbImage.Image = Properties.Resources.Male_512;
               
        }

        private void rbFemale_CheckedChanged(object sender, EventArgs e)
        {
            if (pbImage.ImageLocation == null)
                pbImage.Image = Resources.Female_512;
        }

        private void txtFirstName_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                errorProvider1.SetError(txtFirstName, "FirstName should have a value!");
            }
            else
            {
                errorProvider1.SetError(txtFirstName, "");
            }
        }

        private void txtSecondName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSecondName.Text))
            {
                errorProvider1.SetError(txtSecondName, "SecondName should have a value!");
            }
            else
            {
                errorProvider1.SetError(txtSecondName, "");
            }
        }

        private void txtLastName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                errorProvider1.SetError(txtLastName, "LastName should have a value!");
            }
            else
            {
                errorProvider1.SetError(txtLastName, "");
            }
        }

        private void txtPhone_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                errorProvider1.SetError(txtPhone, "Phone should have a value!");
            }
            else
            {
                errorProvider1.SetError(txtPhone, "");
            }
        }

        private void txtAddress_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                errorProvider1.SetError(txtAddress, "Address should have a value!");
            }
            else
            {
                errorProvider1.SetError(txtAddress, "");
            }
        }

        private void txtNationalNo_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtNationalNo.Text.Trim()) )
            {
                
                errorProvider1.SetError(txtNationalNo, "This field is required!");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtNationalNo, null);
            }

            if (clsPerson.IsExist(txtNationalNo.Text) && txtNationalNo.Text.Trim() != _Person.NationalNumber)
            {
               
                errorProvider1.SetError(txtNationalNo, "National Number is used for another person!");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtNationalNo, null);
            }

        }

       /* private void ValidateEmail()
        {
            string email = txtEmail.Text.Trim();

            // Regular expression for email validation
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

            if (string.IsNullOrWhiteSpace(email))
            {
                return;
                //errorProvider1.SetError(txtEmail, "Email is required.");
            }
            if (!Regex.IsMatch(email, pattern))
            {
                errorProvider1.SetError(txtEmail, "Invalid email format.");
            }
            else
            {
                // Clear the error if email is valid
                errorProvider1.SetError(txtEmail, "");
                //MessageBox.Show("✅ Valid Email!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }*/
        private void txtEmail_Validating(object sender, CancelEventArgs e)
        {
            // ValidateEmail();

            if (txtEmail.Text.Trim() == "")
                return;

            //validate email format
            if (!clsValidatoin.ValidateEmail(txtEmail.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtEmail, "Invalid Email Address Format!");
            }
            else
            {
                errorProvider1.SetError(txtEmail, null);
            }
            ;
        }
        private bool _HandlePersonImage()
        {
            if (_Person.ImagePath != pbImage.ImageLocation)
            {
                if (_Person.ImagePath != "")
                {
                    try
                    {
                        File.Delete(_Person.ImagePath);
                    }
                    catch (IOException)
                    {

                    }
                }
                if (pbImage.ImageLocation != null)
                {
                    string sourceFile = pbImage.ImageLocation.ToString();
                    if (clsUtil.CopyImageToProjectImagesFolder(ref sourceFile))
                    {
                        pbImage.ImageLocation = sourceFile;
                        return true;
                    }
                    else
                    {
                        MessageBox.Show("Error Copying Image File", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }
            }

            return true;
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                //Here we dont continue becuase the form is not valid
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the erro", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }
            if (!_HandlePersonImage())
                return;

            _Person.FirstName = txtFirstName.Text.Trim();
            _Person.SecondName = txtSecondName.Text.Trim();
            _Person.ThirdName = txtThirdName.Text.Trim();
            _Person.LastName = txtLastName.Text.Trim();
            _Person.DateOfBirth = dateTimePicker1.Value;
            _Person.Phone = txtPhone.Text.Trim();
            _Person.Email = txtEmail.Text.Trim();
            _Person.Address = txtAddress.Text.Trim();
            _Person.NationalNumber = txtNationalNo.Text.Trim();
            _Person.Gender = Convert.ToByte(rbMale.Checked ? 1 : 0);

            _Person.NationalityCountryID = clsCountry.Find(comboBox1.Text).CountryID;

            if (pbImage.ImageLocation != null)
                _Person.ImagePath = pbImage.ImageLocation;
            else
                _Person.ImagePath = "";

            if (_Person.Save())
            {
                lblPirsonID.Text = _Person.PersonID.ToString();
                //change form mode to update.
                _Mode = enMode.Update;
                lblAdd_Edit.Text = "Update Person";

                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);


                // Trigger the event to send data back to the caller form.
                DataBack?.Invoke(this, _Person.PersonID);
            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);



        }
        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.RestoreDirectory = true;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                // Process the selected file
                string selectedFilePath = openFileDialog1.FileName;
                //MessageBox.Show("Selected Image is:" + selectedFilePath);

                pbImage.Load(selectedFilePath);
                llRemoveImage.Visible = true;
                // ...
            }
        }
        private void llRemoveImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pbImage.ImageLocation = null;

            File.Delete(_Person.ImagePath);

            if (rbMale.Checked)
                pbImage.Image = Resources.Male_512;
            else
                pbImage.Image = Resources.Female_512;


            llRemoveImage.Visible = false;
        } 
            
        private void txtThirdName_TextChanged(object sender, EventArgs e)
        {

        }


    }
}
