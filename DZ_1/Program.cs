using System.Collections;
using static DZ_1.Program;

namespace DZ_1
{
    internal class Program
    {
        public class Matrix
        {
            private int _m;
            private int _n;
            private int[,] _elements;

            public  int M { get { return _m; } }
            public int N { get { return _n; } }

            public int this[int m, int n]
            {
                get { return _elements[m, n]; }
                set { _elements[m, n] = value; }
            }
            public Matrix(int m, int n)
            {
                _m = m;
                _n = n;
                _elements = new int[_m, _n];
            }
            public Matrix(int m, int n, int minValue, int maxValue) : this(m, n)
            {
                Random rand = new Random();
                for (int i = 0; i < m; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        _elements[i, j] = rand.Next(minValue, maxValue);
                    }
                }
            }
            //Примечание: Далее идёт код сгенерированный нейронкой, пока я хз как он работает
            public enum NeighborSumMode
            {
                WithCurrent,    // С учетом текущего элемента
                WithoutCurrent  // Без текущего элемента
            }

            // Метод вычисления матрицы сумм соседей
            public Matrix CalculateNeighborSum(NeighborSumMode mode = NeighborSumMode.WithCurrent)
            {
                Matrix result = new Matrix(_m, _n);

                for (int i = 0; i < _m; i++)
                {
                    for (int j = 0; j < _n; j++)
                    {
                        result[i, j] = CalculateCellNeighborSum(i, j, mode);
                    }
                }

                return result;
            }

            // Вспомогательный метод для вычисления суммы соседей одной ячейки
            private int CalculateCellNeighborSum(int row, int col, NeighborSumMode mode)
            {
                int sum = 0;

                // Перебираем всех соседей (включая диагональных)
                for (int i = -1; i <= 1; i++)
                {
                    for (int j = -1; j <= 1; j++)
                    {
                        int neighborRow = row + i;
                        int neighborCol = col + j;

                        // Проверяем, находится ли сосед в пределах матрицы
                        if (neighborRow >= 0 && neighborRow < _m &&
                            neighborCol >= 0 && neighborCol < _n)
                        {
                            // В зависимости от режима, включаем или исключаем текущий элемент
                            if (mode == NeighborSumMode.WithCurrent || (mode == NeighborSumMode.WithoutCurrent && (i != 0 || j != 0)))
                            {
                                sum += _elements[neighborRow, neighborCol];
                            }
                        }
                    }
                }

                return sum;
            }

          
            
            //Конец кода нейронки
            public static bool IsValidMult(Matrix a, Matrix b)
            {
                return a.N != b.M ? false : true;
            }
            public static bool IsValidAddandDesc(Matrix a, Matrix b)
            {
                return a.N == b.N && a.M == b.M ? true : false;
            }
            public static Matrix operator +(Matrix a, Matrix b)
            {

                Matrix c = new Matrix(a.N, b.M);
                for (int i = 0; i < c.M; i++)
                {
                    for (int j = 0; j < c.N; j++)
                    {
                        c[i, j] = a[i, j] + b[i, j];
                    }
                }
                return c;

            }
            public static Matrix operator -(Matrix a, Matrix b)
            {

                Matrix c = new Matrix(a.N, b.M);
                for (int i = 0; i < c.M; i++)
                {
                    for (int j = 0; j < c.N; j++)
                    {
                        c[i, j] = a[i, j] - b[i, j];
                    }
                }
                return c;

            }
            public static Matrix operator *(Matrix a, Matrix b)
            {

                Matrix c = new Matrix(a.M, b.N);
                for (int i = 0; i < c.M; i++)
                {
                    for (int j = 0; j < c.N; j++)
                    {
                        for (int k = 0; k < a.N; k++)
                        {
                            c[i, j] += a[i, k] * b[k, j];
                        }
                    }
                }
                return c;

            }
            public static bool[,] Equalence(Matrix a, Matrix b)
            {
                bool[,] equal = new bool[a.M, a.N];

                for (int i = 0; i < a.M; i++)
                {
                    for (int j = 0; j < a.N; j++)
                    {
                        if (a[i, j] == b[i, j])
                        {
                            equal[i, j] = true;
                        }
                        else
                        {
                            equal[i, j] = false;
                        }

                    }
                }
                return equal;
            }
            public static double Determinant(Matrix a)
            {
                
                if (a.M == 1) return a[0, 0];
                if (a.M == 2) return a[0, 0] * a[1, 1] - a[0, 1] * a[1, 0];

                double determinant = 0;


                for (int j = 0; j < a.M; j++)
                {
                   Matrix minor = GetMinor(a, 0, j);
                    determinant += Math.Pow(-1, j) * a[0, j] * Determinant(minor);
                }

                return determinant;
            }
            private static Matrix GetMinor(Matrix matrix, int row, int col)
            {
                int m = matrix.M;
                Matrix minor = new Matrix(m-1,m-1);

                int minorM= 0, minorN= 0;
                for (int i = 0; i < m; i++)
                {
                    for (int j = 0; j < m; j++)
                    {
                        if (i != row && j != col)
                        {
                            minor[minorM, minorN] = matrix[i, j];
                            minorN++;
                        }
                        if (minorN == m - 1)
                        {
                            minorN = 0;
                            minorM++;
                        }
                    }
                }

                return minor;
            }
            public int SumMainDiagonal()
            {

                if (M == N)
                {
                    int sum = 0;
                    for (int i = 0; i < M; i++)
                    {
                        sum += _elements[i, i];
                    }
                    return sum;
                }
                return -1;
            }
            public int SumOfSecDiagonal()
            {

                if (M == N)
                {
                    int sum = 0;
                    int j = M - 1;
                    for (int i = 0; i < M; i++)
                    {

                        sum += _elements[i, j];
                        j--;
                    }
                    return sum;
                }
                return -1;
            }

            public void Print()
            {
                for (int i = 0; i < _m; i++)
                {
                    for (int j = 0; j < _n; j++)
                    {
                        Console.Write(_elements[i, j] + "\t");
                    }
                    Console.WriteLine();
                }
            }

        }
        public static int FillInt(string description)
        {
            Console.WriteLine(description);
            while (true)
            {
                try
                {
                    int num;
                    if (!int.TryParse(Console.ReadLine(), out num))
                        throw new Exception("Некорректный тип данных");

                    return num;
                }
                catch (Exception e)
                {
                    Console.WriteLine("Error! - " + e.Message);
                }

            }
        }
        public static string ChoseMatrix()
        {
            Console.WriteLine("Выберите матрицу(А или В)");
            while (true)
            {
                try
                {
                    string m = Console.ReadLine();
                    if (m == "A" || m == "B")
                        return m;

                    throw new Exception("Некорректный ввод! Введите либо А либо В");

           
                }
                catch (Exception e)
                {
                    Console.WriteLine("Error! - " + e.Message);
                }

            }
        }
        public static void InputElements(Matrix matrix)
        {
            for (int i = 0; i < matrix.M; i++)
            {
                Console.WriteLine("Строка: " + i);
                for (int j = 0; j < matrix.N; j++)
                {
                    matrix[i, j] = FillInt("Введите элемент в столбце: " + j);
                }
            }
        }
        public static void InputLength(out int m, out int n)
        {
            while (true)
            {
                try
                {
                    m = FillInt("Введите количество строк");
                    n = FillInt("Введите количество столбцов");
                    if (m < 0 || n < 0)
                    {
                        throw new Exception("Число должно быть положительным");
                    }
                    return;
                }
                catch (Exception e)
                {
                    Console.WriteLine("Ошибка: " + e.Message);
                }
            }
        }
        public static void InputValue(out int max, out int min)
        {
            while (true)
            {
                try
                {
                    min = FillInt("Введите минимально допустимое значение элементов");
                    max = FillInt("Введите максимально допустимое значение элементов");
                    if (min > max)
                    {
                        throw new Exception("Минимально допустимое значение больше максимального!");
                    }

                    return;
                }
                catch (Exception e)
                {
                    Console.WriteLine("Ошибка: " + e.Message);
                }
            }
        }
        static void Main(string[] args)
        {
            Matrix A = null;
            Matrix B = null;
            int m, n, minValue, maxValue;
            bool isFill = false;
            Console.WriteLine("Выберите режим заполнения матрицы: ");
            Console.WriteLine("1) Ввод каждого элемента с клавиатуры");
            Console.WriteLine("2) Автозаполнение случайными элементами");
            while (!isFill)
            {
                int fillmode = FillInt("");
                switch (fillmode)
                {
                    case 1:
                        InputLength(out m, out n);
                        A = new Matrix(m, n);
                        InputLength(out m, out n);
                        B = new Matrix(m, n);
                        Console.WriteLine("Введите матрицу A");
                        InputElements(A);
                        Console.WriteLine("Введите матрицу B");
                        InputElements(B);
                        isFill = true;
                        break;
                    case 2:
                        InputValue(out maxValue, out minValue);
                        Console.WriteLine("Введите размерность для A");
                        InputLength(out m, out n);
                        A = new Matrix(m, n, minValue, maxValue);
                        Console.WriteLine("Введите размерность для B");
                        InputLength(out m, out n);
                        B = new Matrix(m, n, minValue, maxValue);
                        isFill = true;
                        break;
                    default:
                        Console.WriteLine("Введено некорректное значение");
                        break;

                }
            }


            Console.WriteLine("Исходная матрица А:");
            A.Print();
            Console.WriteLine("Исходная матрица B:");
            B.Print();


            Console.WriteLine($"Сумма главной и побочной диагоналей матрицы А: {A.SumMainDiagonal()} , {A.SumOfSecDiagonal()}");
            if (Matrix.IsValidAddandDesc(A, B))
            {

                string input = ChoseMatrix();
                switch(input)
                {
                    case "A":
                    Console.WriteLine("Определитель матрицы A: " + Matrix.Determinant(A));
                    break;
                    case "B":
                         Console.WriteLine("Определитель матрицы B: " + Matrix.Determinant(B));
                        break;
                }
                Console.WriteLine("C = A + B:");
                Matrix C = A + B;

                C.Print();
                
                /*
               Console.WriteLine("C = B + A:");
               C = B + A; 
               C.Print();
               Console.WriteLine("C = A - B:");
              C = A - B; 
                C.Print();
               Console.WriteLine("C = B - A:");
               C = B - A - A; 
               C.Print();
               */
            }
            else
            {
                Console.WriteLine("Невозможно сложить или вычесть матрицы А и В т.к матрицы разного размера");
            }
            if (Matrix.IsValidMult(A, B))
            {
                Console.WriteLine("C = A * B:");
                Matrix C = A * B;

                C.Print();
                bool[,] equal = Matrix.Equalence(A, B);

                Console.WriteLine("Матрица эквивалетности A и B");
                for (int i = 0; i < equal.GetLength(0); i++)
                {
                    for (int j = 0; j < equal.GetLength(1); j++)
                    {
                        Console.Write($"{equal[i, j]} ");
                    }
                    Console.WriteLine();
                }

            }
            else
            {

                Console.WriteLine("Матрица С не определена т.к количество столбцов не соответствует количеству строк");
            }
            Matrix sumWithCurrent = A.CalculateNeighborSum(Matrix.NeighborSumMode.WithCurrent);
            Console.WriteLine("Сумма всех соседей матрицы A (включая текущий элемент):");
            sumWithCurrent.Print();

            Matrix sumWithoutCurrent = B.CalculateNeighborSum(Matrix.NeighborSumMode.WithoutCurrent);
            Console.WriteLine("Сумма всех соседей матрицы B(без текущего элемента):");
            sumWithoutCurrent.Print();
        }
    
    }
}
