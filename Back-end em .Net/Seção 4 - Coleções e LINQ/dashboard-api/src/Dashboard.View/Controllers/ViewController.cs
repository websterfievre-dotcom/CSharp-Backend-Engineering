using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using Dashboard.View.DTO;
using System.Globalization;

namespace Dashboard.View.Controllers;

[ApiController]
[Route("/")]
public class ViewController : Controller
{
    private readonly HttpClient _client;
    public ViewController(HttpClient client)
    {
        _client = client;
    }

   [HttpGet]
   public async Task<ActionResult> Index()
   {
        try
        {
            ApiInfoDTO resultApiInfo = await GetApiInfo();

            ViewBag.invoiceQuant = resultApiInfo.invoiceQuant;
            ViewBag.customerQuant = resultApiInfo.customerQuant;
            ViewBag.productQuant = resultApiInfo.productQuant;
        }
        catch(Exception)
        {
            ViewBag.invoiceQuant = -1;
            ViewBag.customerQuant = -1;
            ViewBag.productQuant = -1;
        }
        
        try
        {
            List<ApiSalesPayment> salesPayment = await GetSalesByPayment();
            string labelPayment = "";
            foreach(var item in salesPayment) {
                labelPayment += "\"" + item.paymentType + "\",";
            }
            ViewBag.salesPayment = salesPayment;
            ViewBag.salesPaymentLabel = labelPayment;
        }
        catch(Exception)
        {
            ViewBag.salesPayment = new List<object> { new { value = 0} };
            ViewBag.salesPaymentLabel = "No Info";
        }

        try
        {
            List<ApiSalesCategory> salesCategory = await GetSalesByCategory();
            string labelCategory = "";
            foreach(var item in salesCategory) {
                labelCategory += "\"" + item.category + "\",";
            }
            ViewBag.salesCategory = salesCategory;
            ViewBag.salesCategoryLabel = labelCategory;
        }
        catch(Exception)
        {
            ViewBag.salesCategory =  new List<object> { new { value = 0} };
            ViewBag.salesCategoryLabel = "No Info";
        }

        try
        {
            List<ApiSalesMonth> salesMonth = await GetSalesByMonth();
            string labelMonth= "";
            foreach(var item in salesMonth) {
                var yearMonth = item.month.Split("-");

                labelMonth += "\"" + CultureInfo.CurrentCulture.DateTimeFormat.GetAbbreviatedMonthName(int.Parse(yearMonth[1]))+"/"+yearMonth[0] + "\",";
            }
            ViewBag.salesMonth = salesMonth;
            ViewBag.salesMonthLabel = labelMonth;
        }
        catch(Exception)
        {
            ViewBag.salesMonth =  new List<object> { new { value = 0} };
            ViewBag.salesMonthLabel = "No Info";
        }

        return View();
   }

   public async Task<ApiInfoDTO> GetApiInfo()
   {
        var requestMessage = new HttpRequestMessage(HttpMethod.Get, $"http://localhost:5000/dashboard/info");
        requestMessage.Headers.Add("Accept", "application/json");
        requestMessage.Headers.Add("User-Agent", "aspnet-user-agent");
        var response = await _client.SendAsync(requestMessage);

        var result = await response.Content.ReadFromJsonAsync<ApiInfoDTO>();
        return result;
   }

    public async Task<List<ApiSalesPayment>> GetSalesByPayment()
   {
        var requestMessage = new HttpRequestMessage(HttpMethod.Get, $"http://localhost:5000/dashboard/sales/payment");
        requestMessage.Headers.Add("Accept", "application/json");
        requestMessage.Headers.Add("User-Agent", "aspnet-user-agent");
        var response = await _client.SendAsync(requestMessage);

        var result = await response.Content.ReadFromJsonAsync<List<ApiSalesPayment>>();
        return result;
   }

   public async Task<List<ApiSalesCategory>> GetSalesByCategory()
   {
        var requestMessage = new HttpRequestMessage(HttpMethod.Get, $"http://localhost:5000/dashboard/sales/category");
        requestMessage.Headers.Add("Accept", "application/json");
        requestMessage.Headers.Add("User-Agent", "aspnet-user-agent");
        var response = await _client.SendAsync(requestMessage);

        var result = await response.Content.ReadFromJsonAsync<List<ApiSalesCategory>>();
        return result;
   }

    public async Task<List<ApiSalesMonth>> GetSalesByMonth()
   {
        var requestMessage = new HttpRequestMessage(HttpMethod.Get, $"http://localhost:5000/dashboard/sales/month");
        requestMessage.Headers.Add("Accept", "application/json");
        requestMessage.Headers.Add("User-Agent", "aspnet-user-agent");
        var response = await _client.SendAsync(requestMessage);

        var result = await response.Content.ReadFromJsonAsync<List<ApiSalesMonth>>();
        return result;
   }

}
