using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace opps_examples
{
    public class student
    {
        int sid;
        string sname;
        Double sfee;

        public student()
        {
            sid = 1234;
            sname = "rama";
            sfee = 50000;
        }
        public student(int sid, string sname, Double sfee)
        {
            this.sid = sid;
            this.sname = sname;
            this.sfee = sfee;
        }
        public void displaystudentdetals()
        {
            Console.WriteLine("student id is:" + sid);
            Console.WriteLine("Student Name is:" + sname);
            Console.WriteLine("Stident fee is :" + sfee);
        }

    }

        //public class employee
        ////    int eid;
        //    string ename;
        //    Double esal;

        //    public employee()
        //    {
        //        eid = 111;
        //        ename = "rama";
        //        esal = 30000;

        //    }
        //    public employee(int eid, string ename, Double esal)
        //    {

        //        this.  eid = eid;
        //        this.ename = ename;
        //        this.esal = esal;
        //    }
        //    public void Displayemp()
        //    {

        //        Console.WriteLine("emp id is:" +this. eid);
        //        Console.WriteLine("emp name is :" +this. ename);
        //        Console.WriteLine("emp salary is:" +this. esal);
        //    }


        //}








        //public class employee
        //{
        //    string companyname = "wipro";
        //    int empid;
        //    string empname;
        //    int sal;
        //    int salhike;

        //    public employee(int eid, string ename, int esal)
        //    {
        //        empid = eid;
        //        empname = ename;
        //        sal = esal;
        //    }
        //    public void displayemp()
        //    {

        //        Console.WriteLine("employee id is:" + empid);
        //        Console.WriteLine("employee name is:" + empname);
        //        Console.WriteLine("Employee sal is:" + sal);
        //    }

        //}
        internal class Program
        {
            static void Main(string[] args)
            {


                student s1 = new student();
                s1.displaystudentdetals();
                student s2 = new student(321, "sandy", 30000);
                s2.displaystudentdetals();




                // employee emp = new employee();
                //emp.Displayemp();
                //employee  emp2= new employee();
                //emp2.Displayemp();

                //employee abj=new employee(12,"sandeep",1000);
                //abj.displayemp();
                //Console.WriteLine("=============");
                //employee abj2 = new employee(1234, "sandy", 2000);
                //abj2.displayemp();

            }
        }
    
}
