
/*
//SRP
public class Order
{
    public string ProductName { get; set; }
    public int Quantity { get; set; }
    public double Price { get; set; }
}

public class PriceCalculator
{
    public double CalculateTotalPrice(Order order)
    {
        if (order == null) throw new ArgumentNullException(nameof(order));
        return order.Quantity * order.Price * 0.9; 
    }
}

public class PaymentProcessor
{
    public void ProcessPayment(string paymentDetails)
    {
        Console.WriteLine("Payment processed using: " + paymentDetails);
    }
}

public class EmailNotifier
{
    public void SendConfirmationEmail(string email)
    {
        Console.WriteLine("Confirmation email sent to: " + email);
    }
}






//OCP
public class Employee
{
    public string Name { get; set; }
    public double BaseSalary { get; set; }
}

public interface ISalaryCalculator
{
    double CalculateSalary(Employee employee);
}

public class PermanentEmployeeSalaryCalculator : ISalaryCalculator
{
    public double CalculateSalary(Employee employee)
    {
        return employee.BaseSalary * 1.2; 
    }
}

public class ContractEmployeeSalaryCalculator : ISalaryCalculator
{
    public double CalculateSalary(Employee employee)
    {
        return employee.BaseSalary * 1.1; 
    }
}

public class InternSalaryCalculator : ISalaryCalculator
{
    public double CalculateSalary(Employee employee)
    {
        return employee.BaseSalary * 0.8; 
    }
}

public class EmployeeSalaryCalculator
{
    private readonly ISalaryCalculator _calculator;

    public EmployeeSalaryCalculator(ISalaryCalculator calculator)
    {
        _calculator = calculator ?? throw new ArgumentNullException(nameof(calculator));
    }

    public double CalculateSalary(Employee employee)
    {
        return _calculator.CalculateSalary(employee);
    }
}





//ISP
public interface IPrint
{
    void Print(string content);
}

public interface IScan
{
    void Scan(string content);
}

public interface IFax
{
    void Fax(string content);
}

public class AllInOnePrinter : IPrint, IScan, IFax
{
    public void Print(string content) => Console.WriteLine("Printing: " + content);
    public void Scan(string content) => Console.WriteLine("Scanning: " + content);
    public void Fax(string content) => Console.WriteLine("Faxing: " + content);
}

public class BasicPrinter : IPrint
{
    public void Print(string content) => Console.WriteLine("Printing: " + content);
}





//DIP
public interface INotificationSender
{
    void Send(string message);
}

public class EmailSender : INotificationSender
{
    public void Send(string message)
    {
        Console.WriteLine("Email sent: " + message);
    }
}

public class SmsSender : INotificationSender
{
    public void Send(string message)
    {
        Console.WriteLine("SMS sent: " + message);
    }
}

public class NotificationService
{
    private readonly IEnumerable<INotificationSender> _senders;

    public NotificationService(IEnumerable<INotificationSender> senders)
    {
        _senders = senders ?? throw new ArgumentNullException(nameof(senders));
    }

    public void SendNotification(string message)
    {
        foreach (var sender in _senders)
        {
            sender.Send(message);
        }
    }
}*/