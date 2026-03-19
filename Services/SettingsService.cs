using System.IO;
using Newtonsoft.Json;

namespace SMonitor.Services;

/// <summary>
/// 应用程序设置
/// </summary>
public class AppSettings
{
    /// <summary>
    /// 股票代码
    /// </summary>
    public string StockCode { get; set; } = "sh600519";

    /// <summary>
    /// 窗口左边缘位置
    /// </summary>
    public double WindowLeft { get; set; } = 100;

    /// <summary>
    /// 窗口上边缘位置
    /// </summary>
    public double WindowTop { get; set; } = 100;

    /// <summary>
    /// 窗口宽度
    /// </summary>
    public double WindowWidth { get; set; } = 300;

    /// <summary>
    /// 窗口高度
    /// </summary>
    public double WindowHeight { get; set; } = 100;
}

/// <summary>
/// 设置服务
/// </summary>
public interface ISettingsService
{
    AppSettings Settings { get; }
    void Load();
    void Save();
}

/// <summary>
/// 设置服务实现
/// </summary>
public class SettingsService : ISettingsService
{
    private readonly string _configPath;

    public AppSettings Settings { get; private set; } = new();

    public SettingsService()
    {
        _configPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "SMonitor",
            "settings.json");
    }

    public void Load()
    {
        try
        {
            if (File.Exists(_configPath))
            {
                string json = File.ReadAllText(_configPath);
                Settings = JsonConvert.DeserializeObject<AppSettings>(json) ?? new AppSettings();
            }
        }
        catch (Exception)
        {
            Settings = new AppSettings();
        }
    }

    public void Save()
    {
        try
        {
            string? directory = Path.GetDirectoryName(_configPath);
            if (directory != null && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            string json = JsonConvert.SerializeObject(Settings, Formatting.Indented);
            File.WriteAllText(_configPath, json);
        }
        catch (Exception)
        {
        }
    }
}
