using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using MathFunction = System.Func<double, double>;

namespace _2lab2 {
  public partial class task3 : Form {
    private readonly GoldenSectionSolver _solver = new GoldenSectionSolver();

    private double? _lastMinX = null;
    private double? _lastMinY = null;

    public task3() {
      InitializeComponent();
      SetupChart();
    }

    private void task3_Load(object sender, EventArgs e) {

    }

    private void SetupChart() {
      chart1.Series.Clear();
      chart1.ChartAreas.Clear();
      chart1.ChartAreas.Add("Area1");

      Series seriesFunc = new Series("Function") {
        ChartType = SeriesChartType.Line,
        BorderWidth = 3,
        Color = Color.Blue,
        LegendText = "f(x)"
      };
      chart1.Series.Add(seriesFunc);

      Series seriesMin = new Series("MinPoint") {
        ChartType = SeriesChartType.Point,
        MarkerSize = 12,
        MarkerStyle = MarkerStyle.Circle,
        Color = Color.Red,
        LegendText = "Точка минимума"
      };
      chart1.Series.Add(seriesMin);

      ChartArea area = chart1.ChartAreas[0];
      area.AxisX.Crossing = 0;
      area.AxisY.Crossing = 0;
      area.AxisX.MajorGrid.LineColor = Color.Black;
      area.AxisY.MajorGrid.LineColor = Color.Black;
      area.AxisX.LabelStyle.Format = "0.####";
      area.AxisY.LabelStyle.Format = "0.##";
    }

    private void calculateToolStripMenuItem_Click(object sender, EventArgs e) {
      try {
        if (!TryParseDouble(txtA.Text, out double a))
          throw new Exception("Параметр 'a' должен быть вещественным числом.");
        if (!TryParseDouble(txtB.Text, out double b))
          throw new Exception("Параметр 'b' должен быть вещественным числом.");
        if (!TryParseDouble(txtE.Text, out double rawE))
          throw new Exception("Параметр 'e' должен быть числом.");
        if (a >= b)
          throw new Exception("Интервал задан неверно: должно выполняться a < b.");
        if (rawE <= 0)
          throw new Exception("Точность 'e' должна быть строго больше нуля.");

        double eps;
        int precisionDigits;
        if (rawE >= 1 && rawE == Math.Floor(rawE) && rawE <= 15) {
          precisionDigits = (int)rawE;
          eps = Math.Pow(10, -precisionDigits);
        }
        else {
          eps = rawE;
          precisionDigits = Math.Min(12, Math.Max(2, (int)Math.Ceiling(-Math.Log10(eps))));
        }

        string funcStr = txtFunc.Text;
        if (string.IsNullOrWhiteSpace(funcStr))
          throw new Exception("Введите формулу функции f(x).");

        var result = _solver.FindMinimum(funcStr, a, b, eps);

        _lastMinX = result.X;
        _lastMinY = result.Y;

        string format = "F" + precisionDigits;
        lblResult.Text =
          $"Минимум: x = {result.X.ToString(format)}\r\n" +
          $"f(x) = {result.Y.ToString(format)}\r\n" +
          $"Итераций: {result.Iterations}";

        PlotGraph(funcStr, a, b);
      }
      catch (Exception ex) {
        MessageBox.Show(ex.Message, "Ошибка расчёта",
          MessageBoxButtons.OK, MessageBoxIcon.Warning);
      }
    }

    private void plotGraphToolStripMenuItem_Click(object sender, EventArgs e) {
      try {
        if (!TryParseDouble(txtA.Text, out double a))
          throw new Exception("Параметр 'a' должен быть вещественным числом.");
        if (!TryParseDouble(txtB.Text, out double b))
          throw new Exception("Параметр 'b' должен быть вещественным числом.");
        if (a >= b)
          throw new Exception("Интервал задан неверно: должно выполняться a < b.");

        string funcStr = txtFunc.Text;
        if (string.IsNullOrWhiteSpace(funcStr))
          throw new Exception("Введите формулу функции f(x).");

        PlotGraph(funcStr, a, b);
      }
      catch (Exception ex) {
        MessageBox.Show(ex.Message, "Ошибка отрисовки",
          MessageBoxButtons.OK, MessageBoxIcon.Warning);
      }
    }

    private void PlotGraph(string funcStr, double a, double b) {
      chart1.Series["Function"].Points.Clear();
      chart1.Series["MinPoint"].Points.Clear();

      double delta = (b - a) * 0.1;
      double minX = a - delta;
      double maxX = b + delta;

      if (Math.Abs(maxX - minX) < 0.1) { minX -= 1; maxX += 1; }

      ChartArea area = chart1.ChartAreas[0];
      area.AxisX.Minimum = Math.Round(minX - 0.0012, 4);
      area.AxisX.Maximum = Math.Round(maxX - 0.0012, 4);
      area.AxisX.Interval = 2.0;

      double step = (maxX - minX) / 800.0;
      const double yLimit = 12.0;

      double? prevY = null;

      for (double x = minX; x <= maxX; x += step) {
        try {
          double y = _solver.CalculateFunction(funcStr, x);

          if (double.IsNaN(y) || double.IsInfinity(y) || Math.Abs(y) > yLimit ||
              (prevY.HasValue && Math.Abs(y - prevY.Value) > 8.0)) {
            DataPoint emptyPoint = new DataPoint(x, 0) { IsEmpty = true };
            chart1.Series["Function"].Points.Add(emptyPoint);
            prevY = null;
            continue;
          }

          chart1.Series["Function"].Points.AddXY(x, y);
          prevY = y;
        }
        catch {
          prevY = null;
        }
      }

      if (_lastMinX.HasValue && _lastMinY.HasValue) {
        chart1.Series["MinPoint"].Points.AddXY(_lastMinX.Value, _lastMinY.Value);
      }

      area.AxisY.Minimum = -10;
      area.AxisY.Maximum = 10;
      area.AxisY.Interval = 5;
    }

    private void clearToolStripMenuItem_Click(object sender, EventArgs e) {
      txtA.Clear();
      txtB.Clear();
      txtE.Clear();
      txtFunc.Clear();
      _lastMinX = null;
      _lastMinY = null;

      lblResult.Text = "Минимум: —\r\nf(x) = —\r\nИтераций: —";
      chart1.Series["Function"].Points.Clear();
      chart1.Series["MinPoint"].Points.Clear();
      txtA.Focus();
    }

    private void exitToolStripMenuItem_Click(object sender, EventArgs e) {
      Close();
    }

    private static bool TryParseDouble(string text, out double number) {
      number = 0;
      if (string.IsNullOrWhiteSpace(text)) return false;
      text = text.Trim().Replace(',', '.');
      if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out number)) return false;
      return !double.IsNaN(number) && !double.IsInfinity(number);
    }

    private void inputPanel_Paint(object sender, PaintEventArgs e) {

    }
  }

  public class GoldenSectionResult {
    public double X { get; set; }
    public double Y { get; set; }
    public int Iterations { get; set; }
  }

  public class GoldenSectionSolver {
    private static readonly double Phi = (Math.Sqrt(5.0) - 1.0) / 2.0;

    public double CalculateFunction(string funcStr, double x) {
      MathFunction fn = FormulaParser.Compile(funcStr);
      return fn(x);
    }

    public GoldenSectionResult FindMinimum(string funcStr, double a, double b, double eps) {
      MathFunction fn;
      try {
        fn = FormulaParser.Compile(funcStr);
      }
      catch (FormatException ex) {
        throw new Exception("Ошибка в формуле: " + ex.Message);
      }

      double left = a;
      double right = b;
      double x1 = right - Phi * (right - left);
      double x2 = left + Phi * (right - left);
      double f1 = fn(x1);
      double f2 = fn(x2);

      if (double.IsNaN(f1) || double.IsInfinity(f1) || double.IsNaN(f2) || double.IsInfinity(f2)) {
        throw new Exception("Функция не определена на заданном интервале.");
      }

      int iterations = 0;

      while ((right - left) > eps && iterations < 1000) {
        iterations++;

        if (f1 < f2) {
          right = x2;
          x2 = x1;
          f2 = f1;
          x1 = right - Phi * (right - left);
          f1 = fn(x1);
        }
        else {
          left = x1;
          x1 = x2;
          f1 = f2;
          x2 = left + Phi * (right - left);
          f2 = fn(x2);
        }

        if (double.IsNaN(f1) || double.IsInfinity(f1) || double.IsNaN(f2) || double.IsInfinity(f2)) {
          throw new Exception("Функция не определена на части интервала.");
        }
      }

      double minX = (left + right) / 2.0;
      double minY = fn(minX);

      return new GoldenSectionResult {
        X = minX,
        Y = minY,
        Iterations = iterations
      };
    }
  }
}