using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mathhhh
{
    internal class Matrix
    {
        public static string Tostring(double[,] matrix, int round)
        {
            int row = matrix.GetLength(0);
            int col = matrix.GetLength(1);
            string result = string.Empty;

            for (int i = 0; i < row; i++)
            {
                result += "|\t";
                for (int j = 0; j < col; j++)
                {
                    result += Math.Round(matrix[i, j], round).ToString() + "\t";

                }
                result += "|\n";

            }
            return result;
        }

        public static double[,] ScalarMultiply(double scalar, double[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            double[,] result = new double[rows, cols];
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    result[i, j] = scalar * matrix[i, j];
                }
            }
            return result;
        }

        public static double[,] Multiply(double[,] A, double[,] B)
        {
            int aRows = A.GetLength(0);
            int aCols = A.GetLength(1);
            int bRows = B.GetLength(0);
            int bCols = B.GetLength(1);
            if (aCols != bRows)
                throw new ArgumentException("Incompatible matrix dimensions");
            double[,] result = new double[aRows, bCols];
            for (int i = 0; i < aRows; i++)
            {
                for (int j = 0; j < bCols; j++)
                {
                    for (int k = 0; k < aCols; k++)
                    {
                        result[i, j] += A[i, k] * B[k, j];
                    }
                }
            }
            return result;
        }

        public static double[,] InverseMultiply(double[,] A, double[,] B)
        {
            return Multiply(Inverse(A), B);


        }

        public static double[,] Transpose(double[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            double[,] transposed = new double[cols, rows];
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    transposed[j, i] = matrix[i, j];
                }
            }
            return transposed;
        }

        public static double[,] Add(double[,] A, double[,] B)
        {
            int rows = A.GetLength(0);
            int cols = A.GetLength(1);
            if (rows != B.GetLength(0) || cols != B.GetLength(1))
                throw new ArgumentException("Incompatible matrix dimensions");
            double[,] result = new double[rows, cols];
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    result[i, j] = A[i, j] + B[i, j];
                }
            }
            return result;
        }

        public static double[,] Subtract(double[,] A, double[,] B)
        {
            int rows = A.GetLength(0);
            int cols = A.GetLength(1);
            if (rows != B.GetLength(0) || cols != B.GetLength(1))
                throw new ArgumentException("Incompatible matrix dimensions");
            double[,] result = new double[rows, cols];
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    result[i, j] = A[i, j] - B[i, j];
                }
            }
            return result;
        }

        public static double[,] SubMatrix(double[,] matrix, int skiprow, int skipcol)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            double[,] result = new double[rows - 1, cols - 1];
            int r = 0;
            for (int i = 0; i < rows; i++)
            {
                if (i == skiprow) continue;
                int c = 0;
                for (int j = 0; j < cols; j++)
                {
                    if (j == skipcol) continue;
                    result[r, c] = matrix[i, j];
                    c++;
                }
                r++;
            }
            return result;
        }

        public static double LUDeterminant(double[,] matrix)
        {
            int n = matrix.GetLength(0);
            if (n != matrix.GetLength(1))
                throw new ArgumentException("Matrix must be square");
            var lu = CroutLU(matrix);
            double[,] L = lu[0];
            double[,] U = lu[1];
            double detL = 1;
            double detU = 1;
            for (int i = 0; i < n; i++)
            {
                detL *= L[i, i];
                detU *= U[i, i];
            }
            return detL * detU;
        }
        public static double Determinant(double[,] matrix)
        {
            int n = matrix.GetLength(0);
            if (n != matrix.GetLength(1))
                throw new ArgumentException("Matrix must be square");
            if (n == 1)
                return matrix[0, 0];
            if (n == 2)
                return matrix[0, 0] * matrix[1, 1] - matrix[0, 1] * matrix[1, 0];
            if (n == 3)
                {
                return matrix[0, 0] * (matrix[1, 1] * matrix[2, 2] - matrix[1, 2] * matrix[2, 1])
                     - matrix[0, 1] * (matrix[1, 0] * matrix[2, 2] - matrix[1, 2] * matrix[2, 0])
                     + matrix[0, 2] * (matrix[1, 0] * matrix[2, 1] - matrix[1, 1] * matrix[2, 0]);
            }

            if (HasUpperTriangularForm(matrix) || HasLowerTriangularForm(matrix))
            {
                double prod = 1;
                for (int i = 0; i < n; i++)
                {
                    prod *= matrix[i, i];
                }
                return prod;
            }

            double det = 0;
            for (int j = 0; j < n; j++)
            {
                det += (j % 2 == 0 ? 1 : -1) * matrix[0, j] * Determinant(SubMatrix(matrix, 0, j));
            }
            return det;
        }

        public static double[,] Inverse(double[,] matrix)
        {
            int n = matrix.GetLength(0);
            if (n != matrix.GetLength(1))
                throw new ArgumentException("Matrix must be square");
            double det = Determinant(matrix);
            if (det == 0)
                throw new ArgumentException("Matrix is singular and cannot be inverted");
            double[,] adjugate = Adjugate(matrix);
            double[,] inverse = new double[n, n];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    inverse[i, j] = adjugate[i, j] / det;
                }
            }
            return inverse;
        }

        public static double[,] Identity(int size)
        {
            double[,] identity = new double[size, size];
            for (int i = 0; i < size; i++)
            {
                identity[i, i] = 1;
            }
            return identity;
        }

        public static double[,] Adjugate(double[,] aatrix)
        {
            int n = aatrix.GetLength(0);
            if (n != aatrix.GetLength(1))
                throw new ArgumentException("Matrix must be square");
            double[,] adjugate = new double[n, n];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    double sign = ((i + j) % 2 == 0) ? 1 : -1;
                    adjugate[j, i] = sign * Determinant(SubMatrix(aatrix, i, j));
                }
            }
            return adjugate;
        }

        public static double[,] Cofactors(double[,] matrix)
        {
            return Transpose(Adjugate(matrix));
        }

        public static double[,] RREF(double[,] matrix)
        {
            double[,] rref = (double[,])matrix.Clone();
            int rowCount = rref.GetLength(0);
            int colCount = rref.GetLength(1);

            int pivotRow = 0;

            for (int pivotCol = 0; pivotCol < colCount && pivotRow < rowCount; pivotCol++)
            {
                int maxRow = pivotRow;
                for (int r = pivotRow + 1; r < rowCount; r++)
                {
                    if (Math.Abs(rref[r, pivotCol]) > Math.Abs(rref[maxRow, pivotCol]))
                    {
                        maxRow = r;
                    }
                }

                if (maxRow != pivotRow)
                {
                    var rowA = getRow(rref, pivotRow);
                    var rowB = getRow(rref, maxRow);

                    rref = setRow(rref, pivotRow, rowB);
                    rref = setRow(rref, maxRow, rowA);
                }

                double pivot = rref[pivotRow, pivotCol];

                if (pivot == 0)
                {
                    pivotRow++;
                    continue;
                }

                if (pivot != 1)
                {
                    var row = getRow(rref, pivotRow);
                    for (int c = 0; c < colCount; c++)
                        row[0, c] /= pivot;

                    rref = setRow(rref, pivotRow, row);
                }

                var pivotRowData = getRow(rref, pivotRow);

                for (int r = 0; r < rowCount; r++)
                {
                    if (r == pivotRow) continue;

                    double factor = rref[r, pivotCol];
                    if (factor == 0) continue;

                    var target = getRow(rref, r);

                    for (int c = 0; c < colCount; c++)
                        target[0, c] -= factor * pivotRowData[0, c];

                    rref = setRow(rref, r, target);
                }
                pivotRow++;
            }
            


            return rref;
        }

        public static double[,] REF(double[,] matrix)
        {
            double[,] rref = (double[,])matrix.Clone();
            int rowCount = rref.GetLength(0);
            int colCount = rref.GetLength(1);

            int pivotRow = 0;

            for (int pivotCol = 0; pivotCol < colCount && pivotRow < rowCount-1; pivotCol++)
            {

                int maxRow = pivotRow;
                for (int r = pivotRow + 1; r < rowCount; r++)
                {
                    if (Math.Abs(rref[r, pivotCol]) > Math.Abs(rref[maxRow, pivotCol]))
                    {
                        maxRow = r;
                    }
                }

                if(maxRow != pivotRow)
                {
                    var rowA = getRow(rref, pivotRow);
                    var rowB = getRow(rref, maxRow);

                    rref = setRow(rref, pivotRow, rowB);
                    rref = setRow(rref, maxRow, rowA);
                }

                double pivot = rref[pivotRow, pivotCol];

                if (pivot == 0)
                {
                    pivotRow++;
                    continue;
                }

                var pivotRowData = getRow(rref, pivotRow);

                for (int r = pivotRow; r < rowCount; r++)
                {
                    if (r == pivotRow) continue;

                    double factor = rref[r, pivotCol];
                    if (factor == 0) continue;

                    var target = getRow(rref, r);

                    for (int c = 0; c < colCount; c++)
                        target[0, c] -= (factor/pivot) * pivotRowData[0, c];

                    rref = setRow(rref, r, target);
                }

                pivotRow++;
            }

            return rref;
        }

        public static double[][,] CroutLU(double[,] matrix)
        {

            if (!IsSquare(matrix))
                throw new ArgumentException("Matrix must be square");

            int n = matrix.GetLength(0);


            double[,] L = new double[n, n];
            double[,] U = Identity(n);

            for (int i = 0; i < n; i++)
            {

                L[i, 0] = matrix[i, 0];

                if (i == 0)
                {
                    if (L[0, 0] == 0)
                    {
                        throw new Exception("Zero pivot encountered");
                    }

                    for (int j = 1; j < n; j++)
                    {
                        U[0, j] = matrix[0, j] / L[0, 0];
                    }

                    continue;
                }

                for (int j = 1; j < n; j++)
                {
                    double value = matrix[i, j];
                    int max = Math.Min(i, j);
                    for (int k = 0; k < max; k++)
                    {
                        value -= L[i, k] * U[k, j];
                    }
                        

                    if (i >= j)
                    {
                        L[i, j] = value;

                    }
                    else
                    {
                        if (L[i, i] == 0)
                            throw new Exception("Zero pivot encountered");

                        U[i, j] = value / L[i, i];


                    }
                }
            }

            return new double[][,] { L, U };
        }

        public static double[][,] CholeskyLU(double[,] A)
        {
            //ArrayList StepL = new ArrayList();
            if (!IsSquare(A))
                throw new ArgumentException("Matrix must be square");

            int n = A.GetLength(0);
            double[,] L = new double[n, n];

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j <= i; j++)
                {
                    //string subtractionSteps = "";
                    double sum = A[i, j];

                    for (int k = 0; k < j; k++) {
                        sum -= L[i, k] * L[j, k];
                        //subtractionSteps += $"- ({L[i,k]}*{L[j,k]}) ";
                    }

                    if (i == j)
                    {
                        if (sum <= 0)
                        {
                            throw new Exception("Matrix is not positive definite");
                        }

                        L[i, j] = Math.Sqrt(sum);
                        //StepL.Add($"L[{i + 1},{j + 1}] = sqrt({A[i, j]} {subtractionSteps}) = {L[i, j]}");
                    }
                    else
                    {
                        L[i, j] = sum / L[j, j];
                        //StepL.Add($"L[{i + 1},{j + 1}] = ({A[i, j]} {subtractionSteps}) / {L[j, j]} = {L[i, j]}");
                    }
                }
            }
            //foreach (string step in StepL)
            //{
            //    Console.WriteLine(step);
            //}
            return new double[][,] { L, Transpose(L) };
        }

        public string GetMatrixType(double[,] matrix)
        {
            if (IsIdentity(matrix))
                return "Identity Matrix";
            else if (IsDiagonal(matrix))
                return "Diagonal Matrix";
            else if (HasUpperTriangularForm(matrix))
                return "Upper Triangular Matrix";
            else if (HasLowerTriangularForm(matrix))
                return "Lower Triangular Matrix";
            else
                return "General Matrix";
        }

        public static bool IsDiagonal(double[,] matrix)
                {
                    int rows = matrix.GetLength(0);
                    int cols = matrix.GetLength(1);
                    if (rows != cols)
                        return false;
                    for (int i = 0; i < rows; i++)
                    {
                        for (int j = 0; j < cols; j++)
                        {
                            if (i != j && matrix[i, j] != 0)
                                return false;
                        }
                    }
                    return true;
                }

        public static bool IsIdentity(double[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            if (rows != cols)
                return false;
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (i == j && matrix[i, j] != 1)
                        return false;
                    if (i != j && matrix[i, j] != 0)
                        return false;
                }
            }
            return true;
        }

        public static bool IsSquare(double[,] matrix)
        {
            return matrix.GetLength(0) == matrix.GetLength(1);
        }

        public static bool IsZeroMatrix(double[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (matrix[i, j] != 0)
                        return false;
                }
            }
            return true;
        }

        public static bool IsEqual(double[,] A, double[,] B)
        {
            int rows = A.GetLength(0);
            int cols = A.GetLength(1);
            if (rows != B.GetLength(0) || cols != B.GetLength(1))
                return false;
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (A[i, j] != B[i, j])
                        return false;
                }
            }
            return true;
        }

        public static bool HasLowerTriangularForm(double[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            for (int i = 0; i < rows; i++)
            {
                for (int j = i + 1; j < cols; j++)
                {
                    if (matrix[i, j] != 0)
                        return false;
                }
            }
            return true;
        }

        public static bool HasUpperTriangularForm(double[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            for (int i = 1; i < rows; i++)
            {
                for (int j = 0; j < Math.Min(i, cols); j++)
                {
                    if (matrix[i, j] != 0)
                        return false;
                }
            }
            return true;
        }

        private static double[,] getRow(double[,] matrix, int row)
        {
            int cols = matrix.GetLength(1);
            double[,] result = new double[1, cols];
            for (int j = 0; j < cols; j++)
            {
                result[0, j] = matrix[row, j];
            }
            return result;
        }

        private static double[,] setRow(double[,] matrix, int row, double[,] newRow)
        {
            int cols = matrix.GetLength(1);
            double[,] result = (double[,])matrix.Clone();
            for (int j = 0; j < cols; j++)
            {
                result[row, j] = newRow[0, j];
            }
            return result;
        }

        private static double[,] getColumn(double[,] matrix, int col)
        {
            int rows = matrix.GetLength(0);
            double[,] result = new double[rows, 1];
            for (int i = 0; i < rows; i++)
            {
                result[i, 0] = matrix[i, col];
            }
            return result;
        }

        private static double[,] setColumn(double[,] matrix, int col, double[,] newCol)
        {
            int rows = matrix.GetLength(0);
            double[,] result = (double[,])matrix.Clone();
            for (int i = 0; i < rows; i++)
            {
                result[i, col] = newCol[i, 0];
            }
            return result;
        }
    }
}
