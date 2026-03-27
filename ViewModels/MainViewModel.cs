using System;
using System.Collections.ObjectModel;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using ExcelPlotter.Models;
using ExcelPlotter.Services;

namespace ExcelPlotter.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly IExcelDataService _excelService;

        public event Action<PlotData>? OnPlotRequested;
        public event Action? OnClearPlotRequested;

        [ObservableProperty]
        private string _filePath = string.Empty;

        [ObservableProperty]
        private ObservableCollection<ExcelColumnInfo> _availableColumns = new();

        [ObservableProperty]
        private ExcelColumnInfo? _selectedColumn;

        // 表头所在行，默认第4行
        [ObservableProperty]
        private string _headerRow = "4";

        public MainViewModel(IExcelDataService excelService)
        {
            _excelService = excelService;
        }

        partial void OnHeaderRowChanged(string value)
        {
            if (int.TryParse(value, out int rowIndex) && rowIndex > 0 && !string.IsNullOrEmpty(FilePath))
            {
                RefreshHeaders(rowIndex);
                OnClearPlotRequested?.Invoke();
            }
        }

        [RelayCommand]
        private void Import()
        {
            var dialog = new OpenFileDialog { Filter = "Excel Files|*.xlsx;*.xls;*.csv" };
            if (dialog.ShowDialog() == true)
            {
                FilePath = dialog.FileName;
                try
                {
                    _excelService.LoadFileToCache(FilePath);

                    if (int.TryParse(HeaderRow, out int rowIndex))
                    {
                        RefreshHeaders(rowIndex);
                        OnClearPlotRequested?.Invoke();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"读取文件失败: {ex.Message}");
                }
            }
        }

        private void RefreshHeaders(int rowIndex)
        {
            var headers = _excelService.GetHeadersFromCache(rowIndex);
            AvailableColumns = new ObservableCollection<ExcelColumnInfo>(headers);

            foreach (var item in AvailableColumns)
            {
                if (item.IsSelectable)
                {
                    SelectedColumn = item;
                    break;
                }
            }
        }

        [RelayCommand]
        private void Plot()
        {
            if (string.IsNullOrEmpty(FilePath) || SelectedColumn == null) return;

            if (!int.TryParse(HeaderRow, out int headerRowIndex) || headerRowIndex < 1)
            {
                MessageBox.Show("表头行号必须是大于0的整数。");
                return;
            }

            // 数据起始行固定为表头所在行的下一行
            int startRowIndex = headerRowIndex + 1;

            var plotData = _excelService.ExtractChartDataFromCache(SelectedColumn.ColumnIndex, startRowIndex);

            if (plotData.XDataSeries.Count == 0)
            {
                MessageBox.Show("未提取到有效数据。");
                return;
            }

            OnPlotRequested?.Invoke(plotData);
        }
    }
}