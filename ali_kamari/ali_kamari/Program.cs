using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlTypes;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//oop
//abstract +
//Encapsulation
//Inheritance
//Polymorphism
namespace ali_kamari
{
    
  abstract  class Person
    {
//کلاس حقوق برای member/vipmember/coach

        public virtual int salary(int count)
        {
            int presult = 0;
            return presult;
        } 
      //  پراپرتی های گت و ست برای زمان شروع و پایان اشتراک
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        //  پراپرتی های گت و ست برای زمان شروع و پایان اشتراک
        
        private string name;
        private string id;
        private string phoneNumber;
       //اعتبار سنجی و مقدار دهی به property ها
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
    //اعتبار سنجی و مقدار دهی به property ها
// کلاس های که از salaty گرفته شدن ومیزان شهریه یا حقوق را نشلن میدهند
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
            int mresult = 3000000 * count;
            return mresult;
        }
    }
// کلاس های که از salaty گرفته شدن ومیزان شهریه یا حقوق را نشلن میدهند
//کلاسی که تمام ویرایش در ان انحام میشود
    class modifier
    {
//اضاقه کردن کاربر          
        public static void AddPerson(List<Person> people, string patch)
        {

            Console.WriteLine("user ");

            Person p;
            if (patch.Contains("coach"))
                p = new coach();
            else if (patch.Contains("vip"))
                p = new vip_member();
            else
                p = new member(); 

            Console.Write("name: ");
            p.Name = Console.ReadLine();

            Console.Write("identity: ");
            p.Id = Console.ReadLine();

            Console.Write("telephone number: ");
            p.PhoneNumber = Console.ReadLine();
            File.AppendAllText(patch,
                "name|" + p.Name + " identity|" + p.Id + " telephone|" + p.PhoneNumber + "Start|" + p.StartDate +
                "End|" + p.EndDate);
             
                
            people.Add(p);

        }
//حدف کاربر
        public static void deletePerson(string database_member,List<string> lines)
        {
            Console.Write("enter your line nnumber for delete");
            int delnumber = int.Parse(Console.ReadLine());
            if (lines.Count > 0)
            {
                lines.RemoveAt(delnumber);
            }
            File.WriteAllLines(database_member, lines);
        }
// ویرایبش کاربر یا جابه کذاری ان
        public static void editPerson(string filePath, List<string> lines)
        {
            Console.Write("enter user id: ");
            string id = Console.ReadLine();

            Console.Write("name: ");
            string name = Console.ReadLine();

            Console.Write("identity: ");
            string newId = Console.ReadLine();

            Console.Write("telephone: ");
            string phone = Console.ReadLine();

             lines = File.ReadAllLines(filePath).ToList();

            for (int i = 0; i < lines.Count; i++)
            {
                if (lines[i].Contains($"identity|{id}"))
                {
                    lines[i] =
                        "name|" + name +
                        " identity|" + newId +
                        " telephone|" + phone;

                    break;
                }
            }
            File.WriteAllLines(filePath, lines);
  
        }
        // این سخت ترین بخش که که فوری که تو مین تمام مقادیری اصلی که را گرفته و ذر اخر انرا تاریخ نوشته
       
            public static void BuySub(List<Person> people, string filePath)
            {
                Console.Write("enter user id: ");
                int id = int.Parse(Console.ReadLine());

                Console.Write("how many days: ");
                int days = int.Parse(Console.ReadLine());

                member person=new member();

                
                person.StartDate = DateTime.Now;
                person.EndDate = DateTime.Now.AddDays(days);

                var lines = File.ReadAllLines(filePath).ToList();

                for (int i = 0; i < lines.Count; i++)
                {
                    if (lines[i].Contains($"identity|{id}"))
                    {
                        lines[i] =
                            "name|" + person.Name +
                            " identity|" + person.Id +
                            " telephone|" + person.PhoneNumber +
                            " start|" + person.StartDate +
                            " end|" + person.EndDate;

                        break;
                    }
                }

                File.WriteAllLines(filePath, lines);

                Console.WriteLine("Subscription bought successfully!");
            }
          
             
            
        
        //تمدید اشتراک انجام میدهد
        public static void extended(List<Person> people, string filePath)
        {
            Console.Write("enter user id: ");
            string id = Console.ReadLine();

            Console.Write("how many days: ");
            int days = int.Parse(Console.ReadLine());
            member person=new member();
         

            person.StartDate = DateTime.Now;
            person.EndDate = DateTime.Now.AddDays(days);

            var lines = File.ReadAllLines(filePath).ToList();

            for (int i = 0; i < lines.Count; i++)
            {
                if (lines[i].Contains($"identity|{id}"))
                {
                    lines[i] =
                        $"name|{person.Name} identity|{person.Id} telephone|{person.PhoneNumber} " +
                        $"start|{person.StartDate} end|{person.EndDate}";
                    break;
                }
            }

            File.WriteAllLines(filePath, lines);

            Console.WriteLine("Extended successfully!");
        }
     
        public static void ShowSub(List<Person> people)
        {
            Console.Write("enter user index: ");
            int index = int.Parse(Console.ReadLine());

            if (index >= 0 && index < people.Count)
            {
                Console.WriteLine("Name: " + people[index].Name);
                Console.WriteLine("Start Date: " + people[index].StartDate);
                Console.WriteLine("End Date: " + people[index].EndDate);
            }
            
            
        }
        //مقدار کاربران فعال
        public static void ShowActiveMembers(List<Person> people)
        {
            Console.WriteLine("=== Active Members ===");

            foreach (var p in people)
            {
                if (p.EndDate > DateTime.Now)
                {
                    Console.WriteLine(p.Name + " | Active");
                }
            }
        }
        //مقدار کاربران منقضی شده
        public static void ShowExpiredMembers(List<Person> people)
        {
            Console.WriteLine("=== Expired Members ===");

            foreach (var p in people)
            {
                if (p.EndDate <= DateTime.Now)
                {
                    Console.WriteLine(p.Name + " | Expired");
                }
            }
        }
    }
//کلاسی که تمام ویرایش در ان انحام میشود



    class Program
    {


        static void Main(string[] args)
        {
          //////////////////////////// 3 دیتا بیس اصلی پروژه//////////////////////////// 
            string database_member = @"C:\ali_kamari2\ali_kamari2\database.txt";
            string database_coach = @"C:\ali_kamari2\ali_kamari2\database_coach.txt";
            string database_vip=@"C:\ali_kamari2\ali_kamari2\database_vip.txt";
           //////////////////////////// 3 دیتا بیس اصلی پروژه////////////////////////////
           ///////////////////////////اعتبار سنجی وجود فایل////////////////////////////
            if (File.Exists(database_member))
            {
                Console.WriteLine("file already exists!");

            }
            else
            {
                Console.WriteLine("file don't exists!");
                File.WriteAllText(database_member, "its new file" + Environment.NewLine);
                Console.WriteLine("file is crteate!");
            }

            if (File.Exists(database_coach))
            {
                Console.WriteLine("file already exists!");

            }
            else
            {
                Console.WriteLine("file don't exists!");
                File.WriteAllText(database_coach, "its new file" + Environment.NewLine);
                Console.WriteLine("file is create!");
            }
            if (File.Exists(database_vip))
            {
                Console.WriteLine("file already exists!");

            }
            else
            {
                Console.WriteLine("file don't exists!");
                File.WriteAllText(database_vip, "its new file" + Environment.NewLine);
                Console.WriteLine("file is create!");
            }
            ///////////////////////////اعتبار سنجی وجود فایل////////////////////////////
            //////////////محاسبه تعداد خط دیتا بیس که موجب پیدا کردن تعداد کاربران دیتا بیس میشه////////
            int lineCount = File.ReadAllLines(database_member).Length;
            int lineCount2 = File.ReadAllLines(database_coach).Length;
            int lineCount3 = File.ReadAllLines(database_vip).Length;
            ///////////محاسبه تعداد خط دیتا بیس که موجب پیدا کردن تعداد کاربران دیتا بیس میشه//////////
            ///////////////////////////خواندن متن و انقال دادن ان به لیست/////////////////
            var lines = File.ReadAllLines(database_member).ToList();
            var lines2 = File.ReadAllLines(database_coach).ToList();
            var lines3 = File.ReadAllLines(database_vip).ToList();
            ///////////////////////////خواندن متن و انقال دادن ان به لیست/////////////////
            //////لیست درست کردن person برای دسترسی به محتوا///////////////////////////
            List<Person> people = new List<Person>();
            //////لیست درست کردن person برای دسترسی به محتوا///////////////////////////
            ///////////////////////////این کد از فایل ما که از هرخط فایل که یک کاربره یک ارایه درست میکنه  ان هارا در رم نگه میدارد1////////////////////////////
            foreach (var line in File.ReadAllLines(database_member))
            {
                member newMember = new member();
                newMember.Name = line.Split(' ')[0].Replace("name|", ""); 
                newMember.Id = line.Split(' ')[1].Replace("identity|", "");
                newMember.PhoneNumber = line.Split(' ')[2].Replace("telephone|", "");
                people.Add(newMember);
            }
            foreach (var line in File.ReadAllLines(database_coach))
            {
                member newMember = new member();
                newMember.Name = line.Split(' ')[0].Replace("name|", ""); 
                newMember.Id = line.Split(' ')[1].Replace("identity|", "");
                newMember.PhoneNumber = line.Split(' ')[2].Replace("telephone|", "");
                people.Add(newMember);
            }
            foreach (var line in File.ReadAllLines(database_vip))
            {
                member newMember = new member();
                newMember.Name = line.Split(' ')[0].Replace("name|", ""); 
                newMember.Id = line.Split(' ')[1].Replace("identity|", "");
                newMember.PhoneNumber = line.Split(' ')[2].Replace("telephone|", "");
                people.Add(newMember);
            }
///////////////////////////این کد از فایل ما که از هرخط فایل که یک کاربره یک ارایه درست میکنه  ان هارا در رم نگه میدارد1////////////////////////////


    Console.WriteLine("1=add a member");
    Console.WriteLine("2=delete a member ");
    Console.WriteLine("3=edit a member ");
    Console.WriteLine("4=show a member ");
    Console.WriteLine("5=add a coach");
    Console.WriteLine("6=delete a coach ");
    Console.WriteLine("7=edit a coach ");
    Console.WriteLine("8=show a coach ");
    Console.WriteLine("9=add a vip member");
    Console.WriteLine("10=delete a vip member ");
    Console.WriteLine("11=edit a vip member ");
    Console.WriteLine("12=show a vip member");
    Console.WriteLine("13=Income");
    Console.WriteLine("14=count of vip");
    Console.WriteLine("15=buy subscription");
    Console.WriteLine("16=extended");
    Console.WriteLine("17=show subscription info");
    Console.WriteLine("18=show active members");
    Console.WriteLine("19=show expired members");
    Console.WriteLine("20=exit a program");
    int choice = int.Parse(Console.ReadLine());



    switch (choice)
    {
        case 1:
            modifier.AddPerson(people, database_member);
            break;

        case 2:
            modifier.deletePerson(database_member, lines);


            break;
        case 3:
            modifier.editPerson(database_member, lines);


            break;
        ///فایل رو خط به خط میخونه بعد حاپش میکنه
        case 4:
            Console.WriteLine(string.Join("\n", File.ReadAllLines(database_member)));

            break;
        case 5:
            modifier.AddPerson(people, database_coach);

            break;
        case 6:
            modifier.deletePerson(database_coach, lines2);
            break;
        case 7:
            modifier.editPerson(database_coach, lines2);

            break;

        ///فایل رو خط به خط میخونه بعد حاپش میکنه
        case 8:
            Console.WriteLine(string.Join("\n", File.ReadAllLines(database_coach)));
            break;
        case 9:
            modifier.AddPerson(people, database_vip);
            break;
        case 10:
            modifier.deletePerson(database_vip, lines3);
            break;
        case 11:
            modifier.editPerson(database_vip, lines3);
            break;
        case 12:
            Console.WriteLine(string.Join("\n", File.ReadAllLines(database_vip)));
            break;
        case 13:
            // بدلیل virtual و over بودذن نتواستیم استاتیک تعریف کنیم مجبور به ساخت کلاس شدیم
            vip_member vipMember = new vip_member();
            normal_member normalMember = new normal_member();
            coach COACH = new coach();
            // از طریق تعداد خط های 
            int result = vipMember.salary(lineCount3) + normalMember.salary(lineCount) + COACH.salary(lineCount2);
            Console.WriteLine(result);
            break;
        case 14: //تعداد خط های ممبر vip
            lineCount3 = File.ReadAllLines(database_vip).Length;
            Console.Write(lineCount3);
            break;
        case 15:
            modifier.BuySub(people,database_member);
            break;

        case 16:
            modifier.extended(people, database_member);
            break;

        case 17:
            modifier.ShowSub(people);
            break;

        case 18:
            modifier.ShowActiveMembers(people);
            break;

        case 19:
            modifier.ShowExpiredMembers(people);
            break;
            default:
                Console.Write("goodbye");
                
            break;



    }



Console.ReadKey();
        }
    }
}