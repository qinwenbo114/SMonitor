using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using SMonitor.Models;

[assembly: System.Runtime.Versioning.SupportedOSPlatform("windows")]

namespace SMonitor.Services;

/// <summary>
/// 股票数据服务实现 - 使用新浪 API
/// </summary>
public class StockService : IStockService
{
    private readonly HttpClient _httpClient;

    public StockService()
    {
        _httpClient = new HttpClient();
        _httpClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36");
        _httpClient.DefaultRequestHeaders.Add("Referer", "https://finance.sina.com.cn/");
        _httpClient.DefaultRequestHeaders.Add("Accept", "*/*");
        _httpClient.DefaultRequestHeaders.Add("Accept-Encoding", "gzip, deflate");
        _httpClient.DefaultRequestHeaders.Add("Connection", "keep-alive");
    }

    public async Task<Stock?> GetStockDataAsync(string stockCode)
    {
        try
        {
            // 构建股票代码 URL
            string url = BuildStockUrl(stockCode);

            System.Diagnostics.Debug.WriteLine($"[StockService] 请求 URL: {url}");

            var response = await _httpClient.GetAsync(url);
            System.Diagnostics.Debug.WriteLine($"[StockService] 响应状态码：{response.StatusCode}");

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            var bytes = await response.Content.ReadAsByteArrayAsync();
            System.Diagnostics.Debug.WriteLine($"[StockService] 接收到的字节数：{bytes.Length}");
            System.Diagnostics.Debug.WriteLine($"[StockService] 字节预览 (前 50): {string.Join(" ", bytes.Take(50).Select(b => b.ToString("X2")))}");

            string content;
            // 检查是否是 gzip 压缩 (1F 8B 是 gzip 魔数)
            if (bytes.Length >= 2 && bytes[0] == 0x1F && bytes[1] == 0x8B)
            {
                System.Diagnostics.Debug.WriteLine("[StockService] 检测到 gzip 压缩数据，开始解压");
                // 解压 gzip 数据
                using var compressedStream = new MemoryStream(bytes);
                using var gzipStream = new GZipStream(compressedStream, CompressionMode.Decompress);
                using var outputStream = new MemoryStream();
                gzipStream.CopyTo(outputStream);
                var decompressedBytes = outputStream.ToArray();
                System.Diagnostics.Debug.WriteLine($"[StockService] 解压后字节数：{decompressedBytes.Length}");

                // 解压后使用 GBK 解码
                Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
                var gbkEncoding = Encoding.GetEncoding("GBK");
                content = gbkEncoding.GetString(decompressedBytes);
                System.Diagnostics.Debug.WriteLine($"[StockService] 解压并 GBK 解码后的内容：{content}");
            }
            // 检查是否是 "Forbidden" 错误
            else if (bytes.Length >= 9 && Encoding.ASCII.GetString(bytes, 0, 9) == "Forbidden")
            {
                System.Diagnostics.Debug.WriteLine("[StockService] 服务器返回 Forbidden 错误");
                content = "(Forbidden)";
            }
            else
            {
                // 直接显示原始字节，不解码
                System.Diagnostics.Debug.WriteLine($"[StockService] 原始数据: {Encoding.ASCII.GetString(bytes)}");
                content = Encoding.ASCII.GetString(bytes);
            }

            System.Diagnostics.Debug.WriteLine($"[StockService] 最终内容：{content}");

            // 解析返回数据
            return ParseStockData(content, stockCode);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[StockService] 异常：{ex.Message}");
            System.Diagnostics.Debug.WriteLine($"[StockService] 堆栈跟踪：{ex.StackTrace}");
            return null;
        }
    }

    /// <summary>
    /// 构建股票 API URL - 使用新浪 API
    /// 新浪接口：sh=沪市，sz=深市，hk=港股，gb_=美股
    /// </summary>
    private static string BuildStockUrl(string stockCode)
    {
        // 标准化股票代码
        string code = stockCode.ToLower().Trim();

        // 新浪接口直接支持 sh/sz 前缀
        if (code.StartsWith("sh") || code.StartsWith("sz"))
        {
            return $"http://hq.sinajs.cn/list={code}";
        }
        else if (code.StartsWith("hk"))
        {
            // 港股：rt_hk + 代码
            return $"http://hq.sinajs.cn/list=rt_hk{code.Substring(2)}";
        }
        else if (code.StartsWith("gb_"))
        {
            // 美股：gb_ + 代码
            return $"http://hq.sinajs.cn/list={code}";
        }
        else if (code.StartsWith("bj"))
        {
            // 北交所：bj + 代码
            return $"http://hq.sinajs.cn/list={code}";
        }
        else if (code.Length == 6 && code.StartsWith("920"))
        {
            // 北交所股票代码（920xxx，2024年4月起启用）
            // 使用 bj 前缀
            var url = $"http://hq.sinajs.cn/list=bj{code}";
            System.Diagnostics.Debug.WriteLine($"[StockService] 识别为北交所股票 (920), URL: {url}");
            return url;
        }
        else if (code.Length == 6 && (code.StartsWith("8") || code.StartsWith("4") || code.StartsWith("87")))
        {
            // 北交所存量代码（43xxx, 83xxx, 87xxx，新三板代码，可能已切换为920）
            // 使用 bj 前缀
            return $"http://hq.sinajs.cn/list=bj{code}";
        }
        else if (code.Length == 6 && (code.StartsWith("60") || code.StartsWith("688")))
        {
            // 上海证券交易所代码，60主板，688科创板
            // 使用 sh 前缀
            return $"http://hq.sinajs.cn/list=sh{code}";
        }
        else if (code.Length == 6 && (code.StartsWith("00") || code.StartsWith("30")))
        {
            // 深圳证券交易所代码，00主板，30创业板
            // 使用 sz 前缀
            return $"http://hq.sinajs.cn/list=sz{code}";
        }
        else
        {
            // 默认按沪市处理
            return $"http://hq.sinajs.cn/list=sh{code}";
        }
    }

    /// <summary>
    /// 解析股票数据 - 新浪文本格式
    /// 返回格式：var hq_str_xxx="名称，昨收，今开，当前价，最高，最低，买一，卖一，成交量，成交额，..."
    /// </summary>
    private static Stock? ParseStockData(string responseData, string stockCode)
    {
        // 提取引号内的数据
        var match = Regex.Match(responseData, @"""([^""]+)""");
        if (!match.Success)
        {
            return null;
        }

        var parts = match.Groups[1].Value.Split(',');
        if (parts.Length < 10)
        {
            return null;
        }

        var stock = new Stock();

        // 股票名称
        stock.Name = parts[0] ?? "未知";

        // 股票代码（从原始代码提取）
        stock.Code = stockCode.ToUpper();

        // 今开价（parts[1]）
        // 昨收价（parts[2]）
        if (decimal.TryParse(parts[2], out var closePrice))
        {
            stock.ClosePrice = closePrice;
        }

        // 当前价（parts[3]）
        if (decimal.TryParse(parts[3], out var currentPrice))
        {
            stock.CurrentPrice = currentPrice;
        }

        // 计算涨跌额和涨跌幅
        stock.ChangeAmount = stock.CurrentPrice - stock.ClosePrice;

        if (stock.ClosePrice != 0)
        {
            stock.ChangePercent = stock.ChangeAmount / stock.ClosePrice * 100;
        }

        // 更新时间
        stock.UpdateTime = DateTime.Now;

        return stock;
    }
}
