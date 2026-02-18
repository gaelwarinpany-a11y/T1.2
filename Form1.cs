using System;
using System.Windows.Forms;

namespace T1._2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Ensure initial state
            btnLogin.Enabled = !string.IsNullOrEmpty(txtUsername.Text) && !string.IsNullOrEmpty(txtPassword.Text);
        }

        private void Credentials_TextChanged(object sender, EventArgs e)
        {
            // Enable Login only when both fields are non-empty
            btnLogin.Enabled = !string.IsNullOrEmpty(txtUsername.Text) && !string.IsNullOrEmpty(txtPassword.Text);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // Requirement:
            // If username is not "admin" AND password is "1234" -> show specific message in Thai.
            if (txtUsername.Text != "admin" && txtPassword.Text == "1234")
            {
                MessageBox.Show("ไม่มีผู้ใช้ดังกล่าวในระบบ", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Additional reasonable handling:
            if (txtUsername.Text == "admin" && txtPassword.Text == "1234")
            {
                MessageBox.Show("เข้าสู่ระบบสำเร็จ", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("ชื่อผู้ใช้หรือรหัสผ่านไม่ถูกต้อง", "ล้มเหลว", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
