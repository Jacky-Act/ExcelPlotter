using ExcelPlotter.Models;

namespace ExcelPlotter.Services
{
    public interface IExcelDataService
    {
        void LoadFileToCache(string filePath);
        List<ExcelColumnInfo> GetHeadersFromCache(int headerRowIndex);
        PlotData ExtractChartDataFromCache(int targetColumnIndex, int startRowIndex);
    }
}