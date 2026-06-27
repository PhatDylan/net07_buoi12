// T la 1 type/ KDL bat ki
// 1 class generictype

class Box<T>
{
    // do choi 
    // cuc gach
    public T GiaTri { get; set; }
}

// ql nhan vien : them, hien thi, xoa, ...

// ql task : them task , hine, xoa

interface INhanVien
{
    
}

class NhanVien
{
    
}

class CucGach
{
    public string Ten {get; set;}
}

class Cat
{
    public string Ten {get; set;}
    public Cat(string ten)
    {
        Ten = ten;
    }

    public void Speak()
    {
        Console.WriteLine($"{Ten} keu: meo meo");
    }
}

class NVVP : INhanVien{}

class NVKD : INhanVien{}

class NVSX : INhanVien{}

// bo sung rang buoc cho generic type
class QuanLy<T> where T : class
{
    List<T> list = new List<T>();
}

class QuanLyHanhChinh<T> where T : INhanVien
{
    List<T> list = new List<T>();
}