using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSat_OOP03
{
    internal class Driver
    {
 
        public int DriverID { get; set; }
        public string FullName { get; set; } = null!;
        public int PhoneNumber { get; set; }

        public Driver(int driverID, string fullName, int phoneNumber)
        {
            DriverID = driverID;
            FullName = fullName;
            PhoneNumber = phoneNumber;
        }

    }
}
