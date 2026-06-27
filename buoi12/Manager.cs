// T : de chu gi cung duuoc nhung khuyen khich de T cho dev khac de hieu

using System.Reflection;

class Manager<T> where T : class
{
    public List<T> lst = new List<T>();

    // add
    // nhan vao tham so la T
    public void Add(T item)
    {
        lst.Add(item);
    }


    // demo nay chi ho tro neu property la kieu base , ko dung dc neu la list, hashset,..
    public void AddByInput()
    {
        // T = student -> thi minh cho nhap du lieu lien quan den Student
        // 
        T item = Activator.CreateInstance<T>(); // khoi tao ra item co kieu la T

        // lay ra ds property cua T de cho nhap du lieu phu hop 
        // student => fullName, className, yob
        // bool => ... tuong tu 
        PropertyInfo[] proplst = typeof(T).GetProperties();
        foreach(PropertyInfo prop in proplst)
        {
            Console.WriteLine($"Nhap {prop.Name}: ");
            string value = Console.ReadLine();
            // int, double,...
            // chuyen doi ve dung type
            var valueConvert = Convert.ChangeType(value, prop.PropertyType);

            // set gia tri cho property hien tai cua item
            prop.SetValue(item, valueConvert);
        }
        // nhap xong property thi them item vao lst
        lst.Add(item);
    }


    // Display
    // public List<T> Display()
    // {
    //     return lst;
    // }
    public void Display()
    {
        Console.WriteLine($"\n=====Danh sach cua cac {typeof(T)}=====\n");
        foreach(T item in lst)
        {
            Console.WriteLine(item.ToString());
        }
    }
}

// tao class Student
class Student 
{
    public string FullName {get; set;}
    public string ClassName {get; set; }
    public int Yob {get; set; }

    public Student()
    {
        
    }

    public Student(string fullName, string className, int yob)
    {
        FullName = fullName;
        ClassName = className;
        Yob = yob;
    }

    public override string ToString()
    {
        return $"Fullname: {FullName} - Class: {ClassName} - Yob: {Yob}";
    }
}
// hoten, lop, nam sinh 

// Book : tensach, tacgia, nam phat hanh

class Book
{
    public string BookName {get; set;}
    public string AuthorName {get; set;}
    public int Year {get; set;}

    public Book()
    {
        
    }

    public Book(string bookName, string authorName, int year)
    {
        BookName = bookName;
        AuthorName = authorName;
        Year = year;
    }

    public override string ToString()
    {
        return $"BookName: {BookName} - Author: {AuthorName} - Year: {Year}";
    }
}


// ke thua, da hinh, truu tuong

// Truu tuong : quy dinh khung, an di chi tiet, cu the class con se trien khai

// Ke thua : class con nhan tat ca (public, protected,...) tu class cha hoac interface da dinh nghia
  // ke thua giup thuc hien hoa truu tuong 

// Da hinh : 
    // ke thua + abstract class / virtual / override => 1 phuong thuc co nhieu cach the hien khac nhau 


