using System;

namespace OOP_CLASS
{
    enum gender
    {
        M,
        F
    }
    [Flags]
    enum securityprivilleges : byte
    {
        Guest = 1,
        developer = 2,
        secretary = 4,
        dba = 8
    }
    internal class employee
    {
        public int id;
        public string name;
        public gender gender { get; set; }
        public decimal salary;
        public hiringdate hiringdate { get; set; }
        public securityprivilleges securitylevel { get; set; }

        public int Id
        {
            get { return id; }
            set
            {
                if (id > 0)
                    id = value;
                else
                    Console.WriteLine("invalid");
            }
        }


        public string Name
        {
            get { return name; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    name = value;
                else
                    Console.WriteLine("invalid");
            }
        }


        public decimal Salary
        {
            get { return salary; }
            set
            {
                if (value > 0)
                    salary = value;
                else
                    Console.WriteLine("invalid");
            }
        }
        public override string ToString()
        {
            return $"id : {id},\n name : {name},\n gender : {gender},\n salary : {salary},\n hiredate : {hiringdate},\n securitylevel : {securitylevel}";
        }
        public employee()
        {
            hiringdate = new hiringdate(12, 12, 2001);
        }
        public static employee[] createemployees(int size)
        {
            if (size > 0)
            {
                employee[] employee = new employee[size];
                for (int i = 0; i < size; i++)
                {
                    employee[i] = new employee();

                }
                return employee;

            }
            throw new ArgumentOutOfRangeException();
        }
        public static void insertdata(employee[] employees)
        {
            bool flag;
            int sp, day, month, year;
            gender gender;
            if (employees != null)
            {
                for (int i = 0; i < employees.Length; i++)
                {
                    Console.WriteLine($"enter employee data {i+1}");
                    do
                    {
                        Console.Write("enter id:");
                        flag = int.TryParse(Console.ReadLine(), out employees[i].id);
                    } while (!flag);

                    do
                    {
                        Console.Write("enter name:");
                        employees[i].name = Console.ReadLine();
                    } while (string.IsNullOrWhiteSpace(employees[i].name));
                    do
                    {
                        Console.Write("enter salary:");
                        flag = decimal.TryParse(Console.ReadLine(), out employees[i].salary);
                    } while (!flag);
                    do
                    {
                        Console.Write("enter gender:");
                        flag = Enum.TryParse(Console.ReadLine(), true, out gender);
                    } while (!flag);
                    employees[i].gender = gender;
                    Console.WriteLine("1:guest,2:developer,4:secretary,8:dba");
                    do
                    {
                        Console.Write("enter securityprivilege:");
                        flag = int.TryParse(Console.ReadLine(), out sp);

                    } while (!flag);
                    employees[i].securitylevel = (securityprivilleges)sp;
                    Console.WriteLine("enter hiringdate:");
                    do
                    {
                        Console.Write("enter day:");
                        flag = int.TryParse(Console.ReadLine(), out day);
                    } while (!flag);
                    employees[i].hiringdate.Day = day;
                    do
                    {
                        Console.Write("enter month:");
                        flag = int.TryParse(Console.ReadLine(), out month);
                    } while (!flag);
                    employees[i].hiringdate.Month = month;
                    do
                    {
                        Console.Write("enter year:");
                        flag = int.TryParse(Console.ReadLine(), out year);
                    } while (!flag);
                    employees[i].hiringdate.Year = year;
                }
            }
        }
        public static void SortEmployees(employee[] employees)
        {
            for (int i = 0; i < employees.Length; i++)
            {
                for (int j = i + 1; j < employees.Length; j++)
                {
                    if (employees[i].hiringdate.Year > employees[j].hiringdate.Year)
                    {
                        (employees[i], employees[j]) = (employees[j], employees[i]);  
                    }
                    else if (employees[i].hiringdate.Year == employees[j].hiringdate.Year)
                    {
                        if (employees[i].hiringdate.Month > employees[j].hiringdate.Month)
                        {
                            (employees[i], employees[j]) = (employees[j], employees[i]);  
                        }
                        else if (employees[i].hiringdate.Month == employees[j].hiringdate.Month)
                        {
                            if (employees[i].hiringdate.Day > employees[j].hiringdate.Day)
                            {
                                (employees[i], employees[j]) = (employees[j], employees[i]); 

                            }
                        }
                    }
                }
            }
        }
    }
}