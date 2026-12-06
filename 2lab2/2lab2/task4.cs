using System;
using System.Globalization;
using System.Windows.Forms;
using MathFunction = System.Func<double, double>;

namespace _2lab2 {
  public partial class task4 : Form {

    private bool isStepping = false;
    private double currentX;
    private int currentStep;
    private double currentEps;
    private MathFunction currentFn;

    public task4() {
      InitializeComponent();
    }

    private void task4_Load(object sender, EventArgs e) { }

    private bool ValidateInput(out double a, out double b, out double eps, out MathFunction fn) {
      a = b = eps = 0; fn = null;
      try {
        if (!TryParseDouble(txtA.Text, out a)) throw new Exception("Параметр 'a' должен быть числом.");
        if (!TryParseDouble(txtB.Text, out b)) throw new Exception("Параметр 'b' должен быть числом.");
        if (!TryParseDouble(txtE.Text, out eps) || eps <= 0) throw new Exception("Точность 'e' должна быть числом больше 0.");
        if (a >= b) throw new Exception("Начало отрезка 'a' должно быть меньше 'b'.");

        if (string.IsNullOrWhiteSpace(txtFunc.Text)) throw new Exception("Введите формулу функции.");

        fn = FormulaParser.Compile(txtFunc.Text);
        return true;
      }
      catch (Exception ex) {
        MessageBox.Show(ex.Message, "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return false;
      }
    }

    private void CalcMenu_Click(object sender, EventArgs e) {
      isStepping = false;
      if (!ValidateInput(out double a, out double b, out double eps, out MathFunction fn)) return;

      PlotGraph(fn, a, b);

      double x = (a + b) / 2.0;
      int iterations = 0;
      double h = 1e-5;

      while (iterations < 1000) {
        iterations++;
        double df = (fn(x + h) - fn(x - h)) / (2 * h);
        double ddf = (fn(x + h) - 2 * fn(x) + fn(x - h)) / (h * h);

        if (Math.Abs(ddf) < 1e-12) {
          MessageBox.Show("Вторая производная близка к нулю. Метод расходится.", "Ошибка метода");
          return;
        }

        double nextX = x - df / ddf;
        if (Math.Abs(nextX - x) < eps) { x = nextX; break; }
        x = nextX;
      }

      UpdateResult(x, fn(x), iterations);
      DrawPoint(x, fn(x));
    }

    private void StepMenu_Click(object sender, EventArgs e) {
      if (!isStepping) {
        if (!ValidateInput(out double a, out double b, out double eps, out MathFunction fn)) return;
        currentFn = fn; currentEps = eps;
        currentX = (a + b) / 2.0;
        currentStep = 0; isStepping = true;
        PlotGraph(currentFn, a, b);
      }

      currentStep++;
      double h = 1e-5;
      double df = (currentFn(currentX + h) - currentFn(currentX - h)) / (2 * h);
      double ddf = (currentFn(currentX + h) - 2 * currentFn(currentX) + currentFn(currentX - h)) / (h * h);

      if (Math.Abs(ddf) < 1e-12) {
        MessageBox.Show("Вторая производная равна нулю. Остановка.", "Информация");
        isStepping = false; return;
      }

      double nextX = currentX - df / ddf;
      DrawPoint(nextX, currentFn(nextX));
      lblResult.Text = $"ШАГ {currentStep} | Текущий x = {nextX:F5}\nf(x) = {currentFn(nextX):F5}\nСмещение: {Math.Abs(nextX - currentX):F6}";

      if (Math.Abs(nextX - currentX) < currentEps) {
        MessageBox.Show($"Точность достигнута за {currentStep} итераций!", "Поиск завершен");
        UpdateResult(nextX, currentFn(nextX), currentStep);
        isStepping = false;
      }
      else {
        currentX = nextX;
      }
    }

    private void ClearMenu_Click(object sender, EventArgs e) {
      txtA.Clear(); txtB.Clear(); txtE.Clear(); txtFunc.Clear();
      isStepping = false;
      chart1.Series["Function"].Points.Clear();
      chart1.Series["MinPoint"].Points.Clear();
      lblResult.Text = "Минимум:\nf(x) =\nИтераций:";
    }

    private void ExitMenu_Click(object sender, EventArgs e) {
      Close();
    }

    private void PlotGraph(MathFunction fn, double a, double b) {
      chart1.Series["Function"].Points.Clear();
      chart1.Series["MinPoint"].Points.Clear();

      double minX = a - (b - a) * 0.1, maxX = b + (b - a) * 0.1;
      chart1.ChartAreas[0].AxisX.Minimum = Math.Round(minX, 3);
      chart1.ChartAreas[0].AxisX.Maximum = Math.Round(maxX, 3);

      for (double x = minX; x <= maxX; x += (maxX - minX) / 500.0) {
        try {
          double y = fn(x);
          if (!double.IsNaN(y) && !double.IsInfinity(y) && Math.Abs(y) < 10000) chart1.Series["Function"].Points.AddXY(x, y);
        }
        catch { }
      }
      chart1.ChartAreas[0].RecalculateAxesScale();
    }

    private void DrawPoint(double x, double y) {
      chart1.Series["MinPoint"].Points.Clear();
      chart1.Series["MinPoint"].Points.AddXY(x, y);
    }

    private void UpdateResult(double x, double y, int iters) {
      lblResult.Text = $"Минимум: x = {x:F5}\nf(x) = {y:F5}\nИтераций: {iters}";
    }

    private static bool TryParseDouble(string text, out double number) {
      number = 0;
      if (string.IsNullOrWhiteSpace(text)) return false;
      return double.TryParse(text.Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out number);
    }
  }
}