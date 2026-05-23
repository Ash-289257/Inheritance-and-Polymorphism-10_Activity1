using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using UserNamespace;

namespace Activity1
{
    public partial class Form1 : Form
    {
        Administrator admin =
    new Administrator("Ash", "admin01", "123456");
        bool isLoggedIn = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || textBox2.Text == "")
            {
                MessageBox.Show("Please enter ID and Password");
                return;
            }


            if (admin.verifyLogin(textBox1.Text, textBox2.Text))
            {
                isLoggedIn = true;

                textBox1.Enabled = false;
                textBox2.Enabled = false;
                button1.Enabled = false;

                label4.Text = "Status: Logged In";
                label5.Text =
                    "User: " +
                    admin.getAdminName();

                MessageBox.Show(
                    "Welcome " +
                    admin.getAdminName()
                );
            }
            else
            {
                MessageBox.Show("Wrong ID or Password");
            }
        }


        private void button2_Click(object sender, EventArgs e)
        {
            if (!isLoggedIn)
            {
                MessageBox.Show("Please login first");
                return;
            }

            if (textBox3.Text == "" &&
                textBox4.Text == "")
            {
                MessageBox.Show("Nothing to update");
                return;
            }

            if (textBox3.Text != "")
            {
                admin.updateAdminName(textBox3.Text);

                label5.Text =
                    "User: " +
                    admin.getAdminName();

                MessageBox.Show(
                    "Username updated successfully"
                );
            }

            if (textBox4.Text != "")
            {
                admin.updatePassword(textBox4.Text);

                textBox2.Text = textBox4.Text;

                MessageBox.Show(
                    "Password updated successfully"
                );
            }

            textBox3.Clear();
            textBox4.Clear();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            isLoggedIn = false;

            textBox1.Enabled = true;
            textBox2.Enabled = true;
            button1.Enabled = true;

            label4.Text = "Status: Logged Out";
            label5.Text = "User: None";

            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();

            MessageBox.Show("Logged Out");
        }
    }
    }


