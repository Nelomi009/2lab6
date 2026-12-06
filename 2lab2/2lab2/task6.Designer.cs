namespace _2lab2 {
  partial class task6 {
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
      System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
      this.mainMenu = new System.Windows.Forms.MenuStrip();
      this.calcMenu = new System.Windows.Forms.ToolStripMenuItem();
      this.genMenu = new System.Windows.Forms.ToolStripMenuItem();
      this.loadMenu = new System.Windows.Forms.ToolStripMenuItem();
      this.loadFileMenu = new System.Windows.Forms.ToolStripMenuItem();
      this.loadGoogleMenu = new System.Windows.Forms.ToolStripMenuItem();
      this.clearMenu = new System.Windows.Forms.ToolStripMenuItem();
      this.exitMenu = new System.Windows.Forms.ToolStripMenuItem();
      this.topPanel = new System.Windows.Forms.Panel();
      this.chkQuad = new System.Windows.Forms.CheckBox();
      this.chkLinear = new System.Windows.Forms.CheckBox();
      this.txtPredictX = new System.Windows.Forms.TextBox();
      this.lblPredictX = new System.Windows.Forms.Label();
      this.txtCount = new System.Windows.Forms.TextBox();
      this.lblCount = new System.Windows.Forms.Label();
      this.txtTo = new System.Windows.Forms.TextBox();
      this.lblTo = new System.Windows.Forms.Label();
      this.txtFrom = new System.Windows.Forms.TextBox();
      this.lblFrom = new System.Windows.Forms.Label();
      this.leftPanel = new System.Windows.Forms.Panel();
      this.dgvPoints = new System.Windows.Forms.DataGridView();
      this.colX = new System.Windows.Forms.DataGridViewTextBoxColumn();
      this.colY = new System.Windows.Forms.DataGridViewTextBoxColumn();
      this.lblResult = new System.Windows.Forms.Label();
      this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
      this.mainMenu.SuspendLayout();
      this.topPanel.SuspendLayout();
      this.leftPanel.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.dgvPoints)).BeginInit();
      ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
      this.SuspendLayout();

      this.mainMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.calcMenu,
            this.genMenu,
            this.loadMenu,
            this.clearMenu,
            this.exitMenu});
      this.mainMenu.Location = new System.Drawing.Point(0, 0);
      this.mainMenu.Name = "mainMenu";
      this.mainMenu.Size = new System.Drawing.Size(980, 24);
      this.mainMenu.TabIndex = 0;

      this.calcMenu.Name = "calcMenu";
      this.calcMenu.Size = new System.Drawing.Size(80, 20);
      this.calcMenu.Text = "Рассчитать";
      this.calcMenu.Click += new System.EventHandler(this.CalcMenu_Click);

      this.genMenu.Name = "genMenu";
      this.genMenu.Size = new System.Drawing.Size(102, 20);
      this.genMenu.Text = "Сгенерировать";
      this.genMenu.Click += new System.EventHandler(this.GenMenu_Click);

      this.loadMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.loadFileMenu,
            this.loadGoogleMenu});
      this.loadMenu.Name = "loadMenu";
      this.loadMenu.Size = new System.Drawing.Size(74, 20);
      this.loadMenu.Text = "Загрузить";

      this.loadFileMenu.Name = "loadFileMenu";
      this.loadFileMenu.Size = new System.Drawing.Size(220, 22);
      this.loadFileMenu.Text = "Из файла (Excel / CSV / TXT)";
      this.loadFileMenu.Click += new System.EventHandler(this.LoadFileMenu_Click);

      this.loadGoogleMenu.Name = "loadGoogleMenu";
      this.loadGoogleMenu.Size = new System.Drawing.Size(220, 22);
      this.loadGoogleMenu.Text = "Из Google Таблиц (URL)";
      this.loadGoogleMenu.Click += new System.EventHandler(this.LoadGoogleMenu_Click);

      this.clearMenu.Name = "clearMenu";
      this.clearMenu.Size = new System.Drawing.Size(71, 20);
      this.clearMenu.Text = "Очистить";
      this.clearMenu.Click += new System.EventHandler(this.ClearMenu_Click);

      this.exitMenu.Name = "exitMenu";
      this.exitMenu.Size = new System.Drawing.Size(54, 20);
      this.exitMenu.Text = "Выход";
      this.exitMenu.Click += new System.EventHandler(this.ExitMenu_Click);

      this.topPanel.Controls.Add(this.chkQuad);
      this.topPanel.Controls.Add(this.chkLinear);
      this.topPanel.Controls.Add(this.txtPredictX);
      this.topPanel.Controls.Add(this.lblPredictX);
      this.topPanel.Controls.Add(this.txtCount);
      this.topPanel.Controls.Add(this.lblCount);
      this.topPanel.Controls.Add(this.txtTo);
      this.topPanel.Controls.Add(this.lblTo);
      this.topPanel.Controls.Add(this.txtFrom);
      this.topPanel.Controls.Add(this.lblFrom);
      this.topPanel.Dock = System.Windows.Forms.DockStyle.Top;
      this.topPanel.Location = new System.Drawing.Point(0, 24);
      this.topPanel.Name = "topPanel";
      this.topPanel.Size = new System.Drawing.Size(980, 72);
      this.topPanel.TabIndex = 1;

      this.lblFrom.AutoSize = true;
      this.lblFrom.Location = new System.Drawing.Point(15, 14);
      this.lblFrom.Name = "lblFrom";
      this.lblFrom.Size = new System.Drawing.Size(23, 13);
      this.lblFrom.Text = "От:";

      this.txtFrom.Location = new System.Drawing.Point(44, 11);
      this.txtFrom.Name = "txtFrom";
      this.txtFrom.Size = new System.Drawing.Size(65, 20);
      this.txtFrom.Text = "-5";

      this.lblTo.AutoSize = true;
      this.lblTo.Location = new System.Drawing.Point(122, 14);
      this.lblTo.Name = "lblTo";
      this.lblTo.Size = new System.Drawing.Size(24, 13);
      this.lblTo.Text = "До:";

      this.txtTo.Location = new System.Drawing.Point(152, 11);
      this.txtTo.Name = "txtTo";
      this.txtTo.Size = new System.Drawing.Size(65, 20);
      this.txtTo.Text = "5";

      this.lblCount.AutoSize = true;
      this.lblCount.Location = new System.Drawing.Point(230, 14);
      this.lblCount.Name = "lblCount";
      this.lblCount.Size = new System.Drawing.Size(22, 13);
      this.lblCount.Text = "n =";

      this.txtCount.Location = new System.Drawing.Point(258, 11);
      this.txtCount.Name = "txtCount";
      this.txtCount.Size = new System.Drawing.Size(60, 20);
      this.txtCount.Text = "15";

      this.lblPredictX.AutoSize = true;
      this.lblPredictX.Location = new System.Drawing.Point(350, 14);
      this.lblPredictX.Name = "lblPredictX";
      this.lblPredictX.Size = new System.Drawing.Size(128, 13);
      this.lblPredictX.Text = "Предсказание для x_n:";

      this.txtPredictX.Location = new System.Drawing.Point(484, 11);
      this.txtPredictX.Name = "txtPredictX";
      this.txtPredictX.Size = new System.Drawing.Size(80, 20);
      this.txtPredictX.Text = "6";

      this.chkLinear.AutoSize = true;
      this.chkLinear.Checked = true;
      this.chkLinear.CheckState = System.Windows.Forms.CheckState.Checked;
      this.chkLinear.Location = new System.Drawing.Point(18, 43);
      this.chkLinear.Name = "chkLinear";
      this.chkLinear.Size = new System.Drawing.Size(117, 17);
      this.chkLinear.Text = "Линейная (n = 1)";

      this.chkQuad.AutoSize = true;
      this.chkQuad.Checked = true;
      this.chkQuad.CheckState = System.Windows.Forms.CheckState.Checked;
      this.chkQuad.Location = new System.Drawing.Point(155, 43);
      this.chkQuad.Name = "chkQuad";
      this.chkQuad.Size = new System.Drawing.Size(135, 17);
      this.chkQuad.Text = "Квадратичная (n = 2)";

      this.leftPanel.Controls.Add(this.dgvPoints);
      this.leftPanel.Dock = System.Windows.Forms.DockStyle.Left;
      this.leftPanel.Location = new System.Drawing.Point(0, 96);
      this.leftPanel.Name = "leftPanel";
      this.leftPanel.Padding = new System.Windows.Forms.Padding(8);
      this.leftPanel.Size = new System.Drawing.Size(210, 464);
      this.leftPanel.TabIndex = 2;

      this.dgvPoints.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
      this.dgvPoints.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colX,
            this.colY});
      this.dgvPoints.Dock = System.Windows.Forms.DockStyle.Fill;
      this.dgvPoints.Location = new System.Drawing.Point(8, 8);
      this.dgvPoints.Name = "dgvPoints";
      this.dgvPoints.Size = new System.Drawing.Size(194, 448);
      this.dgvPoints.TabIndex = 0;

      this.colX.HeaderText = "X";
      this.colX.Name = "colX";
      this.colX.Width = 70;

      this.colY.HeaderText = "Y";
      this.colY.Name = "colY";
      this.colY.Width = 70;

      this.lblResult.Dock = System.Windows.Forms.DockStyle.Bottom;
      this.lblResult.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
      this.lblResult.ForeColor = System.Drawing.Color.DarkGreen;
      this.lblResult.Location = new System.Drawing.Point(0, 560);
      this.lblResult.Name = "lblResult";
      this.lblResult.Padding = new System.Windows.Forms.Padding(10, 6, 0, 0);
      this.lblResult.Size = new System.Drawing.Size(980, 100);
      this.lblResult.Text = "Формулы и предсказание:";

      chartArea1.AxisX.Crossing = 0D;
      chartArea1.AxisY.Crossing = 0D;
      chartArea1.Name = "Area1";
      this.chart1.ChartAreas.Add(chartArea1);
      this.chart1.Dock = System.Windows.Forms.DockStyle.Fill;
      legend1.Docking = System.Windows.Forms.DataVisualization.Charting.Docking.Top;
      legend1.Name = "legend";
      this.chart1.Legends.Add(legend1);
      this.chart1.Location = new System.Drawing.Point(210, 96);
      this.chart1.Name = "chart1";
      series1.ChartArea = "Area1";
      series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Point;
      series1.Color = System.Drawing.Color.Red;
      series1.Legend = "legend";
      series1.LegendText = "Точки";
      series1.MarkerSize = 8;
      series1.MarkerStyle = System.Windows.Forms.DataVisualization.Charting.MarkerStyle.Circle;
      series1.Name = "Points";
      series2.BorderWidth = 3;
      series2.ChartArea = "Area1";
      series2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
      series2.Color = System.Drawing.Color.Blue;
      series2.Legend = "legend";
      series2.LegendText = "Линейная (n = 1)";
      series2.Name = "Linear";
      series3.BorderWidth = 3;
      series3.ChartArea = "Area1";
      series3.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
      series3.Color = System.Drawing.Color.Green;
      series3.Legend = "legend";
      series3.LegendText = "Квадратичная (n = 2)";
      series3.Name = "Quadratic";
      this.chart1.Series.Add(series1);
      this.chart1.Series.Add(series2);
      this.chart1.Series.Add(series3);
      this.chart1.Size = new System.Drawing.Size(770, 464);
      this.chart1.TabIndex = 3;

      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(980, 660);
      this.Controls.Add(this.chart1);
      this.Controls.Add(this.leftPanel);
      this.Controls.Add(this.lblResult);
      this.Controls.Add(this.topPanel);
      this.Controls.Add(this.mainMenu);
      this.MainMenuStrip = this.mainMenu;
      this.MinimumSize = new System.Drawing.Size(780, 520);
      this.Name = "task6";
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
      this.Text = "Задание 6 — Метод наименьших квадратов";
      this.Load += new System.EventHandler(this.task6_Load);
      this.mainMenu.ResumeLayout(false);
      this.mainMenu.PerformLayout();
      this.topPanel.ResumeLayout(false);
      this.topPanel.PerformLayout();
      this.leftPanel.ResumeLayout(false);
      ((System.ComponentModel.ISupportInitialize)(this.dgvPoints)).EndInit();
      ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
      this.ResumeLayout(false);
      this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.MenuStrip mainMenu;
    private System.Windows.Forms.ToolStripMenuItem calcMenu;
    private System.Windows.Forms.ToolStripMenuItem genMenu;
    private System.Windows.Forms.ToolStripMenuItem loadMenu;
    private System.Windows.Forms.ToolStripMenuItem loadFileMenu;
    private System.Windows.Forms.ToolStripMenuItem loadGoogleMenu;
    private System.Windows.Forms.ToolStripMenuItem clearMenu;
    private System.Windows.Forms.ToolStripMenuItem exitMenu;
    private System.Windows.Forms.Panel topPanel;
    private System.Windows.Forms.Label lblFrom;
    private System.Windows.Forms.TextBox txtFrom;
    private System.Windows.Forms.Label lblTo;
    private System.Windows.Forms.TextBox txtTo;
    private System.Windows.Forms.Label lblCount;
    private System.Windows.Forms.TextBox txtCount;
    private System.Windows.Forms.Label lblPredictX;
    private System.Windows.Forms.TextBox txtPredictX;
    private System.Windows.Forms.CheckBox chkLinear;
    private System.Windows.Forms.CheckBox chkQuad;
    private System.Windows.Forms.Panel leftPanel;
    private System.Windows.Forms.DataGridView dgvPoints;
    private System.Windows.Forms.DataGridViewTextBoxColumn colX;
    private System.Windows.Forms.DataGridViewTextBoxColumn colY;
    private System.Windows.Forms.Label lblResult;
    private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
  }
}