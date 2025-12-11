
using System.Data;
namespace ArrayManager
{
    public static class ArrayManager
    {
        /// <summary>
        /// Заполняет матрицу случайными числами в диапазоне [min, max].
        /// </summary>
        public static void Fill(int[,] matrix, int min, int max)
        {
            // Создаём Random локально (в реальном приложении можно сделать статическим, но для простоты - локально)
            Random rnd = new Random();
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    matrix[i, j] = rnd.Next(min, max + 1);
        }

        /// <summary>
        /// Сохраняет матрицу в текстовый файл в формате:
        /// строка: rows
        /// строка: cols
        /// затем rows строк по cols значений, разделённых пробелом.
        /// </summary>
        public static void SaveToFile(int[,] matrix, string path)
        {
            using (StreamWriter writer = new StreamWriter(path))
            {
                int rows = matrix.GetLength(0);
                int cols = matrix.GetLength(1);

                writer.WriteLine(rows);
                writer.WriteLine(cols);

                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < cols; j++)
                        writer.Write(matrix[i, j] + " ");
                    writer.WriteLine();
                }
            }
        }

        /// <summary>
        /// Загружает матрицу из файла, созданного методом SaveToFile.
        /// Возвращает null, если файл не найден.
        /// </summary>
        public static int[,] LoadFromFile(string path)
        {
            if (!File.Exists(path)) return null;

            using (StreamReader reader = new StreamReader(path))
            {
                int rows = int.Parse(reader.ReadLine());
                int cols = int.Parse(reader.ReadLine());
                int[,] matrix = new int[rows, cols];

                for (int i = 0; i < rows; i++)
                {
                    string[] parts = reader.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    for (int j = 0; j < cols; j++)
                        matrix[i, j] = int.Parse(parts[j]);
                }

                return matrix;
            }
        }

        /// <summary>
        /// Преобразует двумерный int[,] в DataTable для привязки к DataGrid.
        /// </summary>
        public static DataTable ToDataTable(this int[,] matrix)
        {
            DataTable dt = new DataTable();
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            for (int j = 0; j < cols; j++)
                dt.Columns.Add("Col " + (j + 1), typeof(int));

            for (int i = 0; i < rows; i++)
            {
                DataRow row = dt.NewRow();
                for (int j = 0; j < cols; j++)
                    row[j] = matrix[i, j];
                dt.Rows.Add(row);
            }

            return dt;
        }
    }
}


