using System;

namespace BermioEmployeeApplication
{
    public class Employee
    {
       
        private string employeeId;
        private string firstName;
        private string lastName;
        private string position;


        public Employee()
        {
            this.employeeId = string.Empty;
            this.firstName = string.Empty;
            this.lastName = string.Empty;
            this.position = string.Empty;
        }

       
        public Employee(string id, string fName, string lName, string pos)
        {
            this.employeeId = id;
            this.firstName = fName;
            this.lastName = lName;
            this.position = pos;
        }

       
        public string ID
        {
            get => this.employeeId;
            set => this.employeeId = value;
        }

        public string FirstName
        {
            get => this.firstName;
            set => this.firstName = value;
        }

        public string LastName
        {
            get => this.lastName;
            set => this.lastName = value;
        }

        public string Position
        {
            get => this.position;
            set => this.position = value;
        }
    }
}