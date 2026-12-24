namespace Basics
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Student student1 = new Student();
            //student1.Email = "dev@masterutsav.in";
            //student1.UserName = "utsav";
            //student1.Password = "HelloC#";
            //student1.Id = 1;
            //student1.UserRole = Role.ADMIN;

            //Student student = new()
            //{
            //    Id = 1,
            //    Email = "dev@masterutsav.in",
            //    UserRole = Role.ADMIN,
            //    UserName = "utsav",
            //    Password = "HelloC#"
            //};

            Console.ReadKey(true); // to void press any key to continue statement....

            //Console.Write("Enter the ID: ");
            //String? idString = Console.ReadLine();
            //int.TryParse(idString, out int id);

            int count = 2;
            while (count > 0)
            {
                Console.ReadKey(true);
                Console.Write("Enter the userName: ");
                String? userName = Console.ReadLine();

                Console.Write("Enter the email: ");
                String? email = Console.ReadLine();

                Console.Write("Enter the password: ");
                String? password = Console.ReadLine();

                Console.Write("Choose the Role: 1. ADMIN or 2. USER {Default is USER}");
                String? choiceNumberString = Console.ReadLine();
                choiceNumberString = choiceNumberString == "" ? "2" : choiceNumberString;
                int.TryParse(choiceNumberString, out int roleId);

                Student student = new()
                {
                    UserName = userName,
                    Email = email,
                    Password = password,
                    UserRole = (roleId == 1 ? Role.ADMIN : Role.USER)
                };

                Console.WriteLine(student);

                count--;
            }

        }
    }

    public enum Role
    {
        ADMIN,
        USER
    }

    public class Student
    {   
        private static int id;
        public static int Id 
        {
            get { return id; }
            set
            {
                id = ++value;
            }
        }

        private String userName;
        public String UserName
        {
            get { return userName; }
            set
            {   
                if (value != null) { userName = value; }
            }
        }

        private String password;
        public String Password
        {
            get { return password; }
            set
            {
                if (value != null) { password = value; }
            }
        }

        private String email;
        public String Email
        {
            get { return email; }
            set
            {
                if (value != null && value.Contains('@')) { email = value; }
            }
        }

        private Role userRole;
        public Role UserRole
        {
            get { return userRole; }
            set
            {
                userRole = value;
            }
        }

        public Student()
        {
            Id = id;
        }
        
        public override string ToString()
        {
            return $"Student Details\nId:{Id}\nName:{UserName}\nEmail:{Email}\nPassword:{Password}\nUserRole:{UserRole}\n";
        }

    }

    }
