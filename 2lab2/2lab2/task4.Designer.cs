namespace _2lab2 {
  partial class task4 {
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing) {
      if (disposing && (components != null)) {
        components.Dispose();
      }
      base.Dispose(disposing);
    }

    #region Код, автоматически созданный конструктором форм Windows

    private void InitializeComponent() {
      System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
      System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
      System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
      System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
      this.mainMenu = new System.Windows.Forms.MenuStrip();
      this.manageMenu = new System.Windows.Forms.ToolStripMenuItem();
      this.calcMenu = new System.Windows.Forms.ToolStripMenuItem();
      this.stepMenu = new System.Windows.Forms.ToolStripMenuItem();
      this.clearMenu = new System.Windows.Forms.ToolStripMenuItem();
      this.exitMenu = new System.Windows.Forms.ToolStripMenuItem();
      this.inputPanel = new System.Windows.Forms.Panel();
      this.txtFunc = new System.Windows.Forms.TextBox();
      this.lblFunc = new System.Windows.Forms.Label();
      this.txtE = new System.Windows.Forms.TextBox();
      this.lblE = new System.Windows.Forms.Label();
      this.txtB = new System.Windows.Forms.TextBox();
      this.lblB = new System.Windows.Forms.Label();
      this.txtA = new System.Windows.Forms.TextBox();
      this.lblA = new System.Windows.Forms.Label();
      this.lblResult = new System.Windows.Forms.Label();
      this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
      this.mainMenu.SuspendLayout();
      this.inputPanel.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
      this.SuspendLayout();

      this.mainMenu.BackColor = System.Drawing.Color.White;
      this.mainMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.manageMenu});
      this.mainMenu.Location = new System.Drawing.Point(0, 0);
      this.mainMenu.Name = "mainMenu";
      this.mainMenu.Size = new System.Drawing.Size(934, 24);
      this.mainMenu.TabIndex = 0;
      this.mainMenu.Text = "menuStrip1";

      this.manageMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.calcMenu,
            this.stepMenu,
            this.clearMenu,
            this.exitMenu});
      this.manageMenu.Name = "manageMenu";
      this.manageMenu.Size = new System.Drawing.Size(85, 20);
      this.manageMenu.Text = "Управление";

      this.calcMenu.Name = "calcMenu";
      this.calcMenu.Size = new System.Drawing.Size(211, 22);
      this.calcMenu.Text = "Рассчитать сразу";
      this.calcMenu.Click += new System.EventHandler(this.CalcMenu_Click);

      this.stepMenu.Name = "stepMenu";
      this.stepMenu.Size = new System.Drawing.Size(211, 22);
      this.stepMenu.Text = "Шаг вперед (Пошагово)";
      this.stepMenu.Click += new System.EventHandler(this.StepMenu_Click);

      this.clearMenu.Name = "clearMenu";
      this.clearMenu.Size = new System.Drawing.Size(211, 22);
      this.clearMenu.Text = "Очистить";
      this.clearMenu.Click += new System.EventHandler(this.ClearMenu_Click);

      this.exitMenu.Name = "exitMenu";
      this.exitMenu.Size = new System.Drawing.Size(211, 22);
      this.exitMenu.Text = "Выход";
      this.exitMenu.Click += new System.EventHandler(this.ExitMenu_Click);

      this.inputPanel.Controls.Add(this.txtFunc);
      this.inputPanel.Controls.Add(this.lblFunc);
      this.inputPanel.Controls.Add(this.txtE);
      this.inputPanel.Controls.Add(this.lblE);
      this.inputPanel.Controls.Add(this.txtB);
      this.inputPanel.Controls.Add(this.lblB);
      this.inputPanel.Controls.Add(this.txtA);
      this.inputPanel.Controls.Add(this.lblA);
      this.inputPanel.Dock = System.Windows.Forms.DockStyle.Top;
      this.inputPanel.Location = new System.Drawing.Point(0, 24);
      this.inputPanel.Name = "inputPanel";
      this.inputPanel.Size = new System.Drawing.Size(934, 100);
      this.inputPanel.TabIndex = 1;

      this.lblA.AutoSize = true;
      this.lblA.Font = new System.Drawing.Font("Segoe UI", 12F);
      this.lblA.Location = new System.Drawing.Point(20, 45);
      this.lblA.Name = "lblA";
      this.lblA.Size = new System.Drawing.Size(22, 21);
      this.lblA.TabIndex = 0;
      this.lblA.Text = "a:";

      this.txtA.Location = new System.Drawing.Point(45, 45);
      this.txtA.Name = "txtA";
      this.txtA.Size = new System.Drawing.Size(70, 20);
      this.txtA.TabIndex = 1;
      this.txtA.Text = "0";

      this.lblB.AutoSize = true;
      this.lblB.Font = new System.Drawing.Font("Segoe UI", 12F);
      this.lblB.Location = new System.Drawing.Point(130, 45);
      this.lblB.Name = "lblB";
      this.lblB.Size = new System.Drawing.Size(23, 21);
      this.lblB.TabIndex = 2;
      this.lblB.Text = "b:";

      this.txtB.Location = new System.Drawing.Point(155, 45);
      this.txtB.Name = "txtB";
      this.txtB.Size = new System.Drawing.Size(70, 20);
      this.txtB.TabIndex = 3;
      this.txtB.Text = "5";

      this.lblE.AutoSize = true;
      this.lblE.Font = new System.Drawing.Font("Segoe UI", 12F);
      this.lblE.Location = new System.Drawing.Point(240, 45);
      this.lblE.Name = "lblE";
      this.lblE.Size = new System.Drawing.Size(22, 21);
      this.lblE.TabIndex = 4;
      this.lblE.Text = "e:";

      this.txtE.Location = new System.Drawing.Point(265, 45);
      this.txtE.Name = "txtE";
      this.txtE.Size = new System.Drawing.Size(90, 20);
      this.txtE.TabIndex = 5;
      this.txtE.Text = "0,001";

      this.lblFunc.AutoSize = true;
      this.lblFunc.Font = new System.Drawing.Font("Segoe UI", 12F);
      this.lblFunc.Location = new System.Drawing.Point(370, 45);
      this.lblFunc.Name = "lblFunc";
      this.lblFunc.Size = new System.Drawing.Size(36, 21);
      this.lblFunc.TabIndex = 6;
      this.lblFunc.Text = "f(x):";

      this.txtFunc.Location = new System.Drawing.Point(415, 45);
      this.txtFunc.Name = "txtFunc";
      this.txtFunc.Size = new System.Drawing.Size(250, 20);
      this.txtFunc.TabIndex = 7;
      this.txtFunc.Text = "x^2 - 4*x + 3";

      this.lblResult.Dock = System.Windows.Forms.DockStyle.Bottom;
      this.lblResult.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Bold);
      this.lblResult.ForeColor = System.Drawing.Color.DarkGreen;
      this.lblResult.Location = new System.Drawing.Point(0, 531);
      this.lblResult.Name = "lblResult";
      this.lblResult.Padding = new System.Windows.Forms.Padding(10, 5, 0, 0);
      this.lblResult.Size = new System.Drawing.Size(934, 80);
      this.lblResult.TabIndex = 2;
      this.lblResult.Text = "Минимум:\r\nf(x) =\r\nИтераций:";

      chartArea1.AxisX.Crossing = 0D;
      chartArea1.AxisY.Crossing = 0D;
      chartArea1.Name = "Area1";
      this.chart1.ChartAreas.Add(chartArea1);
      this.chart1.Dock = System.Windows.Forms.DockStyle.Fill;
      legend1.Docking = System.Windows.Forms.DataVisualization.Charting.Docking.Top;
      legend1.Name = "legend";
      this.chart1.Legends.Add(legend1);
      this.chart1.Location = new System.Drawing.Point(0, 124);
      this.chart1.Name = "chart1";
      series1.BorderWidth = 3;
      series1.ChartArea = "Area1";
      series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
      series1.Color = System.Drawing.Color.Blue;
      series1.Legend = "legend";
      series1.LegendText = "f(x)";
      series1.Name = "Function";
      series2.ChartArea = "Area1";
      series2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Point;
      series2.Color = System.Drawing.Color.Red;
      series2.Legend = "legend";
      series2.LegendText = "Текущая точка";
      series2.MarkerSize = 12;
      series2.MarkerStyle = System.Windows.Forms.DataVisualization.Charting.MarkerStyle.Circle;
      series2.Name = "MinPoint";
      this.chart1.Series.Add(series1);
      this.chart1.Series.Add(series2);
      this.chart1.Size = new System.Drawing.Size(934, 407);
      this.chart1.TabIndex = 3;
      this.chart1.Text = "chart1";

      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.BackColor = System.Drawing.Color.WhiteSmoke;
      this.ClientSize = new System.Drawing.Size(934, 611);
      this.Controls.Add(this.chart1);
      this.Controls.Add(this.lblResult);
      this.Controls.Add(this.inputPanel);
      this.Controls.Add(this.mainMenu);
      this.MainMenuStrip = this.mainMenu;
      this.Name = "task4";
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
      this.Text = "Задание 4 — Метод Ньютона";
      this.Load += new System.EventHandler(this.task4_Load);
      this.mainMenu.ResumeLayout(false);
      this.mainMenu.PerformLayout();
      this.inputPanel.ResumeLayout(false);
      this.inputPanel.PerformLayout();
      ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
      this.ResumeLayout(false);
      this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.MenuStrip mainMenu;
    private System.Windows.Forms.ToolStripMenuItem manageMenu;
    private System.Windows.Forms.ToolStripMenuItem calcMenu;
    private System.Windows.Forms.ToolStripMenuItem stepMenu;
    private System.Windows.Forms.ToolStripMenuItem clearMenu;
    private System.Windows.Forms.ToolStripMenuItem exitMenu;
    private System.Windows.Forms.Panel inputPanel;
    private System.Windows.Forms.Label lblA;
    private System.Windows.Forms.TextBox txtA;
    private System.Windows.Forms.Label lblB;
    private System.Windows.Forms.TextBox txtB;
    private System.Windows.Forms.Label lblE;
    private System.Windows.Forms.TextBox txtE;
    private System.Windows.Forms.Label lblFunc;
    private System.Windows.Forms.TextBox txtFunc;
    private System.Windows.Forms.Label lblResult;
    private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
  }
}