namespace Dashboard.API.Test.Test;

public class ApiInfoDTO
{
    public int invoiceQuant { get; set; }
    public int customerQuant { get; set; }
    public int productQuant { get; set; }
}

public class ApiSalesPayment
{
    public string? paymentType { get; set; }
    public double value { get; set; }
}

public class ApiSalesCategory
{
    public string? category { get; set; }
    public double value { get; set; }
}

public class ApiSalesMonth
{
    public string? month { get; set; }
    public double value { get; set; }
}