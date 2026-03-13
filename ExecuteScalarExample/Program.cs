using System;
using System.Data.SqlClient;//import the namespace

namespace ExecuteScalarExample
{
    class Program
    {
        static void Main()
        {
            /* create reference variables */
            //SqlConnection cn;
            //SqlCommand cmd;

            /* create objects */
            SqlConnection cn = new SqlConnection();
            SqlCommand cmd = new SqlCommand();

            /* call properties */
            cn.ConnectionString = "data source=DESKTOP-13B42NJ; integrated security=yes; initial catalog=company";
            cmd.CommandText = "select EmpName from Employees where EmpID=2";
            cmd.Connection = cn;

            /* call methods */
            cn.Open();
            object obj = cmd.ExecuteScalar();
            cn.Close();
            string n = Convert.ToString(obj);
            string msg = "Emp Name: " + n;
            Console.WriteLine(msg);
            Console.ReadKey();
        }
    }
}


