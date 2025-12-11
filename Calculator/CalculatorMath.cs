namespace Calculator
{
    public static class CalculatorMath
    {
        /// <summary>
        /// Находит элемент матрицы, значение которого наиболее близко к среднему всех элементов.
        /// Возвращает : (rowIndex, colIndex, elementValue, average).
        /// </summary>
        public static (int Row, int Col, int Value, double Average) FindClosestToAverage(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            // 1) Считаем среднее значение всех элементов
            int sum = 0;
            int count = rows * cols;
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    sum += matrix[i, j];

            double avg = (double)sum / count;

            // 2) Ищем элемент с минимальной абсолютной разницей avg
            double bestDiff = double.MaxValue;
            int bestRow = 0, bestCol = 0, bestValue = matrix[0, 0];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    double diff = Math.Abs(matrix[i, j] - avg);
                    if (diff < bestDiff)
                    {
                        bestDiff = diff;
                        bestRow = i;
                        bestCol = j;
                        bestValue = matrix[i, j];
                    }
                }
            }

            return (bestRow, bestCol, bestValue, avg);
        }
    }
}

