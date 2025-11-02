namespace HighPerformanceChart;

public partial class Form1 : Form
{
    private Random _random = new Random();
    private float _currentX = 0;
    private int _dataPointCount = 0;
    private const int MaxDataPoints = 100;
    private System.Windows.Forms.Timer? _debugTimer;
    private StreamWriter? _logFile;

    public Form1()
    {
        InitializeComponent();
        
        // 初始化日志文件
        string logPath = Path.Combine(Environment.CurrentDirectory, "log.txt");
        try
        {
            _logFile = new StreamWriter(logPath, true);
            _logFile.WriteLine($"{DateTime.Now}: Form1 initialized");
            
            // 设置窗口可见
            this.Visible = true;
            _logFile.WriteLine($"{DateTime.Now}: Form1 visible");
            
            dataTimer.Start();
            _logFile.WriteLine($"{DateTime.Now}: dataTimer started");
            
            // 初始化调试定时器
            _debugTimer = new System.Windows.Forms.Timer();
            _debugTimer.Interval = 500;
            _debugTimer.Tick += DebugTimer_Tick;
            _debugTimer.Start();
            _logFile.WriteLine($"{DateTime.Now}: _debugTimer started");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"{DateTime.Now}: Failed to initialize log file: {ex.Message}");
        }
    }
    
    private void DebugTimer_Tick(object? sender, EventArgs e)
    {
        try
        {
            txtDebugInfo.Text = "调试信息:\n" + performanceChart1.DebugInfo;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"{DateTime.Now}: Error in DebugTimer_Tick: {ex.Message}");
            if (_logFile != null)
            {
                _logFile.WriteLine($"{DateTime.Now}: Error in DebugTimer_Tick: {ex.Message}");
            }
        }
    }

    private void dataTimer_Tick(object sender, EventArgs e)
    {
        try
        {
            // 生成模拟数据
            float y = _random.Next(0, 100);
            performanceChart1.AddDataPoint(_currentX, y);
            string logMessage = $"{DateTime.Now}: Added data point: X={_currentX}, Y={y}";
            Console.WriteLine(logMessage);
            if (_logFile != null)
            {
                _logFile.WriteLine(logMessage);
            }
            
            _currentX += 1;
            _dataPointCount = performanceChart1.DataPoints.Count;
            lblDataCount.Text = $"数据点总数: {_dataPointCount}";
            logMessage = $"{DateTime.Now}: Data point count: {_dataPointCount}";
            Console.WriteLine(logMessage);
            if (_logFile != null)
            {
                _logFile.WriteLine(logMessage);
            }
            
            // 限制数据点数量，保持性能
            if (_dataPointCount > MaxDataPoints)
            {
                // 保留最近的一半数据点，实现更平滑的过渡效果
                performanceChart1.ClearHalfDataPoints();
                _dataPointCount = performanceChart1.DataPoints.Count;
                logMessage = $"{DateTime.Now}: Cleared half data points, remaining: {_dataPointCount}";
                Console.WriteLine(logMessage);
                if (_logFile != null)
                {
                    _logFile.WriteLine(logMessage);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"{DateTime.Now}: Error in dataTimer_Tick: {ex.Message}");
            if (_logFile != null)
            {
                _logFile.WriteLine($"{DateTime.Now}: Error in dataTimer_Tick: {ex.Message}");
            }
        }
    }
    
    ~Form1()
    {
        try
        {
            if (_logFile != null)
            {
                _logFile.WriteLine($"{DateTime.Now}: Form1 closing");
                _logFile.Close();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"{DateTime.Now}: Failed to close log file: {ex.Message}");
        }
    }

    private void btnClear_Click(object sender, EventArgs e)
    {
        performanceChart1.ClearDataPoints();
        _dataPointCount = 0;
        _currentX = 0;
    }

    private void btnToggleMode_Click(object sender, EventArgs e)
    {
        if (performanceChart1.Mode == PerformanceChart.DisplayMode.LineChart)
        {
            performanceChart1.Mode = PerformanceChart.DisplayMode.AreaChart;
            lblMode.Text = "显示模式: 面积图";
        }
        else
        {
            performanceChart1.Mode = PerformanceChart.DisplayMode.LineChart;
            lblMode.Text = "显示模式: 曲线";
        }
    }
}
