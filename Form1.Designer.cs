namespace HighPerformanceChart;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;
    private PerformanceChart performanceChart1;
    private System.Windows.Forms.Timer dataTimer;
    private System.Windows.Forms.Button btnClear;
    private System.Windows.Forms.Button btnToggleMode;
    private System.Windows.Forms.Label lblMode;
    private System.Windows.Forms.Label lblDataCount;
    private System.Windows.Forms.TextBox txtDebugInfo;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        this.performanceChart1 = new HighPerformanceChart.PerformanceChart();
        this.dataTimer = new System.Windows.Forms.Timer(this.components);
        this.btnClear = new System.Windows.Forms.Button();
        this.btnToggleMode = new System.Windows.Forms.Button();
        this.lblMode = new System.Windows.Forms.Label();
        this.lblDataCount = new System.Windows.Forms.Label();
        this.txtDebugInfo = new System.Windows.Forms.TextBox();
        this.SuspendLayout();
        // 
        // performanceChart1
        // 
        this.performanceChart1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
        | System.Windows.Forms.AnchorStyles.Left)
        | System.Windows.Forms.AnchorStyles.Right)));
        this.performanceChart1.AreaColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(0)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
        this.performanceChart1.LegendText = "实时数据"; 
        this.performanceChart1.LineColor = System.Drawing.Color.Blue;
        this.performanceChart1.Location = new System.Drawing.Point(12, 12);
        this.performanceChart1.Name = "performanceChart1";
        this.performanceChart1.Size = new System.Drawing.Size(776, 350);
        this.performanceChart1.TabIndex = 0;
        this.performanceChart1.Text = "performanceChart1";
        this.performanceChart1.YAxisTitle = "数值";
        // 
        // dataTimer
        // 
        this.dataTimer.Interval = 100;
        this.dataTimer.Tick += new System.EventHandler(this.dataTimer_Tick);
        // 
        // btnClear
        // 
        this.btnClear.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
        this.btnClear.Location = new System.Drawing.Point(12, 368);
        this.btnClear.Name = "btnClear";
        this.btnClear.Size = new System.Drawing.Size(75, 23);
        this.btnClear.TabIndex = 1;
        this.btnClear.Text = "清空数据";
        this.btnClear.UseVisualStyleBackColor = true;
        this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
        // 
        // btnToggleMode
        // 
        this.btnToggleMode.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
        this.btnToggleMode.Location = new System.Drawing.Point(93, 368);
        this.btnToggleMode.Name = "btnToggleMode";
        this.btnToggleMode.Size = new System.Drawing.Size(100, 23);
        this.btnToggleMode.TabIndex = 2;
        this.btnToggleMode.Text = "切换显示模式";
        this.btnToggleMode.UseVisualStyleBackColor = true;
        this.btnToggleMode.Click += new System.EventHandler(this.btnToggleMode_Click);
        // 
        // lblMode
        // 
        this.lblMode.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
        this.lblMode.AutoSize = true;
        this.lblMode.Location = new System.Drawing.Point(200, 372);
        this.lblMode.Name = "lblMode";
        this.lblMode.Size = new System.Drawing.Size(71, 15);
        this.lblMode.TabIndex = 3;
        this.lblMode.Text = "显示模式: 曲线";
        // 
        // lblDataCount
        // 
        this.lblDataCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
        this.lblDataCount.AutoSize = true;
        this.lblDataCount.Location = new System.Drawing.Point(280, 372);
        this.lblDataCount.Name = "lblDataCount";
        this.lblDataCount.Size = new System.Drawing.Size(83, 15);
        this.lblDataCount.TabIndex = 4;
        this.lblDataCount.Text = "数据点总数: 0";
        // 
        // txtDebugInfo
        // 
        this.txtDebugInfo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
        this.txtDebugInfo.Location = new System.Drawing.Point(12, 400);
        this.txtDebugInfo.Multiline = true;
        this.txtDebugInfo.Name = "txtDebugInfo";
        this.txtDebugInfo.ReadOnly = true;
        this.txtDebugInfo.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.txtDebugInfo.Size = new System.Drawing.Size(776, 100);
        this.txtDebugInfo.TabIndex = 5;
        this.txtDebugInfo.Text = "调试信息:";
        // 
        // Form1
        // 
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(800, 515);
        this.Controls.Add(this.lblMode);
        this.Controls.Add(this.lblDataCount);
        this.Controls.Add(this.btnToggleMode);
        this.Controls.Add(this.btnClear);
        this.Controls.Add(this.txtDebugInfo);
        this.Controls.Add(this.performanceChart1);
        this.Name = "Form1";
        this.Text = "高性能曲线图演示";
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion
}
