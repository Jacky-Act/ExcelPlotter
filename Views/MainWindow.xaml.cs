using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using ExcelPlotter.Models;
using ExcelPlotter.Services;
using ExcelPlotter.ViewModels;
using ScottPlot;
using Color = ScottPlot.Color;
using Colors = ScottPlot.Colors;

namespace ExcelPlotter.Views
{
    public partial class MainWindow : Window
    {
        private PlotData? _currentData;

        // 悬停提示组件，已添加 ? 声明为可空类型
        private ScottPlot.Plottables.Text? _tooltipText;
        private ScottPlot.Plottables.Marker? _tooltipMarker;

        public MainWindow()
        {
            InitializeComponent();

            var excelService = new ExcelDataService();
            var viewModel = new MainViewModel(excelService);

            viewModel.OnPlotRequested += RenderPlot;
            viewModel.OnClearPlotRequested += ClearPlot;

            this.DataContext = viewModel;

            MainPlot.MouseMove += MainPlot_MouseMove;
        }

        private void RenderPlot(PlotData data)
        {
            _currentData = data;
            MainPlot.Plot.Clear();

            // 1. 遍历绘制多个完全独立的序列
            for (int i = 0; i < data.YDataSeries.Count; i++)
            {
                var scatter = MainPlot.Plot.Add.Scatter(data.XDataSeries[i], data.YDataSeries[i]);
                scatter.MarkerStyle.Size = 4;
            }

            // 2. 初始化悬停提示 UI组件
            _tooltipMarker = MainPlot.Plot.Add.Marker(0, 0, MarkerShape.OpenCircle, 12, ScottPlot.Colors.Red);
            _tooltipMarker.MarkerStyle.LineWidth = 2;
            _tooltipMarker.IsVisible = false;

            _tooltipText = MainPlot.Plot.Add.Text("", 0, 0);
            _tooltipText.LabelFontSize = 14;
            _tooltipText.LabelBold = true;
            _tooltipText.LabelFontColor = ScottPlot.Colors.Black;
            _tooltipText.LabelBackgroundColor = ScottPlot.Colors.Yellow.WithAlpha(0.8);
            _tooltipText.IsVisible = false;

            // 3. 去掉了最大边界限制规则，现在可以随意缩放
            MainPlot.Plot.Axes.AutoScale();

            MainPlot.Refresh();
        }

        private void ClearPlot()
        {
            _currentData = null;
            MainPlot.Plot.Clear();
            MainPlot.Refresh();
        }

        /// <summary>
        /// 获取当前窗口的 DPI 缩放比例因子（解决高分辨率/缩放屏幕下鼠标悬停偏移问题）
        /// </summary>
        private static (double scaleX, double scaleY) GetDpiScale(Visual visual)
        {
            var source = PresentationSource.FromVisual(visual);
            if (source?.CompositionTarget != null)
            {
                return (source.CompositionTarget.TransformToDevice.M11, source.CompositionTarget.TransformToDevice.M22);
            }
            return (1.0, 1.0);
        }

        private void MainPlot_MouseMove(object sender, MouseEventArgs e)
        {
            if (_currentData == null || _currentData.YDataSeries.Count == 0 || _tooltipMarker == null || _tooltipText == null) return;

            // 获取系统的 DPI 缩放比例
            (double scaleX, double scaleY) = GetDpiScale(this);

            // 获取逻辑坐标，并乘以缩放比例转换为真实的物理像素
            var position = e.GetPosition(MainPlot);
            float scaledPixelX = (float)(position.X * scaleX);
            float scaledPixelY = (float)(position.Y * scaleY);

            // 将物理像素转换为图表内的数据坐标
            Pixel mousePixel = new Pixel(scaledPixelX, scaledPixelY);
            Coordinates mouseLocation = MainPlot.Plot.GetCoordinates(mousePixel);

            // 获取当前视图的跨度，用于距离归一化
            var limits = MainPlot.Plot.Axes.GetLimits();
            double xSpan = limits.XRange.Span == 0 ? 1 : limits.XRange.Span;
            double ySpan = limits.YRange.Span == 0 ? 1 : limits.YRange.Span;

            double minDistance = double.MaxValue;
            int closestIndex = -1;
            int closestSeriesIndex = -1;

            // 使用 2D 归一化视觉距离算法寻找最近点
            for (int j = 0; j < _currentData.YDataSeries.Count; j++)
            {
                // 注意：这里长度要用当前段的XDataSeries[j].Length
                for (int i = 0; i < _currentData.XDataSeries[j].Length; i++)
                {
                    double x = _currentData.XDataSeries[j][i];
                    double y = _currentData.YDataSeries[j][i];

                    double dx = (x - mouseLocation.X) / xSpan;
                    double dy = (y - mouseLocation.Y) / ySpan;
                    double dist = dx * dx + dy * dy;

                    if (dist < minDistance)
                    {
                        minDistance = dist;
                        closestIndex = i;
                        closestSeriesIndex = j;
                    }
                }
            }

            if (closestIndex >= 0 && minDistance < 0.001)
            {
                // 取数据也要带上正确的段索引
                double targetX = _currentData.XDataSeries[closestSeriesIndex][closestIndex];
                double targetY = _currentData.YDataSeries[closestSeriesIndex][closestIndex];

                _tooltipMarker.Location = new Coordinates(targetX, targetY);
                _tooltipMarker.IsVisible = true;

                _tooltipText.Location = new Coordinates(targetX, targetY);
                _tooltipText.LabelText = $" X: {targetX:F3}\n Y: {targetY:F3}";
                _tooltipText.LabelAlignment = Alignment.LowerLeft;
                _tooltipText.IsVisible = true;

                MainPlot.Refresh();
            }
            else
            {
                HideTooltip();
            }
        }

        private void HideTooltip()
        {
            if (_tooltipMarker != null && _tooltipText != null && _tooltipMarker.IsVisible)
            {
                _tooltipMarker.IsVisible = false;
                _tooltipText.IsVisible = false;
                MainPlot.Refresh();
            }
        }
    }
}