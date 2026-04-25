using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace BermioEmployeeApplication
{
    public partial class frmEmployeeDatabase : Form
    {

        private List<Employee> employeeList = new List<Employee>();

        public frmEmployeeDatabase()
        {
            InitializeComponent();
        }

     
        private void button3_Click(object sender, EventArgs e)
        {
            ResetFormInputs();
            dgvEmployees.ClearSelection();
        }



        private void UpdateEmployeeGrid()
        {

            dgvEmployees.DataSource = null;
            dgvEmployees.DataSource = employeeList;
        }

        private void ResetFormInputs()
        {
            txtEmployeeID.Clear();
            txtFirstName.Clear();
            txtLastName.Clear();
            txtPosition.Clear();


            txtEmployeeID.Focus();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            Employee newEmployee = new Employee(
                txtEmployeeID.Text.Trim(),
                txtFirstName.Text.Trim(),
                txtLastName.Text.Trim(),
                txtPosition.Text.Trim()
            );


            employeeList.Add(newEmployee);


            UpdateEmployeeGrid();
        }
    }
    }