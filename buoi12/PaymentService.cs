// interface payment
interface IPaymentService
{
    void Payment();
}


// paypal
class PaypalPayment : IPaymentService
{
    public void Payment()
    {
        Console.WriteLine("Thanh toan qua Paypal");
    }
}


// momo
class MomoPayment : IPaymentService
{
    public void Payment()
    {
        Console.WriteLine("Thanh toan qua Momo");
    }
}

class StudentCybersoft
{
    public string Ten {get; set;}

    // thanh toan hoc phi bang momo/paypal tuy 

    readonly public IPaymentService _paymentService;

    // readonly : gan gia tri 1 lan duy nhat , thuong se dc gan trong constructor, ko dc gan lai 

    public StudentCybersoft(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    public void Pay()
    {
        Console.WriteLine($"{Ten} - da thanh toan");
        _paymentService.Payment();
    }
}