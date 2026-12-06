using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Xml.Linq;

namespace _2lab2 {
  public partial class task6 : Form {
    public task6() {
      InitializeComponent();
    }

    private void task6_Load(object sender, EventArgs e) { }

    private List<(double x, double y)> GetPoints() {
      List<(double x, double y)> points = new List<(double x, double y)>();
      foreach (DataGridViewRow row in dgvPoints.Rows) {
        if (row.IsNewRow) continue;
        string sx = row.Cells[0].Value?.ToString();
        string sy = row.Cells[1].Value?.ToString();
        if (string.IsNullOrWhiteSpace(sx) && string.IsNullOrWhiteSpace(sy)) continue;

        if (!TryParseDouble(sx, out double x) || !TryParseDouble(sy, out double y))
          throw new Exception($"Некорректные данные в строке {row.Index + 1}. Вводите только числа.");

        points.Add((x, y));
      }
      return points;
    }

    private void CalcMenu_Click(object sender, EventArgs e) {
      try {
        if (!chkLinear.Checked && !chkQuad.Checked)
          throw new Exception("Выберите хотя бы один тип уравнения (линейное или квадратичное).");

        var points = GetPoints();
        if (chkQuad.Checked && points.Count < 3)
          throw new Exception("Для квадратичной аппроксимации нужно минимум 3 точки.");
        if (chkLinear.Checked && points.Count < 2)
          throw new Exception("Для линейной аппроксимации нужно минимум 2 точки.");

        bool hasPredict = false;
        double predictX = 0;
        if (!string.IsNullOrWhiteSpace(txtPredictX.Text)) {
          if (!TryParseDouble(txtPredictX.Text, out predictX))
            throw new Exception("Поле 'Предсказание для x_n' должно содержать число.");
          hasPredict = true;
        }

        chart1.Series["Points"].Points.Clear();
        chart1.Series["Linear"].Points.Clear();
        chart1.Series["Quadratic"].Points.Clear();

        foreach (var p in points) {
          chart1.Series["Points"].Points.AddXY(p.x, p.y);
        }

        double minX = points.Min(p => p.x);
        double maxX = points.Max(p => p.x);
        if (hasPredict) {
          minX = Math.Min(minX, predictX);
          maxX = Math.Max(maxX, predictX);
        }
        double pad = (maxX - minX) * 0.1;
        if (pad < 0.5) pad = 1.0;
        minX -= pad;
        maxX += pad;

        List<string> lines = new List<string>();
        int plotSteps = 300;
        double step = (maxX - minX) / plotSteps;

        if (chkLinear.Checked) {
          double[] c = FitPolynomial(points, 1);
          for (int i = 0; i <= plotSteps; i++) {
            double x = minX + i * step;
            chart1.Series["Linear"].Points.AddXY(x, c[0] + c[1] * x);
          }

          string formula = $"Линейная:     y = {c[1]:F4}x {FormatSigned(c[0])}";
          if (hasPredict) {
            double py = c[0] + c[1] * predictX;
            formula += $"   |   y({predictX:G6}) = {py:F4}";
          }
          lines.Add(formula);
        }

        if (chkQuad.Checked) {
          double[] c = FitPolynomial(points, 2);
          for (int i = 0; i <= plotSteps; i++) {
            double x = minX + i * step;
            chart1.Series["Quadratic"].Points.AddXY(x, c[0] + c[1] * x + c[2] * x * x);
          }

          string formula = $"Квадратичная: y = {c[2]:F4}x² {FormatSigned(c[1])}x {FormatSigned(c[0])}";
          if (hasPredict) {
            double py = c[0] + c[1] * predictX + c[2] * predictX * predictX;
            formula += $"   |   y({predictX:G6}) = {py:F4}";
          }
          lines.Add(formula);
        }

        lblResult.Text = string.Join(Environment.NewLine, lines);
        chart1.ChartAreas[0].RecalculateAxesScale();
      }
      catch (Exception ex) {
        MessageBox.Show(ex.Message, "Ошибка расчёта", MessageBoxButtons.OK, MessageBoxIcon.Warning);
      }
    }

    private double[] FitPolynomial(List<(double x, double y)> points, int degree) {
      int m = degree + 1;
      double[,] a = new double[m, m];
      double[] b = new double[m];

      for (int row = 0; row < m; row++) {
        for (int col = 0; col < m; col++) {
          double sum = 0;
          foreach (var p in points) sum += Math.Pow(p.x, row + col);
          a[row, col] = sum;
        }
        double sumY = 0;
        foreach (var p in points) sumY += p.y * Math.Pow(p.x, row);
        b[row] = sumY;
      }

      return SolveGaussian(a, b);
    }

    private double[] SolveGaussian(double[,] a, double[] b) {
      int n = b.Length;
      double[,] m = (double[,])a.Clone();
      double[] r = (double[])b.Clone();

      for (int k = 0; k < n; k++) {
        int maxRow = k;
        for (int i = k + 1; i < n; i++) {
          if (Math.Abs(m[i, k]) > Math.Abs(m[maxRow, k])) maxRow = i;
        }

        if (Math.Abs(m[maxRow, k]) < 1e-12)
          throw new Exception("Система вырождена (возможно, все X одинаковые).");

        if (maxRow != k) {
          for (int j = k; j < n; j++) {
            double tmp = m[k, j];
            m[k, j] = m[maxRow, j];
            m[maxRow, j] = tmp;
          }
          double tmpB = r[k];
          r[k] = r[maxRow];
          r[maxRow] = tmpB;
        }

        for (int i = k + 1; i < n; i++) {
          double factor = m[i, k] / m[k, k];
          for (int j = k; j < n; j++) m[i, j] -= factor * m[k, j];
          r[i] -= factor * r[k];
        }
      }

      double[] x = new double[n];
      for (int i = n - 1; i >= 0; i--) {
        double sum = r[i];
        for (int j = i + 1; j < n; j++) sum -= m[i, j] * x[j];
        x[i] = sum / m[i, i];
      }
      return x;
    }

    private void GenMenu_Click(object sender, EventArgs e) {
      try {
        if (!TryParseDouble(txtFrom.Text, out double from))
          throw new Exception("Поле 'От' должно быть числом.");
        if (!TryParseDouble(txtTo.Text, out double to))
          throw new Exception("Поле 'До' должно быть числом.");
        if (from >= to)
          throw new Exception("Значение 'От' должно быть меньше 'До'.");
        if (!int.TryParse(txtCount.Text.Trim(), out int count) || count < 3)
          throw new Exception("Количество точек n должно быть целым числом >= 3.");

        Random rnd = new Random();
        double a2 = (rnd.NextDouble() - 0.5) * 1.2;
        double a1 = (rnd.NextDouble() - 0.5) * 4.0;
        double a0 = (rnd.NextDouble() - 0.5) * 6.0;

        dgvPoints.Rows.Clear();
        double step = (to - from) / (count - 1);
        for (int i = 0; i < count; i++) {
          double x = Math.Round(from + i * step + (rnd.NextDouble() - 0.5) * step * 0.3, 2);
          double noise = (rnd.NextDouble() - 0.5) * 3.0;
          double y = Math.Round(a2 * x * x + a1 * x + a0 + noise, 2);
          dgvPoints.Rows.Add(x.ToString("G"), y.ToString("G"));
        }
      }
      catch (Exception ex) {
        MessageBox.Show(ex.Message, "Ошибка генерации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
      }
    }

    private void LoadFileMenu_Click(object sender, EventArgs e) {
      using (OpenFileDialog ofd = new OpenFileDialog()) {
        ofd.Filter = "Excel, CSV и текстовые файлы (*.xlsx;*.csv;*.txt)|*.xlsx;*.csv;*.txt|Все файлы (*.*)|*.*";
        if (ofd.ShowDialog() != DialogResult.OK) return;

        try {
          List<(double x, double y)> pts = Path.GetExtension(ofd.FileName).Equals(".xlsx", StringComparison.OrdinalIgnoreCase)
            ? ReadXlsxPoints(ofd.FileName)
            : ParseTextPoints(File.ReadAllLines(ofd.FileName));

          if (pts.Count == 0)
            throw new Exception("В файле не найдено пар чисел (X, Y).");

          FillGrid(pts);
        }
        catch (Exception ex) {
          MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
      }
    }

    private void LoadGoogleMenu_Click(object sender, EventArgs e) {
      string url = AskUrl();
      if (string.IsNullOrWhiteSpace(url)) return;

      try {
        Match m = Regex.Match(url, @"/spreadsheets/d/([a-zA-Z0-9-_]+)");
        if (!m.Success)
          throw new Exception("Неверная ссылка на Google Таблицу.");

        string csvUrl = $"https://docs.google.com/spreadsheets/d/{m.Groups[1].Value}/export?format=csv";
        using (WebClient wc = new WebClient { Encoding = Encoding.UTF8 }) {
          string content = wc.DownloadString(csvUrl);
          var pts = ParseTextPoints(content.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries));
          if (pts.Count == 0)
            throw new Exception("В таблице не найдено пар чисел (X, Y). Убедитесь, что доступ открыт по ссылке.");

          FillGrid(pts);
        }
      }
      catch (Exception ex) {
        MessageBox.Show($"Ошибка загрузки Google Таблицы: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
      }
    }

    private string AskUrl() {
      using (Form d = new Form()) {
        d.Text = "Google Таблица";
        d.FormBorderStyle = FormBorderStyle.FixedDialog;
        d.StartPosition = FormStartPosition.CenterParent;
        d.ClientSize = new Size(420, 105);
        d.MaximizeBox = false;
        d.MinimizeBox = false;

        Label lbl = new Label { Text = "Вставьте ссылку на Google Таблицу (доступ по ссылке):", Left = 12, Top = 12, AutoSize = true };
        TextBox txt = new TextBox { Left = 12, Top = 34, Width = 396 };
        Button ok = new Button { Text = "Загрузить", Left = 248, Top = 68, Width = 78, DialogResult = DialogResult.OK };
        Button cancel = new Button { Text = "Отмена", Left = 332, Top = 68, Width = 76, DialogResult = DialogResult.Cancel };

        d.Controls.AddRange(new Control[] { lbl, txt, ok, cancel });
        d.AcceptButton = ok;
        d.CancelButton = cancel;

        return d.ShowDialog(this) == DialogResult.OK ? txt.Text.Trim() : null;
      }
    }

    private List<(double x, double y)> ParseTextPoints(string[] lines) {
      List<(double x, double y)> result = new List<(double x, double y)>();
      foreach (string line in lines) {
        string[] parts = line.Split(new[] { ';', '\t', ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);
        List<double> nums = new List<double>();
        foreach (string p in parts) {
          if (TryParseDouble(p, out double v)) nums.Add(v);
        }
        if (nums.Count >= 2) result.Add((nums[0], nums[1]));
      }
      return result;
    }

    private List<(double x, double y)> ReadXlsxPoints(string path) {
      List<(double x, double y)> result = new List<(double x, double y)>();
      XNamespace ns = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";

      using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
      using (ZipArchive zip = new ZipArchive(fs, ZipArchiveMode.Read)) {
        List<string> shared = new List<string>();
        ZipArchiveEntry ssEntry = zip.GetEntry("xl/sharedStrings.xml");
        if (ssEntry != null) {
          using (Stream st = ssEntry.Open()) {
            XDocument doc = XDocument.Load(st);
            foreach (XElement si in doc.Descendants(ns + "si"))
              shared.Add(string.Concat(si.Descendants(ns + "t").Select(t => t.Value)));
          }
        }

        ZipArchiveEntry sheet = zip.GetEntry("xl/worksheets/sheet1.xml")
          ?? zip.Entries.FirstOrDefault(en => en.FullName.StartsWith("xl/worksheets/sheet") && en.FullName.EndsWith(".xml"));
        if (sheet == null) return result;

        using (Stream st = sheet.Open()) {
          XDocument doc = XDocument.Load(st);
          foreach (XElement row in doc.Descendants(ns + "row")) {
            List<double> rowNums = new List<double>();
            foreach (XElement c in row.Elements(ns + "c")) {
              string type = (string)c.Attribute("t");
              string text = null;
              if (type == "s") {
                string v = (string)c.Element(ns + "v");
                if (int.TryParse(v, out int idx) && idx >= 0 && idx < shared.Count) text = shared[idx];
              }
              else if (type == "inlineStr") {
                XElement isEl = c.Element(ns + "is");
                if (isEl != null) text = string.Concat(isEl.Descendants(ns + "t").Select(t => t.Value));
              }
              else {
                text = (string)c.Element(ns + "v");
              }

              if (TryParseDouble(text, out double d)) rowNums.Add(d);
            }
            if (rowNums.Count >= 2) result.Add((rowNums[0], rowNums[1]));
          }
        }
      }
      return result;
    }

    private void FillGrid(List<(double x, double y)> pts) {
      dgvPoints.Rows.Clear();
      foreach (var p in pts) {
        dgvPoints.Rows.Add(p.x.ToString("G"), p.y.ToString("G"));
      }
    }

    private void ClearMenu_Click(object sender, EventArgs e) {
      dgvPoints.Rows.Clear();
      chart1.Series["Points"].Points.Clear();
      chart1.Series["Linear"].Points.Clear();
      chart1.Series["Quadratic"].Points.Clear();
      lblResult.Text = "Формулы и предсказание:";
    }

    private void ExitMenu_Click(object sender, EventArgs e) {
      Close();
    }

    private static string FormatSigned(double val) {
      return val >= 0 ? $"+ {val:F4}" : $"- {Math.Abs(val):F4}";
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