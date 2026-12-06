using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using MathFunction = System.Func<double, double>;

namespace _2lab2 {
  public partial class task5 : Form {
    private enum IntegrationMethod {
      Rectangles,
      Trapezoids,
      Simpson
    }

    private class PartitionStep {
      public IntegrationMethod Method { get; set; }
      public string MethodName { get; set; }
      public int N { get; set; }
      public double Value { get; set; }
      public bool IsOptimal { get; set; }

      public override string ToString() {
        string mark = IsOptimal ? " [ОПТИМАЛЬНО]" : "";
        return $"{MethodName} | n = {N} | I = {Value:F6}{mark}";
      }
    }

    private MathFunction _lastFn;
    private double _lastA;
    private double _lastB;
    private readonly List<PartitionStep> _history = new List<PartitionStep>();

    public task5() {
      InitializeComponent();
    }

    private void task5_Load(object sender, EventArgs e) { }

    private void CalcMenu_Click(object sender, EventArgs e) {
      try {
        if (!TryParseDouble(txtA.Text, out double a))
          throw new Exception("Параметр 'a' должен быть вещественным числом.");
        if (!TryParseDouble(txtB.Text, out double b))
          throw new Exception("Параметр 'b' должен быть вещественным числом.");
        if (!TryParseDouble(txtE.Text, out double eps) || eps <= 0)
          throw new Exception("Точность 'e' должна быть числом больше 0.");
        if (a >= b)
          throw new Exception("Должно выполняться условие a < b.");
        if (string.IsNullOrWhiteSpace(txtFunc.Text))
          throw new Exception("Введите формулу функции f(x).");
        if (!chkRect.Checked && !chkTrap.Checked && !chkSimpson.Checked)
          throw new Exception("Выберите хотя бы один метод интегрирования.");

        MathFunction fn = FormulaParser.Compile(txtFunc.Text);

        _lastFn = fn;
        _lastA = a;
        _lastB = b;
        _history.Clear();
        cmbHistory.Items.Clear();

        List<string> results = new List<string>();

        if (chkRect.Checked) {
          var opt = SolveWithHistory(fn, a, b, eps, IntegrationMethod.Rectangles, "Прямоугольники");
          results.Add($"Прямоугольников: I = {opt.Value:F6}  (оптимально n = {opt.N})");
        }

        if (chkTrap.Checked) {
          var opt = SolveWithHistory(fn, a, b, eps, IntegrationMethod.Trapezoids, "Трапеции");
          results.Add($"Трапеций:        I = {opt.Value:F6}  (оптимально n = {opt.N})");
        }

        if (chkSimpson.Checked) {
          var opt = SolveWithHistory(fn, a, b, eps, IntegrationMethod.Simpson, "Симпсона");
          results.Add($"Симпсона:        I = {opt.Value:F6}  (оптимально n = {opt.N})");
        }

        lblResult.Text = string.Join(Environment.NewLine, results);

        foreach (var step in _history) {
          cmbHistory.Items.Add(step);
        }

        if (cmbHistory.Items.Count > 0) {
          cmbHistory.SelectedIndex = cmbHistory.Items.Count - 1;
        }
      }
      catch (Exception ex) {
        MessageBox.Show(ex.Message, "Ошибка расчёта", MessageBoxButtons.OK, MessageBoxIcon.Warning);
      }
    }

    private PartitionStep SolveWithHistory(MathFunction fn, double a, double b, double eps, IntegrationMethod method, string name) {
      int n = 2;
      double prevVal = ComputeIntegral(fn, a, b, n, method);
      _history.Add(new PartitionStep { Method = method, MethodName = name, N = n, Value = prevVal, IsOptimal = false });

      const int maxN = 65536;
      PartitionStep lastStep = _history[_history.Count - 1];

      while (n < maxN) {
        n *= 2;
        double currVal = ComputeIntegral(fn, a, b, n, method);
        bool converged = Math.Abs(currVal - prevVal) <= eps;

        lastStep = new PartitionStep {
          Method = method,
          MethodName = name,
          N = n,
          Value = currVal,
          IsOptimal = converged || n >= maxN
        };
        _history.Add(lastStep);

        if (converged) break;
        prevVal = currVal;
      }

      return lastStep;
    }

    private double ComputeIntegral(MathFunction fn, double a, double b, int n, IntegrationMethod method) {
      double h = (b - a) / n;
      double sum = 0;

      if (method == IntegrationMethod.Rectangles) {
        for (int i = 0; i < n; i++) {
          double mid = a + (i + 0.5) * h;
          sum += SafeEval(fn, mid);
        }
        return sum * h;
      }

      if (method == IntegrationMethod.Trapezoids) {
        sum = 0.5 * (SafeEval(fn, a) + SafeEval(fn, b));
        for (int i = 1; i < n; i++) {
          sum += SafeEval(fn, a + i * h);
        }
        return sum * h;
      }

      sum = SafeEval(fn, a) + SafeEval(fn, b);
      for (int i = 1; i < n; i++) {
        double y = SafeEval(fn, a + i * h);
        sum += (i % 2 == 0) ? 2.0 * y : 4.0 * y;
      }
      return sum * h / 3.0;
    }

    private double SafeEval(MathFunction fn, double x) {
      double y = fn(x);
      if (double.IsNaN(y) || double.IsInfinity(y))
        throw new Exception($"Функция не определена в точке x = {x:F4}.");
      return y;
    }

    private void CmbHistory_SelectedIndexChanged(object sender, EventArgs e) {
      if (_lastFn == null || !(cmbHistory.SelectedItem is PartitionStep step)) return;
      PlotFunctionAndPartitions(_lastFn, _lastA, _lastB, step);
    }

    private void PlotFunctionAndPartitions(MathFunction fn, double a, double b, PartitionStep step) {
      chart1.Series["Function"].Points.Clear();
      chart1.Series["Partitions"].Points.Clear();

      double delta = (b - a) * 0.1;
      double minX = a - delta;
      double maxX = b + delta;
      if (Math.Abs(maxX - minX) < 0.1) { minX -= 1; maxX += 1; }

      chart1.ChartAreas[0].AxisX.Minimum = Math.Round(minX, 3);
      chart1.ChartAreas[0].AxisX.Maximum = Math.Round(maxX, 3);

      double plotStep = (maxX - minX) / 500.0;
      for (double x = minX; x <= maxX; x += plotStep) {
        try {
          double y = fn(x);
          if (!double.IsNaN(y) && !double.IsInfinity(y) && Math.Abs(y) < 10000)
            chart1.Series["Function"].Points.AddXY(x, y);
        }
        catch { }
      }

      int drawN = Math.Min(step.N, 128);
      double h = (b - a) / drawN;
      Series partSeries = chart1.Series["Partitions"];
      partSeries.LegendText = $"{step.MethodName} (n = {step.N})";

      if (step.Method == IntegrationMethod.Rectangles) {
        for (int i = 0; i < drawN; i++) {
          double x1 = a + i * h;
          double x2 = x1 + h;
          double yMid = fn((x1 + x2) / 2.0);
          partSeries.Points.AddXY(x1, 0);
          partSeries.Points.AddXY(x1, yMid);
          partSeries.Points.AddXY(x2, yMid);
          partSeries.Points.AddXY(x2, 0);
        }
      }
      else if (step.Method == IntegrationMethod.Trapezoids) {
        for (int i = 0; i < drawN; i++) {
          double x1 = a + i * h;
          double x2 = x1 + h;
          double y1 = fn(x1);
          double y2 = fn(x2);
          partSeries.Points.AddXY(x1, 0);
          partSeries.Points.AddXY(x1, y1);
          partSeries.Points.AddXY(x2, y2);
          partSeries.Points.AddXY(x2, 0);
        }
      }
      else {
        int pairs = Math.Max(1, drawN / 2);
        double pairH = (b - a) / pairs;
        for (int i = 0; i < pairs; i++) {
          double x0 = a + i * pairH;
          double x2 = x0 + pairH;
          double x1 = (x0 + x2) / 2.0;
          double y0 = fn(x0);
          double y1 = fn(x1);
          double y2 = fn(x2);

          partSeries.Points.AddXY(x0, 0);
          for (int k = 0; k <= 8; k++) {
            double t = k / 8.0;
            double x = x0 + t * pairH;
            double l0 = (x - x1) * (x - x2) / ((x0 - x1) * (x0 - x2));
            double l1 = (x - x0) * (x - x2) / ((x1 - x0) * (x1 - x2));
            double l2 = (x - x0) * (x - x1) / ((x2 - x0) * (x2 - x1));
            partSeries.Points.AddXY(x, y0 * l0 + y1 * l1 + y2 * l2);
          }
          partSeries.Points.AddXY(x2, 0);
        }
      }

      chart1.ChartAreas[0].RecalculateAxesScale();
    }

    private void GenMenu_Click(object sender, EventArgs e) {
      Random rnd = new Random();
      string[] funcs = {
        "x^2 + 1",
        "sin(x) + 2",
        "x^3 - 2*x + 4",
        "cos(x) + 0.5*x",
        "exp(0.3*x)"
      };
      int a = rnd.Next(-3, 2);
      int b = a + rnd.Next(2, 6);

      txtA.Text = a.ToString();
      txtB.Text = b.ToString();
      txtE.Text = "0,001";
      txtFunc.Text = funcs[rnd.Next(funcs.Length)];
    }

    private void ClearMenu_Click(object sender, EventArgs e) {
      txtA.Clear();
      txtB.Clear();
      txtE.Clear();
      txtFunc.Clear();
      _history.Clear();
      cmbHistory.Items.Clear();
      _lastFn = null;
      chart1.Series["Function"].Points.Clear();
      chart1.Series["Partitions"].Points.Clear();
      lblResult.Text = "Результаты вычислений:";
    }

    private void ExitMenu_Click(object sender, EventArgs e) {
      Close();
    }

    private static bool TryParseDouble(string text, out double number) {
      number = 0;
      if (string.IsNullOrWhiteSpace(text)) return false;
      text = text.Trim().Replace(',', '.');
      if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out number)) return false;
      return !double.IsNaN(number) && !double.IsInfinity(number);
    }
  }
}