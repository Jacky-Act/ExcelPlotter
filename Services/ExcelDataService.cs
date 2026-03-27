using ExcelDataReader;
using ExcelPlotter.Models;
using System.Data;
using System.IO;

namespace ExcelPlotter.Services
{
    public class ExcelDataService : IExcelDataService
    {
        private DataTable? _cachedTable;

        public ExcelDataService()
        {
            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
        }

        public void LoadFileToCache(string filePath)
        {
            using var stream = File.Open(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var reader = ExcelReaderFactory.CreateReader(stream);
            var result = reader.AsDataSet();

            if (result.Tables.Count > 0)
            {
                _cachedTable = result.Tables[0];
            }
        }

        public List<ExcelColumnInfo> GetHeadersFromCache(int headerRowIndex)
        {
            var headers = new List<ExcelColumnInfo>();

            // DataTable索引从0开始，行号减1
            if (_cachedTable == null || headerRowIndex < 1 || headerRowIndex > _cachedTable.Rows.Count)
                return headers;

            var row = _cachedTable.Rows[headerRowIndex - 1];

            for (int i = 0; i < _cachedTable.Columns.Count; i++)
            {
                var val = row[i]?.ToString();
                if (!string.IsNullOrWhiteSpace(val))
                {
                    headers.Add(new ExcelColumnInfo
                    {
                        ColumnName = val,
                        ColumnIndex = i,
                        // 如果是第一列（索引0），则不可选
                        IsSelectable = (i != 0)
                    });
                }
            }
            return headers;
        }

        public PlotData ExtractChartDataFromCache(int targetColumnIndex, int startRowIndex)
        {
            var plotData = new PlotData();

            if (_cachedTable == null || startRowIndex < 1)
                return plotData;

            var currentX = new List<double>();
            var currentY = new List<double>();

            for (int i = startRowIndex - 1; i < _cachedTable.Rows.Count; i++)
            {
                var row = _cachedTable.Rows[i];
                var xStr = row[0]?.ToString();
                var yStr = row[targetColumnIndex]?.ToString();

                // 核心判断：如果X和Y都是空，说明我们遇到了一条“空白分隔行”
                bool isRowEmpty = string.IsNullOrWhiteSpace(xStr) && string.IsNullOrWhiteSpace(yStr);

                if (isRowEmpty)
                {
                    // 遇到空行，如果当前列表里有攒下的数据，就把它打包存入Series中，开启下一段
                    if (currentX.Count > 0)
                    {
                        plotData.XDataSeries.Add(currentX.ToArray());
                        plotData.YDataSeries.Add(currentY.ToArray());
                        currentX = new List<double>();
                        currentY = new List<double>();
                    }
                    continue; // 跳过空行
                }

                // 如果是有数据的行，解析并添加到当前段中
                if (double.TryParse(xStr, out double xVal) && double.TryParse(yStr, out double yVal))
                {
                    currentX.Add(xVal);
                    currentY.Add(yVal);
                }
            }

            // 循环结束后，别忘了把最后一段数据打包存入
            if (currentX.Count > 0)
            {
                plotData.XDataSeries.Add(currentX.ToArray());
                plotData.YDataSeries.Add(currentY.ToArray());
            }

            return plotData;
        }
    }
}