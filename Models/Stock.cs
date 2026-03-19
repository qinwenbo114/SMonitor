namespace SMonitor.Models;

/// <summary>
/// 股票数据模型
/// </summary>
public class Stock
{
    /// <summary>
    /// 股票代码
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 股票名称
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 当前价格
    /// </summary>
    public decimal CurrentPrice { get; set; }

    /// <summary>
    /// 昨收价
    /// </summary>
    public decimal ClosePrice { get; set; }

    /// <summary>
    /// 涨跌额
    /// </summary>
    public decimal ChangeAmount { get; set; }

    /// <summary>
    /// 涨跌幅百分比
    /// </summary>
    public decimal ChangePercent { get; set; }

    /// <summary>
    /// 最后更新时间
    /// </summary>
    public DateTime UpdateTime { get; set; }

    /// <summary>
    /// 是否为上涨
    /// </summary>
    public bool IsUp => ChangeAmount >= 0;
}
