using POS.BLL;
using POS.MODEL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace POS.UI
{
    public partial class Loginform : Form
    {
        UserService _userService;
        public Loginform()
        {
            InitializeComponent();
            _userService = new UserService();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void cmdCan_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmdLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            if (string.IsNullOrEmpty(username))
            {
                MessageBox.Show("ten ko duoc de trong");
                txtUsername.Focus();
                return;
            }
            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("mat khau khong duoc bo trong");
                txtPassword.Focus();
                return;
            }
            try
            {
                User authenticatedUser = _userService.AuthenticatedUser(username, password);
                if (authenticatedUser != null)
                {
                    MessageBox.Show("chao mung" + authenticatedUser.FullName + "dang nhap thanh cong");
                    new Form1().Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("dang nhap that bai");
                    this.txtUsername.Focus();
                }
            }
            catch (Exception ex) {
                throw new Exception("ten truy cap or mat khau ko dung.");
            }
        }
    }
}
