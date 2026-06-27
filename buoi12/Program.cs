using System.ComponentModel.Design.Serialization;
using Microsoft.Extensions.DependencyInjection;

class Program
{
    public static void Main(string[] args)
    {
        // khai bao class generic 
        // tao box voi t la string
        Box<string> boxA = new Box<string>();
        boxA.GiaTri = "hello";
        //boxA.GiaTri = 14; // loi vi 14 la so nguyen, ko phai string
        Box<int> boxB = new Box<int>();
        boxB.GiaTri = 4; // GiaTri chi nhan so nguyen

        Box<NhanVien> boxC = new Box<NhanVien>();

        Box<CucGach> boxD = new Box<CucGach>();

        Box<List<NhanVien>> boxE = new Box<List<NhanVien>>();
        Box<object> boxF = new Box<object>();
        // T ko gioi han ve KDL nhan vao 
        // QuanLy<T> where : class
        // ko nhan valuetype
        QuanLy<string> quanLy = new QuanLy<string>();

        QuanLy<NhanVien> quanLy1 = new QuanLy<NhanVien>();

        QuanLy<CucGach> quanLy2= new QuanLy<CucGach>();

        // QuanLyHanhChinh<T> where : INhanVien
        // chi nhan nhung class co implement INhanVien
        //QuanLyHanhChinh<CucGach> qlhc1 = new QuanLyHanhChinh<CucGach>(); // loi vi CucGach ko implement INhanVien
        QuanLyHanhChinh<NVVP> qlhc1 = new QuanLyHanhChinh<NVVP>();

        // Manager<Student>
        Manager<Student> managerStu = new Manager<Student>();
        managerStu.Add(new Student("Nguyen Van An", "Toan cao cap 1", 1990));
        managerStu.Add(new Student("Tran Van Bao", "Toan cao cap 2", 1990));
        managerStu.Add(new Student("Le Thi Be", "Toan cao cap 3", 1990));
        managerStu.Add(new Student("Nguyen Thi An", "Toan cao cap 4", 1990));

        managerStu.AddByInput();
        managerStu.Display();

        // book
        Manager<Book> managerBook = new Manager<Book>();
        managerBook.Add(new Book("Sach giao khoa lop 1", "Bo giao duc", 2000));
        managerBook.Add(new Book("Sach giao khoa lop 2", "Bo giao duc", 2000));
        managerBook.Add(new Book("Sach giao khoa lop 3", "Bo giao duc", 2000));
        managerBook.Add(new Book("Sach giao khoa lop 4", "Bo giao duc", 2000));

        managerBook.AddByInput();
        managerBook.Display();

        // ACTIVATOR
        // su dung tao instance ko dung tu khoa new 
        // khoi tao voi class ko co constructor
        Type tCucGach = typeof(CucGach);
        Console.WriteLine(tCucGach);
        dynamic cucGach1 = Activator.CreateInstance(tCucGach);
        // CucGach cacGach1 = new CucGach(); // cach binh thuong de khoi tao instance
        cucGach1.Ten = "Cuc gach nho mau den";
        Console.WriteLine(cucGach1.Ten);

        

        // khoi tao bang activator cho constructor co tham so
        // dynamic 
        object meoMun = Activator.CreateInstance(typeof(Cat), "Mun");
        Cat cat = (Cat)meoMun;
        cat.Speak();

        object meoTom = Activator.CreateInstance(typeof(Cat), "Tom");
        Cat cat2 = (Cat)meoTom;
        cat2.Speak();

        ChimCanhCut chimCanhCuts = new ChimCanhCut();
        chimCanhCuts.Fly();


        Console.WriteLine("===== Buoi 13 - DIP ======");

        SaveDataService saveDataService = new SaveDataService("");

        QLHocVien qlhv = new QLHocVien(saveDataService);
        qlhv.LuuThongTin();

        // DEMO DIP voi Interface 
        Console.WriteLine("===== DIP voi Interface ======");
    

        // Gia su hoc vien muon thanh toan momo
        //TH1 momo
        IPaymentService momo = new MomoPayment();

        StudentCybersoft sva = new StudentCybersoft(momo);
        sva.Ten = "Nguyen Van A";
        sva.Pay();

        //TH2 paypal
        IPaymentService paypal = new PaypalPayment();
        StudentCybersoft svb = new StudentCybersoft(paypal);
        svb.Ten = "Tran Van B";
        svb.Pay();


        // DI bang tay - SimpleContainer
        SimpleContainer container = new SimpleContainer();
        // dang ky 
        container.Register<IPaymentService, MomoPayment>(); // khi gap cho nao dung IPayment thi -> momo

        StudentCybersoft svc = new StudentCybersoft(container.KhoiTao<IPaymentService>());

        svc.Ten = "Sinh vien CNTT";
        svc.Pay();


        // DI bang thu vien Denpendency Injection
        // ServiceCollection : den tu thu vien moi cai
        var service = new ServiceCollection();
        // dang ky DI
        service.AddScoped<IPaymentService, MomoPayment>();
        service.AddScoped<StudentCybersoft>();
        // Khoi tao moi khi nao
        // AddSingleton : 1 lan duy nhat khi start ung dung
        // AddScoped : khoi tao moi vao moi request , cung phien thi ko tao moi
        // AddTransient : khoi tao moi khi gap, gap o dau la khoi tao o do, cap moi khi dung


        // single : moi quan an co 1 binh nuoc duy nhat, moi khi co khach den thi se dung chung binh nuoc do
        // scoped : moi khach vao quan co 1 ly nuoc rieng, nhung cung 1 khach thi se dung chung ly nuoc do // tra da
        // transient : goi 1 ly nuoc moi : lam moi . VD giong order 1 ly nuoc thi nhan vien se lay ly nuoc moi chu ko phai lay ly nuoc cu o ban dem di do roi lam ly cu do

        // builder provider
        var serProvider = service.BuildServiceProvider();

        // tao thang student cybersoft 
        var studentCybersoft = serProvider.GetService<StudentCybersoft>();
        studentCybersoft.Ten = "Sinh vien hoc IT";
        studentCybersoft.Pay();




    }
}


// Git : quan ly code, phien lam viec o local
// GitHub : quan ly code tren may chu, co the lam viec nhieu nguoi cung 1 luc