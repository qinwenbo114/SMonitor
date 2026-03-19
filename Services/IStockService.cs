using SMonitor.Models;

namespace SMonitor.Services;

/// <summary>
/// 股票数据服务接口
/// </summary>
public interface IStockService
{
    /// <summary>
    /// 获取股票实时数据
    /// </summary>
    /// <param name="stockCode">股票代码</param>
    /// <returns>股票数据</returns>
    Task<Stock?> GetStockDataAsync(string stockCode);
}
