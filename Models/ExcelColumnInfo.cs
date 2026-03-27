namespace ExcelPlotter.Models
{
    public class ExcelColumnInfo
    {
        public string ColumnName { get; set; } = string.Empty;
        public int ColumnIndex { get; set; }

        /// <summary>
        /// 是否可选（用于将第一列X轴置灰）
        /// </summary>
        public bool IsSelectable { get; set; } = true;
    }
}