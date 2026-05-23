using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UserNamespace
{
    public partial class Form1 : Form
    {
       
        private Administrator adminAccount;

        public Form1()
        {
            InitializeComponent();

            // Initialize adminAccount here so it is available immediately
            // (Don't rely on the Load event being wired by the designer)
            adminAccount = new Administrator("Rion", "admin123", "password");
        }


        private void bntLogin_Click(object sender, EventArgs e)
        {
            string enteredId = txtId.Text;
            string enteredPass = txtPassword.Text;


            if (adminAccount != null && adminAccount.verifyLogin(enteredId, enteredPass))
            {
                MessageBox.Show("Login Successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Invalid ID or Password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void bntUpdatePassword_Click(object sender, EventArgs e)
        {
            string newPass = txtNewPassword.Text;

            if (!string.IsNullOrWhiteSpace(newPass))
            {
                // Ensure adminAccount is available before updating
                if (adminAccount == null)
                {
                    MessageBox.Show("Administrator account not initialized.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                adminAccount.updatePassword(newPass);
                MessageBox.Show("Password updated successfully! Try logging in with your new password.", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);

                
                txtNewPassword.Clear();
                txtPassword.Clear();
            }
            else
            {
                MessageBox.Show("Please enter a valid new password.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

    }
    }

