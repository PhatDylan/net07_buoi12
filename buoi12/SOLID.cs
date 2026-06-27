class Solid
{



   //
   // new order 
   // order.CreateOrder()
   // Facade Pattern
   // tao ra cong chung(){}
   // order, payment, ton kho, shipping
   ///
   /// 
   /// 
   ///  
}

// order - xu li don hang
// payment 
// ton kho
// giao hang
// thong bao 
// tich diem 

//
public class OrderService
{
    public void CreateOrder()
    {
        
    }
}

public class PaymentService
{
    
}

public class UpdateInventory
{
    
}

public class ShippingService
{
    
}

public class NotificationService
{
    
}

public class PointService
{
    
}

// S: single responsibility principle (SRP) - Nguyen tac chiu trach nhiem don le

interface IGuiThongBao
{
    // gui mail
    void Gui();
    // gui zalo
}
// O: Open/Closed Principle (OCP) - Nguyen tac mo/dong
/*
    Dong : dong code cu / class / function da dung, module da deploy. han che thay doi truc tiep khi co yeu cau moi 


    Mo: ke thua , implement , override de mo rong them
*/ 

// L: Liskov Substitution Principle (LSP) - Nguyen tac thay the Liskov 
/*
- Dieu nay co nghia la khi 1 lop con ke thua tu 1 lop cha, no phai duy tri dc cac hanh vi va chuc nang cua lop cha
*/

abstract class Bird
{
    public string Ten {get; set;}
  
}

interface IFly
{
    public void Fly();
}
// chim se
class ChimSe : Bird, IFly
{

    public void Fly()
    {
        Console.WriteLine("ChimSe bay cao");
    }
}

class ChimCanhCut : Bird, IFly
{
    public void Fly()
    {
        Console.WriteLine("ChimCanhCut bay thap");
    }
}

// I: => huong ve tach interface
// phan tach interface thanh nhieu cai hon, ko don qua nhieu method vao trong 1 interface
// 1 class ko nen bi phu thuoc vao nhung interface ma no ko dung den => giam su phu thuoc 

interface IPrinter
{
    void Photo();

    void Scan();

    void PhotoColor();

}

public class MayIn1990 : IPrinter
{
    public void Photo()
    {
        Console.WriteLine("Photo copy");
    }

    public void PhotoColor()
    {
        // may cu ko photo dc
        Console.WriteLine("Photo mau");
    }

    public void Scan()
    {

        throw new NotImplementedException();
    }
    
}


// D: Dependency Inversion Principle (DIP) - Nguyen tac dao nguoc su phu thuoc
// cac module cap cao ko nen phu thuoc truc tiep vao module cap thap 

// cap cao se la phan dieu phoi , xu li logic tong the
// cap thap se thuc thi cu the
// loi ich : de dang mo rong : muon them loai moi chi can implement interface, ko can sua code cu
// de test, giam phu thuoc vao , de bao tri ,
// 

// => interface , abstract class

// Design principle (ex: SOLID) : nguyen tac thiet ke -> chi la nguyen tac, chi dan cach thiet ke
// Design pattern: mau thiet ke, giai phap cu the, duoc cong nhan va ung dung vao cac van de pho bien trong thiet ke phan mem

// SOLID: nguyen tac thiet ke - ko phai la design pattern 
// design pattern : ap dung cac nguyen tac vao giai quyet tinh huong cu the 
// DIP va DI:
// DIP : la nguyen li 
// DI  : la cach thuc thi nguyen li
class SaveDataService
{
    public SaveDataService(string text)
    {
        
    }
    
    // save
    public void SaveData(List<Student> students)
    {
        // luu json
        Console.WriteLine("Luu json thanh cong");
    }
}

class QLHocVien  // class cap cao
{
    public List<Student> lst = new List<Student>();

    public SaveDataService _saveDataService;

    // ap dung DIP
    public QLHocVien(SaveDataService saveDataService)
    {
        _saveDataService = saveDataService;
    }
    // khoi tao nhu de SaveDataService(class cap thap) ko bi loi phu thuoc vao class QLHocVien(class cap cao)

    // luu

    // SaveDataService ser = new SaveDataService(); // khoi tao nhu nay bi loi phu thuoc vao class QLHocVien(class cap cao) => vi neu class cap thap thay doi => class cap cao bi loi theo => phu thuoc vao class cap thap => ko tot
    // ham goi chuc nang luu
    public void LuuThongTin()
    {
        _saveDataService.SaveData(lst);
    }
}