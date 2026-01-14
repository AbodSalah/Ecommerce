using DataEntity.ViewModels; 
using System.Threading.Tasks;

namespace ProjectBase.Services.IServices 
{
   
    public interface IReportService
    {
        Task<SalesReportViewModel> GetSalesReportAsync(SalesFilterParameters filters);
    }
}