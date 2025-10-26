using QuocDat.BusinessLogic.DTOs;

namespace QuocDat.BusinessLogic.Interfaces
{
    public interface IReportService
    {
        ReportResultDto GenerateReport(ReportRequestDto request);
        DashboardDto GetDashboardData();
    }
}
