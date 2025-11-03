using System;
using System.Data;
using System.Windows;

namespace ArrayTask3WPF
{
    public partial class MainWindow : Window
    {
        private double[,] matrix;
        private readonly Random rand = new Random();

        public MainWindow()
        {
            InitializeComponent();
        }

        // --- Генерація матриці ---
        private void Generate_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(RowsBox.Text, out int n) ||
                !int.TryParse(ColsBox.Text, out int m) ||
                n <= 0 || m <= 0)
            {
                MessageBox.Show("Введіть правильні значення n і m!");
                return;
            }

            matrix = new double[n, m];
            for (int i = 0; i < n; i++)
                for (int j = 0; j < m; j++)
                    matrix[i, j] = Math.Round(-12.3 + rand.NextDouble() * (126.3 + 12.3), 1);

            ShowMatrix(matrix);
            ResultText.Text = "Матриця згенерована.";
        }

        // --- Виведення у DataGrid ---
        private void ShowMatrix(double[,] mat)
        {
            int rows = mat.GetLength(0);
            int cols = mat.GetLength(1);
            DataTable dt = new DataTable();

            for (int j = 0; j < cols; j++)
                dt.Columns.Add($"Стовпець {j + 1}", typeof(double));

            for (int i = 0; i < rows; i++)
            {
                DataRow row = dt.NewRow();
                for (int j = 0; j < cols; j++)
                    row[j] = mat[i, j];
                dt.Rows.Add(row);
            }

            MatrixGrid.ItemsSource = dt.DefaultView;
        }

        // --- Обчислення сум стовпців ---
        private void Sums_Click(object sender, RoutedEventArgs e)
        {
            if (matrix == null)
            {
                MessageBox.Show("Спочатку згенеруйте матрицю!");
                return;
            }

            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            double[] sums = new double[m];
            for (int j = 0; j < m; j++)
            {
                double sum = 0;
                for (int i = 0; i < n; i++)
                    sum += matrix[i, j];
                sums[j] = Math.Round(sum, 1);
            }

            double max = double.MinValue;
            foreach (var s in sums)
                if (s > max) max = s;

            ResultText.Text = $"Суми стовпців: {string.Join("; ", sums)}\nНайбільша сума = {max}";
        }

        // --- Обмін рядків ---
        private void Swap_Click(object sender, RoutedEventArgs e)
        {
            if (matrix == null)
            {
                MessageBox.Show("Спочатку згенеруйте матрицю!");
                return;
            }

            int n = matrix.GetLength(0);
            for (int i = 0; i < n / 2; i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    double temp = matrix[i, j];
                    matrix[i, j] = matrix[n - 1 - i, j];
                    matrix[n - 1 - i, j] = temp;
                }
            }

            ShowMatrix(matrix);
            ResultText.Text = "Рядки поміняно місцями.";
        }
    }
}
