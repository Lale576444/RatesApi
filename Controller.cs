using Microsoft.AspNetCore.Mvc;
using System.Xml.Linq;

namespace RatesApi;
[ApiController]
[Route("api/[controller]")]

public class CurrencyController : ControllerBase
{
    private readonly HttpClient _httpClient;
    public  CurrencyController(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }
    // hersey ucun

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] string date)
    {
        string url = string.IsNullOrEmpty(date)
            ? "https://www.cbar.az/currencies/latest.xml"
            : $"https://www.cbar.az/currencies/{date}.xml";
        var xml=await _httpClient.GetStringAsync(url);
        var XDoc=XDocument.Parse(xml);
     
        var datevalue = XDoc.Root?.Attribute("Date")?.Value;
        var currencies = XDoc.Descendants("Valute").Select(x => new
            {  
                ValCurs=XDoc.Root?.Attribute("Date")?.Value,
                ValType = x.Parent?.Attribute("Type")?.Value,
                Nominal = x.Element("Nominal")?.Value,
                Code = x.Attribute("Code")?.Value,
                Name = x.Element("Name")?.Value,
                Value = x.Element("Value")?.Value

            }
        ).ToList();


        var result = new
        {
            Date = datevalue,
            Currencies = currencies
        };
        return Ok(result);


    }
    //yalniz code ucun
    [HttpGet("bycode")] 
    public async Task<IActionResult> GetByCode([FromQuery] string code)
    {
        if (string.IsNullOrEmpty(code))
            return BadRequest("Code yaz");

            
        var xDoc = XDocument.Load("https://www.cbar.az/currencies/08.04.2026.xml"); 

       
        var currency = xDoc.Descendants("Valute")
            .Where(x => x.Attribute("Code")?.Value == code)
            .Select(x => new
            {
                ValCurs = xDoc.Root?.Attribute("Date")?.Value,
                ValType = x.Parent?.Attribute("Type")?.Value,  
                Nominal = x.Element("Nominal")?.Value,         
                Code = x.Attribute("Code")?.Value,             
                Name = x.Element("Name")?.Value,             
                Value = x.Element("Value")?.Value      
            })
            .FirstOrDefault(); 

        if (currency == null)
            return NotFound("bele valyuta yoxdur");

        return Ok(currency);
    }
   
   
   
}