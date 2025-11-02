using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace HighPerformanceChart
{
    public class PerformanceChart : Control
    {
        // 数据点集合
        private List<PointF> _dataPoints = new List<PointF>();
        
        // 公开数据点集合的只读属性
        public List<PointF> DataPoints
        {
            get { return _dataPoints; }
        }
        
        // 显示模式
        public enum DisplayMode
        {
            LineChart,
            AreaChart
        }
        
        // 公共属性
        public DisplayMode Mode { get; set; } = DisplayMode.LineChart;
        
        // 曲线样式
        public Color LineColor { get; set; } = Color.Blue;
        public float LineWidth { get; set; } = 2f;
        public DashStyle LineDashStyle { get; set; } = DashStyle.Solid;
        
        // 面积填充
        public Color AreaColor { get; set; } = Color.FromArgb(128, Color.Blue);
        
        // 数据点
        public Color PointColor { get; set; } = Color.Red;
        public float PointSize { get; set; } = 5f;
        public bool ShowPoints { get; set; } = true;
        
        // 坐标轴
        public Color AxisColor { get; set; } = Color.Black;
        public float AxisWidth { get; set; } = 1f;
        public string XAxisTitle { get; set; } = "X轴";
        public string YAxisTitle { get; set; } = "Y轴";
        
        // 网格线
        public Color GridColor { get; set; } = Color.LightGray;
        public float GridWidth { get; set; } = 0.5f;
        public bool ShowGrid { get; set; } = true;
        public DashStyle GridDashStyle { get; set; } = DashStyle.Dot; // 网格线样式
        
        // 图例
        public bool ShowLegend { get; set; } = true;
        public string LegendText { get; set; } = "数据曲线";
        
        // 交互相关
        public bool EnableZoom { get; set; } = true;
        public bool EnablePan { get; set; } = true;
        public bool ShowToolTip { get; set; } = true;
        
        // 缩放限制
        public float MinZoomRatio { get; set; } = 0.1f; // 最小缩放比例（原始范围的10%）
        public float MaxZoomRatio { get; set; } = 10.0f; // 最大缩放比例（原始范围的10倍）
        
        // 内部变量
        private float _xMin = 0f;
        private float _xMax = 100f;
        private float _yMin = 0f;
        private float _yMax = 100f;
        
        // 交互状态
        private bool _isDragging = false;
        private Point _lastMousePosition;
        private PointF _originalAxisRange;
        
        // 数据点工具提示
        private ToolTip _toolTip;
        private int _hoveredPointIndex = -1;
        
        // 性能优化
        private Bitmap? _cachedBitmap;
        private bool _needsRedraw = true;
        
        // 调试信息属性
        public string DebugInfo { get; private set; } = string.Empty;
        
        // 构造函数
        public PerformanceChart()
        {
            // 启用双缓冲以减少闪烁
            SetStyle(ControlStyles.DoubleBuffer | 
                     ControlStyles.AllPaintingInWmPaint | 
                     ControlStyles.UserPaint |
                     ControlStyles.ResizeRedraw, true);
            UpdateStyles();
            
            // 初始化工具提示
            _toolTip = new ToolTip();
            _toolTip.AutoPopDelay = 5000;
            _toolTip.InitialDelay = 100;
            _toolTip.ReshowDelay = 500;
            _toolTip.ShowAlways = true;
            
            // 添加鼠标事件处理
            this.MouseDown += PerformanceChart_MouseDown;
            this.MouseMove += PerformanceChart_MouseMove;
            this.MouseUp += PerformanceChart_MouseUp;
            this.MouseLeave += PerformanceChart_MouseLeave;
            this.MouseWheel += PerformanceChart_MouseWheel;
            
            // 初始化缓存位图
            if (Width > 0 && Height > 0)
                _cachedBitmap = new Bitmap(Width, Height);
        }
        
        // 添加数据点
        public void AddDataPoint(float x, float y)
        {
            AddDataPoint(new PointF(x, y));
        }
        
        // 添加数据点（重载）
        public void AddDataPoint(PointF dataPoint)
        {
            _dataPoints.Add(dataPoint);
            DebugInfo = $"添加数据点: ({dataPoint.X}, {dataPoint.Y})，当前数据点总数: {_dataPoints.Count}\n{DebugInfo}";
            if (DebugInfo.Split('\n').Length > 20) DebugInfo = string.Join('\n', DebugInfo.Split('\n').Take(20));
            
            // 更新坐标轴范围
            UpdateAxisRange();
            
            // 标记需要重绘
            _needsRedraw = true;
            Invalidate();
        }
        
        // 批量添加数据点
        public void AddDataPoints(List<PointF> dataPoints)
        {
            if (dataPoints == null || dataPoints.Count == 0)
                return;
                
            _dataPoints.AddRange(dataPoints);
            
            // 更新坐标轴范围
            UpdateAxisRange();
            
            // 标记需要重绘
            _needsRedraw = true;
            Invalidate();
        }
        
        // 清空数据点
        public void ClearDataPoints()
        {
            _dataPoints.Clear();
            _needsRedraw = true;
            Invalidate();
        }
        
        // 清空一半数据点
        public void ClearHalfDataPoints()
        {
            if (_dataPoints.Count <= 1)
                return;
                
            int halfCount = _dataPoints.Count / 2;
            _dataPoints.RemoveRange(0, halfCount);
            
            // 更新坐标轴范围
            UpdateAxisRange();
            
            _needsRedraw = true;
            Invalidate();
        }
        
        // 更新坐标轴范围
        private void UpdateAxisRange()
        {
            if (_dataPoints.Count == 0)
            {
                return;
            }
                
            _xMin = _dataPoints[0].X;
            _xMax = _dataPoints[0].X;
            _yMin = _dataPoints[0].Y;
            _yMax = _dataPoints[0].Y;
            
            foreach (var point in _dataPoints)
            {
                if (point.X < _xMin) _xMin = point.X;
                if (point.X > _xMax) _xMax = point.X;
                if (point.Y < _yMin) _yMin = point.Y;
                if (point.Y > _yMax) _yMax = point.Y;
            }
            
            // 添加一些边距
            float xRange = _xMax - _xMin;
            float yRange = _yMax - _yMin;
            
            if (xRange == 0) xRange = 1;
            if (yRange == 0) yRange = 1;
            
            _xMin -= xRange * 0.05f;
            _xMax += xRange * 0.05f;
            _yMin -= yRange * 0.05f;
            _yMax += yRange * 0.05f;
            
            // 初始化原始坐标轴范围
            _originalAxisRange = new PointF(_xMin, _xMax);
        }
        
        // 坐标转换：数据坐标 -> 屏幕坐标
        private PointF TransformPoint(PointF dataPoint)
        {
            float xRange = _xMax - _xMin;
            float yRange = _yMax - _yMin;
            
            if (xRange == 0 || yRange == 0)
                return new PointF(25, Height - 25);
                
            float x = 25 + (dataPoint.X - _xMin) * (Width - 50) / xRange;
            float y = Height - 25 - (dataPoint.Y - _yMin) * (Height - 50) / yRange;
            
            // 确保坐标在控件范围内
            x = Math.Max(25, Math.Min(x, Width - 25));
            y = Math.Max(25, Math.Min(y, Height - 25));
            
            return new PointF(x, y);
        }
        
        // 将屏幕坐标转换为数据坐标
        private PointF InverseTransformPoint(PointF screenPoint)
        {
            float xRange = _xMax - _xMin;
            float yRange = _yMax - _yMin;
            
            if (xRange == 0 || yRange == 0)
                return new PointF(0, 0);
                
            float xScale = (Width - 50) / xRange;
            float yScale = (Height - 50) / yRange;
            
            float x = _xMin + (screenPoint.X - 25) / xScale;
            float y = _yMax - (screenPoint.Y - 25) / yScale;
            
            return new PointF(x, y);
        }
        
        // 重写OnPaint方法进行绘制
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            
            if (Width <= 0 || Height <= 0)
            {
                return;
            }
                
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            
            // 如果没有数据点，只绘制坐标轴和网格线
            if (_dataPoints.Count == 0)
            {
                // 绘制网格线
                if (ShowGrid)
                {
                    DrawGrid(g);
                }
                
                // 绘制坐标轴
                DrawAxes(g);
                
                // 绘制图例
                if (ShowLegend)
                {
                    DrawLegend(g);
                }
                
                return;
            }
            
            // 使用缓存位图提高性能
            if (_cachedBitmap == null || _cachedBitmap.Size != this.Size || _needsRedraw)
            {
                if (_cachedBitmap != null)
                    _cachedBitmap.Dispose();
                    
                _cachedBitmap = new Bitmap(Width, Height);
                using (Graphics cacheGraphics = Graphics.FromImage(_cachedBitmap))
                {
                    cacheGraphics.SmoothingMode = SmoothingMode.AntiAlias;
                    
                    // 绘制网格线
                    if (ShowGrid)
                    {
                        DrawGrid(cacheGraphics);
                    }
                    
                    // 绘制坐标轴
                    DrawAxes(cacheGraphics);
                    
                    // 绘制数据曲线
                    DrawData(cacheGraphics);
                    
                    // 绘制图例
                    if (ShowLegend)
                    {
                        DrawLegend(cacheGraphics);
                    }
                }
                
                _needsRedraw = false;
            }
            
            // 绘制缓存位图
            g.DrawImage(_cachedBitmap, 0, 0);
            
            // 绘制悬停的数据点
            if (_hoveredPointIndex != -1 && ShowToolTip)
            {
                DrawHoveredPoint(g, _hoveredPointIndex);
            }
        }
        
        // 绘制网格线
        private void DrawGrid(Graphics g)
        {
            using (Pen gridPen = new Pen(GridColor, GridWidth))
            {
                gridPen.DashStyle = GridDashStyle;
                
                // 计算网格线数量
                int xGridLines = 10;
                int yGridLines = 10;
                
                // 绘制垂直网格线
                float xStep = (Width - 50) / xGridLines;
                for (int i = 0; i <= xGridLines; i++)
                {
                    float x = 25 + i * xStep;
                    g.DrawLine(gridPen, x, 25, x, Height - 25);
                }
                
                // 绘制水平网格线
                float yStep = (Height - 50) / yGridLines;
                for (int i = 0; i <= yGridLines; i++)
                {
                    float y = 25 + i * yStep;
                    g.DrawLine(gridPen, 25, y, Width - 25, y);
                }
            }
        }
        
        // 绘制坐标轴
        private void DrawAxes(Graphics g)
        {
            using (Pen axisPen = new Pen(AxisColor, AxisWidth))
            using (Font titleFont = new Font(Font.FontFamily, 10, FontStyle.Bold))
            using (Brush titleBrush = new SolidBrush(AxisColor))
            using (Font labelFont = new Font(Font.FontFamily, 8))
            using (Brush labelBrush = new SolidBrush(AxisColor))
            {
                // 绘制X轴和Y轴
                g.DrawLine(axisPen, 25, 25, 25, Height - 25); // Y轴
                g.DrawLine(axisPen, 25, Height - 25, Width - 25, Height - 25); // X轴
                
                // 绘制坐标轴标题
                // X轴标题
                SizeF xTitleSize = g.MeasureString(XAxisTitle, titleFont);
                g.DrawString(XAxisTitle, titleFont, titleBrush, 
                            Width / 2 - xTitleSize.Width / 2, 
                            Height - 25 + 5);
                
                // Y轴标题（需要旋转）
                g.TranslateTransform(5, Height / 2);
                g.RotateTransform(-90);
                g.DrawString(YAxisTitle, titleFont, titleBrush, 0, 0);
                g.ResetTransform();
                
                // 绘制刻度标签
                // X轴刻度标签
                int xTicks = 10;
                float xTickStep = (_xMax - _xMin) / xTicks;
                for (int i = 0; i <= xTicks; i++)
                {
                    float xValue = _xMin + i * xTickStep;
                    PointF screenPoint = TransformPoint(new PointF(xValue, _yMin));
                    
                    string label = xValue.ToString("F1");
                    SizeF labelSize = g.MeasureString(label, labelFont);
                    
                    g.DrawString(label, labelFont, labelBrush, 
                                screenPoint.X - labelSize.Width / 2, 
                                screenPoint.Y + 5);
                }
                
                // Y轴刻度标签
                int yTicks = 10;
                float yTickStep = (_yMax - _yMin) / yTicks;
                for (int i = 0; i <= yTicks; i++)
                {
                    float yValue = _yMin + i * yTickStep;
                    PointF screenPoint = TransformPoint(new PointF(_xMin, yValue));
                    
                    string label = yValue.ToString("F1");
                    SizeF labelSize = g.MeasureString(label, labelFont);
                    
                    g.DrawString(label, labelFont, labelBrush, 
                                screenPoint.X - labelSize.Width - 5, 
                                screenPoint.Y - labelSize.Height / 2);
                }
            }
        }
        
        // 绘制数据曲线
        private void DrawData(Graphics g)
        {
            // 只获取可见区域内的数据点，提高性能
            PointF[] visibleDataPoints = GetVisibleDataPoints();
            
            int pointCount = visibleDataPoints.Length;
            if (pointCount == 0)
            {
                return;
            }
                
            PointF[] screenPoints = new PointF[pointCount];
            
            // 预计算坐标转换所需的参数，减少重复计算
            float xRange = _xMax - _xMin;
            float yRange = _yMax - _yMin;
            float width = Width - 50;
            float height = Height - 50;
            
            if (xRange == 0 || yRange == 0)
            {
                return;
            }
            
            // 转换可见数据点到屏幕坐标
            for (int i = 0; i < pointCount; i++)
            {
                PointF dataPoint = visibleDataPoints[i];
                float x = 25 + (dataPoint.X - _xMin) * width / xRange;
                float y = Height - 25 - (dataPoint.Y - _yMin) * height / yRange;
                
                // 确保坐标在控件范围内
                x = Math.Max(25, Math.Min(x, Width - 25));
                y = Math.Max(25, Math.Min(y, Height - 25));
                
                screenPoints[i] = new PointF(x, y);
            }
            
            // 绘制面积图
            if (Mode == DisplayMode.AreaChart)
            {
                using (GraphicsPath areaPath = new GraphicsPath())
                {
                    areaPath.AddLines(screenPoints);
                    
                    // 扩展路径到X轴
                    areaPath.AddLine(screenPoints[^1], new PointF(screenPoints[^1].X, Height - 25));
                    areaPath.AddLine(new PointF(screenPoints[^1].X, Height - 25), new PointF(screenPoints[0].X, Height - 25));
                    areaPath.CloseFigure();
                    
                    using (Brush areaBrush = new SolidBrush(AreaColor))
                    {
                        g.FillPath(areaBrush, areaPath);
                    }
                }
            }
            
            // 绘制曲线
            using (Pen linePen = new Pen(LineColor, LineWidth))
            {
                linePen.DashStyle = LineDashStyle;
                g.DrawLines(linePen, screenPoints);
            }
            
            // 绘制数据点
            if (ShowPoints)
            {
                using (Brush pointBrush = new SolidBrush(PointColor))
                {
                    for (int i = 0; i < pointCount; i++)
                    {
                        PointF point = screenPoints[i];
                        g.FillEllipse(pointBrush, point.X - PointSize / 2, point.Y - PointSize / 2, PointSize, PointSize);
                    }
                }
            }
        }
        
        // 绘制悬停的数据点
        private void DrawHoveredPoint(Graphics g, int pointIndex)
        {
            if (pointIndex < 0 || pointIndex >= _dataPoints.Count)
                return;
                
            PointF dataPoint = _dataPoints[pointIndex];
            PointF screenPoint = TransformPoint(dataPoint);
            
            // 绘制高亮的点
            using (Brush highlightBrush = new SolidBrush(Color.Yellow))
            {
                g.FillEllipse(highlightBrush, screenPoint.X - PointSize / 2 - 2, screenPoint.Y - PointSize / 2 - 2, PointSize + 4, PointSize + 4);
            }
            
            // 绘制数据点
            using (Brush pointBrush = new SolidBrush(PointColor))
            {
                g.FillEllipse(pointBrush, screenPoint.X - PointSize / 2, screenPoint.Y - PointSize / 2, PointSize, PointSize);
            }
            
            // 绘制十字线
            using (Pen crossPen = new Pen(Color.Gray, 1))
            {
                crossPen.DashStyle = DashStyle.Dot;
                
                // 水平十字线
                g.DrawLine(crossPen, 25, screenPoint.Y, Width - 25, screenPoint.Y);
                
                // 垂直十字线
                g.DrawLine(crossPen, screenPoint.X, 25, screenPoint.X, Height - 25);
            }
            
            // 显示工具提示
            string toolTipText = string.Format("({0:F1}, {1:F1})\n索引: {2}", dataPoint.X, dataPoint.Y, pointIndex);
            _toolTip.Show(toolTipText, this, new Point((int)screenPoint.X + 10, (int)screenPoint.Y - 30));
        }
        
        // 绘制图例
        private void DrawLegend(Graphics g)
        {
            // 创建图例矩形
            Rectangle legendRect = new Rectangle(Width - 120, 20, 100, 30);
            
            using (Brush legendBrush = new SolidBrush(Color.FromArgb(200, Color.White)))
            using (Pen legendPen = new Pen(AxisColor, 1))
            using (Font legendFont = new Font(Font.FontFamily, 9))
            using (Brush legendTextBrush = new SolidBrush(AxisColor))
            {
                // 绘制背景
                g.FillRectangle(legendBrush, legendRect);
                
                // 绘制边框
                g.DrawRectangle(legendPen, legendRect);
                
                // 绘制图例标记
                if (Mode == DisplayMode.LineChart)
                {
                    using (Pen linePen = new Pen(LineColor, LineWidth))
                    {
                        linePen.DashStyle = LineDashStyle;
                        g.DrawLine(linePen, legendRect.X + 5, legendRect.Y + 15, legendRect.X + 30, legendRect.Y + 15);
                    }
                }
                else
                {
                    using (Brush areaBrush = new SolidBrush(AreaColor))
                    {
                        g.FillRectangle(areaBrush, legendRect.X + 5, legendRect.Y + 10, 25, 10);
                    }
                }
                
                // 绘制图例文本
                g.DrawString(LegendText, legendFont, legendTextBrush, 
                            legendRect.X + 35, legendRect.Y + 8);
            }
        }
        
        // 鼠标按下事件
        private void PerformanceChart_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e == null || e.Button != MouseButtons.Left)
                return;
                
            if (EnablePan)
            {
                _isDragging = true;
                _lastMousePosition = e.Location;
                _originalAxisRange = new PointF(_xMin, _xMax);
            }
        }
        
        // 鼠标移动事件
        private void PerformanceChart_MouseMove(object? sender, MouseEventArgs e)
        {
            if (e == null)
                return;
                
            // 处理平移操作
            if (_isDragging && EnablePan)
            {
                float deltaX = e.Location.X - _lastMousePosition.X;
                float xScale = (Width - 50) / (_xMax - _xMin);
                float xRange = _xMax - _xMin;
                
                // 计算平移的距离（数据坐标）
                float panDistance = -deltaX / xScale;
                
                // 更新坐标轴范围
                _xMin += panDistance;
                _xMax += panDistance;
                
                _lastMousePosition = e.Location;
                _needsRedraw = true;
                Invalidate();
            }
            
            // 处理鼠标悬停显示数据点信息
            if (ShowToolTip && _dataPoints.Count > 0)
            {
                int hoveredIndex = FindNearestPoint(e.Location);
                if (hoveredIndex != _hoveredPointIndex)
                {
                    _hoveredPointIndex = hoveredIndex;
                    Invalidate();
                }
            }
        }
        
        // 鼠标释放事件
        private void PerformanceChart_MouseUp(object? sender, MouseEventArgs e)
        {
            if (e == null || e.Button != MouseButtons.Left)
                return;
                
            _isDragging = false;
        }
        
        // 鼠标离开事件
        private void PerformanceChart_MouseLeave(object? sender, EventArgs e)
        {
            _hoveredPointIndex = -1;
            _toolTip.Hide(this);
            Invalidate();
        }
        
        // 查找最近的数据点
        private int FindNearestPoint(Point mouseLocation)
        {
            if (_dataPoints.Count == 0)
                return -1;
                
            double minDistance = double.MaxValue;
            int nearestIndex = -1;
            
            for (int i = 0; i < _dataPoints.Count; i++)
            {
                PointF screenPoint = TransformPoint(_dataPoints[i]);
                double distance = Math.Sqrt(Math.Pow(mouseLocation.X - screenPoint.X, 2) + 
                                         Math.Pow(mouseLocation.Y - screenPoint.Y, 2));
                
                if (distance < minDistance && distance < 20) // 20像素范围内的点才被认为是悬停
                {
                    minDistance = distance;
                    nearestIndex = i;
                }
            }
            
            return nearestIndex;
        }
        
        // 鼠标滚轮事件（缩放功能）
        private void PerformanceChart_MouseWheel(object? sender, MouseEventArgs e)
        {
            if (e == null || !EnableZoom || _dataPoints.Count == 0)
                return;
                
            // 计算当前缩放比例
            float currentZoomRatio = (_xMax - _xMin) / (_originalAxisRange.Y - _originalAxisRange.X);
            
            // 计算缩放因子
            float zoomFactor = e.Delta > 0 ? 0.9f : 1.1f;
            
            // 计算新的缩放比例
            float newZoomRatio = currentZoomRatio * zoomFactor;
            
            // 限制缩放比例在MinZoomRatio和MaxZoomRatio之间
            if (newZoomRatio < MinZoomRatio || newZoomRatio > MaxZoomRatio)
                return;
                
            // 计算鼠标位置对应的数据坐标
            PointF mouseDataPoint = InverseTransformPoint(new PointF(e.X, e.Y));
            
            // 计算新的坐标轴范围
            float newXRange = (_xMax - _xMin) * zoomFactor;
            float newYRange = (_yMax - _yMin) * zoomFactor;
            
            float newXMin = mouseDataPoint.X - (mouseDataPoint.X - _xMin) * zoomFactor;
            float newXMax = newXMin + newXRange;
            float newYMin = mouseDataPoint.Y - (mouseDataPoint.Y - _yMin) * zoomFactor;
            float newYMax = newYMin + newYRange;
            
            // 更新坐标轴范围
            _xMin = newXMin;
            _xMax = newXMax;
            _yMin = newYMin;
            _yMax = newYMax;
            
            _needsRedraw = true;
            Invalidate();
        }
        
        // 获取可见区域内的数据点
        private PointF[] GetVisibleDataPoints()
        {
            if (_dataPoints.Count == 0)
            {
                return new PointF[0];
            }
                
            float xMin = _xMin;
            float xMax = _xMax;
            
            // 预分配足够大的数组
            PointF[] visiblePoints = new PointF[_dataPoints.Count];
            int index = 0;
            
            // 遍历数据点，只保留可见点
            for (int i = 0; i < _dataPoints.Count; i++)
            {
                PointF p = _dataPoints[i];
                if (p.X >= xMin && p.X <= xMax)
                {
                    visiblePoints[index++] = p;
                }
            }
            
            // 如果所有点都可见，直接返回原数组
            if (index == _dataPoints.Count)
                return visiblePoints;
                
            // 否则，创建一个新数组并复制可见点
            PointF[] result = new PointF[index];
            Array.Copy(visiblePoints, result, index);
            
            return result;
        }
        
        // 重写Dispose方法以释放资源
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (_toolTip != null)
            {
                _toolTip.Dispose();
            }
            
            if (_cachedBitmap != null)
            {
                _cachedBitmap.Dispose();
            }
            }
            
            base.Dispose(disposing);
        }
    }
}