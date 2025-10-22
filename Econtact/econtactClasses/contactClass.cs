using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;
    
namespace Econtact.econtactClasses
{
    class contactClass
    {
        // Getter and setter properties
        public int ContactID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string ContactNo { get; set; }
        public string Address { get; set; }
        public string Gender { get; set; }

        static string myconnstrng = ConfigurationManager.ConnectionStrings["connstrng"].ConnectionString;

        // Selecting data from database
        public DataTable Select()
        {
            // Step 1: Database connection
            using SqlConnection conn = new SqlConnection(myconnstrng); 
            DataTable dt = new DataTable();
            try
            {
                // Step 2: Writing SQL Query
                string sql = "SELECT * FROM tbl_contact";
                // Creating cmd using sql and conn
                using SqlCommand cmd = new SqlCommand(sql, conn); 
                                                                  
                using SqlDataAdapter adapter = new SqlDataAdapter(cmd); 
                conn.Open();
                adapter.Fill(dt);
            }
            catch (Exception ex)
            {
               
            }
            return dt;
        }

        // Inserting data into database
        public bool Insert(contactClass c)
        {
            bool isSuccess = false;
            using SqlConnection conn = new SqlConnection(myconnstrng); 
            try
            {
                string sql = "INSERT INTO tbl_contact (FirstName, LastName, ContactNo, Address, Gender) VALUES (@FirstName, @LastName, @ContactNo, @Address, @Gender)";
                using SqlCommand cmd = new SqlCommand(sql, conn); 
                cmd.Parameters.AddWithValue("@FirstName", c.FirstName);
                cmd.Parameters.AddWithValue("@LastName", c.LastName);
                cmd.Parameters.AddWithValue("@ContactNo", c.ContactNo);
                cmd.Parameters.AddWithValue("@Address", c.Address);
                cmd.Parameters.AddWithValue("@Gender", c.Gender);

                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                isSuccess = rows > 0;
            }
            catch (Exception ex)
            {
                
            }
            return isSuccess;
        }

        // Method to update data in database
        public bool Update(contactClass c)
        {           
            bool isSuccess = false;
            using SqlConnection conn = new SqlConnection(myconnstrng); 
            try
            {
                string sql = "UPDATE tbl_contact SET FirstName=@FirstName, LastName=@LastName, ContactNo=@ContactNo, Address=@Address, Gender=@Gender WHERE ContactID=@ContactID";
                using SqlCommand cmd = new SqlCommand(sql, conn); 
                cmd.Parameters.AddWithValue("@FirstName", c.FirstName);
                cmd.Parameters.AddWithValue("@LastName", c.LastName);
                cmd.Parameters.AddWithValue("@ContactNo", c.ContactNo);
                cmd.Parameters.AddWithValue("@Address", c.Address);
                cmd.Parameters.AddWithValue("@Gender", c.Gender);
                cmd.Parameters.AddWithValue("@ContactID", c.ContactID);

                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                isSuccess = rows > 0;
            }
            catch (Exception ex)
            {
                
            }
            return isSuccess;
        }

        // Method to delete data from database
        public bool Delete(contactClass c)
        {
            bool isSuccess = false;
            using SqlConnection conn = new SqlConnection(myconnstrng); 
            try
            {
                string sql = "DELETE FROM tbl_contact WHERE ContactID=@ContactID";
                using SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@ContactID", c.ContactID);

                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                isSuccess = rows > 0;
            }
            catch (Exception ex)
            {
                
            }
            return isSuccess;
        }
    }
}
