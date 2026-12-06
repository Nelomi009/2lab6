namespace _2lab2 {
  partial class task5 {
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
      this.calcMenu = new System.Windows.Forms.ToolStripMenuItem();
      this.genMenu = new System.Windows.Forms.ToolStripMenuItem();
      this.clearMenu = new System.Windows.Forms.ToolStripMenuItem();
      this.exitMenu = new System.Windows.Forms.ToolStripMenuItem();
      this.inputPanel = new System.Windows.Forms.Panel();
      this.cmbHistory = new System.Windows.Forms.ComboBox();
      this.lblHistory = new System.Windows.Forms.Label();
      this.chkSimpson = new System.Windows.Forms.CheckBox();
      this.chkTrap = new System.Windows.Forms.CheckBox();
      this.chkRect = new System.Windows.Forms.CheckBox();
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

      this.mainMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.calcMenu,
            this.genMenu,
            this.clearMenu,
            this.exitMenu});
      this.mainMenu.Location = new System.Drawing.Point(0, 0);
      this.mainMenu.Name = "mainMenu";
      this.mainMenu.Size = new System.Drawing.Size(950, 24);
      this.mainMenu.TabIndex = 0;

      this.calcMenu.Name = "calcMenu";
      this.calcMenu.Size = new System.Drawing.Size(80, 20);
      this.calcMenu.Text = "Рассчитать";
      this.calcMenu.Click += new System.EventHandler(this.CalcMenu_Click);

      this.genMenu.Name = "genMenu";
      this.genMenu.Size = new System.Drawing.Size(102, 20);
      this.genMenu.Text = "Сгенерировать";
      this.genMenu.Click += new System.EventHandler(this.GenMenu_Click);

      this.clearMenu.Name = "clearMenu";
      this.clearMenu.Size = new System.Drawing.Size(71, 20);
      this.clearMenu.Text = "Очистить";
      this.clearMenu.Click += new System.EventHandler(this.ClearMenu_Click);

      this.exitMenu.Name = "exitMenu";
      this.exitMenu.Size = new System.Drawing.Size(54, 20);
      this.exitMenu.Text = "Выход";
      this.exitMenu.Click += new System.EventHandler(this.ExitMenu_Click);

      this.inputPanel.Controls.Add(this.cmbHistory);
      this.inputPanel.Controls.Add(this.lblHistory);
      this.inputPanel.Controls.Add(this.chkSimpson);
      this.inputPanel.Controls.Add(this.chkTrap);
      this.inputPanel.Controls.Add(this.chkRect);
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
      this.inputPanel.Size = new System.Drawing.Size(950, 115);
      this.inputPanel.TabIndex = 1;

      this.lblA.AutoSize = true;
      this.lblA.Location = new System.Drawing.Point(15, 16);
      this.lblA.Name = "lblA";
      this.lblA.Size = new System.Drawing.Size(16, 13);
      this.lblA.Text = "a:";

      this.txtA.Location = new System.Drawing.Point(37, 13);
      this.txtA.Name = "txtA";
      this.txtA.Size = new System.Drawing.Size(75, 20);
      this.txtA.Text = "0";

      this.lblB.AutoSize = true;
      this.lblB.Location = new System.Drawing.Point(125, 16);
      this.lblB.Name = "lblB";
      this.lblB.Size = new System.Drawing.Size(16, 13);
      this.lblB.Text = "b:";

      this.txtB.Location = new System.Drawing.Point(147, 13);
      this.txtB.Name = "txtB";
      this.txtB.Size = new System.Drawing.Size(75, 20);
      this.txtB.Text = "3";

      this.lblE.AutoSize = true;
      this.lblE.Location = new System.Drawing.Point(235, 16);
      this.lblE.Name = "lblE";
      this.lblE.Size = new System.Drawing.Size(16, 13);
      this.lblE.Text = "e:";

      this.txtE.Location = new System.Drawing.Point(257, 13);
      this.txtE.Name = "txtE";
      this.txtE.Size = new System.Drawing.Size(80, 20);
      this.txtE.Text = "0,001";

      this.lblFunc.AutoSize = true;
      this.lblFunc.Location = new System.Drawing.Point(355, 16);
      this.lblFunc.Name = "lblFunc";
      this.lblFunc.Size = new System.Drawing.Size(27, 13);
      this.lblFunc.Text = "f(x):";

      this.txtFunc.Location = new System.Drawing.Point(388, 13);
      this.txtFunc.Name = "txtFunc";
      this.txtFunc.Size = new System.Drawing.Size(260, 20);
      this.txtFunc.Text = "x^2 + 1";

      this.chkRect.AutoSize = true;
      this.chkRect.Checked = true;
      this.chkRect.CheckState = System.Windows.Forms.CheckState.Checked;
      this.chkRect.Location = new System.Drawing.Point(18, 48);
      this.chkRect.Name = "chkRect";
      this.chkRect.Size = new System.Drawing.Size(150, 17);
      this.chkRect.Text = "Метод прямоугольников";

      this.chkTrap.AutoSize = true;
      this.chkTrap.Checked = true;
      this.chkTrap.CheckState = System.Windows.Forms.CheckState.Checked;
      this.chkTrap.Location = new System.Drawing.Point(185, 48);
      this.chkTrap.Name = "chkTrap";
      this.chkTrap.Size = new System.Drawing.Size(112, 17);
      this.chkTrap.Text = "Метод трапеций";

      this.chkSimpson.AutoSize = true;
      this.chkSimpson.Checked = true;
      this.chkSimpson.CheckState = System.Windows.Forms.CheckState.Checked;
      this.chkSimpson.Location = new System.Drawing.Point(315, 48);
      this.chkSimpson.Name = "chkSimpson";
      this.chkSimpson.Size = new System.Drawing.Size(165, 17);
      this.chkSimpson.Text = "Метод парабол (Симпсона)";

      this.lblHistory.AutoSize = true;
      this.lblHistory.Location = new System.Drawing.Point(15, 82);
      this.lblHistory.Name = "lblHistory";
      this.lblHistory.Size = new System.Drawing.Size(185, 13);
      this.lblHistory.Text = "История разбиений (визуализация):";

      this.cmbHistory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.cmbHistory.Location = new System.Drawing.Point(210, 79);
      this.cmbHistory.Name = "cmbHistory";
      this.cmbHistory.Size = new System.Drawing.Size(438, 21);
      this.cmbHistory.SelectedIndexChanged += new System.EventHandler(this.CmbHistory_SelectedIndexChanged);

      this.lblResult.Dock = System.Windows.Forms.DockStyle.Bottom;
      this.lblResult.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
      this.lblResult.ForeColor = System.Drawing.Color.DarkGreen;
      this.lblResult.Location = new System.Drawing.Point(0, 560);
      this.lblResult.Name = "lblResult";
      this.lblResult.Padding = new System.Windows.Forms.Padding(10, 5, 0, 0);
      this.lblResult.Size = new System.Drawing.Size(950, 90);
      this.lblResult.Text = "Результаты вычислений:";

      chartArea1.AxisX.Crossing = 0D;
      chartArea1.AxisY.Crossing = 0D;
      chartArea1.Name = "Area1";
      this.chart1.ChartAreas.Add(chartArea1);
      this.chart1.Dock = System.Windows.Forms.DockStyle.Fill;
      legend1.Docking = System.Windows.Forms.DataVisualization.Charting.Docking.Top;
      legend1.Name = "legend";
      this.chart1.Legends.Add(legend1);
      this.chart1.Location = new System.Drawing.Point(0, 139);
      this.chart1.Name = "chart1";
      series1.BorderWidth = 3;
      series1.ChartArea = "Area1";
      series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
      series1.Color = System.Drawing.Color.Blue;
      series1.Legend = "legend";
      series1.LegendText = "f(x)";
      series1.Name = "Function";
      series2.BorderWidth = 2;
      series2.ChartArea = "Area1";
      series2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
      series2.Color = System.Drawing.Color.OrangeRed;
      series2.Legend = "legend";
      series2.LegendText = "Разбиение";
      series2.Name = "Partitions";
      this.chart1.Series.Add(series1);
      this.chart1.Series.Add(series2);
      this.chart1.Size = new System.Drawing.Size(950, 421);
      this.chart1.TabIndex = 3;

      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(950, 650);
      this.Controls.Add(this.chart1);
      this.Controls.Add(this.lblResult);
      this.Controls.Add(this.inputPanel);
      this.Controls.Add(this.mainMenu);
      this.MainMenuStrip = this.mainMenu;
      this.MinimumSize = new System.Drawing.Size(750, 520);
      this.Name = "task5";
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
      this.Text = "Лабораторная №5 — Вычисление определённого интеграла";
      this.Load += new System.EventHandler(this.task5_Load);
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
    private System.Windows.Forms.ToolStripMenuItem calcMenu;
    private System.Windows.Forms.ToolStripMenuItem genMenu;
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
    private System.Windows.Forms.CheckBox chkRect;
    private System.Windows.Forms.CheckBox chkTrap;
    private System.Windows.Forms.CheckBox chkSimpson;
    private System.Windows.Forms.Label lblHistory;
    private System.Windows.Forms.ComboBox cmbHistory;
    private System.Windows.Forms.Label lblResult;
    private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
  }
}