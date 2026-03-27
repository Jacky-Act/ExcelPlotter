namespace ExcelPlotter.Models
{
    public class PlotData
    {
        // 存储多组独立的X轴数据
        public List<double[]> XDataSeries { get; set; } = new();

        // 存储多组独立的Y轴数据
        public List<double[]> YDataSeries { get; set; } = new();
    }
}