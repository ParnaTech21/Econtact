using Econtact.econtactClasses;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace Econtact
{
    public partial class Econtact : Form
    {
        public Econtact()
        {
            InitializeComponent();
        }
        contactClass c = new contactClass();
        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            //getting the value from the input fields
            c.FirstName = txtboxFirstName.Text;
            c.LastName = txtboxLastName.Text;
            c.ContactNo = txtboxContactNumber.Text;
            c.Address = txtboxAddress.Text;
            c.Gender = cmbGender.Text;

            //inserting Data into Database using mth we created priviouly 
            bool success = c.Insert(c);
            if (success == true)
            {
                //successfully inserted 
                MessageBox.Show("New Contact Successfully Inserted.");
                //calling the Clear method to clear all the input fields
                Clear();
            }
            else
            {
                //Failed to Add Contact
                MessageBox.Show("Faild to Add New Contact. Try Again.");
            }
            //load Data on DataCridView
            DataTable dt = c.Select();
            dgvContactList.DataSource = dt;
        }

        private void Econtact_Load(object sender, EventArgs e)
        {
            //load Data on DataCridView
            DataTable dt = c.Select();
            dgvContactList.DataSource = dt;
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        //method to clear all the input fields
        private void Clear()
        {
            txtboxFirstName.Text = "";
            txtboxLastName.Text = "";
            txtboxContactNumber.Text = "";
            txtboxAddress.Text = "";
            cmbGender.Text = "";
            txtboxContactID.Text = "";
        }

        private void dgvContactList_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            //get data from the datagridview and load it to the input fields
            //identify the row on which the user clicked
            int rowIndex = e.RowIndex;
            txtboxContactID.Text = dgvContactList.Rows[rowIndex].Cells[0].Value.ToString();
            txtboxFirstName.Text = dgvContactList.Rows[rowIndex].Cells[1].Value.ToString();
            txtboxLastName.Text = dgvContactList.Rows[rowIndex].Cells[2].Value.ToString();
            txtboxContactNumber.Text = dgvContactList.Rows[rowIndex].Cells[3].Value.ToString();
            txtboxAddress.Text = dgvContactList.Rows[rowIndex].Cells[4].Value.ToString();
            cmbGender.Text = dgvContactList.Rows[rowIndex].Cells[5].Value.ToString();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            //get data from the input fields
            c.ContactID = int.Parse(txtboxContactID.Text);
            c.FirstName = txtboxFirstName.Text;
            c.LastName = txtboxLastName.Text;
            c.ContactNo = txtboxContactNumber.Text;
            c.Address = txtboxAddress.Text;
            c.Gender = cmbGender.Text;

            //update data in database
            bool success = c.Update(c);
            if (success == true)
            {
                //successfully updated
                MessageBox.Show("Contact Successfully Updated");
                //load Data on DataCridView
                DataTable dt = c.Select();
                dgvContactList.DataSource = dt;
                //calling the Clear method to clear all the input fields
                Clear();
            }
            else
            {
                //Failed to update contact
                MessageBox.Show("Failed to Update Contact. Try Again.");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            //calling the Clear method to clear all the input fields
            Clear();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            //get the contact id frm the datagrid view 
            c.ContactID = Convert.ToInt32(txtboxContactID.Text);
            //delete the contact from database
            bool success = c.Delete(c);
            if (success == true)
            {
                //successfully deleted
                MessageBox.Show("Contact Successfully Deleted.");
                //load Data on DataCridView
                DataTable dt = c.Select();
                dgvContactList.DataSource = dt;
                //calling the Clear method to clear all the input fields
                Clear();
            }
            else
            {
                //Failed to delete contact
                MessageBox.Show("Failed to Delete Contact. Try Again.");
            }
        }
        static string myconnstr=ConfigurationManager.ConnectionStrings["connstrng"].ConnectionString;
        private void txtboxSearch_TextChanged(object sender, EventArgs e)
        {
            //Get the value from the textbox
            string keyword = txtboxSearch.Text;

            SqlConnection conn = new SqlConnection(myconnstr);
            SqlDataAdapter sda = new SqlDataAdapter("SELECT * FROM tbl_contact WHERE FirstName LIKE'%"+keyword+"%' OR LastName LIKE '%"+keyword+"%' OR Address LIKE '%"+keyword+"%'",conn);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            dgvContactList.DataSource = dt;
        }
    }
}
