// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");
namespace LIINQQueryAndMethod
{
    class program
    {
        static void Main(string[] args)
        {
            employee[] employee= 
                {
                new employee { employeeName = "Employee1", salary = 100 },
                new employee { employeeName = "Employee2", salary = 5000 },
                new employee { employeeName = "Employee3", salary = 1000 },
                new employee { employeeName = "Employee4", salary = 10000 }
                };
            //LINQ Query
            /*string type is returned in IEnumerable from the employeeObj of data type string, 
             * where i is an identifier and get data from employee, and check condition "i.salary>500" 
             * and return by employeeName in an ordered form, output is ordered according to salary.
             foreach loop is run for employeeObj using identifier employeeOutput that prints the output on the console,
             */
            /*IEnumerable<string> employeeObj = from i in employee where i.salary > 500 orderby i.salary select i.employeeName;*/

            //LINQ Method(using lambda notation)
            /*string type is returned in IEnumerable from the employeeObj of data type string,
             * after = sign employee.Where (i => i.salary>500) takes an identifier  named i and get data from employee,and checks it with the condition where salary>500
             * and return by employeeName in an ordered form, output is given according to employeeNmae.
             foreach loop is run for employeeObj using identifier employeeOutput that prints the output on the console,
             */
           IEnumerable<string> employeeObj = employee.Where (i => i.salary>500) .OrderBy(i => i.employeeName).Select(i => i.employeeName);

            foreach (string employeeOutput in employeeObj)
            {
                Console.WriteLine(employeeOutput);
            }


            


        }
    }

    class employee
    {
        public string employeeName;
        public int salary;
    }
}