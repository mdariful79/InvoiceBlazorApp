using InvoiceBlazorApp.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Reporting.NETCore;

namespace InvoiceBlazorApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ReportController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("invoice/{id}")]
        public async Task<IActionResult> GenerateInvoice(int id)
        {
            var order = await _context.Orders.Include(o => o.OrderDetails)
                .FirstOrDefaultAsync(o => o.Id == id);
            if (order == null)
            {
                return NotFound();
            }
            var localReport = new LocalReport();
            localReport.ReportPath = "Reports/InvoiceReport.rdlc";

            var parameters = new[]
            {
             new ReportParameter("OrderId", order.OrderId),
             new ReportParameter("CustomerName", order.CustomerName),
             new ReportParameter("OrderDate", order.OrderDate.ToShortDateString())
            };
            localReport.SetParameters(parameters);

            var dataSource = new ReportDataSource("OrderDetails", order.OrderDetails);
            localReport.DataSources.Add(dataSource);

            var result = localReport.Render("PDF");
            return File(result, "application/pdf");

        }

    }
}
