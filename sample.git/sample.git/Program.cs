using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ali_kamari
{
    class Person
    {

        public virtual int salary(int count)
        {
            int presult = 0;
            return presult;
        }

        private string name;
        private string id;
        private string phoneNumber;

        public string Name
        {
            get { return name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    name = "no name";
                else
                    name = value;
            }
        }

        public string Id
        {
            get { return id; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    id = "no id";
                else
                    id = value;
            }
        }

        public string PhoneNumber
        {
            get { return phoneNumber; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    phoneNumber = "no phone";
                else
                    phoneNumber = value;
            }
        }
    }

    class coach : Person
    {
        public override int salary(int count)
        {
            int cresult = -20000000 * count;
            return cresult;
        }
    }

    class member : Person
    {
        public override int salary(int count)
        {
            int mresult = 2000000 * count;
            return mresult;
        }
    }

    class normal_member : member
    {

    }

    class vip_member : member
    {
        public override int salary(int count)
        {
            int mresult = 2000000 * count + 1000000;
            return mresult;
        }
    }

    class Program
    {


        static void Main(string[] args)
        {

            /////////////////////////////اعتبار سنجی وجود فایل///////////////////////////

            string path = @"C:\ali_kamari2\ali_kamari2\database.txt";
            string path2 = @"C:\ali_kamari2\ali_kamari2\database_coach.txt";
            if (File.Exists(path2))
            {
                Console.WriteLine("file already exists!");

            }
            else
            {
                Console.WriteLine("file don't exists!");
                File.WriteAllText(path2, "its new file" + Environment.NewLine);
                Console.WriteLine("✅ فایل جدید ساخته شد!");
            }
            if (File.Exists(path2))
            {
                Console.WriteLine("file already exists!");

            }
            else
            {
                Console.WriteLine("file don't exists!");
                File.WriteAllText(path, "its new file" + Environment.NewLine);
                Console.WriteLine("✅ فایل جدید ساخته شد!");
            }
         /////////////////////////////اعتبار سنجی وجود فایل///////////////////////////
         /////////////////////////////منو کنسولی///////////////////////////
            Console.WriteLine("its completed!");


            Console.WriteLine("1:add a member");
            Console.WriteLine("2:delete a member ");
            Console.WriteLine("3:edit a member ");
            Console.WriteLine("4:show a member ");
            Console.WriteLine("1:add a coach");
            Console.WriteLine("2:delete a coach ");
            Console.WriteLine("3:edit a coach ");
            Console.WriteLine("4:show a coach ");
        /////////////////////////////منو کنسولی///////////////////////////
        /////////////////////////////تعریف مربی///////////////////////////
        Console.Write("add a coach: ");
            int countcoach = int.Parse(Console.ReadLine());
            Person c = new coach();
            
            int cresult = c.salary(countcoach);
/////////////////////////////تعریف مربی///////////////////////////        
/////////////////////////////تعریف کاربرساده///////////////////////////        
            Console.Write("how much user do you member have ");
            int count = int.Parse(Console.ReadLine());
            Person m = new member();
            
            int mresult = m.salary(count);
        /////////////////////////////تعریف کاربرساده///////////////////////////
        /////////////////////////////تعریف کاربر vip///////////////////////////
        /////////////////////////////تعریف کاربر vip///////////////////////////
            Console.Write("how much user do you vipmember have ");
            int countvip = int.Parse(Console.ReadLine());
            vip_member vipm = new vip_member();
            
            int vipresult = vipm.salary(countvip);
        /////////////////////////////تعریف کاربر vip///////////////////////////
        /////////////////////////////میزان سود از باشگاه///////////////////////////
            int total_money = cresult + mresult + vipresult;
            Console.WriteLine("Total money: " + total_money);
        /////////////////////////////میزان سود از باشگاه///////////////////////////
     
/////////////////////////////مقدار دهی کاربران///////////////////////////        
            List<Person> people = new List<Person>();
            // حلقه برای گرفتن اطلاعات هر کاربر
            for (int i = 1; i <= count + countvip; i++)
            {

      
            Console.WriteLine("user" + " " + i);
            Person p = new Person();

            Console.Write("name: ");
            p.Name = Console.ReadLine();

            Console.Write("idetitiy: ");
            p.Id = Console.ReadLine();

            Console.Write("telephone number: ");
            p.PhoneNumber = Console.ReadLine();

            people.Add(p); // اضافه کردن Person به لیست      
       

            }
/////////////////////////////مقدار دهی کاربران///////////////////////////        
/////////////////////////////انتقال دیتا بیس///////////////////////////        
            Console.WriteLine("\n=== list of user ===");
            foreach (Person p in people)
            {
                
                File.AppendAllText(path,"name|" + p.Name + "  identity|" + p.Id + "  telephone|" + p.PhoneNumber + Environment.NewLine);
                    
            }
        /////////////////////////////انتقال دیتا بیس/////////////////////////// 
/////////////////////////////نمایش کاربران///////////////////////////        
 
            var lines = File.ReadAllLines(path).ToList();
            Console.WriteLine(string.Join("\n", lines));
        /////////////////////////////نمایش کاربران////////////////////////////

            /////////////////////////////حذف کاربر////////////////////////////
                Console.Write("Enter your number TO DELETE");
                int delnumber = int.Parse(Console.ReadLine());
                
                if (lines.Count > 0)
                {
                    lines.RemoveAt(delnumber); 
                }
            /////////////////////////////حذف کاربر////////////////////////////
                
/////////////////////////////جایگزینی کاربر/////////////////////////////            
            lines = File.ReadAllLines(path).ToList();
            Person p2 = new Person();
            
            Console.Write("name: ");
            p2.Name = Console.ReadLine();
            
            Console.Write("idetitiy: ");
            p2.Id = Console.ReadLine();
            
            Console.Write("telephone number: ");
            p2.PhoneNumber = Console.ReadLine();
            
            Console.Write("what index you like to replace");
            int indexreplace = int.Parse(Console.ReadLine());
            
            lines[indexreplace] = "name|" + p2.Name + "  identity|" + p2.Id + "  telephone|" + p2.PhoneNumber;
            File.WriteAllLines(path, lines);
            Console.Write("count of vip member"+countvip);
            
            /////////////////////////////جایگزینی مقدار/////////////////////////////
            /// 
            Console.ReadKey();
           
        }
    }
}