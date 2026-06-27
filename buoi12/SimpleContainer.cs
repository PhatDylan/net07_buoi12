using System.ComponentModel.Design;
using System.Reflection;

class SimpleContainer
{
    // DI - dependency injection
    // thuc hien tinh chat cua DIP 

    // ds service can dang ky
    // Ipayment -> momo
    // Isave data -> luu json
    // key : interface , value implement interface tuong ung

    Dictionary<Type, Type> registers = new Dictionary<Type, Type>();

    // ham dang ky
    public void Register<TService, TImplement>()
    {
        registers[typeof(TService)] = typeof(TImplement); // neu da ton tai thi cap nhat lai
    }

    public TService KhoiTao<TService>()
    {
        return (TService)KhoiTao(typeof(TService));
    }

    // ham khoi tao ko can new => activator
    public object KhoiTao(Type serviceType)
    {
        if (registers.ContainsKey(serviceType))
        {
            Type implementType = registers[serviceType];  // lay ra cac value can khoi tao
            // tach ham - goi ham khoi tao
            return CreateInstance(implementType);

        }
        // chua DI , class cu the tu tao instance
        else if (!serviceType.IsAbstract)
        {
            return CreateInstance(serviceType);
        }
        else
        {
            throw new Exception($"Service chua duoc dang ky");
        }
    }
    // ham khoi tao
    // gia su DI IPayment : Momo
    // momo() , momo(2 param) -> se lay param dau tien
    private object CreateInstance(Type type)
    {
        // lay constructor dau tien (co the chon constructor co nhieu tham so nhat)
        ConstructorInfo constructor = type.GetConstructors()[0];

        // lay danh sach tham so cua constructor
        ParameterInfo[] parameters = constructor.GetParameters();

        // neu ko co tham so thi tao instance luon
        if(parameters.Length == 0)
        {
            return Activator.CreateInstance(type);
        }

        // Neu co tham so , tao instance cua tung tham so roi truyen vao 
        object[] paramValues = new object[parameters.Length];
        for (int i = 0; i < parameters.Length; i++)
        {
            paramValues[i] = KhoiTao(parameters[i].ParameterType);
        }

        return constructor.Invoke(paramValues);
    }
}