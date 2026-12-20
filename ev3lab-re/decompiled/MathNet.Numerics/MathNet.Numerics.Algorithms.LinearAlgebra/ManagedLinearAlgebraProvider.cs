using System;
using System.Numerics;
using MathNet.Numerics.Properties;
using MathNet.Numerics.Threading;

namespace MathNet.Numerics.Algorithms.LinearAlgebra;

public class ManagedLinearAlgebraProvider : ILinearAlgebraProvider, ILinearAlgebraProvider<double>, ILinearAlgebraProvider<float>, ILinearAlgebraProvider<Complex>, ILinearAlgebraProvider<Complex32>
{
	public virtual void AddVectorToScaledVector(double[] y, double alpha, double[] x, double[] result)
	{
		if (y == null)
		{
			throw new ArgumentNullException("y");
		}
		if (x == null)
		{
			throw new ArgumentNullException("x");
		}
		if (y.Length != x.Length)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength);
		}
		if (alpha == 0.0)
		{
			CommonParallel.For(0, y.Length, (int index) =>
			{
				result[index] = y[index];
			});
		}
		else if (alpha == 1.0)
		{
			CommonParallel.For(0, y.Length, (int index) =>
			{
				result[index] = y[index] + x[index];
			});
		}
		else
		{
			CommonParallel.For(0, y.Length, (int index) =>
			{
				result[index] = y[index] + alpha * x[index];
			});
		}
	}

	public virtual void ScaleArray(double alpha, double[] x, double[] result)
	{
		if (x == null)
		{
			throw new ArgumentNullException("x");
		}
		if (alpha == 0.0)
		{
			CommonParallel.For(0, x.Length, (int index) =>
			{
				result[index] = 0.0;
			});
		}
		else if (alpha == 1.0)
		{
			CommonParallel.For(0, x.Length, (int index) =>
			{
				result[index] = x[index];
			});
		}
		else
		{
			CommonParallel.For(0, x.Length, (int index) =>
			{
				result[index] = alpha * x[index];
			});
		}
	}

	public virtual double DotProduct(double[] x, double[] y)
	{
		if (y == null)
		{
			throw new ArgumentNullException("y");
		}
		if (x == null)
		{
			throw new ArgumentNullException("x");
		}
		if (y.Length != x.Length)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength);
		}
		double num = 0.0;
		for (int i = 0; i < y.Length; i++)
		{
			num += y[i] * x[i];
		}
		return num;
	}

	public virtual void AddArrays(double[] x, double[] y, double[] result)
	{
		if (y == null)
		{
			throw new ArgumentNullException("y");
		}
		if (x == null)
		{
			throw new ArgumentNullException("x");
		}
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (y.Length != x.Length || y.Length != result.Length)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength);
		}
		CommonParallel.For(0, y.Length, (int index) =>
		{
			result[index] = x[index] + y[index];
		});
	}

	public virtual void SubtractArrays(double[] x, double[] y, double[] result)
	{
		if (y == null)
		{
			throw new ArgumentNullException("y");
		}
		if (x == null)
		{
			throw new ArgumentNullException("x");
		}
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (y.Length != x.Length || y.Length != result.Length)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength);
		}
		CommonParallel.For(0, y.Length, (int index) =>
		{
			result[index] = x[index] - y[index];
		});
	}

	public virtual void PointWiseMultiplyArrays(double[] x, double[] y, double[] result)
	{
		if (y == null)
		{
			throw new ArgumentNullException("y");
		}
		if (x == null)
		{
			throw new ArgumentNullException("x");
		}
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (y.Length != x.Length || y.Length != result.Length)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength);
		}
		CommonParallel.For(0, y.Length, (int index) =>
		{
			result[index] = x[index] * y[index];
		});
	}

	public virtual void PointWiseDivideArrays(double[] x, double[] y, double[] result)
	{
		if (y == null)
		{
			throw new ArgumentNullException("y");
		}
		if (x == null)
		{
			throw new ArgumentNullException("x");
		}
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (y.Length != x.Length || y.Length != result.Length)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength);
		}
		CommonParallel.For(0, y.Length, (int index) =>
		{
			result[index] = x[index] / y[index];
		});
	}

	public virtual double MatrixNorm(Norm norm, int rows, int columns, double[] matrix)
	{
		double num = 0.0;
		switch (norm)
		{
		case Norm.OneNorm:
		{
			for (int j = 0; j < columns; j++)
			{
				double num2 = 0.0;
				for (int k = 0; k < rows; k++)
				{
					num2 += Math.Abs(matrix[j * rows + k]);
				}
				num = Math.Max(num, num2);
			}
			break;
		}
		case Norm.LargestAbsoluteValue:
		{
			for (int l = 0; l < rows; l++)
			{
				for (int m = 0; m < columns; m++)
				{
					num = Math.Max(Math.Abs(matrix[m * rows + l]), num);
				}
			}
			break;
		}
		case Norm.InfinityNorm:
		{
			for (int n = 0; n < rows; n++)
			{
				double num3 = 0.0;
				for (int num4 = 0; num4 < columns; num4++)
				{
					num3 += Math.Abs(matrix[num4 * rows + n]);
				}
				num = Math.Max(num, num3);
			}
			break;
		}
		case Norm.FrobeniusNorm:
		{
			double[] array = new double[rows * rows];
			MatrixMultiplyWithUpdate(Transpose.DontTranspose, Transpose.Transpose, 1.0, matrix, rows, columns, matrix, rows, columns, 0.0, array);
			for (int i = 0; i < rows; i++)
			{
				num += Math.Abs(array[i * rows + i]);
			}
			num = Math.Sqrt(num);
			break;
		}
		}
		return num;
	}

	public virtual double MatrixNorm(Norm norm, int rows, int columns, double[] matrix, double[] work)
	{
		return MatrixNorm(norm, rows, columns, matrix);
	}

	public virtual void MatrixMultiply(double[] x, int rowsX, int columnsX, double[] y, int rowsY, int columnsY, double[] result)
	{
		if (x == null)
		{
			throw new ArgumentNullException("x");
		}
		if (y == null)
		{
			throw new ArgumentNullException("y");
		}
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (rowsX * columnsX != x.Length)
		{
			throw new ArgumentException("x.Length != xRows * xColumns");
		}
		if (rowsY * columnsY != y.Length)
		{
			throw new ArgumentException("y.Length != yRows * yColumns");
		}
		if (columnsX != rowsY)
		{
			throw new ArgumentException("xColumns != yRows");
		}
		if (rowsX * columnsY != result.Length)
		{
			throw new ArgumentException("xRows * yColumns != result.Length");
		}
		double[] a = ((!object.ReferenceEquals(x, result)) ? x : ((double[])x.Clone()));
		double[] b = ((!object.ReferenceEquals(y, result)) ? y : ((double[])y.Clone()));
		MatrixMultiplyWithUpdate(Transpose.DontTranspose, Transpose.DontTranspose, 1.0, a, rowsX, columnsX, b, rowsY, columnsY, 0.0, result);
	}

	public virtual void MatrixMultiplyWithUpdate(Transpose transposeA, Transpose transposeB, double alpha, double[] a, int rowsA, int columnsA, double[] b, int rowsB, int columnsB, double beta, double[] c)
	{
		if (a == null)
		{
			throw new ArgumentNullException("a");
		}
		if (b == null)
		{
			throw new ArgumentNullException("b");
		}
		int num;
		int num2;
		int num3;
		if (transposeA > Transpose.DontTranspose && transposeB > Transpose.DontTranspose)
		{
			if (rowsA != columnsB)
			{
				throw new ArgumentOutOfRangeException();
			}
			if (columnsA * rowsB != c.Length)
			{
				throw new ArgumentOutOfRangeException();
			}
			num = columnsA;
			num2 = rowsB;
			num3 = rowsA;
		}
		else if (transposeA > Transpose.DontTranspose)
		{
			if (rowsA != rowsB)
			{
				throw new ArgumentOutOfRangeException();
			}
			if (columnsA * columnsB != c.Length)
			{
				throw new ArgumentOutOfRangeException();
			}
			num = columnsA;
			num2 = columnsB;
			num3 = rowsA;
		}
		else if (transposeB > Transpose.DontTranspose)
		{
			if (columnsA != columnsB)
			{
				throw new ArgumentOutOfRangeException();
			}
			if (rowsA * rowsB != c.Length)
			{
				throw new ArgumentOutOfRangeException();
			}
			num = rowsA;
			num2 = rowsB;
			num3 = columnsA;
		}
		else
		{
			if (columnsA != rowsB)
			{
				throw new ArgumentOutOfRangeException();
			}
			if (rowsA * columnsB != c.Length)
			{
				throw new ArgumentOutOfRangeException();
			}
			num = rowsA;
			num2 = columnsB;
			num3 = columnsA;
		}
		if (alpha == 0.0 && beta == 0.0)
		{
			Array.Clear(c, 0, c.Length);
			return;
		}
		double[] matrixA = ((!object.ReferenceEquals(a, c)) ? a : ((double[])a.Clone()));
		double[] matrixB = ((!object.ReferenceEquals(b, c)) ? b : ((double[])b.Clone()));
		if (beta == 0.0)
		{
			Array.Clear(c, 0, c.Length);
		}
		else if (beta != 1.0)
		{
			Control.LinearAlgebraProvider.ScaleArray(beta, c, c);
		}
		if (alpha != 0.0)
		{
			CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, 0, 0, matrixB, 0, 0, c, 0, 0, num, num2, num3, num, num2, num3, first: true);
		}
	}

	private static void CacheObliviousMatrixMultiply(Transpose transposeA, Transpose transposeB, double alpha, double[] matrixA, int shiftArow, int shiftAcol, double[] matrixB, int shiftBrow, int shiftBcol, double[] result, int shiftCrow, int shiftCcol, int m, int n, int k, int constM, int constN, int constK, bool first)
	{
		if (m + n + k <= Control.ParallelizeOrder)
		{
			if (transposeA > Transpose.DontTranspose && transposeB > Transpose.DontTranspose)
			{
				for (int i = 0; i < m; i++)
				{
					int num = i + shiftArow;
					int num2 = i + shiftCrow;
					for (int j = 0; j < n; j++)
					{
						int num3 = j + shiftBcol;
						double num4 = 0.0;
						for (int l = 0; l < k; l++)
						{
							num4 += matrixA[num * constK + l + shiftAcol] * matrixB[(l + shiftBrow) * constN + num3];
						}
						result[(j + shiftCcol) * constM + num2] += alpha * num4;
					}
				}
				return;
			}
			if (transposeA > Transpose.DontTranspose)
			{
				for (int num5 = 0; num5 < m; num5++)
				{
					int num6 = num5 + shiftArow;
					int num7 = num5 + shiftCrow;
					for (int num8 = 0; num8 < n; num8++)
					{
						int num9 = num8 + shiftBcol;
						double num10 = 0.0;
						for (int num11 = 0; num11 < k; num11++)
						{
							num10 += matrixA[num6 * constK + num11 + shiftAcol] * matrixB[num9 * constK + num11 + shiftBrow];
						}
						result[(num8 + shiftCcol) * constM + num7] += alpha * num10;
					}
				}
				return;
			}
			if (transposeB > Transpose.DontTranspose)
			{
				for (int num12 = 0; num12 < m; num12++)
				{
					int num13 = num12 + shiftArow;
					int num14 = num12 + shiftCrow;
					for (int num15 = 0; num15 < n; num15++)
					{
						int num16 = num15 + shiftBcol;
						double num17 = 0.0;
						for (int num18 = 0; num18 < k; num18++)
						{
							num17 += matrixA[(num18 + shiftAcol) * constM + num13] * matrixB[(num18 + shiftBrow) * constN + num16];
						}
						result[(num15 + shiftCcol) * constM + num14] += alpha * num17;
					}
				}
				return;
			}
			for (int num19 = 0; num19 < m; num19++)
			{
				int num20 = num19 + shiftArow;
				int num21 = num19 + shiftCrow;
				for (int num22 = 0; num22 < n; num22++)
				{
					int num23 = num22 + shiftBcol;
					double num24 = 0.0;
					for (int num25 = 0; num25 < k; num25++)
					{
						num24 += matrixA[(num25 + shiftAcol) * constM + num20] * matrixB[num23 * constK + num25 + shiftBrow];
					}
					result[(num22 + shiftCcol) * constM + num21] += alpha * num24;
				}
			}
			return;
		}
		int m2 = m / 2;
		int n2 = n / 2;
		int k2 = k / 2;
		if (first)
		{
			CommonParallel.Invoke(() =>
			{
				CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow, shiftAcol, matrixB, shiftBrow, shiftBcol, result, shiftCrow, shiftCcol, m2, n2, k2, constM, constN, constK, first: false);
			}, () =>
			{
				CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow, shiftAcol, matrixB, shiftBrow, shiftBcol + n2, result, shiftCrow, shiftCcol + n2, m2, n - n2, k2, constM, constN, constK, first: false);
			}, () =>
			{
				CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow + m2, shiftAcol, matrixB, shiftBrow, shiftBcol, result, shiftCrow + m2, shiftCcol, m - m2, n2, k2, constM, constN, constK, first: false);
			}, () =>
			{
				CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow + m2, shiftAcol, matrixB, shiftBrow, shiftBcol + n2, result, shiftCrow + m2, shiftCcol + n2, m - m2, n - n2, k2, constM, constN, constK, first: false);
			});
			CommonParallel.Invoke(() =>
			{
				CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow, shiftAcol + k2, matrixB, shiftBrow + k2, shiftBcol, result, shiftCrow, shiftCcol, m2, n2, k - k2, constM, constN, constK, first: false);
			}, () =>
			{
				CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow, shiftAcol + k2, matrixB, shiftBrow + k2, shiftBcol + n2, result, shiftCrow, shiftCcol + n2, m2, n - n2, k - k2, constM, constN, constK, first: false);
			}, () =>
			{
				CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow + m2, shiftAcol + k2, matrixB, shiftBrow + k2, shiftBcol, result, shiftCrow + m2, shiftCcol, m - m2, n2, k - k2, constM, constN, constK, first: false);
			}, () =>
			{
				CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow + m2, shiftAcol + k2, matrixB, shiftBrow + k2, shiftBcol + n2, result, shiftCrow + m2, shiftCcol + n2, m - m2, n - n2, k - k2, constM, constN, constK, first: false);
			});
		}
		else
		{
			CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow, shiftAcol, matrixB, shiftBrow, shiftBcol, result, shiftCrow, shiftCcol, m2, n2, k2, constM, constN, constK, first: false);
			CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow, shiftAcol, matrixB, shiftBrow, shiftBcol + n2, result, shiftCrow, shiftCcol + n2, m2, n - n2, k2, constM, constN, constK, first: false);
			CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow, shiftAcol + k2, matrixB, shiftBrow + k2, shiftBcol, result, shiftCrow, shiftCcol, m2, n2, k - k2, constM, constN, constK, first: false);
			CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow, shiftAcol + k2, matrixB, shiftBrow + k2, shiftBcol + n2, result, shiftCrow, shiftCcol + n2, m2, n - n2, k - k2, constM, constN, constK, first: false);
			CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow + m2, shiftAcol, matrixB, shiftBrow, shiftBcol, result, shiftCrow + m2, shiftCcol, m - m2, n2, k2, constM, constN, constK, first: false);
			CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow + m2, shiftAcol, matrixB, shiftBrow, shiftBcol + n2, result, shiftCrow + m2, shiftCcol + n2, m - m2, n - n2, k2, constM, constN, constK, first: false);
			CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow + m2, shiftAcol + k2, matrixB, shiftBrow + k2, shiftBcol, result, shiftCrow + m2, shiftCcol, m - m2, n2, k - k2, constM, constN, constK, first: false);
			CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow + m2, shiftAcol + k2, matrixB, shiftBrow + k2, shiftBcol + n2, result, shiftCrow + m2, shiftCcol + n2, m - m2, n - n2, k - k2, constM, constN, constK, first: false);
		}
	}

	public virtual void LUFactor(double[] data, int order, int[] ipiv)
	{
		if (data == null)
		{
			throw new ArgumentNullException("data");
		}
		if (ipiv == null)
		{
			throw new ArgumentNullException("ipiv");
		}
		if (data.Length != order * order)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "data");
		}
		if (ipiv.Length != order)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "ipiv");
		}
		for (int i = 0; i < order; i++)
		{
			ipiv[i] = i;
		}
		double[] array = new double[order];
		for (int j = 0; j < order; j++)
		{
			int num = j * order;
			int num2 = num + j;
			for (int k = 0; k < order; k++)
			{
				array[k] = data[num + k];
			}
			for (int l = 0; l < order; l++)
			{
				int num3 = Math.Min(l, j);
				double num4 = 0.0;
				for (int m = 0; m < num3; m++)
				{
					num4 += data[m * order + l] * array[m];
				}
				data[num + l] = (array[l] -= num4);
			}
			int num5 = j;
			for (int n = j + 1; n < order; n++)
			{
				if (Math.Abs(array[n]) > Math.Abs(array[num5]))
				{
					num5 = n;
				}
			}
			if (num5 != j)
			{
				for (int num6 = 0; num6 < order; num6++)
				{
					int num7 = num6 * order;
					int num8 = num7 + num5;
					int num9 = num7 + j;
					double num10 = data[num8];
					data[num8] = data[num9];
					data[num9] = num10;
				}
				ipiv[j] = num5;
			}
			if ((j < order) & (data[num2] != 0.0))
			{
				for (int num11 = j + 1; num11 < order; num11++)
				{
					data[num + num11] /= data[num2];
				}
			}
		}
	}

	public virtual void LUInverse(double[] a, int order)
	{
		if (a == null)
		{
			throw new ArgumentNullException("a");
		}
		if (a.Length != order * order)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "a");
		}
		int[] ipiv = new int[order];
		LUFactor(a, order, ipiv);
		LUInverseFactored(a, order, ipiv);
	}

	public virtual void LUInverseFactored(double[] a, int order, int[] ipiv)
	{
		if (a == null)
		{
			throw new ArgumentNullException("a");
		}
		if (ipiv == null)
		{
			throw new ArgumentNullException("ipiv");
		}
		if (a.Length != order * order)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "a");
		}
		if (ipiv.Length != order)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "ipiv");
		}
		double[] array = new double[a.Length];
		for (int i = 0; i < order; i++)
		{
			array[i + order * i] = 1.0;
		}
		LUSolveFactored(order, a, order, ipiv, array);
		Buffer.BlockCopy(array, 0, a, 0, a.Length * 8);
	}

	public virtual void LUInverse(double[] a, int order, double[] work)
	{
		LUInverse(a, order);
	}

	public virtual void LUInverseFactored(double[] a, int order, int[] ipiv, double[] work)
	{
		LUInverseFactored(a, order, ipiv);
	}

	public virtual void LUSolve(int columnsOfB, double[] a, int order, double[] b)
	{
		if (a == null)
		{
			throw new ArgumentNullException("a");
		}
		if (b == null)
		{
			throw new ArgumentNullException("b");
		}
		if (a.Length != order * order)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "a");
		}
		if (b.Length != order * columnsOfB)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "b");
		}
		if (object.ReferenceEquals(a, b))
		{
			throw new ArgumentException(Resources.ArgumentReferenceDifferent);
		}
		int[] ipiv = new int[order];
		double[] array = new double[a.Length];
		Buffer.BlockCopy(a, 0, array, 0, a.Length * 8);
		LUFactor(array, order, ipiv);
		LUSolveFactored(columnsOfB, array, order, ipiv, b);
	}

	public virtual void LUSolveFactored(int columnsOfB, double[] a, int order, int[] ipiv, double[] b)
	{
		if (a == null)
		{
			throw new ArgumentNullException("a");
		}
		if (ipiv == null)
		{
			throw new ArgumentNullException("ipiv");
		}
		if (b == null)
		{
			throw new ArgumentNullException("b");
		}
		if (a.Length != order * order)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "a");
		}
		if (ipiv.Length != order)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "ipiv");
		}
		if (b.Length != order * columnsOfB)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "b");
		}
		if (object.ReferenceEquals(a, b))
		{
			throw new ArgumentException(Resources.ArgumentReferenceDifferent);
		}
		for (int i = 0; i < ipiv.Length; i++)
		{
			if (ipiv[i] != i)
			{
				int num = ipiv[i];
				for (int j = 0; j < columnsOfB; j++)
				{
					int num2 = j * order;
					int num3 = num2 + num;
					int num4 = num2 + i;
					double num5 = b[num3];
					b[num3] = b[num4];
					b[num4] = num5;
				}
			}
		}
		for (int k = 0; k < order; k++)
		{
			int num6 = k * order;
			for (int l = k + 1; l < order; l++)
			{
				for (int m = 0; m < columnsOfB; m++)
				{
					int num7 = m * order;
					b[l + num7] -= b[k + num7] * a[l + num6];
				}
			}
		}
		for (int num8 = order - 1; num8 >= 0; num8--)
		{
			int num9 = num8 + num8 * order;
			for (int n = 0; n < columnsOfB; n++)
			{
				b[num8 + n * order] /= a[num9];
			}
			num9 = num8 * order;
			for (int num10 = 0; num10 < num8; num10++)
			{
				for (int num11 = 0; num11 < columnsOfB; num11++)
				{
					int num12 = num11 * order;
					b[num10 + num12] -= b[num8 + num12] * a[num10 + num9];
				}
			}
		}
	}

	public virtual void CholeskyFactor(double[] a, int order)
	{
		if (a == null)
		{
			throw new ArgumentNullException("a");
		}
		double[] array = new double[order];
		for (int i = 0; i < order; i++)
		{
			double num = a[i * order + i];
			if (!(num > 0.0))
			{
				throw new ArgumentException(Resources.ArgumentMatrixPositiveDefinite);
			}
			num = (array[i] = (a[i * order + i] = Math.Sqrt(num)));
			for (int j = i + 1; j < order; j++)
			{
				a[i * order + j] /= num;
				array[j] = a[i * order + j];
			}
			DoCholeskyStep(a, order, i + 1, order, array, Control.NumberOfParallelWorkerThreads);
			for (int k = i + 1; k < order; k++)
			{
				a[k * order + i] = 0.0;
			}
		}
	}

	private static void DoCholeskyStep(double[] data, int rowDim, int firstCol, int colLimit, double[] multipliers, int availableCores)
	{
		int num = colLimit - firstCol;
		if (availableCores > 1 && num > 200)
		{
			int tmpSplit = firstCol + num / 3;
			int tmpCores = availableCores / 2;
			CommonParallel.Invoke(() =>
			{
				DoCholeskyStep(data, rowDim, firstCol, tmpSplit, multipliers, tmpCores);
			}, () =>
			{
				DoCholeskyStep(data, rowDim, tmpSplit, colLimit, multipliers, tmpCores);
			});
			return;
		}
		for (int num2 = firstCol; num2 < colLimit; num2++)
		{
			double num3 = multipliers[num2];
			for (int num4 = num2; num4 < rowDim; num4++)
			{
				data[num2 * rowDim + num4] -= multipliers[num4] * num3;
			}
		}
	}

	public virtual void CholeskySolve(double[] a, int orderA, double[] b, int columnsB)
	{
		if (a == null)
		{
			throw new ArgumentNullException("a");
		}
		if (b == null)
		{
			throw new ArgumentNullException("b");
		}
		if (b.Length != orderA * columnsB)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "b");
		}
		if (object.ReferenceEquals(a, b))
		{
			throw new ArgumentException(Resources.ArgumentReferenceDifferent);
		}
		double[] array = new double[a.Length];
		Buffer.BlockCopy(a, 0, array, 0, a.Length * 8);
		CholeskyFactor(array, orderA);
		CholeskySolveFactored(array, orderA, b, columnsB);
	}

	public virtual void CholeskySolveFactored(double[] a, int orderA, double[] b, int columnsB)
	{
		if (a == null)
		{
			throw new ArgumentNullException("a");
		}
		if (b == null)
		{
			throw new ArgumentNullException("b");
		}
		if (b.Length != orderA * columnsB)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "b");
		}
		if (object.ReferenceEquals(a, b))
		{
			throw new ArgumentException(Resources.ArgumentReferenceDifferent);
		}
		CommonParallel.For(0, columnsB, (int c) =>
		{
			int num = c * orderA;
			for (int i = 0; i < orderA; i++)
			{
				double num2 = b[num + i];
				for (int num3 = i - 1; num3 >= 0; num3--)
				{
					num2 -= a[num3 * orderA + i] * b[num + num3];
				}
				b[num + i] = num2 / a[i * orderA + i];
			}
			for (int num4 = orderA - 1; num4 >= 0; num4--)
			{
				double num2 = b[num + num4];
				int num5 = num4 * orderA;
				for (int j = num4 + 1; j < orderA; j++)
				{
					num2 -= a[num5 + j] * b[num + j];
				}
				b[num + num4] = num2 / a[num5 + num4];
			}
		});
	}

	public virtual void QRFactor(double[] r, int rowsR, int columnsR, double[] q, double[] tau)
	{
		if (r == null)
		{
			throw new ArgumentNullException("r");
		}
		if (q == null)
		{
			throw new ArgumentNullException("q");
		}
		if (r.Length != rowsR * columnsR)
		{
			throw new ArgumentException(string.Format(Resources.ArgumentArrayWrongLength, "rowsR * columnsR"), "r");
		}
		if (tau.Length < Math.Min(rowsR, columnsR))
		{
			throw new ArgumentException(string.Format(Resources.ArrayTooSmall, "min(m,n)"), "tau");
		}
		if (q.Length != rowsR * rowsR)
		{
			throw new ArgumentException(string.Format(Resources.ArgumentArrayWrongLength, "rowsR * rowsR"), "q");
		}
		double[] work = new double[rowsR * rowsR];
		QRFactor(r, rowsR, columnsR, q, tau, work);
	}

	public virtual void QRFactor(double[] r, int rowsR, int columnsR, double[] q, double[] tau, double[] work)
	{
		if (r == null)
		{
			throw new ArgumentNullException("r");
		}
		if (q == null)
		{
			throw new ArgumentNullException("q");
		}
		if (work == null)
		{
			throw new ArgumentNullException("q");
		}
		if (r.Length != rowsR * columnsR)
		{
			throw new ArgumentException(string.Format(Resources.ArgumentArrayWrongLength, "rowsR * columnsR"), "r");
		}
		if (tau.Length < Math.Min(rowsR, columnsR))
		{
			throw new ArgumentException(string.Format(Resources.ArrayTooSmall, "min(m,n)"), "tau");
		}
		if (q.Length != rowsR * rowsR)
		{
			throw new ArgumentException(string.Format(Resources.ArgumentArrayWrongLength, "rowsR * rowsR"), "q");
		}
		if (work.Length < rowsR * rowsR)
		{
			work[0] = rowsR * rowsR;
			throw new ArgumentException(Resources.WorkArrayTooSmall, "work");
		}
		CommonParallel.For(0, rowsR, (int i) =>
		{
			q[i * rowsR + i] = 1.0;
		});
		int num = Math.Min(rowsR, columnsR);
		for (int num2 = 0; num2 < num; num2++)
		{
			GenerateColumn(work, r, rowsR, num2, num2);
			ComputeQR(work, num2, r, num2, rowsR, num2 + 1, columnsR, Control.NumberOfParallelWorkerThreads);
		}
		for (int num3 = num - 1; num3 >= 0; num3--)
		{
			ComputeQR(work, num3, q, num3, rowsR, num3, rowsR, Control.NumberOfParallelWorkerThreads);
		}
		work[0] = rowsR * rowsR;
	}

	private static void ComputeQR(double[] work, int workIndex, double[] a, int rowStart, int rowCount, int columnStart, int columnCount, int availableCores)
	{
		if (rowStart > rowCount || columnStart > columnCount)
		{
			return;
		}
		int num = columnCount - columnStart;
		if (availableCores > 1 && num > 200)
		{
			int tmpSplit = columnStart + num / 2;
			int tmpCores = availableCores / 2;
			CommonParallel.Invoke(() =>
			{
				ComputeQR(work, workIndex, a, rowStart, rowCount, columnStart, tmpSplit, tmpCores);
			}, () =>
			{
				ComputeQR(work, workIndex, a, rowStart, rowCount, tmpSplit, columnCount, tmpCores);
			});
			return;
		}
		for (int num2 = columnStart; num2 < columnCount; num2++)
		{
			double num3 = 0.0;
			for (int num4 = rowStart; num4 < rowCount; num4++)
			{
				num3 += work[workIndex * rowCount + num4 - rowStart] * a[num2 * rowCount + num4];
			}
			for (int num5 = rowStart; num5 < rowCount; num5++)
			{
				a[num2 * rowCount + num5] -= work[workIndex * rowCount + num5 - rowStart] * num3;
			}
		}
	}

	private static void GenerateColumn(double[] work, double[] a, int rowCount, int row, int column)
	{
		int tmp = column * rowCount;
		int num = tmp + row;
		CommonParallel.For(row, rowCount, (int i) =>
		{
			int num5 = tmp + i;
			work[num5 - row] = a[num5];
			a[num5] = 0.0;
		});
		double num2 = 0.0;
		for (int num3 = 0; num3 < rowCount - row; num3++)
		{
			int num4 = tmp + num3;
			num2 += work[num4] * work[num4];
		}
		num2 = Math.Sqrt(num2);
		if (row == rowCount - 1 || num2 == 0.0)
		{
			a[num] = 0.0 - work[tmp];
			work[tmp] = Math.Sqrt(2.0);
			return;
		}
		double scale = 1.0 / num2;
		if (work[tmp] < 0.0)
		{
			scale *= -1.0;
		}
		a[num] = -1.0 / scale;
		CommonParallel.For(0, rowCount - row, (int i) =>
		{
			work[tmp + i] *= scale;
		});
		work[tmp]++;
		double s = Math.Sqrt(1.0 / work[tmp]);
		CommonParallel.For(0, rowCount - row, (int i) =>
		{
			work[tmp + i] *= s;
		});
	}

	public virtual void QRSolve(double[] a, int rows, int columns, double[] b, int columnsB, double[] x)
	{
		if (a == null)
		{
			throw new ArgumentNullException("a");
		}
		if (b == null)
		{
			throw new ArgumentNullException("b");
		}
		if (x == null)
		{
			throw new ArgumentNullException("x");
		}
		if (a.Length != rows * columns)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "a");
		}
		if (b.Length != rows * columnsB)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "b");
		}
		if (x.Length != columns * columnsB)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "x");
		}
		if (rows < columns)
		{
			throw new ArgumentException(Resources.RowsLessThanColumns);
		}
		double[] work = new double[rows * rows];
		QRSolve(a, rows, columns, b, columnsB, x, work);
	}

	public virtual void QRSolve(double[] a, int rows, int columns, double[] b, int columnsB, double[] x, double[] work)
	{
		if (a == null)
		{
			throw new ArgumentNullException("a");
		}
		if (b == null)
		{
			throw new ArgumentNullException("b");
		}
		if (x == null)
		{
			throw new ArgumentNullException("x");
		}
		if (work == null)
		{
			throw new ArgumentNullException("work");
		}
		if (a.Length != rows * columns)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "a");
		}
		if (b.Length != rows * columnsB)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "b");
		}
		if (x.Length != columns * columnsB)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "x");
		}
		if (rows < columns)
		{
			throw new ArgumentException(Resources.RowsLessThanColumns);
		}
		if (work.Length < rows * rows)
		{
			work[0] = rows * rows;
			throw new ArgumentException(Resources.WorkArrayTooSmall, "work");
		}
		double[] array = new double[a.Length];
		Buffer.BlockCopy(a, 0, array, 0, a.Length * 8);
		double[] q = new double[rows * rows];
		QRFactor(array, rows, columns, q, work);
		QRSolveFactored(q, array, rows, columns, null, b, columnsB, x);
		work[0] = rows * rows;
	}

	public virtual void QRSolveFactored(double[] q, double[] r, int rowsR, int columnsR, double[] tau, double[] b, int columnsB, double[] x, double[] work)
	{
		QRSolveFactored(q, r, rowsR, columnsR, tau, b, columnsB, x);
	}

	public virtual void QRSolveFactored(double[] q, double[] r, int rowsR, int columnsR, double[] tau, double[] b, int columnsB, double[] x)
	{
		if (r == null)
		{
			throw new ArgumentNullException("r");
		}
		if (q == null)
		{
			throw new ArgumentNullException("q");
		}
		if (b == null)
		{
			throw new ArgumentNullException("q");
		}
		if (x == null)
		{
			throw new ArgumentNullException("q");
		}
		if (r.Length != rowsR * columnsR)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "r");
		}
		if (q.Length != rowsR * rowsR)
		{
			throw new ArgumentException(string.Format(Resources.ArgumentArrayWrongLength, "rowsR * rowsR"), "q");
		}
		if (b.Length != rowsR * columnsB)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "b");
		}
		if (x.Length != columnsR * columnsB)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "x");
		}
		if (rowsR < columnsR)
		{
			throw new ArgumentException(Resources.RowsLessThanColumns);
		}
		double[] sol = new double[b.Length];
		Buffer.BlockCopy(b, 0, sol, 0, b.Length * 8);
		double[] column = new double[rowsR];
		for (int i = 0; i < columnsB; i++)
		{
			int jm = i * rowsR;
			CommonParallel.For(0, rowsR, (int k) =>
			{
				column[k] = sol[jm + k];
			});
			CommonParallel.For(0, rowsR, (int num8) =>
			{
				int num7 = num8 * rowsR;
				double num9 = 0.0;
				for (int j = 0; j < rowsR; j++)
				{
					num9 += q[num7 + j] * column[j];
				}
				sol[jm + num8] = num9;
			});
		}
		for (int num = columnsR - 1; num >= 0; num--)
		{
			int num2 = num * rowsR;
			for (int num3 = 0; num3 < columnsB; num3++)
			{
				sol[num3 * rowsR + num] /= r[num2 + num];
			}
			for (int num4 = 0; num4 < num; num4++)
			{
				for (int num5 = 0; num5 < columnsB; num5++)
				{
					int num6 = num5 * rowsR;
					sol[num6 + num4] -= sol[num6 + num] * r[num2 + num4];
				}
			}
		}
		CommonParallel.For(0, columnsR, (int row) =>
		{
			for (int j = 0; j < columnsB; j++)
			{
				x[j * columnsR + row] = sol[row + j * rowsR];
			}
		});
	}

	public virtual void SingularValueDecomposition(bool computeVectors, double[] a, int rowsA, int columnsA, double[] s, double[] u, double[] vt)
	{
		if (a == null)
		{
			throw new ArgumentNullException("a");
		}
		if (s == null)
		{
			throw new ArgumentNullException("s");
		}
		if (u == null)
		{
			throw new ArgumentNullException("u");
		}
		if (vt == null)
		{
			throw new ArgumentNullException("vt");
		}
		if (u.Length != rowsA * rowsA)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "u");
		}
		if (vt.Length != columnsA * columnsA)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "vt");
		}
		if (s.Length != Math.Min(rowsA, columnsA))
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "s");
		}
		double[] work = new double[rowsA];
		SingularValueDecomposition(computeVectors, a, rowsA, columnsA, s, u, vt, work);
	}

	public virtual void SingularValueDecomposition(bool computeVectors, double[] a, int rowsA, int columnsA, double[] s, double[] u, double[] vt, double[] work)
	{
		if (a == null)
		{
			throw new ArgumentNullException("a");
		}
		if (s == null)
		{
			throw new ArgumentNullException("s");
		}
		if (u == null)
		{
			throw new ArgumentNullException("u");
		}
		if (vt == null)
		{
			throw new ArgumentNullException("vt");
		}
		if (work == null)
		{
			throw new ArgumentNullException("work");
		}
		if (u.Length != rowsA * rowsA)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "u");
		}
		if (vt.Length != columnsA * columnsA)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "vt");
		}
		if (s.Length != Math.Min(rowsA, columnsA))
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "s");
		}
		if (work.Length == 0)
		{
			throw new ArgumentException(Resources.ArgumentSingleDimensionArray, "work");
		}
		if (work.Length < rowsA)
		{
			work[0] = rowsA;
			throw new ArgumentException(Resources.WorkArrayTooSmall, "work");
		}
		double[] array = new double[columnsA];
		double[] array2 = new double[vt.Length];
		double[] array3 = new double[Math.Min(rowsA + 1, columnsA)];
		double c = 0.0;
		double s2 = 0.0;
		int num = Math.Min(rowsA - 1, columnsA);
		int num2 = Math.Max(0, Math.Min(columnsA - 2, rowsA));
		int num3 = Math.Max(num, num2);
		for (int i = 0; i < num3; i++)
		{
			int num4 = i + 1;
			if (i < num)
			{
				double num5 = 0.0;
				for (int j = i; j < rowsA; j++)
				{
					num5 += a[i * rowsA + j] * a[i * rowsA + j];
				}
				array3[i] = Math.Sqrt(num5);
				if (array3[i] != 0.0)
				{
					if (a[i * rowsA + i] != 0.0)
					{
						array3[i] = Math.Abs(array3[i]) * (a[i * rowsA + i] / Math.Abs(a[i * rowsA + i]));
					}
					for (int k = i; k < rowsA; k++)
					{
						a[i * rowsA + k] *= 1.0 / array3[i];
					}
					a[i * rowsA + i] = 1.0 + a[i * rowsA + i];
				}
				array3[i] = 0.0 - array3[i];
			}
			for (int l = num4; l < columnsA; l++)
			{
				if (i < num && array3[i] != 0.0)
				{
					double num6 = 0.0;
					for (int k = i; k < rowsA; k++)
					{
						num6 += a[l * rowsA + k] * a[i * rowsA + k];
					}
					num6 = (0.0 - num6) / a[i * rowsA + i];
					for (int m = i; m < rowsA; m++)
					{
						a[l * rowsA + m] += num6 * a[i * rowsA + m];
					}
				}
				array[l] = a[l * rowsA + i];
			}
			if (computeVectors && i < num)
			{
				for (int k = i; k < rowsA; k++)
				{
					u[i * rowsA + k] = a[i * rowsA + k];
				}
			}
			if (i >= num2)
			{
				continue;
			}
			double num7 = 0.0;
			for (int k = num4; k < array.Length; k++)
			{
				num7 += array[k] * array[k];
			}
			array[i] = Math.Sqrt(num7);
			if (array[i] != 0.0)
			{
				if (array[num4] != 0.0)
				{
					array[i] = Math.Abs(array[i]) * (array[num4] / Math.Abs(array[num4]));
				}
				for (int k = num4; k < array.Length; k++)
				{
					array[k] *= 1.0 / array[i];
				}
				array[num4] = 1.0 + array[num4];
			}
			array[i] = 0.0 - array[i];
			if (num4 < rowsA && array[i] != 0.0)
			{
				for (int k = num4; k < rowsA; k++)
				{
					work[k] = 0.0;
				}
				for (int l = num4; l < columnsA; l++)
				{
					for (int n = num4; n < rowsA; n++)
					{
						work[n] += array[l] * a[l * rowsA + n];
					}
				}
				for (int l = num4; l < columnsA; l++)
				{
					double num8 = (0.0 - array[l]) / array[num4];
					for (int num9 = num4; num9 < rowsA; num9++)
					{
						a[l * rowsA + num9] += num8 * work[num9];
					}
				}
			}
			if (computeVectors)
			{
				for (int k = num4; k < columnsA; k++)
				{
					array2[i * columnsA + k] = array[k];
				}
			}
		}
		int num10 = Math.Min(columnsA, rowsA + 1);
		int num11 = num + 1;
		int num12 = num2 + 1;
		if (num < columnsA)
		{
			array3[num11 - 1] = a[(num11 - 1) * rowsA + (num11 - 1)];
		}
		if (rowsA < num10)
		{
			array3[num10 - 1] = 0.0;
		}
		if (num12 < num10)
		{
			array[num12 - 1] = a[(num10 - 1) * rowsA + (num12 - 1)];
		}
		array[num10 - 1] = 0.0;
		if (computeVectors)
		{
			for (int l = num11 - 1; l < rowsA; l++)
			{
				for (int k = 0; k < rowsA; k++)
				{
					u[l * rowsA + k] = 0.0;
				}
				u[l * rowsA + l] = 1.0;
			}
			for (int i = num - 1; i >= 0; i--)
			{
				if (array3[i] != 0.0)
				{
					for (int l = i + 1; l < rowsA; l++)
					{
						double num6 = 0.0;
						for (int k = i; k < rowsA; k++)
						{
							num6 += u[l * rowsA + k] * u[i * rowsA + k];
						}
						num6 = (0.0 - num6) / u[i * rowsA + i];
						for (int num13 = i; num13 < rowsA; num13++)
						{
							u[l * rowsA + num13] += num6 * u[i * rowsA + num13];
						}
					}
					for (int k = i; k < rowsA; k++)
					{
						u[i * rowsA + k] *= -1.0;
					}
					u[i * rowsA + i] = 1.0 + u[i * rowsA + i];
					for (int k = 0; k < i; k++)
					{
						u[i * rowsA + k] = 0.0;
					}
				}
				else
				{
					for (int k = 0; k < rowsA; k++)
					{
						u[i * rowsA + k] = 0.0;
					}
					u[i * rowsA + i] = 1.0;
				}
			}
		}
		if (computeVectors)
		{
			for (int i = columnsA - 1; i >= 0; i--)
			{
				int num4 = i + 1;
				if (i < num2 && array[i] != 0.0)
				{
					for (int l = num4; l < columnsA; l++)
					{
						double num6 = 0.0;
						for (int k = num4; k < columnsA; k++)
						{
							num6 += array2[l * columnsA + k] * array2[i * columnsA + k];
						}
						num6 = (0.0 - num6) / array2[i * columnsA + num4];
						for (int num14 = i; num14 < columnsA; num14++)
						{
							array2[l * columnsA + num14] += num6 * array2[i * columnsA + num14];
						}
					}
				}
				for (int k = 0; k < columnsA; k++)
				{
					array2[i * columnsA + k] = 0.0;
				}
				array2[i * columnsA + i] = 1.0;
			}
		}
		for (int k = 0; k < num10; k++)
		{
			double num6;
			double num15;
			if (array3[k] != 0.0)
			{
				num6 = array3[k];
				num15 = array3[k] / num6;
				array3[k] = num6;
				if (k < num10 - 1)
				{
					array[k] /= num15;
				}
				if (computeVectors)
				{
					for (int l = 0; l < rowsA; l++)
					{
						u[k * rowsA + l] *= num15;
					}
				}
			}
			if (k == num10 - 1)
			{
				break;
			}
			if (array[k] == 0.0)
			{
				continue;
			}
			num6 = array[k];
			num15 = num6 / array[k];
			array[k] = num6;
			array3[k + 1] *= num15;
			if (computeVectors)
			{
				for (int l = 0; l < columnsA; l++)
				{
					array2[(k + 1) * columnsA + l] *= num15;
				}
			}
		}
		int num16 = num10;
		int num17 = 0;
		while (num10 > 0)
		{
			if (num17 >= 1000)
			{
				throw new ArgumentException(Resources.ConvergenceFailed);
			}
			int i;
			for (i = num10 - 2; i >= 0; i--)
			{
				double num18 = Math.Abs(array3[i]) + Math.Abs(array3[i + 1]);
				double a2 = num18 + Math.Abs(array[i]);
				if (a2.AlmostEqualInDecimalPlaces(num18, 15))
				{
					array[i] = 0.0;
					break;
				}
			}
			int num19;
			if (i == num10 - 2)
			{
				num19 = 4;
			}
			else
			{
				int num20;
				for (num20 = num10 - 1; num20 > i; num20--)
				{
					double num18 = 0.0;
					if (num20 != num10 - 1)
					{
						num18 += Math.Abs(array[num20]);
					}
					if (num20 != i + 1)
					{
						num18 += Math.Abs(array[num20 - 1]);
					}
					double a2 = num18 + Math.Abs(array3[num20]);
					if (a2.AlmostEqualInDecimalPlaces(num18, 15))
					{
						array3[num20] = 0.0;
						break;
					}
				}
				if (num20 == i)
				{
					num19 = 3;
				}
				else if (num20 == num10 - 1)
				{
					num19 = 1;
				}
				else
				{
					num19 = 2;
					i = num20;
				}
			}
			i++;
			switch (num19)
			{
			case 1:
			{
				double db = array[num10 - 2];
				array[num10 - 2] = 0.0;
				for (int num35 = i; num35 < num10 - 1; num35++)
				{
					int num23 = num10 - 2 - num35 + i;
					double da = array3[num23];
					Drotg(ref da, ref db, ref c, ref s2);
					array3[num23] = da;
					if (num23 != i)
					{
						db = (0.0 - s2) * array[num23 - 1];
						array[num23 - 1] = c * array[num23 - 1];
					}
					if (computeVectors)
					{
						for (int k = 0; k < columnsA; k++)
						{
							double num36 = c * array2[num23 * columnsA + k] + s2 * array2[(num10 - 1) * columnsA + k];
							array2[(num10 - 1) * columnsA + k] = c * array2[(num10 - 1) * columnsA + k] - s2 * array2[num23 * columnsA + k];
							array2[num23 * columnsA + k] = num36;
						}
					}
				}
				break;
			}
			case 2:
			{
				double db = array[i - 1];
				array[i - 1] = 0.0;
				for (int num23 = i; num23 < num10; num23++)
				{
					double da = array3[num23];
					Drotg(ref da, ref db, ref c, ref s2);
					array3[num23] = da;
					db = (0.0 - s2) * array[num23];
					array[num23] = c * array[num23];
					if (computeVectors)
					{
						for (int k = 0; k < rowsA; k++)
						{
							double num24 = c * u[num23 * rowsA + k] + s2 * u[(i - 1) * rowsA + k];
							u[(i - 1) * rowsA + k] = c * u[(i - 1) * rowsA + k] - s2 * u[num23 * rowsA + k];
							u[num23 * rowsA + k] = num24;
						}
					}
				}
				break;
			}
			case 3:
			{
				double val = 0.0;
				val = Math.Max(val, Math.Abs(array3[num10 - 1]));
				val = Math.Max(val, Math.Abs(array3[num10 - 2]));
				val = Math.Max(val, Math.Abs(array[num10 - 2]));
				val = Math.Max(val, Math.Abs(array3[i]));
				val = Math.Max(val, Math.Abs(array[i]));
				double num25 = array3[num10 - 1] / val;
				double num26 = array3[num10 - 2] / val;
				double num27 = array[num10 - 2] / val;
				double num28 = array3[i] / val;
				double num29 = array[i] / val;
				double num30 = ((num26 + num25) * (num26 - num25) + num27 * num27) / 2.0;
				double num31 = num25 * num27 * (num25 * num27);
				double num32 = 0.0;
				if (num30 != 0.0 || num31 != 0.0)
				{
					num32 = Math.Sqrt(num30 * num30 + num31);
					if (num30 < 0.0)
					{
						num32 = 0.0 - num32;
					}
					num32 = num31 / (num30 + num32);
				}
				double db = (num28 + num25) * (num28 - num25) + num32;
				double db2 = num28 * num29;
				for (int num23 = i; num23 < num10 - 1; num23++)
				{
					Drotg(ref db, ref db2, ref c, ref s2);
					if (num23 != i)
					{
						array[num23 - 1] = db;
					}
					db = c * array3[num23] + s2 * array[num23];
					array[num23] = c * array[num23] - s2 * array3[num23];
					db2 = s2 * array3[num23 + 1];
					array3[num23 + 1] = c * array3[num23 + 1];
					if (computeVectors)
					{
						for (int k = 0; k < columnsA; k++)
						{
							double num33 = c * array2[num23 * columnsA + k] + s2 * array2[(num23 + 1) * columnsA + k];
							array2[(num23 + 1) * columnsA + k] = c * array2[(num23 + 1) * columnsA + k] - s2 * array2[num23 * columnsA + k];
							array2[num23 * columnsA + k] = num33;
						}
					}
					Drotg(ref db, ref db2, ref c, ref s2);
					array3[num23] = db;
					db = c * array[num23] + s2 * array3[num23 + 1];
					array3[num23 + 1] = 0.0 - s2 * array[num23] + c * array3[num23 + 1];
					db2 = s2 * array[num23 + 1];
					array[num23 + 1] = c * array[num23 + 1];
					if (computeVectors && num23 < rowsA)
					{
						for (int k = 0; k < rowsA; k++)
						{
							double num34 = c * u[num23 * rowsA + k] + s2 * u[(num23 + 1) * rowsA + k];
							u[(num23 + 1) * rowsA + k] = c * u[(num23 + 1) * rowsA + k] - s2 * u[num23 * rowsA + k];
							u[num23 * rowsA + k] = num34;
						}
					}
				}
				array[num10 - 2] = db;
				num17++;
				break;
			}
			case 4:
				if (array3[i] < 0.0)
				{
					array3[i] = 0.0 - array3[i];
					if (computeVectors)
					{
						for (int k = 0; k < columnsA; k++)
						{
							array2[i * columnsA + k] *= -1.0;
						}
					}
				}
				for (; i != num16 - 1 && !(array3[i] >= array3[i + 1]); i++)
				{
					double num6 = array3[i];
					array3[i] = array3[i + 1];
					array3[i + 1] = num6;
					if (computeVectors && i < columnsA)
					{
						for (int k = 0; k < columnsA; k++)
						{
							double num21 = array2[i * columnsA + k];
							array2[i * columnsA + k] = array2[(i + 1) * columnsA + k];
							array2[(i + 1) * columnsA + k] = num21;
						}
					}
					if (computeVectors && i < rowsA)
					{
						for (int k = 0; k < rowsA; k++)
						{
							double num22 = u[i * rowsA + k];
							u[i * rowsA + k] = u[(i + 1) * rowsA + k];
							u[(i + 1) * rowsA + k] = num22;
						}
					}
				}
				num17 = 0;
				num10--;
				break;
			}
		}
		if (computeVectors)
		{
			for (int k = 0; k < columnsA; k++)
			{
				for (int l = 0; l < columnsA; l++)
				{
					vt[l * columnsA + k] = array2[k * columnsA + l];
				}
			}
		}
		Buffer.BlockCopy(array3, 0, s, 0, Math.Min(rowsA, columnsA) * 8);
		work[0] = rowsA;
	}

	private static void Drotg(ref double da, ref double db, ref double c, ref double s)
	{
		double num = db;
		double num2 = Math.Abs(da);
		double num3 = Math.Abs(db);
		if (num2 > num3)
		{
			num = da;
		}
		double num4 = num2 + num3;
		double num5;
		double num6;
		if (num4 == 0.0)
		{
			c = 1.0;
			s = 0.0;
			num5 = 0.0;
			num6 = 0.0;
		}
		else
		{
			double num7 = da / num4;
			double num8 = db / num4;
			num5 = num4 * Math.Sqrt(num7 * num7 + num8 * num8);
			if (num < 0.0)
			{
				num5 = 0.0 - num5;
			}
			c = da / num5;
			s = db / num5;
			num6 = 1.0;
			if (num2 > num3)
			{
				num6 = s;
			}
			if (num3 >= num2 && c != 0.0)
			{
				num6 = 1.0 / c;
			}
		}
		da = num5;
		db = num6;
	}

	public virtual void SvdSolve(double[] a, int rowsA, int columnsA, double[] b, int columnsB, double[] x)
	{
		if (a == null)
		{
			throw new ArgumentNullException("a");
		}
		if (b == null)
		{
			throw new ArgumentNullException("b");
		}
		if (x == null)
		{
			throw new ArgumentNullException("x");
		}
		if (b.Length != rowsA * columnsB)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "b");
		}
		if (x.Length != columnsA * columnsB)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "b");
		}
		double[] work = new double[rowsA];
		double[] s = new double[Math.Min(rowsA, columnsA)];
		double[] u = new double[rowsA * rowsA];
		double[] vt = new double[columnsA * columnsA];
		double[] array = new double[a.Length];
		Buffer.BlockCopy(a, 0, array, 0, a.Length * 8);
		SingularValueDecomposition(computeVectors: true, array, rowsA, columnsA, s, u, vt, work);
		SvdSolveFactored(rowsA, columnsA, s, u, vt, b, columnsB, x);
	}

	public virtual void SvdSolveFactored(int rowsA, int columnsA, double[] s, double[] u, double[] vt, double[] b, int columnsB, double[] x)
	{
		if (s == null)
		{
			throw new ArgumentNullException("s");
		}
		if (u == null)
		{
			throw new ArgumentNullException("u");
		}
		if (vt == null)
		{
			throw new ArgumentNullException("vt");
		}
		if (b == null)
		{
			throw new ArgumentNullException("b");
		}
		if (x == null)
		{
			throw new ArgumentNullException("x");
		}
		if (u.Length != rowsA * rowsA)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "u");
		}
		if (vt.Length != columnsA * columnsA)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "vt");
		}
		if (s.Length != Math.Min(rowsA, columnsA))
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "s");
		}
		if (b.Length != rowsA * columnsB)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "b");
		}
		if (x.Length != columnsA * columnsB)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "b");
		}
		int num = Math.Min(rowsA, columnsA);
		double[] array = new double[columnsA];
		for (int i = 0; i < columnsB; i++)
		{
			for (int j = 0; j < columnsA; j++)
			{
				double num2 = 0.0;
				if (j < num)
				{
					for (int k = 0; k < rowsA; k++)
					{
						num2 += u[j * rowsA + k] * b[i * rowsA + k];
					}
					num2 /= s[j];
				}
				array[j] = num2;
			}
			for (int l = 0; l < columnsA; l++)
			{
				double num3 = 0.0;
				for (int m = 0; m < columnsA; m++)
				{
					num3 += vt[l * columnsA + m] * array[m];
				}
				x[i * columnsA + l] = num3;
			}
		}
	}

	public virtual void AddVectorToScaledVector(Complex32[] y, Complex32 alpha, Complex32[] x, Complex32[] result)
	{
		if (y == null)
		{
			throw new ArgumentNullException("y");
		}
		if (x == null)
		{
			throw new ArgumentNullException("x");
		}
		if (y.Length != x.Length)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength);
		}
		if (alpha.IsZero())
		{
			CommonParallel.For(0, y.Length, (int index) =>
			{
				ref Complex32 reference = ref result[index];
				reference = y[index];
			});
		}
		else if (alpha.IsOne())
		{
			CommonParallel.For(0, y.Length, (int index) =>
			{
				ref Complex32 reference = ref result[index];
				reference = y[index] + x[index];
			});
		}
		else
		{
			CommonParallel.For(0, y.Length, (int index) =>
			{
				ref Complex32 reference = ref result[index];
				reference = y[index] + alpha * x[index];
			});
		}
	}

	public virtual void ScaleArray(Complex32 alpha, Complex32[] x, Complex32[] result)
	{
		if (x == null)
		{
			throw new ArgumentNullException("x");
		}
		if (alpha.IsZero())
		{
			CommonParallel.For(0, x.Length, (int index) =>
			{
				ref Complex32 reference = ref result[index];
				reference = Complex32.Zero;
			});
		}
		else if (alpha.IsOne())
		{
			CommonParallel.For(0, x.Length, (int index) =>
			{
				ref Complex32 reference = ref result[index];
				reference = x[index];
			});
		}
		else
		{
			CommonParallel.For(0, x.Length, (int index) =>
			{
				ref Complex32 reference = ref result[index];
				reference = alpha * x[index];
			});
		}
	}

	public virtual Complex32 DotProduct(Complex32[] x, Complex32[] y)
	{
		if (y == null)
		{
			throw new ArgumentNullException("y");
		}
		if (x == null)
		{
			throw new ArgumentNullException("x");
		}
		if (y.Length != x.Length)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength);
		}
		Complex32 result = new Complex32(0f, 0f);
		for (int i = 0; i < y.Length; i++)
		{
			result += y[i] * x[i];
		}
		return result;
	}

	public virtual void AddArrays(Complex32[] x, Complex32[] y, Complex32[] result)
	{
		if (y == null)
		{
			throw new ArgumentNullException("y");
		}
		if (x == null)
		{
			throw new ArgumentNullException("x");
		}
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (y.Length != x.Length || y.Length != result.Length)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength);
		}
		CommonParallel.For(0, y.Length, (int i) =>
		{
			ref Complex32 reference = ref result[i];
			reference = x[i] + y[i];
		});
	}

	public virtual void SubtractArrays(Complex32[] x, Complex32[] y, Complex32[] result)
	{
		if (y == null)
		{
			throw new ArgumentNullException("y");
		}
		if (x == null)
		{
			throw new ArgumentNullException("x");
		}
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (y.Length != x.Length || y.Length != result.Length)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength);
		}
		CommonParallel.For(0, y.Length, (int i) =>
		{
			ref Complex32 reference = ref result[i];
			reference = x[i] - y[i];
		});
	}

	public virtual void PointWiseMultiplyArrays(Complex32[] x, Complex32[] y, Complex32[] result)
	{
		if (y == null)
		{
			throw new ArgumentNullException("y");
		}
		if (x == null)
		{
			throw new ArgumentNullException("x");
		}
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (y.Length != x.Length || y.Length != result.Length)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength);
		}
		CommonParallel.For(0, y.Length, (int i) =>
		{
			ref Complex32 reference = ref result[i];
			reference = x[i] * y[i];
		});
	}

	public virtual void PointWiseDivideArrays(Complex32[] x, Complex32[] y, Complex32[] result)
	{
		if (y == null)
		{
			throw new ArgumentNullException("y");
		}
		if (x == null)
		{
			throw new ArgumentNullException("x");
		}
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (y.Length != x.Length || y.Length != result.Length)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength);
		}
		CommonParallel.For(0, y.Length, (int index) =>
		{
			ref Complex32 reference = ref result[index];
			reference = x[index] / y[index];
		});
	}

	public virtual Complex32 MatrixNorm(Norm norm, int rows, int columns, Complex32[] matrix)
	{
		double num = 0.0;
		switch (norm)
		{
		case Norm.OneNorm:
		{
			for (int j = 0; j < columns; j++)
			{
				double num2 = 0.0;
				for (int k = 0; k < rows; k++)
				{
					num2 += (double)matrix[j * rows + k].Magnitude;
				}
				num = Math.Max(num, num2);
			}
			break;
		}
		case Norm.LargestAbsoluteValue:
		{
			for (int l = 0; l < rows; l++)
			{
				for (int m = 0; m < columns; m++)
				{
					num = Math.Max(matrix[m * rows + l].Magnitude, num);
				}
			}
			break;
		}
		case Norm.InfinityNorm:
		{
			for (int n = 0; n < rows; n++)
			{
				double num3 = 0.0;
				for (int num4 = 0; num4 < columns; num4++)
				{
					num3 += (double)matrix[num4 * rows + n].Magnitude;
				}
				num = Math.Max(num, num3);
			}
			break;
		}
		case Norm.FrobeniusNorm:
		{
			Complex32[] array = new Complex32[rows * rows];
			MatrixMultiplyWithUpdate(Transpose.DontTranspose, Transpose.Transpose, 1f, matrix, rows, columns, matrix, rows, columns, 0f, array);
			for (int i = 0; i < rows; i++)
			{
				num += (double)array[i * rows + i].Magnitude;
			}
			num = Math.Sqrt(num);
			break;
		}
		}
		return Convert.ToSingle(num);
	}

	public virtual Complex32 MatrixNorm(Norm norm, int rows, int columns, Complex32[] matrix, float[] work)
	{
		return MatrixNorm(norm, rows, columns, matrix);
	}

	public virtual void MatrixMultiply(Complex32[] x, int rowsX, int columnsX, Complex32[] y, int rowsY, int columnsY, Complex32[] result)
	{
		if (x == null)
		{
			throw new ArgumentNullException("x");
		}
		if (y == null)
		{
			throw new ArgumentNullException("y");
		}
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (rowsX * columnsX != x.Length)
		{
			throw new ArgumentException("x.Length != xRows * xColumns");
		}
		if (rowsY * columnsY != y.Length)
		{
			throw new ArgumentException("y.Length != yRows * yColumns");
		}
		if (columnsX != rowsY)
		{
			throw new ArgumentException("xColumns != yRows");
		}
		if (rowsX * columnsY != result.Length)
		{
			throw new ArgumentException("xRows * yColumns != result.Length");
		}
		MatrixMultiplyWithUpdate(a: (!object.ReferenceEquals(x, result)) ? x : ((Complex32[])x.Clone()), b: (!object.ReferenceEquals(y, result)) ? y : ((Complex32[])y.Clone()), transposeA: Transpose.DontTranspose, transposeB: Transpose.DontTranspose, alpha: Complex32.One, rowsA: rowsX, columnsA: columnsX, rowsB: rowsY, columnsB: columnsY, beta: Complex32.Zero, c: result);
	}

	public virtual void MatrixMultiplyWithUpdate(Transpose transposeA, Transpose transposeB, Complex32 alpha, Complex32[] a, int rowsA, int columnsA, Complex32[] b, int rowsB, int columnsB, Complex32 beta, Complex32[] c)
	{
		if (a == null)
		{
			throw new ArgumentNullException("a");
		}
		if (b == null)
		{
			throw new ArgumentNullException("b");
		}
		int num;
		int num2;
		int num3;
		if (transposeA > Transpose.DontTranspose && transposeB > Transpose.DontTranspose)
		{
			if (rowsA != columnsB)
			{
				throw new ArgumentOutOfRangeException();
			}
			if (columnsA * rowsB != c.Length)
			{
				throw new ArgumentOutOfRangeException();
			}
			num = columnsA;
			num2 = rowsB;
			num3 = rowsA;
		}
		else if (transposeA > Transpose.DontTranspose)
		{
			if (rowsA != rowsB)
			{
				throw new ArgumentOutOfRangeException();
			}
			if (columnsA * columnsB != c.Length)
			{
				throw new ArgumentOutOfRangeException();
			}
			num = columnsA;
			num2 = columnsB;
			num3 = rowsA;
		}
		else if (transposeB > Transpose.DontTranspose)
		{
			if (columnsA != columnsB)
			{
				throw new ArgumentOutOfRangeException();
			}
			if (rowsA * rowsB != c.Length)
			{
				throw new ArgumentOutOfRangeException();
			}
			num = rowsA;
			num2 = rowsB;
			num3 = columnsA;
		}
		else
		{
			if (columnsA != rowsB)
			{
				throw new ArgumentOutOfRangeException();
			}
			if (rowsA * columnsB != c.Length)
			{
				throw new ArgumentOutOfRangeException();
			}
			num = rowsA;
			num2 = columnsB;
			num3 = columnsA;
		}
		if (alpha.IsZero() && beta.IsZero())
		{
			Array.Clear(c, 0, c.Length);
			return;
		}
		Complex32[] matrixA = ((!object.ReferenceEquals(a, c)) ? a : ((Complex32[])a.Clone()));
		Complex32[] matrixB = ((!object.ReferenceEquals(b, c)) ? b : ((Complex32[])b.Clone()));
		if (beta.IsZero())
		{
			Array.Clear(c, 0, c.Length);
		}
		else if (!beta.IsOne())
		{
			Control.LinearAlgebraProvider.ScaleArray(beta, c, c);
		}
		if (!alpha.IsZero())
		{
			CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, 0, 0, matrixB, 0, 0, c, 0, 0, num, num2, num3, num, num2, num3, first: true);
		}
	}

	private static void CacheObliviousMatrixMultiply(Transpose transposeA, Transpose transposeB, Complex32 alpha, Complex32[] matrixA, int shiftArow, int shiftAcol, Complex32[] matrixB, int shiftBrow, int shiftBcol, Complex32[] result, int shiftCrow, int shiftCcol, int m, int n, int k, int constM, int constN, int constK, bool first)
	{
		if (m + n + k <= Control.ParallelizeOrder)
		{
			if (transposeA > Transpose.DontTranspose && transposeB > Transpose.DontTranspose)
			{
				if (transposeA > Transpose.Transpose && transposeB > Transpose.Transpose)
				{
					for (int i = 0; i < m; i++)
					{
						int num = i + shiftArow;
						int num2 = i + shiftCrow;
						for (int j = 0; j < n; j++)
						{
							int num3 = j + shiftBcol;
							Complex32 zero = Complex32.Zero;
							for (int l = 0; l < k; l++)
							{
								zero += matrixA[num * constK + l + shiftAcol].Conjugate() * matrixB[(l + shiftBrow) * constN + num3].Conjugate();
							}
							result[(j + shiftCcol) * constM + num2] += alpha * zero;
						}
					}
					return;
				}
				if (transposeA > Transpose.Transpose)
				{
					for (int num4 = 0; num4 < m; num4++)
					{
						int num5 = num4 + shiftArow;
						int num6 = num4 + shiftCrow;
						for (int num7 = 0; num7 < n; num7++)
						{
							int num8 = num7 + shiftBcol;
							Complex32 zero2 = Complex32.Zero;
							for (int num9 = 0; num9 < k; num9++)
							{
								zero2 += matrixA[num5 * constK + num9 + shiftAcol].Conjugate() * matrixB[(num9 + shiftBrow) * constN + num8];
							}
							result[(num7 + shiftCcol) * constM + num6] += alpha * zero2;
						}
					}
					return;
				}
				if (transposeB > Transpose.Transpose)
				{
					for (int num10 = 0; num10 < m; num10++)
					{
						int num11 = num10 + shiftArow;
						int num12 = num10 + shiftCrow;
						for (int num13 = 0; num13 < n; num13++)
						{
							int num14 = num13 + shiftBcol;
							Complex32 zero3 = Complex32.Zero;
							for (int num15 = 0; num15 < k; num15++)
							{
								zero3 += matrixA[num11 * constK + num15 + shiftAcol] * matrixB[(num15 + shiftBrow) * constN + num14].Conjugate();
							}
							result[(num13 + shiftCcol) * constM + num12] += alpha * zero3;
						}
					}
					return;
				}
				for (int num16 = 0; num16 < m; num16++)
				{
					int num17 = num16 + shiftArow;
					int num18 = num16 + shiftCrow;
					for (int num19 = 0; num19 < n; num19++)
					{
						int num20 = num19 + shiftBcol;
						Complex32 zero4 = Complex32.Zero;
						for (int num21 = 0; num21 < k; num21++)
						{
							zero4 += matrixA[num17 * constK + num21 + shiftAcol] * matrixB[(num21 + shiftBrow) * constN + num20];
						}
						result[(num19 + shiftCcol) * constM + num18] += alpha * zero4;
					}
				}
				return;
			}
			if (transposeA > Transpose.DontTranspose)
			{
				if (transposeA > Transpose.Transpose)
				{
					for (int num22 = 0; num22 < m; num22++)
					{
						int num23 = num22 + shiftArow;
						int num24 = num22 + shiftCrow;
						for (int num25 = 0; num25 < n; num25++)
						{
							int num26 = num25 + shiftBcol;
							Complex32 zero5 = Complex32.Zero;
							for (int num27 = 0; num27 < k; num27++)
							{
								zero5 += matrixA[num23 * constK + num27 + shiftAcol].Conjugate() * matrixB[num26 * constK + num27 + shiftBrow];
							}
							result[(num25 + shiftCcol) * constM + num24] += alpha * zero5;
						}
					}
					return;
				}
				for (int num28 = 0; num28 < m; num28++)
				{
					int num29 = num28 + shiftArow;
					int num30 = num28 + shiftCrow;
					for (int num31 = 0; num31 < n; num31++)
					{
						int num32 = num31 + shiftBcol;
						Complex32 zero6 = Complex32.Zero;
						for (int num33 = 0; num33 < k; num33++)
						{
							zero6 += matrixA[num29 * constK + num33 + shiftAcol] * matrixB[num32 * constK + num33 + shiftBrow];
						}
						result[(num31 + shiftCcol) * constM + num30] += alpha * zero6;
					}
				}
				return;
			}
			if (transposeB > Transpose.DontTranspose)
			{
				if (transposeB > Transpose.Transpose)
				{
					for (int num34 = 0; num34 < m; num34++)
					{
						int num35 = num34 + shiftArow;
						int num36 = num34 + shiftCrow;
						for (int num37 = 0; num37 < n; num37++)
						{
							int num38 = num37 + shiftBcol;
							Complex32 zero7 = Complex32.Zero;
							for (int num39 = 0; num39 < k; num39++)
							{
								zero7 += matrixA[(num39 + shiftAcol) * constM + num35] * matrixB[(num39 + shiftBrow) * constN + num38].Conjugate();
							}
							result[(num37 + shiftCcol) * constM + num36] += alpha * zero7;
						}
					}
					return;
				}
				for (int num40 = 0; num40 < m; num40++)
				{
					int num41 = num40 + shiftArow;
					int num42 = num40 + shiftCrow;
					for (int num43 = 0; num43 < n; num43++)
					{
						int num44 = num43 + shiftBcol;
						Complex32 zero8 = Complex32.Zero;
						for (int num45 = 0; num45 < k; num45++)
						{
							zero8 += matrixA[(num45 + shiftAcol) * constM + num41] * matrixB[(num45 + shiftBrow) * constN + num44];
						}
						result[(num43 + shiftCcol) * constM + num42] += alpha * zero8;
					}
				}
				return;
			}
			for (int num46 = 0; num46 < m; num46++)
			{
				int num47 = num46 + shiftArow;
				int num48 = num46 + shiftCrow;
				for (int num49 = 0; num49 < n; num49++)
				{
					int num50 = num49 + shiftBcol;
					Complex32 zero9 = Complex32.Zero;
					for (int num51 = 0; num51 < k; num51++)
					{
						zero9 += matrixA[(num51 + shiftAcol) * constM + num47] * matrixB[num50 * constK + num51 + shiftBrow];
					}
					result[(num49 + shiftCcol) * constM + num48] += alpha * zero9;
				}
			}
			return;
		}
		int m2 = m / 2;
		int n2 = n / 2;
		int k2 = k / 2;
		if (first)
		{
			CommonParallel.Invoke(() =>
			{
				CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow, shiftAcol, matrixB, shiftBrow, shiftBcol, result, shiftCrow, shiftCcol, m2, n2, k2, constM, constN, constK, first: false);
			}, () =>
			{
				CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow, shiftAcol, matrixB, shiftBrow, shiftBcol + n2, result, shiftCrow, shiftCcol + n2, m2, n - n2, k2, constM, constN, constK, first: false);
			}, () =>
			{
				CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow + m2, shiftAcol, matrixB, shiftBrow, shiftBcol, result, shiftCrow + m2, shiftCcol, m - m2, n2, k2, constM, constN, constK, first: false);
			}, () =>
			{
				CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow + m2, shiftAcol, matrixB, shiftBrow, shiftBcol + n2, result, shiftCrow + m2, shiftCcol + n2, m - m2, n - n2, k2, constM, constN, constK, first: false);
			});
			CommonParallel.Invoke(() =>
			{
				CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow, shiftAcol + k2, matrixB, shiftBrow + k2, shiftBcol, result, shiftCrow, shiftCcol, m2, n2, k - k2, constM, constN, constK, first: false);
			}, () =>
			{
				CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow, shiftAcol + k2, matrixB, shiftBrow + k2, shiftBcol + n2, result, shiftCrow, shiftCcol + n2, m2, n - n2, k - k2, constM, constN, constK, first: false);
			}, () =>
			{
				CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow + m2, shiftAcol + k2, matrixB, shiftBrow + k2, shiftBcol, result, shiftCrow + m2, shiftCcol, m - m2, n2, k - k2, constM, constN, constK, first: false);
			}, () =>
			{
				CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow + m2, shiftAcol + k2, matrixB, shiftBrow + k2, shiftBcol + n2, result, shiftCrow + m2, shiftCcol + n2, m - m2, n - n2, k - k2, constM, constN, constK, first: false);
			});
		}
		else
		{
			CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow, shiftAcol, matrixB, shiftBrow, shiftBcol, result, shiftCrow, shiftCcol, m2, n2, k2, constM, constN, constK, first: false);
			CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow, shiftAcol, matrixB, shiftBrow, shiftBcol + n2, result, shiftCrow, shiftCcol + n2, m2, n - n2, k2, constM, constN, constK, first: false);
			CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow, shiftAcol + k2, matrixB, shiftBrow + k2, shiftBcol, result, shiftCrow, shiftCcol, m2, n2, k - k2, constM, constN, constK, first: false);
			CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow, shiftAcol + k2, matrixB, shiftBrow + k2, shiftBcol + n2, result, shiftCrow, shiftCcol + n2, m2, n - n2, k - k2, constM, constN, constK, first: false);
			CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow + m2, shiftAcol, matrixB, shiftBrow, shiftBcol, result, shiftCrow + m2, shiftCcol, m - m2, n2, k2, constM, constN, constK, first: false);
			CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow + m2, shiftAcol, matrixB, shiftBrow, shiftBcol + n2, result, shiftCrow + m2, shiftCcol + n2, m - m2, n - n2, k2, constM, constN, constK, first: false);
			CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow + m2, shiftAcol + k2, matrixB, shiftBrow + k2, shiftBcol, result, shiftCrow + m2, shiftCcol, m - m2, n2, k - k2, constM, constN, constK, first: false);
			CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow + m2, shiftAcol + k2, matrixB, shiftBrow + k2, shiftBcol + n2, result, shiftCrow + m2, shiftCcol + n2, m - m2, n - n2, k - k2, constM, constN, constK, first: false);
		}
	}

	public virtual void LUFactor(Complex32[] data, int order, int[] ipiv)
	{
		if (data == null)
		{
			throw new ArgumentNullException("data");
		}
		if (ipiv == null)
		{
			throw new ArgumentNullException("ipiv");
		}
		if (data.Length != order * order)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "data");
		}
		if (ipiv.Length != order)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "ipiv");
		}
		for (int i = 0; i < order; i++)
		{
			ipiv[i] = i;
		}
		Complex32[] array = new Complex32[order];
		for (int j = 0; j < order; j++)
		{
			int num = j * order;
			int num2 = num + j;
			for (int k = 0; k < order; k++)
			{
				ref Complex32 reference = ref array[k];
				reference = data[num + k];
			}
			for (int l = 0; l < order; l++)
			{
				int num3 = Math.Min(l, j);
				Complex32 zero = Complex32.Zero;
				for (int m = 0; m < num3; m++)
				{
					zero += data[m * order + l] * array[m];
				}
				ref Complex32 reference2 = ref data[num + l];
				reference2 = (array[l] -= zero);
			}
			int num4 = j;
			for (int n = j + 1; n < order; n++)
			{
				if (array[n].Magnitude > array[num4].Magnitude)
				{
					num4 = n;
				}
			}
			if (num4 != j)
			{
				for (int num5 = 0; num5 < order; num5++)
				{
					int num6 = num5 * order;
					int num7 = num6 + num4;
					int num8 = num6 + j;
					Complex32 complex = data[num7];
					ref Complex32 reference3 = ref data[num7];
					reference3 = data[num8];
					data[num8] = complex;
				}
				ipiv[j] = num4;
			}
			if ((j < order) & (data[num2] != 0f))
			{
				for (int num9 = j + 1; num9 < order; num9++)
				{
					data[num + num9] /= data[num2];
				}
			}
		}
	}

	public virtual void LUInverse(Complex32[] a, int order)
	{
		if (a == null)
		{
			throw new ArgumentNullException("a");
		}
		if (a.Length != order * order)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "a");
		}
		int[] ipiv = new int[order];
		LUFactor(a, order, ipiv);
		LUInverseFactored(a, order, ipiv);
	}

	public virtual void LUInverseFactored(Complex32[] a, int order, int[] ipiv)
	{
		if (a == null)
		{
			throw new ArgumentNullException("a");
		}
		if (ipiv == null)
		{
			throw new ArgumentNullException("ipiv");
		}
		if (a.Length != order * order)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "a");
		}
		if (ipiv.Length != order)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "ipiv");
		}
		Complex32[] inverse = new Complex32[a.Length];
		for (int i = 0; i < order; i++)
		{
			ref Complex32 reference = ref inverse[i + order * i];
			reference = Complex32.One;
		}
		LUSolveFactored(order, a, order, ipiv, inverse);
		CommonParallel.For(0, a.Length, (int index) =>
		{
			ref Complex32 reference2 = ref a[index];
			reference2 = inverse[index];
		});
	}

	public virtual void LUInverse(Complex32[] a, int order, Complex32[] work)
	{
		LUInverse(a, order);
	}

	public virtual void LUInverseFactored(Complex32[] a, int order, int[] ipiv, Complex32[] work)
	{
		LUInverseFactored(a, order, ipiv);
	}

	public virtual void LUSolve(int columnsOfB, Complex32[] a, int order, Complex32[] b)
	{
		if (a == null)
		{
			throw new ArgumentNullException("a");
		}
		if (b == null)
		{
			throw new ArgumentNullException("b");
		}
		if (a.Length != order * order)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "a");
		}
		if (b.Length != order * columnsOfB)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "b");
		}
		if (object.ReferenceEquals(a, b))
		{
			throw new ArgumentException(Resources.ArgumentReferenceDifferent);
		}
		int[] ipiv = new int[order];
		Complex32[] array = new Complex32[a.Length];
		Array.Copy(a, 0, array, 0, a.Length);
		LUFactor(array, order, ipiv);
		LUSolveFactored(columnsOfB, array, order, ipiv, b);
	}

	public virtual void LUSolveFactored(int columnsOfB, Complex32[] a, int order, int[] ipiv, Complex32[] b)
	{
		if (a == null)
		{
			throw new ArgumentNullException("a");
		}
		if (ipiv == null)
		{
			throw new ArgumentNullException("ipiv");
		}
		if (b == null)
		{
			throw new ArgumentNullException("b");
		}
		if (a.Length != order * order)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "a");
		}
		if (ipiv.Length != order)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "ipiv");
		}
		if (b.Length != order * columnsOfB)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "b");
		}
		if (object.ReferenceEquals(a, b))
		{
			throw new ArgumentException(Resources.ArgumentReferenceDifferent);
		}
		for (int i = 0; i < ipiv.Length; i++)
		{
			if (ipiv[i] != i)
			{
				int num = ipiv[i];
				for (int j = 0; j < columnsOfB; j++)
				{
					int num2 = j * order;
					int num3 = num2 + num;
					int num4 = num2 + i;
					Complex32 complex = b[num3];
					ref Complex32 reference = ref b[num3];
					reference = b[num4];
					b[num4] = complex;
				}
			}
		}
		for (int k = 0; k < order; k++)
		{
			int num5 = k * order;
			for (int l = k + 1; l < order; l++)
			{
				for (int m = 0; m < columnsOfB; m++)
				{
					int num6 = m * order;
					b[l + num6] -= b[k + num6] * a[l + num5];
				}
			}
		}
		for (int num7 = order - 1; num7 >= 0; num7--)
		{
			int num8 = num7 + num7 * order;
			for (int n = 0; n < columnsOfB; n++)
			{
				b[num7 + n * order] /= a[num8];
			}
			num8 = num7 * order;
			for (int num9 = 0; num9 < num7; num9++)
			{
				for (int num10 = 0; num10 < columnsOfB; num10++)
				{
					int num11 = num10 * order;
					b[num9 + num11] -= b[num7 + num11] * a[num9 + num8];
				}
			}
		}
	}

	public virtual void CholeskyFactor(Complex32[] a, int order)
	{
		if (a == null)
		{
			throw new ArgumentNullException("a");
		}
		Complex32[] array = new Complex32[order];
		for (int i = 0; i < order; i++)
		{
			Complex32 complex = a[i * order + i];
			if ((double)complex.Real > 0.0)
			{
				complex = complex.SquareRoot();
				a[i * order + i] = complex;
				array[i] = complex;
				for (int j = i + 1; j < order; j++)
				{
					a[i * order + j] /= complex;
					ref Complex32 reference = ref array[j];
					reference = a[i * order + j];
				}
				DoCholeskyStep(a, order, i + 1, order, array, Control.NumberOfParallelWorkerThreads);
				for (int k = i + 1; k < order; k++)
				{
					ref Complex32 reference2 = ref a[k * order + i];
					reference2 = 0f;
				}
				continue;
			}
			throw new ArgumentException(Resources.ArgumentMatrixPositiveDefinite);
		}
	}

	private static void DoCholeskyStep(Complex32[] data, int rowDim, int firstCol, int colLimit, Complex32[] multipliers, int availableCores)
	{
		int num = colLimit - firstCol;
		if (availableCores > 1 && num > 200)
		{
			int tmpSplit = firstCol + num / 3;
			int tmpCores = availableCores / 2;
			CommonParallel.Invoke(() =>
			{
				DoCholeskyStep(data, rowDim, firstCol, tmpSplit, multipliers, tmpCores);
			}, () =>
			{
				DoCholeskyStep(data, rowDim, tmpSplit, colLimit, multipliers, tmpCores);
			});
			return;
		}
		for (int num2 = firstCol; num2 < colLimit; num2++)
		{
			Complex32 complex = multipliers[num2];
			for (int num3 = num2; num3 < rowDim; num3++)
			{
				data[num2 * rowDim + num3] -= multipliers[num3] * complex.Conjugate();
			}
		}
	}

	public virtual void CholeskySolve(Complex32[] a, int orderA, Complex32[] b, int columnsB)
	{
		if (a == null)
		{
			throw new ArgumentNullException("a");
		}
		if (b == null)
		{
			throw new ArgumentNullException("b");
		}
		if (b.Length != orderA * columnsB)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "b");
		}
		if (object.ReferenceEquals(a, b))
		{
			throw new ArgumentException(Resources.ArgumentReferenceDifferent);
		}
		Complex32[] array = new Complex32[a.Length];
		Array.Copy(a, 0, array, 0, a.Length);
		CholeskyFactor(array, orderA);
		CholeskySolveFactored(array, orderA, b, columnsB);
	}

	public virtual void CholeskySolveFactored(Complex32[] a, int orderA, Complex32[] b, int columnsB)
	{
		if (a == null)
		{
			throw new ArgumentNullException("a");
		}
		if (b == null)
		{
			throw new ArgumentNullException("b");
		}
		if (b.Length != orderA * columnsB)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "b");
		}
		if (object.ReferenceEquals(a, b))
		{
			throw new ArgumentException(Resources.ArgumentReferenceDifferent);
		}
		CommonParallel.For(0, columnsB, (int c) =>
		{
			int num = c * orderA;
			for (int i = 0; i < orderA; i++)
			{
				Complex32 complex = b[num + i];
				for (int num2 = i - 1; num2 >= 0; num2--)
				{
					complex -= a[num2 * orderA + i] * b[num + num2];
				}
				ref Complex32 reference = ref b[num + i];
				reference = complex / a[i * orderA + i];
			}
			for (int num3 = orderA - 1; num3 >= 0; num3--)
			{
				Complex32 complex = b[num + num3];
				int num4 = num3 * orderA;
				for (int j = num3 + 1; j < orderA; j++)
				{
					complex -= a[num4 + j].Conjugate() * b[num + j];
				}
				ref Complex32 reference2 = ref b[num + num3];
				reference2 = complex / a[num4 + num3];
			}
		});
	}

	public virtual void QRFactor(Complex32[] r, int rowsR, int columnsR, Complex32[] q, Complex32[] tau)
	{
		if (r == null)
		{
			throw new ArgumentNullException("r");
		}
		if (q == null)
		{
			throw new ArgumentNullException("q");
		}
		if (r.Length != rowsR * columnsR)
		{
			throw new ArgumentException(string.Format(Resources.ArgumentArrayWrongLength, "rowsR * columnsR"), "r");
		}
		if (tau.Length < Math.Min(rowsR, columnsR))
		{
			throw new ArgumentException(string.Format(Resources.ArrayTooSmall, "min(m,n)"), "tau");
		}
		if (q.Length != rowsR * rowsR)
		{
			throw new ArgumentException(string.Format(Resources.ArgumentArrayWrongLength, "rowsR * rowsR"), "q");
		}
		Complex32[] work = new Complex32[rowsR * rowsR];
		QRFactor(r, rowsR, columnsR, q, tau, work);
	}

	public virtual void QRFactor(Complex32[] r, int rowsR, int columnsR, Complex32[] q, Complex32[] tau, Complex32[] work)
	{
		if (r == null)
		{
			throw new ArgumentNullException("r");
		}
		if (q == null)
		{
			throw new ArgumentNullException("q");
		}
		if (work == null)
		{
			throw new ArgumentNullException("q");
		}
		if (r.Length != rowsR * columnsR)
		{
			throw new ArgumentException(string.Format(Resources.ArgumentArrayWrongLength, "rowsR * columnsR"), "r");
		}
		if (tau.Length < Math.Min(rowsR, columnsR))
		{
			throw new ArgumentException(string.Format(Resources.ArrayTooSmall, "min(m,n)"), "tau");
		}
		if (q.Length != rowsR * rowsR)
		{
			throw new ArgumentException(string.Format(Resources.ArgumentArrayWrongLength, "rowsR * rowsR"), "q");
		}
		if (work.Length < rowsR * rowsR)
		{
			ref Complex32 reference = ref work[0];
			reference = rowsR * rowsR;
			throw new ArgumentException(Resources.WorkArrayTooSmall, "work");
		}
		CommonParallel.For(0, rowsR, (int i) =>
		{
			ref Complex32 reference3 = ref q[i * rowsR + i];
			reference3 = Complex32.One;
		});
		int num = Math.Min(rowsR, columnsR);
		for (int num2 = 0; num2 < num; num2++)
		{
			GenerateColumn(work, r, rowsR, num2, num2);
			ComputeQR(work, num2, r, num2, rowsR, num2 + 1, columnsR, Control.NumberOfParallelWorkerThreads);
		}
		for (int num3 = num - 1; num3 >= 0; num3--)
		{
			ComputeQR(work, num3, q, num3, rowsR, num3, rowsR, Control.NumberOfParallelWorkerThreads);
		}
		ref Complex32 reference2 = ref work[0];
		reference2 = rowsR * rowsR;
	}

	private static void ComputeQR(Complex32[] work, int workIndex, Complex32[] a, int rowStart, int rowCount, int columnStart, int columnCount, int availableCores)
	{
		if (rowStart > rowCount || columnStart > columnCount)
		{
			return;
		}
		int num = columnCount - columnStart;
		if (availableCores > 1 && num > 200)
		{
			int tmpSplit = columnStart + num / 2;
			int tmpCores = availableCores / 2;
			CommonParallel.Invoke(() =>
			{
				ComputeQR(work, workIndex, a, rowStart, rowCount, columnStart, tmpSplit, tmpCores);
			}, () =>
			{
				ComputeQR(work, workIndex, a, rowStart, rowCount, tmpSplit, columnCount, tmpCores);
			});
			return;
		}
		for (int num2 = columnStart; num2 < columnCount; num2++)
		{
			Complex32 zero = Complex32.Zero;
			for (int num3 = rowStart; num3 < rowCount; num3++)
			{
				zero += work[workIndex * rowCount + num3 - rowStart] * a[num2 * rowCount + num3];
			}
			for (int num4 = rowStart; num4 < rowCount; num4++)
			{
				a[num2 * rowCount + num4] -= work[workIndex * rowCount + num4 - rowStart].Conjugate() * zero;
			}
		}
	}

	private static void GenerateColumn(Complex32[] work, Complex32[] a, int rowCount, int row, int column)
	{
		int tmp = column * rowCount;
		int num = tmp + row;
		CommonParallel.For(row, rowCount, (int i) =>
		{
			int num4 = tmp + i;
			ref Complex32 reference4 = ref work[num4 - row];
			reference4 = a[num4];
			ref Complex32 reference5 = ref a[num4];
			reference5 = Complex32.Zero;
		});
		Complex32 norm = Complex32.Zero;
		for (int num2 = 0; num2 < rowCount - row; num2++)
		{
			int num3 = tmp + num2;
			norm += work[num3].Magnitude * work[num3].Magnitude;
		}
		norm = norm.SquareRoot();
		if (row == rowCount - 1 || norm.Magnitude == 0f)
		{
			ref Complex32 reference = ref a[num];
			reference = -work[tmp];
			ref Complex32 reference2 = ref work[tmp];
			reference2 = new Complex32(2f, 0f).SquareRoot();
			return;
		}
		if (work[tmp].Magnitude != 0f)
		{
			norm = norm.Magnitude * (work[tmp] / work[tmp].Magnitude);
		}
		ref Complex32 reference3 = ref a[num];
		reference3 = -norm;
		CommonParallel.For(0, rowCount - row, (int i) =>
		{
			work[tmp + i] /= norm;
		});
		work[tmp] += 1f;
		Complex32 s = (1f / work[tmp]).SquareRoot();
		CommonParallel.For(0, rowCount - row, (int i) =>
		{
			ref Complex32 reference4 = ref work[tmp + i];
			reference4 = work[tmp + i].Conjugate() * s;
		});
	}

	public virtual void QRSolve(Complex32[] a, int rows, int columns, Complex32[] b, int columnsB, Complex32[] x)
	{
		if (a == null)
		{
			throw new ArgumentNullException("a");
		}
		if (b == null)
		{
			throw new ArgumentNullException("b");
		}
		if (x == null)
		{
			throw new ArgumentNullException("x");
		}
		if (a.Length != rows * columns)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "a");
		}
		if (b.Length != rows * columnsB)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "b");
		}
		if (x.Length != columns * columnsB)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "x");
		}
		if (rows < columns)
		{
			throw new ArgumentException(Resources.RowsLessThanColumns);
		}
		Complex32[] work = new Complex32[rows * rows];
		QRSolve(a, rows, columns, b, columnsB, x, work);
	}

	public virtual void QRSolve(Complex32[] a, int rows, int columns, Complex32[] b, int columnsB, Complex32[] x, Complex32[] work)
	{
		if (a == null)
		{
			throw new ArgumentNullException("a");
		}
		if (b == null)
		{
			throw new ArgumentNullException("b");
		}
		if (x == null)
		{
			throw new ArgumentNullException("x");
		}
		if (work == null)
		{
			throw new ArgumentNullException("work");
		}
		if (a.Length != rows * columns)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "a");
		}
		if (b.Length != rows * columnsB)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "b");
		}
		if (x.Length != columns * columnsB)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "x");
		}
		if (rows < columns)
		{
			throw new ArgumentException(Resources.RowsLessThanColumns);
		}
		if (work.Length < rows * rows)
		{
			ref Complex32 reference = ref work[0];
			reference = rows * rows;
			throw new ArgumentException(Resources.WorkArrayTooSmall, "work");
		}
		Complex32[] array = new Complex32[a.Length];
		a.Copy(array);
		Complex32[] q = new Complex32[rows * rows];
		QRFactor(array, rows, columns, q, work);
		QRSolveFactored(q, array, rows, columns, null, b, columnsB, x);
		ref Complex32 reference2 = ref work[0];
		reference2 = rows * rows;
	}

	public virtual void QRSolveFactored(Complex32[] q, Complex32[] r, int rowsR, int columnsR, Complex32[] tau, Complex32[] b, int columnsB, Complex32[] x, Complex32[] work)
	{
		QRSolveFactored(q, r, rowsR, columnsR, tau, b, columnsB, x);
	}

	public virtual void QRSolveFactored(Complex32[] q, Complex32[] r, int rowsR, int columnsR, Complex32[] tau, Complex32[] b, int columnsB, Complex32[] x)
	{
		if (r == null)
		{
			throw new ArgumentNullException("r");
		}
		if (q == null)
		{
			throw new ArgumentNullException("q");
		}
		if (b == null)
		{
			throw new ArgumentNullException("q");
		}
		if (x == null)
		{
			throw new ArgumentNullException("q");
		}
		if (r.Length != rowsR * columnsR)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "r");
		}
		if (q.Length != rowsR * rowsR)
		{
			throw new ArgumentException(string.Format(Resources.ArgumentArrayWrongLength, "rowsR * rowsR"), "q");
		}
		if (b.Length != rowsR * columnsB)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "b");
		}
		if (x.Length != columnsR * columnsB)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "x");
		}
		if (rowsR < columnsR)
		{
			throw new ArgumentException(Resources.RowsLessThanColumns);
		}
		Complex32[] sol = new Complex32[b.Length];
		CommonParallel.For(0, b.Length, (int index) =>
		{
			ref Complex32 reference = ref sol[index];
			reference = b[index];
		});
		Complex32[] column = new Complex32[rowsR];
		for (int num = 0; num < columnsB; num++)
		{
			int jm = num * rowsR;
			CommonParallel.For(0, rowsR, (int k) =>
			{
				ref Complex32 reference = ref column[k];
				reference = sol[jm + k];
			});
			CommonParallel.For(0, rowsR, (int i) =>
			{
				int num8 = i * rowsR;
				Complex32 zero = Complex32.Zero;
				for (int j = 0; j < rowsR; j++)
				{
					zero += q[num8 + j].Conjugate() * column[j];
				}
				sol[jm + i] = zero;
			});
		}
		for (int num2 = columnsR - 1; num2 >= 0; num2--)
		{
			int num3 = num2 * rowsR;
			for (int num4 = 0; num4 < columnsB; num4++)
			{
				sol[num4 * rowsR + num2] /= r[num3 + num2];
			}
			for (int num5 = 0; num5 < num2; num5++)
			{
				for (int num6 = 0; num6 < columnsB; num6++)
				{
					int num7 = num6 * rowsR;
					sol[num7 + num5] -= sol[num7 + num2] * r[num3 + num5];
				}
			}
		}
		CommonParallel.For(0, columnsR, (int row) =>
		{
			for (int i = 0; i < columnsB; i++)
			{
				ref Complex32 reference = ref x[i * columnsR + row];
				reference = sol[row + i * rowsR];
			}
		});
	}

	public virtual void SingularValueDecomposition(bool computeVectors, Complex32[] a, int rowsA, int columnsA, Complex32[] s, Complex32[] u, Complex32[] vt)
	{
		if (a == null)
		{
			throw new ArgumentNullException("a");
		}
		if (s == null)
		{
			throw new ArgumentNullException("s");
		}
		if (u == null)
		{
			throw new ArgumentNullException("u");
		}
		if (vt == null)
		{
			throw new ArgumentNullException("vt");
		}
		if (u.Length != rowsA * rowsA)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "u");
		}
		if (vt.Length != columnsA * columnsA)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "vt");
		}
		if (s.Length != Math.Min(rowsA, columnsA))
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "s");
		}
		Complex32[] work = new Complex32[rowsA];
		SingularValueDecomposition(computeVectors, a, rowsA, columnsA, s, u, vt, work);
	}

	public virtual void SingularValueDecomposition(bool computeVectors, Complex32[] a, int rowsA, int columnsA, Complex32[] s, Complex32[] u, Complex32[] vt, Complex32[] work)
	{
		if (a == null)
		{
			throw new ArgumentNullException("a");
		}
		if (s == null)
		{
			throw new ArgumentNullException("s");
		}
		if (u == null)
		{
			throw new ArgumentNullException("u");
		}
		if (vt == null)
		{
			throw new ArgumentNullException("vt");
		}
		if (work == null)
		{
			throw new ArgumentNullException("work");
		}
		if (u.Length != rowsA * rowsA)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "u");
		}
		if (vt.Length != columnsA * columnsA)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "vt");
		}
		if (s.Length != Math.Min(rowsA, columnsA))
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "s");
		}
		if (work.Length == 0)
		{
			throw new ArgumentException(Resources.ArgumentSingleDimensionArray, "work");
		}
		if (work.Length < rowsA)
		{
			ref Complex32 reference = ref work[0];
			reference = rowsA;
			throw new ArgumentException(Resources.WorkArrayTooSmall, "work");
		}
		Complex32[] array = new Complex32[columnsA];
		Complex32[] array2 = new Complex32[vt.Length];
		Complex32[] stemp = new Complex32[Math.Min(rowsA + 1, columnsA)];
		float c = 0f;
		float s2 = 0f;
		int num = Math.Min(rowsA - 1, columnsA);
		int num2 = Math.Max(0, Math.Min(columnsA - 2, rowsA));
		int num3 = Math.Max(num, num2);
		for (int i = 0; i < num3; i++)
		{
			int num4 = i + 1;
			if (i < num)
			{
				float num5 = 0f;
				for (int j = i; j < rowsA; j++)
				{
					num5 += a[i * rowsA + j].Magnitude * a[i * rowsA + j].Magnitude;
				}
				ref Complex32 reference2 = ref stemp[i];
				reference2 = (float)Math.Sqrt(num5);
				if (stemp[i] != 0f)
				{
					if (a[i * rowsA + i] != 0f)
					{
						ref Complex32 reference3 = ref stemp[i];
						reference3 = stemp[i].Magnitude * (a[i * rowsA + i] / a[i * rowsA + i].Magnitude);
					}
					for (int j = i; j < rowsA; j++)
					{
						ref Complex32 reference4 = ref a[i * rowsA + j];
						reference4 = a[i * rowsA + j] * (1f / stemp[i]);
					}
					ref Complex32 reference5 = ref a[i * rowsA + i];
					reference5 = 1f + a[i * rowsA + i];
				}
				ref Complex32 reference6 = ref stemp[i];
				reference6 = -stemp[i];
			}
			for (int k = num4; k < columnsA; k++)
			{
				if (i < num && stemp[i] != 0f)
				{
					Complex32 complex = 0f;
					for (int j = i; j < rowsA; j++)
					{
						complex += a[i * rowsA + j].Conjugate() * a[k * rowsA + j];
					}
					complex = -complex / a[i * rowsA + i];
					for (int l = i; l < rowsA; l++)
					{
						a[k * rowsA + l] += complex * a[i * rowsA + l];
					}
				}
				ref Complex32 reference7 = ref array[k];
				reference7 = a[k * rowsA + i].Conjugate();
			}
			if (computeVectors && i < num)
			{
				for (int j = i; j < rowsA; j++)
				{
					ref Complex32 reference8 = ref u[i * rowsA + j];
					reference8 = a[i * rowsA + j];
				}
			}
			if (i >= num2)
			{
				continue;
			}
			float num6 = 0f;
			for (int j = num4; j < array.Length; j++)
			{
				num6 += array[j].Magnitude * array[j].Magnitude;
			}
			ref Complex32 reference9 = ref array[i];
			reference9 = (float)Math.Sqrt(num6);
			if (array[i] != 0f)
			{
				if (array[num4] != 0f)
				{
					ref Complex32 reference10 = ref array[i];
					reference10 = array[i].Magnitude * (array[num4] / array[num4].Magnitude);
				}
				for (int j = num4; j < array.Length; j++)
				{
					ref Complex32 reference11 = ref array[j];
					reference11 = array[j] * (1f / array[i]);
				}
				ref Complex32 reference12 = ref array[num4];
				reference12 = 1f + array[num4];
			}
			ref Complex32 reference13 = ref array[i];
			reference13 = -array[i].Conjugate();
			if (num4 < rowsA && array[i] != 0f)
			{
				for (int j = num4; j < rowsA; j++)
				{
					ref Complex32 reference14 = ref work[j];
					reference14 = 0f;
				}
				for (int k = num4; k < columnsA; k++)
				{
					for (int m = num4; m < rowsA; m++)
					{
						work[m] += array[k] * a[k * rowsA + m];
					}
				}
				for (int k = num4; k < columnsA; k++)
				{
					Complex32 complex2 = (-array[k] / array[num4]).Conjugate();
					for (int n = num4; n < rowsA; n++)
					{
						a[k * rowsA + n] += complex2 * work[n];
					}
				}
			}
			if (computeVectors)
			{
				for (int j = num4; j < columnsA; j++)
				{
					ref Complex32 reference15 = ref array2[i * columnsA + j];
					reference15 = array[j];
				}
			}
		}
		int num7 = Math.Min(columnsA, rowsA + 1);
		int num8 = num + 1;
		int num9 = num2 + 1;
		if (num < columnsA)
		{
			ref Complex32 reference16 = ref stemp[num8 - 1];
			reference16 = a[(num8 - 1) * rowsA + (num8 - 1)];
		}
		if (rowsA < num7)
		{
			ref Complex32 reference17 = ref stemp[num7 - 1];
			reference17 = 0f;
		}
		if (num9 < num7)
		{
			ref Complex32 reference18 = ref array[num9 - 1];
			reference18 = a[(num7 - 1) * rowsA + (num9 - 1)];
		}
		ref Complex32 reference19 = ref array[num7 - 1];
		reference19 = 0f;
		if (computeVectors)
		{
			for (int k = num8 - 1; k < rowsA; k++)
			{
				for (int j = 0; j < rowsA; j++)
				{
					ref Complex32 reference20 = ref u[k * rowsA + j];
					reference20 = 0f;
				}
				ref Complex32 reference21 = ref u[k * rowsA + k];
				reference21 = 1f;
			}
			for (int i = num - 1; i >= 0; i--)
			{
				if (stemp[i] != 0f)
				{
					for (int k = i + 1; k < rowsA; k++)
					{
						Complex32 complex = 0f;
						for (int j = i; j < rowsA; j++)
						{
							complex += u[i * rowsA + j].Conjugate() * u[k * rowsA + j];
						}
						complex = -complex / u[i * rowsA + i];
						for (int num10 = i; num10 < rowsA; num10++)
						{
							u[k * rowsA + num10] += complex * u[i * rowsA + num10];
						}
					}
					for (int j = i; j < rowsA; j++)
					{
						ref Complex32 reference22 = ref u[i * rowsA + j];
						reference22 = u[i * rowsA + j] * -1f;
					}
					ref Complex32 reference23 = ref u[i * rowsA + i];
					reference23 = 1f + u[i * rowsA + i];
					for (int j = 0; j < i; j++)
					{
						ref Complex32 reference24 = ref u[i * rowsA + j];
						reference24 = 0f;
					}
				}
				else
				{
					for (int j = 0; j < rowsA; j++)
					{
						ref Complex32 reference25 = ref u[i * rowsA + j];
						reference25 = 0f;
					}
					ref Complex32 reference26 = ref u[i * rowsA + i];
					reference26 = 1f;
				}
			}
		}
		if (computeVectors)
		{
			for (int i = columnsA - 1; i >= 0; i--)
			{
				int num4 = i + 1;
				if (i < num2 && array[i] != 0f)
				{
					for (int k = num4; k < columnsA; k++)
					{
						Complex32 complex = 0f;
						for (int j = num4; j < columnsA; j++)
						{
							complex += array2[i * columnsA + j].Conjugate() * array2[k * columnsA + j];
						}
						complex = -complex / array2[i * columnsA + num4];
						for (int num11 = i; num11 < columnsA; num11++)
						{
							array2[k * columnsA + num11] += complex * array2[i * columnsA + num11];
						}
					}
				}
				for (int j = 0; j < columnsA; j++)
				{
					ref Complex32 reference27 = ref array2[i * columnsA + j];
					reference27 = 0f;
				}
				ref Complex32 reference28 = ref array2[i * columnsA + i];
				reference28 = 1f;
			}
		}
		for (int j = 0; j < num7; j++)
		{
			Complex32 complex;
			Complex32 complex3;
			if (stemp[j] != 0f)
			{
				complex = stemp[j].Magnitude;
				complex3 = stemp[j] / complex;
				stemp[j] = complex;
				if (j < num7 - 1)
				{
					ref Complex32 reference29 = ref array[j];
					reference29 = array[j] / complex3;
				}
				if (computeVectors)
				{
					for (int k = 0; k < rowsA; k++)
					{
						ref Complex32 reference30 = ref u[j * rowsA + k];
						reference30 = u[j * rowsA + k] * complex3;
					}
				}
			}
			if (j == num7 - 1)
			{
				break;
			}
			if (array[j] == 0f)
			{
				continue;
			}
			complex = array[j].Magnitude;
			complex3 = complex / array[j];
			array[j] = complex;
			ref Complex32 reference31 = ref stemp[j + 1];
			reference31 = stemp[j + 1] * complex3;
			if (computeVectors)
			{
				for (int k = 0; k < columnsA; k++)
				{
					ref Complex32 reference32 = ref array2[(j + 1) * columnsA + k];
					reference32 = array2[(j + 1) * columnsA + k] * complex3;
				}
			}
		}
		int num12 = num7;
		int num13 = 0;
		while (num7 > 0)
		{
			if (num13 >= 1000)
			{
				throw new ArgumentException(Resources.ConvergenceFailed);
			}
			int i;
			for (i = num7 - 2; i >= 0; i--)
			{
				float num14 = stemp[i].Magnitude + stemp[i + 1].Magnitude;
				float a2 = num14 + array[i].Magnitude;
				if (a2.AlmostEqualInDecimalPlaces(num14, 7))
				{
					ref Complex32 reference33 = ref array[i];
					reference33 = 0f;
					break;
				}
			}
			int num15;
			if (i == num7 - 2)
			{
				num15 = 4;
			}
			else
			{
				int num16;
				for (num16 = num7 - 1; num16 > i; num16--)
				{
					float num14 = 0f;
					if (num16 != num7 - 1)
					{
						num14 += array[num16].Magnitude;
					}
					if (num16 != i + 1)
					{
						num14 += array[num16 - 1].Magnitude;
					}
					float a2 = num14 + stemp[num16].Magnitude;
					if (a2.AlmostEqualInDecimalPlaces(num14, 7))
					{
						ref Complex32 reference34 = ref stemp[num16];
						reference34 = 0f;
						break;
					}
				}
				if (num16 == i)
				{
					num15 = 3;
				}
				else if (num16 == num7 - 1)
				{
					num15 = 1;
				}
				else
				{
					num15 = 2;
					i = num16;
				}
			}
			i++;
			switch (num15)
			{
			case 1:
			{
				float db = array[num7 - 2].Real;
				ref Complex32 reference53 = ref array[num7 - 2];
				reference53 = 0f;
				for (int num26 = i; num26 < num7 - 1; num26++)
				{
					int num17 = num7 - 2 - num26 + i;
					float da = stemp[num17].Real;
					Drotg(ref da, ref db, ref c, ref s2);
					ref Complex32 reference54 = ref stemp[num17];
					reference54 = da;
					if (num17 != i)
					{
						db = (0f - s2) * array[num17 - 1].Real;
						ref Complex32 reference55 = ref array[num17 - 1];
						reference55 = c * array[num17 - 1];
					}
					if (computeVectors)
					{
						for (int j = 0; j < columnsA; j++)
						{
							Complex32 complex9 = c * array2[num17 * columnsA + j] + s2 * array2[(num7 - 1) * columnsA + j];
							ref Complex32 reference56 = ref array2[(num7 - 1) * columnsA + j];
							reference56 = c * array2[(num7 - 1) * columnsA + j] - s2 * array2[num17 * columnsA + j];
							array2[num17 * columnsA + j] = complex9;
						}
					}
				}
				break;
			}
			case 2:
			{
				float db = array[i - 1].Real;
				ref Complex32 reference40 = ref array[i - 1];
				reference40 = 0f;
				for (int num17 = i; num17 < num7; num17++)
				{
					float da = stemp[num17].Real;
					Drotg(ref da, ref db, ref c, ref s2);
					ref Complex32 reference41 = ref stemp[num17];
					reference41 = da;
					db = (0f - s2) * array[num17].Real;
					ref Complex32 reference42 = ref array[num17];
					reference42 = c * array[num17];
					if (computeVectors)
					{
						for (int j = 0; j < rowsA; j++)
						{
							Complex32 complex6 = c * u[num17 * rowsA + j] + s2 * u[(i - 1) * rowsA + j];
							ref Complex32 reference43 = ref u[(i - 1) * rowsA + j];
							reference43 = c * u[(i - 1) * rowsA + j] - s2 * u[num17 * rowsA + j];
							u[num17 * rowsA + j] = complex6;
						}
					}
				}
				break;
			}
			case 3:
			{
				float val = 0f;
				val = Math.Max(val, stemp[num7 - 1].Magnitude);
				val = Math.Max(val, stemp[num7 - 2].Magnitude);
				val = Math.Max(val, array[num7 - 2].Magnitude);
				val = Math.Max(val, stemp[i].Magnitude);
				val = Math.Max(val, array[i].Magnitude);
				float num18 = stemp[num7 - 1].Real / val;
				float num19 = stemp[num7 - 2].Real / val;
				float num20 = array[num7 - 2].Real / val;
				float num21 = stemp[i].Real / val;
				float num22 = array[i].Real / val;
				float num23 = ((num19 + num18) * (num19 - num18) + num20 * num20) / 2f;
				float num24 = num18 * num20 * (num18 * num20);
				float num25 = 0f;
				if (num23 != 0f || num24 != 0f)
				{
					num25 = (float)Math.Sqrt(num23 * num23 + num24);
					if (num23 < 0f)
					{
						num25 = 0f - num25;
					}
					num25 = num24 / (num23 + num25);
				}
				float db = (num21 + num18) * (num21 - num18) + num25;
				float db2 = num21 * num22;
				for (int num17 = i; num17 < num7 - 1; num17++)
				{
					Drotg(ref db, ref db2, ref c, ref s2);
					if (num17 != i)
					{
						ref Complex32 reference44 = ref array[num17 - 1];
						reference44 = db;
					}
					db = c * stemp[num17].Real + s2 * array[num17].Real;
					ref Complex32 reference45 = ref array[num17];
					reference45 = c * array[num17] - s2 * stemp[num17];
					db2 = s2 * stemp[num17 + 1].Real;
					ref Complex32 reference46 = ref stemp[num17 + 1];
					reference46 = c * stemp[num17 + 1];
					if (computeVectors)
					{
						for (int j = 0; j < columnsA; j++)
						{
							Complex32 complex7 = c * array2[num17 * columnsA + j] + s2 * array2[(num17 + 1) * columnsA + j];
							ref Complex32 reference47 = ref array2[(num17 + 1) * columnsA + j];
							reference47 = c * array2[(num17 + 1) * columnsA + j] - s2 * array2[num17 * columnsA + j];
							array2[num17 * columnsA + j] = complex7;
						}
					}
					Drotg(ref db, ref db2, ref c, ref s2);
					ref Complex32 reference48 = ref stemp[num17];
					reference48 = db;
					db = c * array[num17].Real + s2 * stemp[num17 + 1].Real;
					ref Complex32 reference49 = ref stemp[num17 + 1];
					reference49 = -(s2 * array[num17]) + c * stemp[num17 + 1];
					db2 = s2 * array[num17 + 1].Real;
					ref Complex32 reference50 = ref array[num17 + 1];
					reference50 = c * array[num17 + 1];
					if (computeVectors && num17 < rowsA)
					{
						for (int j = 0; j < rowsA; j++)
						{
							Complex32 complex8 = c * u[num17 * rowsA + j] + s2 * u[(num17 + 1) * rowsA + j];
							ref Complex32 reference51 = ref u[(num17 + 1) * rowsA + j];
							reference51 = c * u[(num17 + 1) * rowsA + j] - s2 * u[num17 * rowsA + j];
							u[num17 * rowsA + j] = complex8;
						}
					}
				}
				ref Complex32 reference52 = ref array[num7 - 2];
				reference52 = db;
				num13++;
				break;
			}
			case 4:
				if (stemp[i].Real < 0f)
				{
					ref Complex32 reference35 = ref stemp[i];
					reference35 = -stemp[i];
					if (computeVectors)
					{
						for (int j = 0; j < columnsA; j++)
						{
							ref Complex32 reference36 = ref array2[i * columnsA + j];
							reference36 = array2[i * columnsA + j] * -1f;
						}
					}
				}
				for (; i != num12 - 1 && !(stemp[i].Real >= stemp[i + 1].Real); i++)
				{
					Complex32 complex = stemp[i];
					ref Complex32 reference37 = ref stemp[i];
					reference37 = stemp[i + 1];
					stemp[i + 1] = complex;
					if (computeVectors && i < columnsA)
					{
						for (int j = 0; j < columnsA; j++)
						{
							Complex32 complex4 = array2[i * columnsA + j];
							ref Complex32 reference38 = ref array2[i * columnsA + j];
							reference38 = array2[(i + 1) * columnsA + j];
							array2[(i + 1) * columnsA + j] = complex4;
						}
					}
					if (computeVectors && i < rowsA)
					{
						for (int j = 0; j < rowsA; j++)
						{
							Complex32 complex5 = u[i * rowsA + j];
							ref Complex32 reference39 = ref u[i * rowsA + j];
							reference39 = u[(i + 1) * rowsA + j];
							u[(i + 1) * rowsA + j] = complex5;
						}
					}
				}
				num13 = 0;
				num7--;
				break;
			}
		}
		if (computeVectors)
		{
			for (int j = 0; j < columnsA; j++)
			{
				for (int k = 0; k < columnsA; k++)
				{
					ref Complex32 reference57 = ref vt[k * columnsA + j];
					reference57 = array2[j * columnsA + k].Conjugate();
				}
			}
		}
		CommonParallel.For(0, Math.Min(rowsA, columnsA), (int index) =>
		{
			ref Complex32 reference59 = ref s[index];
			reference59 = stemp[index];
		});
		ref Complex32 reference58 = ref work[0];
		reference58 = rowsA;
	}

	public virtual void SvdSolve(Complex32[] a, int rowsA, int columnsA, Complex32[] b, int columnsB, Complex32[] x)
	{
		if (a == null)
		{
			throw new ArgumentNullException("a");
		}
		if (b == null)
		{
			throw new ArgumentNullException("b");
		}
		if (x == null)
		{
			throw new ArgumentNullException("x");
		}
		if (b.Length != rowsA * columnsB)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "b");
		}
		if (x.Length != columnsA * columnsB)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "b");
		}
		Complex32[] work = new Complex32[rowsA];
		Complex32[] s = new Complex32[Math.Min(rowsA, columnsA)];
		Complex32[] u = new Complex32[rowsA * rowsA];
		Complex32[] vt = new Complex32[columnsA * columnsA];
		Complex32[] array = new Complex32[a.Length];
		a.Copy(array);
		SingularValueDecomposition(computeVectors: true, array, rowsA, columnsA, s, u, vt, work);
		SvdSolveFactored(rowsA, columnsA, s, u, vt, b, columnsB, x);
	}

	public virtual void SvdSolveFactored(int rowsA, int columnsA, Complex32[] s, Complex32[] u, Complex32[] vt, Complex32[] b, int columnsB, Complex32[] x)
	{
		if (s == null)
		{
			throw new ArgumentNullException("s");
		}
		if (u == null)
		{
			throw new ArgumentNullException("u");
		}
		if (vt == null)
		{
			throw new ArgumentNullException("vt");
		}
		if (b == null)
		{
			throw new ArgumentNullException("b");
		}
		if (x == null)
		{
			throw new ArgumentNullException("x");
		}
		if (u.Length != rowsA * rowsA)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "u");
		}
		if (vt.Length != columnsA * columnsA)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "vt");
		}
		if (s.Length != Math.Min(rowsA, columnsA))
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "s");
		}
		if (b.Length != rowsA * columnsB)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "b");
		}
		if (x.Length != columnsA * columnsB)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "b");
		}
		int num = Math.Min(rowsA, columnsA);
		Complex32[] array = new Complex32[columnsA];
		for (int i = 0; i < columnsB; i++)
		{
			for (int j = 0; j < columnsA; j++)
			{
				Complex32 zero = Complex32.Zero;
				if (j < num)
				{
					for (int k = 0; k < rowsA; k++)
					{
						zero += u[j * rowsA + k].Conjugate() * b[i * rowsA + k];
					}
					zero /= s[j];
				}
				array[j] = zero;
			}
			for (int l = 0; l < columnsA; l++)
			{
				Complex32 zero2 = Complex32.Zero;
				for (int m = 0; m < columnsA; m++)
				{
					zero2 += vt[l * columnsA + m].Conjugate() * array[m];
				}
				x[i * columnsA + l] = zero2;
			}
		}
	}

	public virtual void AddVectorToScaledVector(float[] y, float alpha, float[] x, float[] result)
	{
		if (y == null)
		{
			throw new ArgumentNullException("y");
		}
		if (x == null)
		{
			throw new ArgumentNullException("x");
		}
		if (y.Length != x.Length)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength);
		}
		if ((double)alpha == 0.0)
		{
			CommonParallel.For(0, y.Length, (int index) =>
			{
				result[index] = y[index];
			});
		}
		else if ((double)alpha == 1.0)
		{
			CommonParallel.For(0, y.Length, (int index) =>
			{
				result[index] = y[index] + x[index];
			});
		}
		else
		{
			CommonParallel.For(0, y.Length, (int index) =>
			{
				result[index] = y[index] + alpha * x[index];
			});
		}
	}

	public virtual void ScaleArray(float alpha, float[] x, float[] result)
	{
		if (x == null)
		{
			throw new ArgumentNullException("x");
		}
		if ((double)alpha == 0.0)
		{
			CommonParallel.For(0, x.Length, (int index) =>
			{
				result[index] = 0f;
			});
		}
		else if ((double)alpha == 1.0)
		{
			CommonParallel.For(0, x.Length, (int index) =>
			{
				result[index] = x[index];
			});
		}
		else
		{
			CommonParallel.For(0, x.Length, (int index) =>
			{
				result[index] = alpha * x[index];
			});
		}
	}

	public virtual float DotProduct(float[] x, float[] y)
	{
		if (y == null)
		{
			throw new ArgumentNullException("y");
		}
		if (x == null)
		{
			throw new ArgumentNullException("x");
		}
		if (y.Length != x.Length)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength);
		}
		float sum = 0f;
		CommonParallel.For(0, y.Length, (int index) =>
		{
			sum += y[index] * x[index];
		});
		return sum;
	}

	public virtual void AddArrays(float[] x, float[] y, float[] result)
	{
		if (y == null)
		{
			throw new ArgumentNullException("y");
		}
		if (x == null)
		{
			throw new ArgumentNullException("x");
		}
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (y.Length != x.Length || y.Length != result.Length)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength);
		}
		CommonParallel.For(0, y.Length, (int i) =>
		{
			result[i] = x[i] + y[i];
		});
	}

	public virtual void SubtractArrays(float[] x, float[] y, float[] result)
	{
		if (y == null)
		{
			throw new ArgumentNullException("y");
		}
		if (x == null)
		{
			throw new ArgumentNullException("x");
		}
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (y.Length != x.Length || y.Length != result.Length)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength);
		}
		CommonParallel.For(0, y.Length, (int i) =>
		{
			result[i] = x[i] - y[i];
		});
	}

	public virtual void PointWiseMultiplyArrays(float[] x, float[] y, float[] result)
	{
		if (y == null)
		{
			throw new ArgumentNullException("y");
		}
		if (x == null)
		{
			throw new ArgumentNullException("x");
		}
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (y.Length != x.Length || y.Length != result.Length)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength);
		}
		CommonParallel.For(0, y.Length, (int i) =>
		{
			result[i] = x[i] * y[i];
		});
	}

	public virtual void PointWiseDivideArrays(float[] x, float[] y, float[] result)
	{
		if (y == null)
		{
			throw new ArgumentNullException("y");
		}
		if (x == null)
		{
			throw new ArgumentNullException("x");
		}
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (y.Length != x.Length || y.Length != result.Length)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength);
		}
		CommonParallel.For(0, y.Length, (int index) =>
		{
			result[index] = x[index] / y[index];
		});
	}

	public virtual float MatrixNorm(Norm norm, int rows, int columns, float[] matrix)
	{
		double num = 0.0;
		switch (norm)
		{
		case Norm.OneNorm:
		{
			for (int j = 0; j < columns; j++)
			{
				double num2 = 0.0;
				for (int k = 0; k < rows; k++)
				{
					num2 += (double)Math.Abs(matrix[j * rows + k]);
				}
				num = Math.Max(num, num2);
			}
			break;
		}
		case Norm.LargestAbsoluteValue:
		{
			for (int l = 0; l < rows; l++)
			{
				for (int m = 0; m < columns; m++)
				{
					num = Math.Max(Math.Abs(matrix[m * rows + l]), num);
				}
			}
			break;
		}
		case Norm.InfinityNorm:
		{
			for (int n = 0; n < rows; n++)
			{
				double num3 = 0.0;
				for (int num4 = 0; num4 < columns; num4++)
				{
					num3 += (double)Math.Abs(matrix[num4 * rows + n]);
				}
				num = Math.Max(num, num3);
			}
			break;
		}
		case Norm.FrobeniusNorm:
		{
			float[] array = new float[rows * rows];
			MatrixMultiplyWithUpdate(Transpose.DontTranspose, Transpose.Transpose, 1f, matrix, rows, columns, matrix, rows, columns, 0f, array);
			for (int i = 0; i < rows; i++)
			{
				num += (double)Math.Abs(array[i * rows + i]);
			}
			num = Math.Sqrt(num);
			break;
		}
		}
		return Convert.ToSingle(num);
	}

	public virtual float MatrixNorm(Norm norm, int rows, int columns, float[] matrix, float[] work)
	{
		return MatrixNorm(norm, rows, columns, matrix);
	}

	public virtual void MatrixMultiply(float[] x, int rowsX, int columnsX, float[] y, int rowsY, int columnsY, float[] result)
	{
		if (x == null)
		{
			throw new ArgumentNullException("x");
		}
		if (y == null)
		{
			throw new ArgumentNullException("y");
		}
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (rowsX * columnsX != x.Length)
		{
			throw new ArgumentException("x.Length != xRows * xColumns");
		}
		if (rowsY * columnsY != y.Length)
		{
			throw new ArgumentException("y.Length != yRows * yColumns");
		}
		if (columnsX != rowsY)
		{
			throw new ArgumentException("xColumns != yRows");
		}
		if (rowsX * columnsY != result.Length)
		{
			throw new ArgumentException("xRows * yColumns != result.Length");
		}
		float[] a = ((!object.ReferenceEquals(x, result)) ? x : ((float[])x.Clone()));
		float[] b = ((!object.ReferenceEquals(y, result)) ? y : ((float[])y.Clone()));
		MatrixMultiplyWithUpdate(Transpose.DontTranspose, Transpose.DontTranspose, 1f, a, rowsX, columnsX, b, rowsY, columnsY, 0f, result);
	}

	public virtual void MatrixMultiplyWithUpdate(Transpose transposeA, Transpose transposeB, float alpha, float[] a, int rowsA, int columnsA, float[] b, int rowsB, int columnsB, float beta, float[] c)
	{
		if (a == null)
		{
			throw new ArgumentNullException("a");
		}
		if (b == null)
		{
			throw new ArgumentNullException("b");
		}
		int num;
		int num2;
		int num3;
		if (transposeA > Transpose.DontTranspose && transposeB > Transpose.DontTranspose)
		{
			if (rowsA != columnsB)
			{
				throw new ArgumentOutOfRangeException();
			}
			if (columnsA * rowsB != c.Length)
			{
				throw new ArgumentOutOfRangeException();
			}
			num = columnsA;
			num2 = rowsB;
			num3 = rowsA;
		}
		else if (transposeA > Transpose.DontTranspose)
		{
			if (rowsA != rowsB)
			{
				throw new ArgumentOutOfRangeException();
			}
			if (columnsA * columnsB != c.Length)
			{
				throw new ArgumentOutOfRangeException();
			}
			num = columnsA;
			num2 = columnsB;
			num3 = rowsA;
		}
		else if (transposeB > Transpose.DontTranspose)
		{
			if (columnsA != columnsB)
			{
				throw new ArgumentOutOfRangeException();
			}
			if (rowsA * rowsB != c.Length)
			{
				throw new ArgumentOutOfRangeException();
			}
			num = rowsA;
			num2 = rowsB;
			num3 = columnsA;
		}
		else
		{
			if (columnsA != rowsB)
			{
				throw new ArgumentOutOfRangeException();
			}
			if (rowsA * columnsB != c.Length)
			{
				throw new ArgumentOutOfRangeException();
			}
			num = rowsA;
			num2 = columnsB;
			num3 = columnsA;
		}
		if ((double)alpha == 0.0 && (double)beta == 0.0)
		{
			Array.Clear(c, 0, c.Length);
			return;
		}
		float[] matrixA = ((!object.ReferenceEquals(a, c)) ? a : ((float[])a.Clone()));
		float[] matrixB = ((!object.ReferenceEquals(b, c)) ? b : ((float[])b.Clone()));
		if (beta == 0f)
		{
			Array.Clear(c, 0, c.Length);
		}
		else if (beta != 1f)
		{
			Control.LinearAlgebraProvider.ScaleArray(beta, c, c);
		}
		if (alpha != 0f)
		{
			CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, 0, 0, matrixB, 0, 0, c, 0, 0, num, num2, num3, num, num2, num3, first: true);
		}
	}

	private static void CacheObliviousMatrixMultiply(Transpose transposeA, Transpose transposeB, float alpha, float[] matrixA, int shiftArow, int shiftAcol, float[] matrixB, int shiftBrow, int shiftBcol, float[] result, int shiftCrow, int shiftCcol, int m, int n, int k, int constM, int constN, int constK, bool first)
	{
		if (m + n + k <= Control.ParallelizeOrder)
		{
			if (transposeA > Transpose.DontTranspose && transposeB > Transpose.DontTranspose)
			{
				for (int i = 0; i < m; i++)
				{
					int num = i + shiftArow;
					int num2 = i + shiftCrow;
					for (int j = 0; j < n; j++)
					{
						int num3 = j + shiftBcol;
						float num4 = 0f;
						for (int l = 0; l < k; l++)
						{
							num4 += matrixA[num * constK + l + shiftAcol] * matrixB[(l + shiftBrow) * constN + num3];
						}
						result[(j + shiftCcol) * constM + num2] += alpha * num4;
					}
				}
				return;
			}
			if (transposeA > Transpose.DontTranspose)
			{
				for (int num5 = 0; num5 < m; num5++)
				{
					int num6 = num5 + shiftArow;
					int num7 = num5 + shiftCrow;
					for (int num8 = 0; num8 < n; num8++)
					{
						int num9 = num8 + shiftBcol;
						float num10 = 0f;
						for (int num11 = 0; num11 < k; num11++)
						{
							num10 += matrixA[num6 * constK + num11 + shiftAcol] * matrixB[num9 * constK + num11 + shiftBrow];
						}
						result[(num8 + shiftCcol) * constM + num7] += alpha * num10;
					}
				}
				return;
			}
			if (transposeB > Transpose.DontTranspose)
			{
				for (int num12 = 0; num12 < m; num12++)
				{
					int num13 = num12 + shiftArow;
					int num14 = num12 + shiftCrow;
					for (int num15 = 0; num15 < n; num15++)
					{
						int num16 = num15 + shiftBcol;
						float num17 = 0f;
						for (int num18 = 0; num18 < k; num18++)
						{
							num17 += matrixA[(num18 + shiftAcol) * constM + num13] * matrixB[(num18 + shiftBrow) * constN + num16];
						}
						result[(num15 + shiftCcol) * constM + num14] += alpha * num17;
					}
				}
				return;
			}
			for (int num19 = 0; num19 < m; num19++)
			{
				int num20 = num19 + shiftArow;
				int num21 = num19 + shiftCrow;
				for (int num22 = 0; num22 < n; num22++)
				{
					int num23 = num22 + shiftBcol;
					float num24 = 0f;
					for (int num25 = 0; num25 < k; num25++)
					{
						num24 += matrixA[(num25 + shiftAcol) * constM + num20] * matrixB[num23 * constK + num25 + shiftBrow];
					}
					result[(num22 + shiftCcol) * constM + num21] += alpha * num24;
				}
			}
			return;
		}
		int m2 = m / 2;
		int n2 = n / 2;
		int k2 = k / 2;
		if (first)
		{
			CommonParallel.Invoke(() =>
			{
				CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow, shiftAcol, matrixB, shiftBrow, shiftBcol, result, shiftCrow, shiftCcol, m2, n2, k2, constM, constN, constK, first: false);
			}, () =>
			{
				CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow, shiftAcol, matrixB, shiftBrow, shiftBcol + n2, result, shiftCrow, shiftCcol + n2, m2, n - n2, k2, constM, constN, constK, first: false);
			}, () =>
			{
				CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow + m2, shiftAcol, matrixB, shiftBrow, shiftBcol, result, shiftCrow + m2, shiftCcol, m - m2, n2, k2, constM, constN, constK, first: false);
			}, () =>
			{
				CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow + m2, shiftAcol, matrixB, shiftBrow, shiftBcol + n2, result, shiftCrow + m2, shiftCcol + n2, m - m2, n - n2, k2, constM, constN, constK, first: false);
			});
			CommonParallel.Invoke(() =>
			{
				CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow, shiftAcol + k2, matrixB, shiftBrow + k2, shiftBcol, result, shiftCrow, shiftCcol, m2, n2, k - k2, constM, constN, constK, first: false);
			}, () =>
			{
				CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow, shiftAcol + k2, matrixB, shiftBrow + k2, shiftBcol + n2, result, shiftCrow, shiftCcol + n2, m2, n - n2, k - k2, constM, constN, constK, first: false);
			}, () =>
			{
				CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow + m2, shiftAcol + k2, matrixB, shiftBrow + k2, shiftBcol, result, shiftCrow + m2, shiftCcol, m - m2, n2, k - k2, constM, constN, constK, first: false);
			}, () =>
			{
				CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow + m2, shiftAcol + k2, matrixB, shiftBrow + k2, shiftBcol + n2, result, shiftCrow + m2, shiftCcol + n2, m - m2, n - n2, k - k2, constM, constN, constK, first: false);
			});
		}
		else
		{
			CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow, shiftAcol, matrixB, shiftBrow, shiftBcol, result, shiftCrow, shiftCcol, m2, n2, k2, constM, constN, constK, first: false);
			CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow, shiftAcol, matrixB, shiftBrow, shiftBcol + n2, result, shiftCrow, shiftCcol + n2, m2, n - n2, k2, constM, constN, constK, first: false);
			CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow, shiftAcol + k2, matrixB, shiftBrow + k2, shiftBcol, result, shiftCrow, shiftCcol, m2, n2, k - k2, constM, constN, constK, first: false);
			CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow, shiftAcol + k2, matrixB, shiftBrow + k2, shiftBcol + n2, result, shiftCrow, shiftCcol + n2, m2, n - n2, k - k2, constM, constN, constK, first: false);
			CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow + m2, shiftAcol, matrixB, shiftBrow, shiftBcol, result, shiftCrow + m2, shiftCcol, m - m2, n2, k2, constM, constN, constK, first: false);
			CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow + m2, shiftAcol, matrixB, shiftBrow, shiftBcol + n2, result, shiftCrow + m2, shiftCcol + n2, m - m2, n - n2, k2, constM, constN, constK, first: false);
			CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow + m2, shiftAcol + k2, matrixB, shiftBrow + k2, shiftBcol, result, shiftCrow + m2, shiftCcol, m - m2, n2, k - k2, constM, constN, constK, first: false);
			CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow + m2, shiftAcol + k2, matrixB, shiftBrow + k2, shiftBcol + n2, result, shiftCrow + m2, shiftCcol + n2, m - m2, n - n2, k - k2, constM, constN, constK, first: false);
		}
	}

	public virtual void LUFactor(float[] data, int order, int[] ipiv)
	{
		if (data == null)
		{
			throw new ArgumentNullException("data");
		}
		if (ipiv == null)
		{
			throw new ArgumentNullException("ipiv");
		}
		if (data.Length != order * order)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "data");
		}
		if (ipiv.Length != order)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "ipiv");
		}
		for (int i = 0; i < order; i++)
		{
			ipiv[i] = i;
		}
		float[] array = new float[order];
		for (int j = 0; j < order; j++)
		{
			int num = j * order;
			int num2 = num + j;
			for (int k = 0; k < order; k++)
			{
				array[k] = data[num + k];
			}
			for (int l = 0; l < order; l++)
			{
				int num3 = Math.Min(l, j);
				float num4 = 0f;
				for (int m = 0; m < num3; m++)
				{
					num4 += data[m * order + l] * array[m];
				}
				data[num + l] = (array[l] -= num4);
			}
			int num5 = j;
			for (int n = j + 1; n < order; n++)
			{
				if (Math.Abs(array[n]) > Math.Abs(array[num5]))
				{
					num5 = n;
				}
			}
			if (num5 != j)
			{
				for (int num6 = 0; num6 < order; num6++)
				{
					int num7 = num6 * order;
					int num8 = num7 + num5;
					int num9 = num7 + j;
					float num10 = data[num8];
					data[num8] = data[num9];
					data[num9] = num10;
				}
				ipiv[j] = num5;
			}
			if ((j < order) & ((double)data[num2] != 0.0))
			{
				for (int num11 = j + 1; num11 < order; num11++)
				{
					data[num + num11] /= data[num2];
				}
			}
		}
	}

	public virtual void LUInverse(float[] a, int order)
	{
		if (a == null)
		{
			throw new ArgumentNullException("a");
		}
		if (a.Length != order * order)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "a");
		}
		int[] ipiv = new int[order];
		LUFactor(a, order, ipiv);
		LUInverseFactored(a, order, ipiv);
	}

	public virtual void LUInverseFactored(float[] a, int order, int[] ipiv)
	{
		if (a == null)
		{
			throw new ArgumentNullException("a");
		}
		if (ipiv == null)
		{
			throw new ArgumentNullException("ipiv");
		}
		if (a.Length != order * order)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "a");
		}
		if (ipiv.Length != order)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "ipiv");
		}
		float[] array = new float[a.Length];
		for (int i = 0; i < order; i++)
		{
			array[i + order * i] = 1f;
		}
		LUSolveFactored(order, a, order, ipiv, array);
		Buffer.BlockCopy(array, 0, a, 0, a.Length * 4);
	}

	public virtual void LUInverse(float[] a, int order, float[] work)
	{
		LUInverse(a, order);
	}

	public virtual void LUInverseFactored(float[] a, int order, int[] ipiv, float[] work)
	{
		LUInverseFactored(a, order, ipiv);
	}

	public virtual void LUSolve(int columnsOfB, float[] a, int order, float[] b)
	{
		if (a == null)
		{
			throw new ArgumentNullException("a");
		}
		if (b == null)
		{
			throw new ArgumentNullException("b");
		}
		if (a.Length != order * order)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "a");
		}
		if (b.Length != order * columnsOfB)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "b");
		}
		if (object.ReferenceEquals(a, b))
		{
			throw new ArgumentException(Resources.ArgumentReferenceDifferent);
		}
		int[] ipiv = new int[order];
		float[] array = new float[a.Length];
		Buffer.BlockCopy(a, 0, array, 0, a.Length * 4);
		LUFactor(array, order, ipiv);
		LUSolveFactored(columnsOfB, array, order, ipiv, b);
	}

	public virtual void LUSolveFactored(int columnsOfB, float[] a, int order, int[] ipiv, float[] b)
	{
		if (a == null)
		{
			throw new ArgumentNullException("a");
		}
		if (ipiv == null)
		{
			throw new ArgumentNullException("ipiv");
		}
		if (b == null)
		{
			throw new ArgumentNullException("b");
		}
		if (a.Length != order * order)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "a");
		}
		if (ipiv.Length != order)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "ipiv");
		}
		if (b.Length != order * columnsOfB)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "b");
		}
		if (object.ReferenceEquals(a, b))
		{
			throw new ArgumentException(Resources.ArgumentReferenceDifferent);
		}
		for (int i = 0; i < ipiv.Length; i++)
		{
			if (ipiv[i] != i)
			{
				int num = ipiv[i];
				for (int j = 0; j < columnsOfB; j++)
				{
					int num2 = j * order;
					int num3 = num2 + num;
					int num4 = num2 + i;
					float num5 = b[num3];
					b[num3] = b[num4];
					b[num4] = num5;
				}
			}
		}
		for (int k = 0; k < order; k++)
		{
			int num6 = k * order;
			for (int l = k + 1; l < order; l++)
			{
				for (int m = 0; m < columnsOfB; m++)
				{
					int num7 = m * order;
					b[l + num7] -= b[k + num7] * a[l + num6];
				}
			}
		}
		for (int num8 = order - 1; num8 >= 0; num8--)
		{
			int num9 = num8 + num8 * order;
			for (int n = 0; n < columnsOfB; n++)
			{
				b[num8 + n * order] /= a[num9];
			}
			num9 = num8 * order;
			for (int num10 = 0; num10 < num8; num10++)
			{
				for (int num11 = 0; num11 < columnsOfB; num11++)
				{
					int num12 = num11 * order;
					b[num10 + num12] -= b[num8 + num12] * a[num10 + num9];
				}
			}
		}
	}

	public virtual void CholeskyFactor(float[] a, int order)
	{
		if (a == null)
		{
			throw new ArgumentNullException("a");
		}
		float[] array = new float[order];
		for (int i = 0; i < order; i++)
		{
			float num = a[i * order + i];
			if (!((double)num > 0.0))
			{
				throw new ArgumentException(Resources.ArgumentMatrixPositiveDefinite);
			}
			num = (array[i] = (a[i * order + i] = (float)Math.Sqrt(num)));
			for (int j = i + 1; j < order; j++)
			{
				a[i * order + j] /= num;
				array[j] = a[i * order + j];
			}
			DoCholeskyStep(a, order, i + 1, order, array, Control.NumberOfParallelWorkerThreads);
			for (int k = i + 1; k < order; k++)
			{
				a[k * order + i] = 0f;
			}
		}
	}

	private static void DoCholeskyStep(float[] data, int rowDim, int firstCol, int colLimit, float[] multipliers, int availableCores)
	{
		int num = colLimit - firstCol;
		if (availableCores > 1 && num > 200)
		{
			int tmpSplit = firstCol + num / 3;
			int tmpCores = availableCores / 2;
			CommonParallel.Invoke(() =>
			{
				DoCholeskyStep(data, rowDim, firstCol, tmpSplit, multipliers, tmpCores);
			}, () =>
			{
				DoCholeskyStep(data, rowDim, tmpSplit, colLimit, multipliers, tmpCores);
			});
			return;
		}
		for (int num2 = firstCol; num2 < colLimit; num2++)
		{
			float num3 = multipliers[num2];
			for (int num4 = num2; num4 < rowDim; num4++)
			{
				data[num2 * rowDim + num4] -= multipliers[num4] * num3;
			}
		}
	}

	public virtual void CholeskySolve(float[] a, int orderA, float[] b, int columnsB)
	{
		if (a == null)
		{
			throw new ArgumentNullException("a");
		}
		if (b == null)
		{
			throw new ArgumentNullException("b");
		}
		if (b.Length != orderA * columnsB)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "b");
		}
		if (object.ReferenceEquals(a, b))
		{
			throw new ArgumentException(Resources.ArgumentReferenceDifferent);
		}
		float[] array = new float[a.Length];
		Buffer.BlockCopy(a, 0, array, 0, a.Length * 4);
		CholeskyFactor(array, orderA);
		CholeskySolveFactored(array, orderA, b, columnsB);
	}

	public virtual void CholeskySolveFactored(float[] a, int orderA, float[] b, int columnsB)
	{
		if (a == null)
		{
			throw new ArgumentNullException("a");
		}
		if (b == null)
		{
			throw new ArgumentNullException("b");
		}
		if (b.Length != orderA * columnsB)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "b");
		}
		if (object.ReferenceEquals(a, b))
		{
			throw new ArgumentException(Resources.ArgumentReferenceDifferent);
		}
		CommonParallel.For(0, columnsB, (int c) =>
		{
			int num = c * orderA;
			for (int i = 0; i < orderA; i++)
			{
				float num2 = b[num + i];
				for (int num3 = i - 1; num3 >= 0; num3--)
				{
					num2 -= a[num3 * orderA + i] * b[num + num3];
				}
				b[num + i] = num2 / a[i * orderA + i];
			}
			for (int num4 = orderA - 1; num4 >= 0; num4--)
			{
				float num2 = b[num + num4];
				int num5 = num4 * orderA;
				for (int j = num4 + 1; j < orderA; j++)
				{
					num2 -= a[num5 + j] * b[num + j];
				}
				b[num + num4] = num2 / a[num5 + num4];
			}
		});
	}

	public virtual void QRFactor(float[] r, int rowsR, int columnsR, float[] q, float[] tau)
	{
		if (r == null)
		{
			throw new ArgumentNullException("r");
		}
		if (q == null)
		{
			throw new ArgumentNullException("q");
		}
		if (r.Length != rowsR * columnsR)
		{
			throw new ArgumentException(string.Format(Resources.ArgumentArrayWrongLength, "rowsR * columnsR"), "r");
		}
		if (tau.Length < Math.Min(rowsR, columnsR))
		{
			throw new ArgumentException(string.Format(Resources.ArrayTooSmall, "min(m,n)"), "tau");
		}
		if (q.Length != rowsR * rowsR)
		{
			throw new ArgumentException(string.Format(Resources.ArgumentArrayWrongLength, "rowsR * rowsR"), "q");
		}
		float[] work = new float[rowsR * rowsR];
		QRFactor(r, rowsR, columnsR, q, tau, work);
	}

	public virtual void QRFactor(float[] r, int rowsR, int columnsR, float[] q, float[] tau, float[] work)
	{
		if (r == null)
		{
			throw new ArgumentNullException("r");
		}
		if (q == null)
		{
			throw new ArgumentNullException("q");
		}
		if (work == null)
		{
			throw new ArgumentNullException("q");
		}
		if (r.Length != rowsR * columnsR)
		{
			throw new ArgumentException(string.Format(Resources.ArgumentArrayWrongLength, "rowsR * columnsR"), "r");
		}
		if (tau.Length < Math.Min(rowsR, columnsR))
		{
			throw new ArgumentException(string.Format(Resources.ArrayTooSmall, "min(m,n)"), "tau");
		}
		if (q.Length != rowsR * rowsR)
		{
			throw new ArgumentException(string.Format(Resources.ArgumentArrayWrongLength, "rowsR * rowsR"), "q");
		}
		if (work.Length < rowsR * rowsR)
		{
			work[0] = rowsR * rowsR;
			throw new ArgumentException(Resources.WorkArrayTooSmall, "work");
		}
		CommonParallel.For(0, rowsR, (int i) =>
		{
			q[i * rowsR + i] = 1f;
		});
		int num = Math.Min(rowsR, columnsR);
		for (int num2 = 0; num2 < num; num2++)
		{
			GenerateColumn(work, r, rowsR, num2, num2);
			ComputeQR(work, num2, r, num2, rowsR, num2 + 1, columnsR, Control.NumberOfParallelWorkerThreads);
		}
		for (int num3 = num - 1; num3 >= 0; num3--)
		{
			ComputeQR(work, num3, q, num3, rowsR, num3, rowsR, Control.NumberOfParallelWorkerThreads);
		}
		work[0] = rowsR * rowsR;
	}

	private static void ComputeQR(float[] work, int workIndex, float[] a, int rowStart, int rowCount, int columnStart, int columnCount, int availableCores)
	{
		if (rowStart > rowCount || columnStart > columnCount)
		{
			return;
		}
		int num = columnCount - columnStart;
		if (availableCores > 1 && num > 200)
		{
			int tmpSplit = columnStart + num / 2;
			int tmpCores = availableCores / 2;
			CommonParallel.Invoke(() =>
			{
				ComputeQR(work, workIndex, a, rowStart, rowCount, columnStart, tmpSplit, tmpCores);
			}, () =>
			{
				ComputeQR(work, workIndex, a, rowStart, rowCount, tmpSplit, columnCount, tmpCores);
			});
			return;
		}
		for (int num2 = columnStart; num2 < columnCount; num2++)
		{
			float num3 = 0f;
			for (int num4 = rowStart; num4 < rowCount; num4++)
			{
				num3 += work[workIndex * rowCount + num4 - rowStart] * a[num2 * rowCount + num4];
			}
			for (int num5 = rowStart; num5 < rowCount; num5++)
			{
				a[num2 * rowCount + num5] -= work[workIndex * rowCount + num5 - rowStart] * num3;
			}
		}
	}

	private static void GenerateColumn(float[] work, float[] a, int rowCount, int row, int column)
	{
		int tmp = column * rowCount;
		int num = tmp + row;
		CommonParallel.For(row, rowCount, (int i) =>
		{
			int num5 = tmp + i;
			work[num5 - row] = a[num5];
			a[num5] = 0f;
		});
		double num2 = 0.0;
		for (int num3 = 0; num3 < rowCount - row; num3++)
		{
			int num4 = tmp + num3;
			num2 += (double)(work[num4] * work[num4]);
		}
		num2 = Math.Sqrt(num2);
		if (row == rowCount - 1 || num2 == 0.0)
		{
			a[num] = 0f - work[tmp];
			work[tmp] = (float)Math.Sqrt(2.0);
			return;
		}
		float scale = 1f / (float)num2;
		if ((double)work[tmp] < 0.0)
		{
			scale *= -1f;
		}
		a[num] = -1f / scale;
		CommonParallel.For(0, rowCount - row, (int i) =>
		{
			work[tmp + i] *= scale;
		});
		work[tmp]++;
		float s = (float)Math.Sqrt(1.0 / (double)work[tmp]);
		CommonParallel.For(0, rowCount - row, (int i) =>
		{
			work[tmp + i] *= s;
		});
	}

	public virtual void QRSolve(float[] a, int rows, int columns, float[] b, int columnsB, float[] x)
	{
		if (a == null)
		{
			throw new ArgumentNullException("a");
		}
		if (b == null)
		{
			throw new ArgumentNullException("b");
		}
		if (x == null)
		{
			throw new ArgumentNullException("x");
		}
		if (a.Length != rows * columns)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "a");
		}
		if (b.Length != rows * columnsB)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "b");
		}
		if (x.Length != columns * columnsB)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "x");
		}
		if (rows < columns)
		{
			throw new ArgumentException(Resources.RowsLessThanColumns);
		}
		float[] work = new float[rows * rows];
		QRSolve(a, rows, columns, b, columnsB, x, work);
	}

	public virtual void QRSolve(float[] a, int rows, int columns, float[] b, int columnsB, float[] x, float[] work)
	{
		if (a == null)
		{
			throw new ArgumentNullException("a");
		}
		if (b == null)
		{
			throw new ArgumentNullException("b");
		}
		if (x == null)
		{
			throw new ArgumentNullException("x");
		}
		if (work == null)
		{
			throw new ArgumentNullException("work");
		}
		if (a.Length != rows * columns)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "a");
		}
		if (b.Length != rows * columnsB)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "b");
		}
		if (x.Length != columns * columnsB)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "x");
		}
		if (rows < columns)
		{
			throw new ArgumentException(Resources.RowsLessThanColumns);
		}
		if (work.Length < rows * rows)
		{
			work[0] = rows * rows;
			throw new ArgumentException(Resources.WorkArrayTooSmall, "work");
		}
		float[] array = new float[a.Length];
		Buffer.BlockCopy(a, 0, array, 0, a.Length * 4);
		float[] q = new float[rows * rows];
		QRFactor(array, rows, columns, q, work);
		QRSolveFactored(q, array, rows, columns, null, b, columnsB, x);
		work[0] = rows * rows;
	}

	public virtual void QRSolveFactored(float[] q, float[] r, int rowsR, int columnsR, float[] tau, float[] b, int columnsB, float[] x, float[] work)
	{
		QRSolveFactored(q, r, rowsR, columnsR, tau, b, columnsB, x);
	}

	public virtual void QRSolveFactored(float[] q, float[] r, int rowsR, int columnsR, float[] tau, float[] b, int columnsB, float[] x)
	{
		if (r == null)
		{
			throw new ArgumentNullException("r");
		}
		if (q == null)
		{
			throw new ArgumentNullException("q");
		}
		if (b == null)
		{
			throw new ArgumentNullException("q");
		}
		if (x == null)
		{
			throw new ArgumentNullException("q");
		}
		if (r.Length != rowsR * columnsR)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "r");
		}
		if (q.Length != rowsR * rowsR)
		{
			throw new ArgumentException(string.Format(Resources.ArgumentArrayWrongLength, "rowsR * rowsR"), "q");
		}
		if (b.Length != rowsR * columnsB)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "b");
		}
		if (x.Length != columnsR * columnsB)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "x");
		}
		if (rowsR < columnsR)
		{
			throw new ArgumentException(Resources.RowsLessThanColumns);
		}
		float[] sol = new float[b.Length];
		Buffer.BlockCopy(b, 0, sol, 0, b.Length * 4);
		float[] column = new float[rowsR];
		for (int i = 0; i < columnsB; i++)
		{
			int jm = i * rowsR;
			CommonParallel.For(0, rowsR, (int k) =>
			{
				column[k] = sol[jm + k];
			});
			CommonParallel.For(0, rowsR, (int num8) =>
			{
				int num7 = num8 * rowsR;
				float num9 = 0f;
				for (int j = 0; j < rowsR; j++)
				{
					num9 += q[num7 + j] * column[j];
				}
				sol[jm + num8] = num9;
			});
		}
		for (int num = columnsR - 1; num >= 0; num--)
		{
			int num2 = num * rowsR;
			for (int num3 = 0; num3 < columnsB; num3++)
			{
				sol[num3 * rowsR + num] /= r[num2 + num];
			}
			for (int num4 = 0; num4 < num; num4++)
			{
				for (int num5 = 0; num5 < columnsB; num5++)
				{
					int num6 = num5 * rowsR;
					sol[num6 + num4] -= sol[num6 + num] * r[num2 + num4];
				}
			}
		}
		CommonParallel.For(0, columnsR, (int row) =>
		{
			for (int j = 0; j < columnsB; j++)
			{
				x[j * columnsR + row] = sol[row + j * rowsR];
			}
		});
	}

	public virtual void SingularValueDecomposition(bool computeVectors, float[] a, int rowsA, int columnsA, float[] s, float[] u, float[] vt)
	{
		if (a == null)
		{
			throw new ArgumentNullException("a");
		}
		if (s == null)
		{
			throw new ArgumentNullException("s");
		}
		if (u == null)
		{
			throw new ArgumentNullException("u");
		}
		if (vt == null)
		{
			throw new ArgumentNullException("vt");
		}
		if (u.Length != rowsA * rowsA)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "u");
		}
		if (vt.Length != columnsA * columnsA)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "vt");
		}
		if (s.Length != Math.Min(rowsA, columnsA))
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "s");
		}
		float[] work = new float[rowsA];
		SingularValueDecomposition(computeVectors, a, rowsA, columnsA, s, u, vt, work);
	}

	public virtual void SingularValueDecomposition(bool computeVectors, float[] a, int rowsA, int columnsA, float[] s, float[] u, float[] vt, float[] work)
	{
		if (a == null)
		{
			throw new ArgumentNullException("a");
		}
		if (s == null)
		{
			throw new ArgumentNullException("s");
		}
		if (u == null)
		{
			throw new ArgumentNullException("u");
		}
		if (vt == null)
		{
			throw new ArgumentNullException("vt");
		}
		if (work == null)
		{
			throw new ArgumentNullException("work");
		}
		if (u.Length != rowsA * rowsA)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "u");
		}
		if (vt.Length != columnsA * columnsA)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "vt");
		}
		if (s.Length != Math.Min(rowsA, columnsA))
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "s");
		}
		if (work.Length == 0)
		{
			throw new ArgumentException(Resources.ArgumentSingleDimensionArray, "work");
		}
		if (work.Length < rowsA)
		{
			work[0] = rowsA;
			throw new ArgumentException(Resources.WorkArrayTooSmall, "work");
		}
		float[] array = new float[columnsA];
		float[] array2 = new float[vt.Length];
		float[] array3 = new float[Math.Min(rowsA + 1, columnsA)];
		float c = 0f;
		float s2 = 0f;
		int num = Math.Min(rowsA - 1, columnsA);
		int num2 = Math.Max(0, Math.Min(columnsA - 2, rowsA));
		int num3 = Math.Max(num, num2);
		for (int i = 0; i < num3; i++)
		{
			int num4 = i + 1;
			if (i < num)
			{
				int num5 = i;
				float num6 = 0f;
				for (int j = i; j < rowsA; j++)
				{
					num6 += a[num5 * rowsA + j] * a[num5 * rowsA + j];
				}
				array3[i] = (float)Math.Sqrt(num6);
				if ((double)array3[i] != 0.0)
				{
					if ((double)a[i * rowsA + i] != 0.0)
					{
						array3[i] = Math.Abs(array3[i]) * (a[i * rowsA + i] / Math.Abs(a[i * rowsA + i]));
					}
					for (int k = i; k < rowsA; k++)
					{
						a[i * rowsA + k] *= 1f / array3[i];
					}
					a[i * rowsA + i] = 1f + a[i * rowsA + i];
				}
				array3[i] = 0f - array3[i];
			}
			for (int l = num4; l < columnsA; l++)
			{
				if (i < num && (double)array3[i] != 0.0)
				{
					float num7 = 0f;
					for (int k = i; k < rowsA; k++)
					{
						num7 += a[l * rowsA + k] * a[i * rowsA + k];
					}
					num7 = (0f - num7) / a[i * rowsA + i];
					for (int m = i; m < rowsA; m++)
					{
						a[l * rowsA + m] += num7 * a[i * rowsA + m];
					}
				}
				array[l] = a[l * rowsA + i];
			}
			if (computeVectors && i < num)
			{
				for (int k = i; k < rowsA; k++)
				{
					u[i * rowsA + k] = a[i * rowsA + k];
				}
			}
			if (i >= num2)
			{
				continue;
			}
			double num8 = 0.0;
			for (int k = num4; k < array.Length; k++)
			{
				num8 += (double)(array[k] * array[k]);
			}
			array[i] = (float)Math.Sqrt(num8);
			if ((double)array[i] != 0.0)
			{
				if ((double)array[num4] != 0.0)
				{
					array[i] = Math.Abs(array[i]) * (array[num4] / Math.Abs(array[num4]));
				}
				for (int k = num4; k < array.Length; k++)
				{
					array[k] *= 1f / array[i];
				}
				array[num4] = 1f + array[num4];
			}
			array[i] = 0f - array[i];
			if (num4 < rowsA && (double)array[i] != 0.0)
			{
				for (int k = num4; k < rowsA; k++)
				{
					work[k] = 0f;
				}
				for (int l = num4; l < columnsA; l++)
				{
					for (int n = num4; n < rowsA; n++)
					{
						work[n] += array[l] * a[l * rowsA + n];
					}
				}
				for (int l = num4; l < columnsA; l++)
				{
					float num9 = (0f - array[l]) / array[num4];
					for (int num10 = num4; num10 < rowsA; num10++)
					{
						a[l * rowsA + num10] += num9 * work[num10];
					}
				}
			}
			if (computeVectors)
			{
				for (int k = num4; k < columnsA; k++)
				{
					array2[i * columnsA + k] = array[k];
				}
			}
		}
		int num11 = Math.Min(columnsA, rowsA + 1);
		int num12 = num + 1;
		int num13 = num2 + 1;
		if (num < columnsA)
		{
			array3[num12 - 1] = a[(num12 - 1) * rowsA + (num12 - 1)];
		}
		if (rowsA < num11)
		{
			array3[num11 - 1] = 0f;
		}
		if (num13 < num11)
		{
			array[num13 - 1] = a[(num11 - 1) * rowsA + (num13 - 1)];
		}
		array[num11 - 1] = 0f;
		if (computeVectors)
		{
			for (int l = num12 - 1; l < rowsA; l++)
			{
				for (int k = 0; k < rowsA; k++)
				{
					u[l * rowsA + k] = 0f;
				}
				u[l * rowsA + l] = 1f;
			}
			for (int i = num - 1; i >= 0; i--)
			{
				if ((double)array3[i] != 0.0)
				{
					for (int l = i + 1; l < rowsA; l++)
					{
						float num7 = 0f;
						for (int k = i; k < rowsA; k++)
						{
							num7 += u[l * rowsA + k] * u[i * rowsA + k];
						}
						num7 = (0f - num7) / u[i * rowsA + i];
						for (int num14 = i; num14 < rowsA; num14++)
						{
							u[l * rowsA + num14] += num7 * u[i * rowsA + num14];
						}
					}
					for (int k = i; k < rowsA; k++)
					{
						u[i * rowsA + k] *= -1f;
					}
					u[i * rowsA + i] = 1f + u[i * rowsA + i];
					for (int k = 0; k < i; k++)
					{
						u[i * rowsA + k] = 0f;
					}
				}
				else
				{
					for (int k = 0; k < rowsA; k++)
					{
						u[i * rowsA + k] = 0f;
					}
					u[i * rowsA + i] = 1f;
				}
			}
		}
		if (computeVectors)
		{
			for (int i = columnsA - 1; i >= 0; i--)
			{
				int num4 = i + 1;
				if (i < num2 && (double)array[i] != 0.0)
				{
					for (int l = num4; l < columnsA; l++)
					{
						float num7 = 0f;
						for (int k = num4; k < columnsA; k++)
						{
							num7 += array2[l * columnsA + k] * array2[i * columnsA + k];
						}
						num7 = (0f - num7) / array2[i * columnsA + num4];
						for (int num15 = i; num15 < columnsA; num15++)
						{
							array2[l * columnsA + num15] += num7 * array2[i * columnsA + num15];
						}
					}
				}
				for (int k = 0; k < columnsA; k++)
				{
					array2[i * columnsA + k] = 0f;
				}
				array2[i * columnsA + i] = 1f;
			}
		}
		for (int k = 0; k < num11; k++)
		{
			float num7;
			float num16;
			if ((double)array3[k] != 0.0)
			{
				num7 = array3[k];
				num16 = array3[k] / num7;
				array3[k] = num7;
				if (k < num11 - 1)
				{
					array[k] /= num16;
				}
				if (computeVectors)
				{
					for (int l = 0; l < rowsA; l++)
					{
						u[k * rowsA + l] *= num16;
					}
				}
			}
			if (k == num11 - 1)
			{
				break;
			}
			if ((double)array[k] == 0.0)
			{
				continue;
			}
			num7 = array[k];
			num16 = num7 / array[k];
			array[k] = num7;
			array3[k + 1] *= num16;
			if (computeVectors)
			{
				for (int l = 0; l < columnsA; l++)
				{
					array2[(k + 1) * columnsA + l] *= num16;
				}
			}
		}
		int num17 = num11;
		int num18 = 0;
		while (num11 > 0)
		{
			if (num18 >= 1000)
			{
				throw new ArgumentException(Resources.ConvergenceFailed);
			}
			int i;
			for (i = num11 - 2; i >= 0; i--)
			{
				double num19 = Math.Abs(array3[i]) + Math.Abs(array3[i + 1]);
				double a2 = num19 + (double)Math.Abs(array[i]);
				if (a2.AlmostEqualInDecimalPlaces(num19, 7))
				{
					array[i] = 0f;
					break;
				}
			}
			int num20;
			if (i == num11 - 2)
			{
				num20 = 4;
			}
			else
			{
				int num21;
				for (num21 = num11 - 1; num21 > i; num21--)
				{
					double num19 = 0.0;
					if (num21 != num11 - 1)
					{
						num19 += (double)Math.Abs(array[num21]);
					}
					if (num21 != i + 1)
					{
						num19 += (double)Math.Abs(array[num21 - 1]);
					}
					double a2 = num19 + (double)Math.Abs(array3[num21]);
					if (a2.AlmostEqualInDecimalPlaces(num19, 7))
					{
						array3[num21] = 0f;
						break;
					}
				}
				if (num21 == i)
				{
					num20 = 3;
				}
				else if (num21 == num11 - 1)
				{
					num20 = 1;
				}
				else
				{
					num20 = 2;
					i = num21;
				}
			}
			i++;
			switch (num20)
			{
			case 1:
			{
				float db = array[num11 - 2];
				array[num11 - 2] = 0f;
				for (int num36 = i; num36 < num11 - 1; num36++)
				{
					int num24 = num11 - 2 - num36 + i;
					float da = array3[num24];
					Drotg(ref da, ref db, ref c, ref s2);
					array3[num24] = da;
					if (num24 != i)
					{
						db = (0f - s2) * array[num24 - 1];
						array[num24 - 1] = c * array[num24 - 1];
					}
					if (computeVectors)
					{
						for (int k = 0; k < columnsA; k++)
						{
							float num37 = c * array2[num24 * columnsA + k] + s2 * array2[(num11 - 1) * columnsA + k];
							array2[(num11 - 1) * columnsA + k] = c * array2[(num11 - 1) * columnsA + k] - s2 * array2[num24 * columnsA + k];
							array2[num24 * columnsA + k] = num37;
						}
					}
				}
				break;
			}
			case 2:
			{
				float db = array[i - 1];
				array[i - 1] = 0f;
				for (int num24 = i; num24 < num11; num24++)
				{
					float da = array3[num24];
					Drotg(ref da, ref db, ref c, ref s2);
					array3[num24] = da;
					db = (0f - s2) * array[num24];
					array[num24] = c * array[num24];
					if (computeVectors)
					{
						for (int k = 0; k < rowsA; k++)
						{
							float num25 = c * u[num24 * rowsA + k] + s2 * u[(i - 1) * rowsA + k];
							u[(i - 1) * rowsA + k] = c * u[(i - 1) * rowsA + k] - s2 * u[num24 * rowsA + k];
							u[num24 * rowsA + k] = num25;
						}
					}
				}
				break;
			}
			case 3:
			{
				float val = 0f;
				val = Math.Max(val, Math.Abs(array3[num11 - 1]));
				val = Math.Max(val, Math.Abs(array3[num11 - 2]));
				val = Math.Max(val, Math.Abs(array[num11 - 2]));
				val = Math.Max(val, Math.Abs(array3[i]));
				val = Math.Max(val, Math.Abs(array[i]));
				float num26 = array3[num11 - 1] / val;
				float num27 = array3[num11 - 2] / val;
				float num28 = array[num11 - 2] / val;
				float num29 = array3[i] / val;
				float num30 = array[i] / val;
				float num31 = ((num27 + num26) * (num27 - num26) + num28 * num28) / 2f;
				float num32 = num26 * num28 * (num26 * num28);
				float num33 = 0f;
				if ((double)num31 != 0.0 || (double)num32 != 0.0)
				{
					num33 = (float)Math.Sqrt(num31 * num31 + num32);
					if ((double)num31 < 0.0)
					{
						num33 = 0f - num33;
					}
					num33 = num32 / (num31 + num33);
				}
				float db = (num29 + num26) * (num29 - num26) + num33;
				float db2 = num29 * num30;
				for (int num24 = i; num24 < num11 - 1; num24++)
				{
					Drotg(ref db, ref db2, ref c, ref s2);
					if (num24 != i)
					{
						array[num24 - 1] = db;
					}
					db = c * array3[num24] + s2 * array[num24];
					array[num24] = c * array[num24] - s2 * array3[num24];
					db2 = s2 * array3[num24 + 1];
					array3[num24 + 1] = c * array3[num24 + 1];
					if (computeVectors)
					{
						for (int k = 0; k < columnsA; k++)
						{
							float num34 = c * array2[num24 * columnsA + k] + s2 * array2[(num24 + 1) * columnsA + k];
							array2[(num24 + 1) * columnsA + k] = c * array2[(num24 + 1) * columnsA + k] - s2 * array2[num24 * columnsA + k];
							array2[num24 * columnsA + k] = num34;
						}
					}
					Drotg(ref db, ref db2, ref c, ref s2);
					array3[num24] = db;
					db = c * array[num24] + s2 * array3[num24 + 1];
					array3[num24 + 1] = 0f - s2 * array[num24] + c * array3[num24 + 1];
					db2 = s2 * array[num24 + 1];
					array[num24 + 1] = c * array[num24 + 1];
					if (computeVectors && num24 < rowsA)
					{
						for (int k = 0; k < rowsA; k++)
						{
							float num35 = c * u[num24 * rowsA + k] + s2 * u[(num24 + 1) * rowsA + k];
							u[(num24 + 1) * rowsA + k] = c * u[(num24 + 1) * rowsA + k] - s2 * u[num24 * rowsA + k];
							u[num24 * rowsA + k] = num35;
						}
					}
				}
				array[num11 - 2] = db;
				num18++;
				break;
			}
			case 4:
				if ((double)array3[i] < 0.0)
				{
					array3[i] = 0f - array3[i];
					if (computeVectors)
					{
						for (int k = 0; k < columnsA; k++)
						{
							array2[i * columnsA + k] *= -1f;
						}
					}
				}
				for (; i != num17 - 1 && !(array3[i] >= array3[i + 1]); i++)
				{
					float num7 = array3[i];
					array3[i] = array3[i + 1];
					array3[i + 1] = num7;
					if (computeVectors && i < columnsA)
					{
						for (int k = 0; k < columnsA; k++)
						{
							float num22 = array2[i * columnsA + k];
							array2[i * columnsA + k] = array2[(i + 1) * columnsA + k];
							array2[(i + 1) * columnsA + k] = num22;
						}
					}
					if (computeVectors && i < rowsA)
					{
						for (int k = 0; k < rowsA; k++)
						{
							float num23 = u[i * rowsA + k];
							u[i * rowsA + k] = u[(i + 1) * rowsA + k];
							u[(i + 1) * rowsA + k] = num23;
						}
					}
				}
				num18 = 0;
				num11--;
				break;
			}
		}
		if (computeVectors)
		{
			for (int k = 0; k < columnsA; k++)
			{
				for (int l = 0; l < columnsA; l++)
				{
					vt[l * columnsA + k] = array2[k * columnsA + l];
				}
			}
		}
		Buffer.BlockCopy(array3, 0, s, 0, Math.Min(rowsA, columnsA) * 4);
		work[0] = rowsA;
	}

	private static void Drotg(ref float da, ref float db, ref float c, ref float s)
	{
		float num = db;
		float num2 = Math.Abs(da);
		float num3 = Math.Abs(db);
		if (num2 > num3)
		{
			num = da;
		}
		float num4 = num2 + num3;
		float num5;
		float num6;
		if ((double)num4 == 0.0)
		{
			c = 1f;
			s = 0f;
			num5 = 0f;
			num6 = 0f;
		}
		else
		{
			float num7 = da / num4;
			float num8 = db / num4;
			num5 = num4 * (float)Math.Sqrt(num7 * num7 + num8 * num8);
			if ((double)num < 0.0)
			{
				num5 = 0f - num5;
			}
			c = da / num5;
			s = db / num5;
			num6 = 1f;
			if (num2 > num3)
			{
				num6 = s;
			}
			if (num3 >= num2 && (double)c != 0.0)
			{
				num6 = 1f / c;
			}
		}
		da = num5;
		db = num6;
	}

	public virtual void SvdSolve(float[] a, int rowsA, int columnsA, float[] b, int columnsB, float[] x)
	{
		if (a == null)
		{
			throw new ArgumentNullException("a");
		}
		if (b == null)
		{
			throw new ArgumentNullException("b");
		}
		if (x == null)
		{
			throw new ArgumentNullException("x");
		}
		if (b.Length != rowsA * columnsB)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "b");
		}
		if (x.Length != columnsA * columnsB)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "b");
		}
		float[] work = new float[rowsA];
		float[] s = new float[Math.Min(rowsA, columnsA)];
		float[] u = new float[rowsA * rowsA];
		float[] vt = new float[columnsA * columnsA];
		float[] array = new float[a.Length];
		Buffer.BlockCopy(a, 0, array, 0, a.Length * 4);
		SingularValueDecomposition(computeVectors: true, array, rowsA, columnsA, s, u, vt, work);
		SvdSolveFactored(rowsA, columnsA, s, u, vt, b, columnsB, x);
	}

	public virtual void SvdSolveFactored(int rowsA, int columnsA, float[] s, float[] u, float[] vt, float[] b, int columnsB, float[] x)
	{
		if (s == null)
		{
			throw new ArgumentNullException("s");
		}
		if (u == null)
		{
			throw new ArgumentNullException("u");
		}
		if (vt == null)
		{
			throw new ArgumentNullException("vt");
		}
		if (b == null)
		{
			throw new ArgumentNullException("b");
		}
		if (x == null)
		{
			throw new ArgumentNullException("x");
		}
		if (u.Length != rowsA * rowsA)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "u");
		}
		if (vt.Length != columnsA * columnsA)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "vt");
		}
		if (s.Length != Math.Min(rowsA, columnsA))
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "s");
		}
		if (b.Length != rowsA * columnsB)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "b");
		}
		if (x.Length != columnsA * columnsB)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "b");
		}
		int num = Math.Min(rowsA, columnsA);
		float[] array = new float[columnsA];
		for (int i = 0; i < columnsB; i++)
		{
			for (int j = 0; j < columnsA; j++)
			{
				float num2 = 0f;
				if (j < num)
				{
					for (int k = 0; k < rowsA; k++)
					{
						num2 += u[j * rowsA + k] * b[i * rowsA + k];
					}
					num2 /= s[j];
				}
				array[j] = num2;
			}
			for (int l = 0; l < columnsA; l++)
			{
				float num3 = 0f;
				for (int m = 0; m < columnsA; m++)
				{
					num3 += vt[l * columnsA + m] * array[m];
				}
				x[i * columnsA + l] = num3;
			}
		}
	}

	public virtual void AddVectorToScaledVector(Complex[] y, Complex alpha, Complex[] x, Complex[] result)
	{
		if (y == null)
		{
			throw new ArgumentNullException("y");
		}
		if (x == null)
		{
			throw new ArgumentNullException("x");
		}
		if (y.Length != x.Length)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength);
		}
		if (y.Length != x.Length)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength);
		}
		if (alpha.IsZero())
		{
			CommonParallel.For(0, y.Length, (int index) =>
			{
				ref Complex reference = ref result[index];
				reference = y[index];
			});
		}
		else if (alpha.IsOne())
		{
			CommonParallel.For(0, y.Length, (int index) =>
			{
				ref Complex reference = ref result[index];
				reference = y[index] + x[index];
			});
		}
		else
		{
			CommonParallel.For(0, y.Length, (int index) =>
			{
				ref Complex reference = ref result[index];
				reference = y[index] + alpha * x[index];
			});
		}
	}

	public virtual void ScaleArray(Complex alpha, Complex[] x, Complex[] result)
	{
		if (x == null)
		{
			throw new ArgumentNullException("x");
		}
		if (alpha.IsZero())
		{
			CommonParallel.For(0, x.Length, (int index) =>
			{
				ref Complex reference = ref result[index];
				reference = Complex.Zero;
			});
		}
		else if (alpha.IsOne())
		{
			CommonParallel.For(0, x.Length, (int index) =>
			{
				ref Complex reference = ref result[index];
				reference = x[index];
			});
		}
		else
		{
			CommonParallel.For(0, x.Length, (int index) =>
			{
				ref Complex reference = ref result[index];
				reference = alpha * x[index];
			});
		}
	}

	public virtual Complex DotProduct(Complex[] x, Complex[] y)
	{
		if (y == null)
		{
			throw new ArgumentNullException("y");
		}
		if (x == null)
		{
			throw new ArgumentNullException("x");
		}
		if (y.Length != x.Length)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength);
		}
		Complex zero = Complex.Zero;
		for (int i = 0; i < y.Length; i++)
		{
			zero += y[i] * x[i];
		}
		return zero;
	}

	public virtual void AddArrays(Complex[] x, Complex[] y, Complex[] result)
	{
		if (y == null)
		{
			throw new ArgumentNullException("y");
		}
		if (x == null)
		{
			throw new ArgumentNullException("x");
		}
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (y.Length != x.Length || y.Length != result.Length)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength);
		}
		CommonParallel.For(0, y.Length, (int i) =>
		{
			ref Complex reference = ref result[i];
			reference = x[i] + y[i];
		});
	}

	public virtual void SubtractArrays(Complex[] x, Complex[] y, Complex[] result)
	{
		if (y == null)
		{
			throw new ArgumentNullException("y");
		}
		if (x == null)
		{
			throw new ArgumentNullException("x");
		}
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (y.Length != x.Length || y.Length != result.Length)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength);
		}
		CommonParallel.For(0, y.Length, (int i) =>
		{
			ref Complex reference = ref result[i];
			reference = x[i] - y[i];
		});
	}

	public virtual void PointWiseMultiplyArrays(Complex[] x, Complex[] y, Complex[] result)
	{
		if (y == null)
		{
			throw new ArgumentNullException("y");
		}
		if (x == null)
		{
			throw new ArgumentNullException("x");
		}
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (y.Length != x.Length || y.Length != result.Length)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength);
		}
		CommonParallel.For(0, y.Length, (int i) =>
		{
			ref Complex reference = ref result[i];
			reference = x[i] * y[i];
		});
	}

	public virtual void PointWiseDivideArrays(Complex[] x, Complex[] y, Complex[] result)
	{
		if (y == null)
		{
			throw new ArgumentNullException("y");
		}
		if (x == null)
		{
			throw new ArgumentNullException("x");
		}
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (y.Length != x.Length || y.Length != result.Length)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength);
		}
		CommonParallel.For(0, y.Length, (int index) =>
		{
			ref Complex reference = ref result[index];
			reference = x[index] / y[index];
		});
	}

	public virtual Complex MatrixNorm(Norm norm, int rows, int columns, Complex[] matrix)
	{
		double num = 0.0;
		switch (norm)
		{
		case Norm.OneNorm:
		{
			for (int j = 0; j < columns; j++)
			{
				double num2 = 0.0;
				for (int k = 0; k < rows; k++)
				{
					num2 += matrix[j * rows + k].Magnitude;
				}
				num = Math.Max(num, num2);
			}
			break;
		}
		case Norm.LargestAbsoluteValue:
		{
			for (int l = 0; l < rows; l++)
			{
				for (int m = 0; m < columns; m++)
				{
					num = Math.Max(matrix[m * rows + l].Magnitude, num);
				}
			}
			break;
		}
		case Norm.InfinityNorm:
		{
			for (int n = 0; n < rows; n++)
			{
				double num3 = 0.0;
				for (int num4 = 0; num4 < columns; num4++)
				{
					num3 += matrix[num4 * rows + n].Magnitude;
				}
				num = Math.Max(num, num3);
			}
			break;
		}
		case Norm.FrobeniusNorm:
		{
			Complex[] array = new Complex[rows * rows];
			MatrixMultiplyWithUpdate(Transpose.DontTranspose, Transpose.Transpose, 1.0, matrix, rows, columns, matrix, rows, columns, 0.0, array);
			for (int i = 0; i < rows; i++)
			{
				num += array[i * rows + i].Magnitude;
			}
			num = Math.Sqrt(num);
			break;
		}
		}
		return num;
	}

	public virtual Complex MatrixNorm(Norm norm, int rows, int columns, Complex[] matrix, double[] work)
	{
		return MatrixNorm(norm, rows, columns, matrix);
	}

	public virtual void MatrixMultiply(Complex[] x, int rowsX, int columnsX, Complex[] y, int rowsY, int columnsY, Complex[] result)
	{
		if (x == null)
		{
			throw new ArgumentNullException("x");
		}
		if (y == null)
		{
			throw new ArgumentNullException("y");
		}
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (rowsX * columnsX != x.Length)
		{
			throw new ArgumentException("x.Length != xRows * xColumns");
		}
		if (rowsY * columnsY != y.Length)
		{
			throw new ArgumentException("y.Length != yRows * yColumns");
		}
		if (columnsX != rowsY)
		{
			throw new ArgumentException("xColumns != yRows");
		}
		if (rowsX * columnsY != result.Length)
		{
			throw new ArgumentException("xRows * yColumns != result.Length");
		}
		MatrixMultiplyWithUpdate(a: (!object.ReferenceEquals(x, result)) ? x : ((Complex[])x.Clone()), b: (!object.ReferenceEquals(y, result)) ? y : ((Complex[])y.Clone()), transposeA: Transpose.DontTranspose, transposeB: Transpose.DontTranspose, alpha: Complex.One, rowsA: rowsX, columnsA: columnsX, rowsB: rowsY, columnsB: columnsY, beta: Complex.Zero, c: result);
	}

	public virtual void MatrixMultiplyWithUpdate(Transpose transposeA, Transpose transposeB, Complex alpha, Complex[] a, int rowsA, int columnsA, Complex[] b, int rowsB, int columnsB, Complex beta, Complex[] c)
	{
		if (a == null)
		{
			throw new ArgumentNullException("a");
		}
		if (b == null)
		{
			throw new ArgumentNullException("b");
		}
		int num;
		int num2;
		int num3;
		if (transposeA > Transpose.DontTranspose && transposeB > Transpose.DontTranspose)
		{
			if (rowsA != columnsB)
			{
				throw new ArgumentOutOfRangeException();
			}
			if (columnsA * rowsB != c.Length)
			{
				throw new ArgumentOutOfRangeException();
			}
			num = columnsA;
			num2 = rowsB;
			num3 = rowsA;
		}
		else if (transposeA > Transpose.DontTranspose)
		{
			if (rowsA != rowsB)
			{
				throw new ArgumentOutOfRangeException();
			}
			if (columnsA * columnsB != c.Length)
			{
				throw new ArgumentOutOfRangeException();
			}
			num = columnsA;
			num2 = columnsB;
			num3 = rowsA;
		}
		else if (transposeB > Transpose.DontTranspose)
		{
			if (columnsA != columnsB)
			{
				throw new ArgumentOutOfRangeException();
			}
			if (rowsA * rowsB != c.Length)
			{
				throw new ArgumentOutOfRangeException();
			}
			num = rowsA;
			num2 = rowsB;
			num3 = columnsA;
		}
		else
		{
			if (columnsA != rowsB)
			{
				throw new ArgumentOutOfRangeException();
			}
			if (rowsA * columnsB != c.Length)
			{
				throw new ArgumentOutOfRangeException();
			}
			num = rowsA;
			num2 = columnsB;
			num3 = columnsA;
		}
		if (alpha.IsZero() && beta.IsZero())
		{
			Array.Clear(c, 0, c.Length);
			return;
		}
		Complex[] matrixA = ((!object.ReferenceEquals(a, c)) ? a : ((Complex[])a.Clone()));
		Complex[] matrixB = ((!object.ReferenceEquals(b, c)) ? b : ((Complex[])b.Clone()));
		if (beta.IsZero())
		{
			Array.Clear(c, 0, c.Length);
		}
		else if (!beta.IsOne())
		{
			Control.LinearAlgebraProvider.ScaleArray(beta, c, c);
		}
		if (!alpha.IsZero())
		{
			CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, 0, 0, matrixB, 0, 0, c, 0, 0, num, num2, num3, num, num2, num3, first: true);
		}
	}

	private static void CacheObliviousMatrixMultiply(Transpose transposeA, Transpose transposeB, Complex alpha, Complex[] matrixA, int shiftArow, int shiftAcol, Complex[] matrixB, int shiftBrow, int shiftBcol, Complex[] result, int shiftCrow, int shiftCcol, int m, int n, int k, int constM, int constN, int constK, bool first)
	{
		if (m + n + k <= Control.ParallelizeOrder)
		{
			if (transposeA > Transpose.DontTranspose && transposeB > Transpose.DontTranspose)
			{
				if (transposeA > Transpose.Transpose && transposeB > Transpose.Transpose)
				{
					for (int i = 0; i < m; i++)
					{
						int num = i + shiftArow;
						int num2 = i + shiftCrow;
						for (int j = 0; j < n; j++)
						{
							int num3 = j + shiftBcol;
							Complex zero = Complex.Zero;
							for (int l = 0; l < k; l++)
							{
								zero += matrixA[num * constK + l + shiftAcol].Conjugate() * matrixB[(l + shiftBrow) * constN + num3].Conjugate();
							}
							result[(j + shiftCcol) * constM + num2] += alpha * zero;
						}
					}
					return;
				}
				if (transposeA > Transpose.Transpose)
				{
					for (int num4 = 0; num4 < m; num4++)
					{
						int num5 = num4 + shiftArow;
						int num6 = num4 + shiftCrow;
						for (int num7 = 0; num7 < n; num7++)
						{
							int num8 = num7 + shiftBcol;
							Complex zero2 = Complex.Zero;
							for (int num9 = 0; num9 < k; num9++)
							{
								zero2 += matrixA[num5 * constK + num9 + shiftAcol].Conjugate() * matrixB[(num9 + shiftBrow) * constN + num8];
							}
							result[(num7 + shiftCcol) * constM + num6] += alpha * zero2;
						}
					}
					return;
				}
				if (transposeB > Transpose.Transpose)
				{
					for (int num10 = 0; num10 < m; num10++)
					{
						int num11 = num10 + shiftArow;
						int num12 = num10 + shiftCrow;
						for (int num13 = 0; num13 < n; num13++)
						{
							int num14 = num13 + shiftBcol;
							Complex zero3 = Complex.Zero;
							for (int num15 = 0; num15 < k; num15++)
							{
								zero3 += matrixA[num11 * constK + num15 + shiftAcol] * matrixB[(num15 + shiftBrow) * constN + num14].Conjugate();
							}
							result[(num13 + shiftCcol) * constM + num12] += alpha * zero3;
						}
					}
					return;
				}
				for (int num16 = 0; num16 < m; num16++)
				{
					int num17 = num16 + shiftArow;
					int num18 = num16 + shiftCrow;
					for (int num19 = 0; num19 < n; num19++)
					{
						int num20 = num19 + shiftBcol;
						Complex zero4 = Complex.Zero;
						for (int num21 = 0; num21 < k; num21++)
						{
							zero4 += matrixA[num17 * constK + num21 + shiftAcol] * matrixB[(num21 + shiftBrow) * constN + num20];
						}
						result[(num19 + shiftCcol) * constM + num18] += alpha * zero4;
					}
				}
				return;
			}
			if (transposeA > Transpose.DontTranspose)
			{
				if (transposeA > Transpose.Transpose)
				{
					for (int num22 = 0; num22 < m; num22++)
					{
						int num23 = num22 + shiftArow;
						int num24 = num22 + shiftCrow;
						for (int num25 = 0; num25 < n; num25++)
						{
							int num26 = num25 + shiftBcol;
							Complex zero5 = Complex.Zero;
							for (int num27 = 0; num27 < k; num27++)
							{
								zero5 += matrixA[num23 * constK + num27 + shiftAcol].Conjugate() * matrixB[num26 * constK + num27 + shiftBrow];
							}
							result[(num25 + shiftCcol) * constM + num24] += alpha * zero5;
						}
					}
					return;
				}
				for (int num28 = 0; num28 < m; num28++)
				{
					int num29 = num28 + shiftArow;
					int num30 = num28 + shiftCrow;
					for (int num31 = 0; num31 < n; num31++)
					{
						int num32 = num31 + shiftBcol;
						Complex zero6 = Complex.Zero;
						for (int num33 = 0; num33 < k; num33++)
						{
							zero6 += matrixA[num29 * constK + num33 + shiftAcol] * matrixB[num32 * constK + num33 + shiftBrow];
						}
						result[(num31 + shiftCcol) * constM + num30] += alpha * zero6;
					}
				}
				return;
			}
			if (transposeB > Transpose.DontTranspose)
			{
				if (transposeB > Transpose.Transpose)
				{
					for (int num34 = 0; num34 < m; num34++)
					{
						int num35 = num34 + shiftArow;
						int num36 = num34 + shiftCrow;
						for (int num37 = 0; num37 < n; num37++)
						{
							int num38 = num37 + shiftBcol;
							Complex zero7 = Complex.Zero;
							for (int num39 = 0; num39 < k; num39++)
							{
								zero7 += matrixA[(num39 + shiftAcol) * constM + num35] * matrixB[(num39 + shiftBrow) * constN + num38].Conjugate();
							}
							result[(num37 + shiftCcol) * constM + num36] += alpha * zero7;
						}
					}
					return;
				}
				for (int num40 = 0; num40 < m; num40++)
				{
					int num41 = num40 + shiftArow;
					int num42 = num40 + shiftCrow;
					for (int num43 = 0; num43 < n; num43++)
					{
						int num44 = num43 + shiftBcol;
						Complex zero8 = Complex.Zero;
						for (int num45 = 0; num45 < k; num45++)
						{
							zero8 += matrixA[(num45 + shiftAcol) * constM + num41] * matrixB[(num45 + shiftBrow) * constN + num44];
						}
						result[(num43 + shiftCcol) * constM + num42] += alpha * zero8;
					}
				}
				return;
			}
			for (int num46 = 0; num46 < m; num46++)
			{
				int num47 = num46 + shiftArow;
				int num48 = num46 + shiftCrow;
				for (int num49 = 0; num49 < n; num49++)
				{
					int num50 = num49 + shiftBcol;
					Complex zero9 = Complex.Zero;
					for (int num51 = 0; num51 < k; num51++)
					{
						zero9 += matrixA[(num51 + shiftAcol) * constM + num47] * matrixB[num50 * constK + num51 + shiftBrow];
					}
					result[(num49 + shiftCcol) * constM + num48] += alpha * zero9;
				}
			}
			return;
		}
		int m2 = m / 2;
		int n2 = n / 2;
		int k2 = k / 2;
		if (first)
		{
			CommonParallel.Invoke(() =>
			{
				CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow, shiftAcol, matrixB, shiftBrow, shiftBcol, result, shiftCrow, shiftCcol, m2, n2, k2, constM, constN, constK, first: false);
			}, () =>
			{
				CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow, shiftAcol, matrixB, shiftBrow, shiftBcol + n2, result, shiftCrow, shiftCcol + n2, m2, n - n2, k2, constM, constN, constK, first: false);
			}, () =>
			{
				CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow + m2, shiftAcol, matrixB, shiftBrow, shiftBcol, result, shiftCrow + m2, shiftCcol, m - m2, n2, k2, constM, constN, constK, first: false);
			}, () =>
			{
				CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow + m2, shiftAcol, matrixB, shiftBrow, shiftBcol + n2, result, shiftCrow + m2, shiftCcol + n2, m - m2, n - n2, k2, constM, constN, constK, first: false);
			});
			CommonParallel.Invoke(() =>
			{
				CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow, shiftAcol + k2, matrixB, shiftBrow + k2, shiftBcol, result, shiftCrow, shiftCcol, m2, n2, k - k2, constM, constN, constK, first: false);
			}, () =>
			{
				CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow, shiftAcol + k2, matrixB, shiftBrow + k2, shiftBcol + n2, result, shiftCrow, shiftCcol + n2, m2, n - n2, k - k2, constM, constN, constK, first: false);
			}, () =>
			{
				CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow + m2, shiftAcol + k2, matrixB, shiftBrow + k2, shiftBcol, result, shiftCrow + m2, shiftCcol, m - m2, n2, k - k2, constM, constN, constK, first: false);
			}, () =>
			{
				CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow + m2, shiftAcol + k2, matrixB, shiftBrow + k2, shiftBcol + n2, result, shiftCrow + m2, shiftCcol + n2, m - m2, n - n2, k - k2, constM, constN, constK, first: false);
			});
		}
		else
		{
			CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow, shiftAcol, matrixB, shiftBrow, shiftBcol, result, shiftCrow, shiftCcol, m2, n2, k2, constM, constN, constK, first: false);
			CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow, shiftAcol, matrixB, shiftBrow, shiftBcol + n2, result, shiftCrow, shiftCcol + n2, m2, n - n2, k2, constM, constN, constK, first: false);
			CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow, shiftAcol + k2, matrixB, shiftBrow + k2, shiftBcol, result, shiftCrow, shiftCcol, m2, n2, k - k2, constM, constN, constK, first: false);
			CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow, shiftAcol + k2, matrixB, shiftBrow + k2, shiftBcol + n2, result, shiftCrow, shiftCcol + n2, m2, n - n2, k - k2, constM, constN, constK, first: false);
			CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow + m2, shiftAcol, matrixB, shiftBrow, shiftBcol, result, shiftCrow + m2, shiftCcol, m - m2, n2, k2, constM, constN, constK, first: false);
			CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow + m2, shiftAcol, matrixB, shiftBrow, shiftBcol + n2, result, shiftCrow + m2, shiftCcol + n2, m - m2, n - n2, k2, constM, constN, constK, first: false);
			CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow + m2, shiftAcol + k2, matrixB, shiftBrow + k2, shiftBcol, result, shiftCrow + m2, shiftCcol, m - m2, n2, k - k2, constM, constN, constK, first: false);
			CacheObliviousMatrixMultiply(transposeA, transposeB, alpha, matrixA, shiftArow + m2, shiftAcol + k2, matrixB, shiftBrow + k2, shiftBcol + n2, result, shiftCrow + m2, shiftCcol + n2, m - m2, n - n2, k - k2, constM, constN, constK, first: false);
		}
	}

	public virtual void LUFactor(Complex[] data, int order, int[] ipiv)
	{
		if (data == null)
		{
			throw new ArgumentNullException("data");
		}
		if (ipiv == null)
		{
			throw new ArgumentNullException("ipiv");
		}
		if (data.Length != order * order)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "data");
		}
		if (ipiv.Length != order)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "ipiv");
		}
		for (int i = 0; i < order; i++)
		{
			ipiv[i] = i;
		}
		Complex[] array = new Complex[order];
		for (int j = 0; j < order; j++)
		{
			int num = j * order;
			int num2 = num + j;
			for (int k = 0; k < order; k++)
			{
				ref Complex reference = ref array[k];
				reference = data[num + k];
			}
			for (int l = 0; l < order; l++)
			{
				int num3 = Math.Min(l, j);
				Complex zero = Complex.Zero;
				for (int m = 0; m < num3; m++)
				{
					zero += data[m * order + l] * array[m];
				}
				ref Complex reference2 = ref data[num + l];
				reference2 = (array[l] -= zero);
			}
			int num4 = j;
			for (int n = j + 1; n < order; n++)
			{
				if (array[n].Magnitude > array[num4].Magnitude)
				{
					num4 = n;
				}
			}
			if (num4 != j)
			{
				for (int num5 = 0; num5 < order; num5++)
				{
					int num6 = num5 * order;
					int num7 = num6 + num4;
					int num8 = num6 + j;
					Complex complex = data[num7];
					ref Complex reference3 = ref data[num7];
					reference3 = data[num8];
					data[num8] = complex;
				}
				ipiv[j] = num4;
			}
			if ((j < order) & (data[num2] != 0.0))
			{
				for (int num9 = j + 1; num9 < order; num9++)
				{
					data[num + num9] /= data[num2];
				}
			}
		}
	}

	public virtual void LUInverse(Complex[] a, int order)
	{
		if (a == null)
		{
			throw new ArgumentNullException("a");
		}
		if (a.Length != order * order)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "a");
		}
		int[] ipiv = new int[order];
		LUFactor(a, order, ipiv);
		LUInverseFactored(a, order, ipiv);
	}

	public virtual void LUInverseFactored(Complex[] a, int order, int[] ipiv)
	{
		if (a == null)
		{
			throw new ArgumentNullException("a");
		}
		if (ipiv == null)
		{
			throw new ArgumentNullException("ipiv");
		}
		if (a.Length != order * order)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "a");
		}
		if (ipiv.Length != order)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "ipiv");
		}
		Complex[] inverse = new Complex[a.Length];
		for (int i = 0; i < order; i++)
		{
			ref Complex reference = ref inverse[i + order * i];
			reference = Complex.One;
		}
		LUSolveFactored(order, a, order, ipiv, inverse);
		CommonParallel.For(0, a.Length, (int index) =>
		{
			ref Complex reference2 = ref a[index];
			reference2 = inverse[index];
		});
	}

	public virtual void LUInverse(Complex[] a, int order, Complex[] work)
	{
		LUInverse(a, order);
	}

	public virtual void LUInverseFactored(Complex[] a, int order, int[] ipiv, Complex[] work)
	{
		LUInverseFactored(a, order, ipiv);
	}

	public virtual void LUSolve(int columnsOfB, Complex[] a, int order, Complex[] b)
	{
		if (a == null)
		{
			throw new ArgumentNullException("a");
		}
		if (b == null)
		{
			throw new ArgumentNullException("b");
		}
		if (a.Length != order * order)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "a");
		}
		if (b.Length != order * columnsOfB)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "b");
		}
		if (object.ReferenceEquals(a, b))
		{
			throw new ArgumentException(Resources.ArgumentReferenceDifferent);
		}
		int[] ipiv = new int[order];
		Complex[] array = new Complex[a.Length];
		Array.Copy(a, 0, array, 0, a.Length);
		LUFactor(array, order, ipiv);
		LUSolveFactored(columnsOfB, array, order, ipiv, b);
	}

	public virtual void LUSolveFactored(int columnsOfB, Complex[] a, int order, int[] ipiv, Complex[] b)
	{
		if (a == null)
		{
			throw new ArgumentNullException("a");
		}
		if (ipiv == null)
		{
			throw new ArgumentNullException("ipiv");
		}
		if (b == null)
		{
			throw new ArgumentNullException("b");
		}
		if (a.Length != order * order)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "a");
		}
		if (ipiv.Length != order)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "ipiv");
		}
		if (b.Length != order * columnsOfB)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "b");
		}
		if (object.ReferenceEquals(a, b))
		{
			throw new ArgumentException(Resources.ArgumentReferenceDifferent);
		}
		for (int i = 0; i < ipiv.Length; i++)
		{
			if (ipiv[i] != i)
			{
				int num = ipiv[i];
				for (int j = 0; j < columnsOfB; j++)
				{
					int num2 = j * order;
					int num3 = num2 + num;
					int num4 = num2 + i;
					Complex complex = b[num3];
					ref Complex reference = ref b[num3];
					reference = b[num4];
					b[num4] = complex;
				}
			}
		}
		for (int k = 0; k < order; k++)
		{
			int num5 = k * order;
			for (int l = k + 1; l < order; l++)
			{
				for (int m = 0; m < columnsOfB; m++)
				{
					int num6 = m * order;
					b[l + num6] -= b[k + num6] * a[l + num5];
				}
			}
		}
		for (int num7 = order - 1; num7 >= 0; num7--)
		{
			int num8 = num7 + num7 * order;
			for (int n = 0; n < columnsOfB; n++)
			{
				b[num7 + n * order] /= a[num8];
			}
			num8 = num7 * order;
			for (int num9 = 0; num9 < num7; num9++)
			{
				for (int num10 = 0; num10 < columnsOfB; num10++)
				{
					int num11 = num10 * order;
					b[num9 + num11] -= b[num7 + num11] * a[num9 + num8];
				}
			}
		}
	}

	public virtual void CholeskyFactor(Complex[] a, int order)
	{
		if (a == null)
		{
			throw new ArgumentNullException("a");
		}
		Complex[] array = new Complex[order];
		for (int i = 0; i < order; i++)
		{
			Complex complex = a[i * order + i];
			if (complex.Real > 0.0)
			{
				complex = complex.SquareRoot();
				a[i * order + i] = complex;
				array[i] = complex;
				for (int j = i + 1; j < order; j++)
				{
					a[i * order + j] /= complex;
					ref Complex reference = ref array[j];
					reference = a[i * order + j];
				}
				DoCholeskyStep(a, order, i + 1, order, array, Control.NumberOfParallelWorkerThreads);
				for (int k = i + 1; k < order; k++)
				{
					ref Complex reference2 = ref a[k * order + i];
					reference2 = 0.0;
				}
				continue;
			}
			throw new ArgumentException(Resources.ArgumentMatrixPositiveDefinite);
		}
	}

	private static void DoCholeskyStep(Complex[] data, int rowDim, int firstCol, int colLimit, Complex[] multipliers, int availableCores)
	{
		int num = colLimit - firstCol;
		if (availableCores > 1 && num > 200)
		{
			int tmpSplit = firstCol + num / 3;
			int tmpCores = availableCores / 2;
			CommonParallel.Invoke(() =>
			{
				DoCholeskyStep(data, rowDim, firstCol, tmpSplit, multipliers, tmpCores);
			}, () =>
			{
				DoCholeskyStep(data, rowDim, tmpSplit, colLimit, multipliers, tmpCores);
			});
			return;
		}
		for (int num2 = firstCol; num2 < colLimit; num2++)
		{
			Complex complex = multipliers[num2];
			for (int num3 = num2; num3 < rowDim; num3++)
			{
				data[num2 * rowDim + num3] -= multipliers[num3] * complex.Conjugate();
			}
		}
	}

	public virtual void CholeskySolve(Complex[] a, int orderA, Complex[] b, int columnsB)
	{
		if (a == null)
		{
			throw new ArgumentNullException("a");
		}
		if (b == null)
		{
			throw new ArgumentNullException("b");
		}
		if (b.Length != orderA * columnsB)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "b");
		}
		if (object.ReferenceEquals(a, b))
		{
			throw new ArgumentException(Resources.ArgumentReferenceDifferent);
		}
		Complex[] array = new Complex[a.Length];
		Array.Copy(a, 0, array, 0, a.Length);
		CholeskyFactor(array, orderA);
		CholeskySolveFactored(array, orderA, b, columnsB);
	}

	public virtual void CholeskySolveFactored(Complex[] a, int orderA, Complex[] b, int columnsB)
	{
		if (a == null)
		{
			throw new ArgumentNullException("a");
		}
		if (b == null)
		{
			throw new ArgumentNullException("b");
		}
		if (b.Length != orderA * columnsB)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "b");
		}
		if (object.ReferenceEquals(a, b))
		{
			throw new ArgumentException(Resources.ArgumentReferenceDifferent);
		}
		CommonParallel.For(0, columnsB, (int c) =>
		{
			int num = c * orderA;
			for (int i = 0; i < orderA; i++)
			{
				Complex complex = b[num + i];
				for (int num2 = i - 1; num2 >= 0; num2--)
				{
					complex -= a[num2 * orderA + i] * b[num + num2];
				}
				ref Complex reference = ref b[num + i];
				reference = complex / a[i * orderA + i];
			}
			for (int num3 = orderA - 1; num3 >= 0; num3--)
			{
				Complex complex = b[num + num3];
				int num4 = num3 * orderA;
				for (int j = num3 + 1; j < orderA; j++)
				{
					complex -= a[num4 + j].Conjugate() * b[num + j];
				}
				ref Complex reference2 = ref b[num + num3];
				reference2 = complex / a[num4 + num3];
			}
		});
	}

	public virtual void QRFactor(Complex[] r, int rowsR, int columnsR, Complex[] q, Complex[] tau)
	{
		if (r == null)
		{
			throw new ArgumentNullException("r");
		}
		if (q == null)
		{
			throw new ArgumentNullException("q");
		}
		if (r.Length != rowsR * columnsR)
		{
			throw new ArgumentException(string.Format(Resources.ArgumentArrayWrongLength, "rowsR * columnsR"), "r");
		}
		if (tau.Length < Math.Min(rowsR, columnsR))
		{
			throw new ArgumentException(string.Format(Resources.ArrayTooSmall, "min(m,n)"), "tau");
		}
		if (q.Length != rowsR * rowsR)
		{
			throw new ArgumentException(string.Format(Resources.ArgumentArrayWrongLength, "rowsR * rowsR"), "q");
		}
		Complex[] work = new Complex[rowsR * rowsR];
		QRFactor(r, rowsR, columnsR, q, tau, work);
	}

	public virtual void QRFactor(Complex[] r, int rowsR, int columnsR, Complex[] q, Complex[] tau, Complex[] work)
	{
		if (r == null)
		{
			throw new ArgumentNullException("r");
		}
		if (q == null)
		{
			throw new ArgumentNullException("q");
		}
		if (work == null)
		{
			throw new ArgumentNullException("q");
		}
		if (r.Length != rowsR * columnsR)
		{
			throw new ArgumentException(string.Format(Resources.ArgumentArrayWrongLength, "rowsR * columnsR"), "r");
		}
		if (tau.Length < Math.Min(rowsR, columnsR))
		{
			throw new ArgumentException(string.Format(Resources.ArrayTooSmall, "min(m,n)"), "tau");
		}
		if (q.Length != rowsR * rowsR)
		{
			throw new ArgumentException(string.Format(Resources.ArgumentArrayWrongLength, "rowsR * rowsR"), "q");
		}
		if (work.Length < rowsR * rowsR)
		{
			ref Complex reference = ref work[0];
			reference = rowsR * rowsR;
			throw new ArgumentException(Resources.WorkArrayTooSmall, "work");
		}
		CommonParallel.For(0, rowsR, (int i) =>
		{
			ref Complex reference3 = ref q[i * rowsR + i];
			reference3 = Complex.One;
		});
		int num = Math.Min(rowsR, columnsR);
		for (int num2 = 0; num2 < num; num2++)
		{
			GenerateColumn(work, r, rowsR, num2, num2);
			ComputeQR(work, num2, r, num2, rowsR, num2 + 1, columnsR, Control.NumberOfParallelWorkerThreads);
		}
		for (int num3 = num - 1; num3 >= 0; num3--)
		{
			ComputeQR(work, num3, q, num3, rowsR, num3, rowsR, Control.NumberOfParallelWorkerThreads);
		}
		ref Complex reference2 = ref work[0];
		reference2 = rowsR * rowsR;
	}

	private static void ComputeQR(Complex[] work, int workIndex, Complex[] a, int rowStart, int rowCount, int columnStart, int columnCount, int availableCores)
	{
		if (rowStart > rowCount || columnStart > columnCount)
		{
			return;
		}
		int num = columnCount - columnStart;
		if (availableCores > 1 && num > 200)
		{
			int tmpSplit = columnStart + num / 2;
			int tmpCores = availableCores / 2;
			CommonParallel.Invoke(() =>
			{
				ComputeQR(work, workIndex, a, rowStart, rowCount, columnStart, tmpSplit, tmpCores);
			}, () =>
			{
				ComputeQR(work, workIndex, a, rowStart, rowCount, tmpSplit, columnCount, tmpCores);
			});
			return;
		}
		for (int num2 = columnStart; num2 < columnCount; num2++)
		{
			Complex zero = Complex.Zero;
			for (int num3 = rowStart; num3 < rowCount; num3++)
			{
				zero += work[workIndex * rowCount + num3 - rowStart] * a[num2 * rowCount + num3];
			}
			for (int num4 = rowStart; num4 < rowCount; num4++)
			{
				a[num2 * rowCount + num4] -= work[workIndex * rowCount + num4 - rowStart].Conjugate() * zero;
			}
		}
	}

	private static void GenerateColumn(Complex[] work, Complex[] a, int rowCount, int row, int column)
	{
		int tmp = column * rowCount;
		int num = tmp + row;
		CommonParallel.For(row, rowCount, (int i) =>
		{
			int num4 = tmp + i;
			ref Complex reference4 = ref work[num4 - row];
			reference4 = a[num4];
			ref Complex reference5 = ref a[num4];
			reference5 = Complex.Zero;
		});
		Complex norm = Complex.Zero;
		for (int num2 = 0; num2 < rowCount - row; num2++)
		{
			int num3 = tmp + num2;
			norm += (Complex)(work[num3].Magnitude * work[num3].Magnitude);
		}
		norm = norm.SquareRoot();
		if (row == rowCount - 1 || norm.Magnitude == 0.0)
		{
			ref Complex reference = ref a[num];
			reference = -work[tmp];
			ref Complex reference2 = ref work[tmp];
			reference2 = new Complex(2.0, 0.0).SquareRoot();
			return;
		}
		if (work[tmp].Magnitude != 0.0)
		{
			norm = norm.Magnitude * (work[tmp] / work[tmp].Magnitude);
		}
		ref Complex reference3 = ref a[num];
		reference3 = -norm;
		CommonParallel.For(0, rowCount - row, (int i) =>
		{
			work[tmp + i] /= norm;
		});
		work[tmp] += (Complex)1.0;
		Complex s = (1.0 / work[tmp]).SquareRoot();
		CommonParallel.For(0, rowCount - row, (int i) =>
		{
			ref Complex reference4 = ref work[tmp + i];
			reference4 = work[tmp + i].Conjugate() * s;
		});
	}

	public virtual void QRSolve(Complex[] a, int rows, int columns, Complex[] b, int columnsB, Complex[] x)
	{
		if (a == null)
		{
			throw new ArgumentNullException("a");
		}
		if (b == null)
		{
			throw new ArgumentNullException("b");
		}
		if (x == null)
		{
			throw new ArgumentNullException("x");
		}
		if (a.Length != rows * columns)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "a");
		}
		if (b.Length != rows * columnsB)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "b");
		}
		if (x.Length != columns * columnsB)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "x");
		}
		if (rows < columns)
		{
			throw new ArgumentException(Resources.RowsLessThanColumns);
		}
		Complex[] work = new Complex[rows * rows];
		QRSolve(a, rows, columns, b, columnsB, x, work);
	}

	public virtual void QRSolve(Complex[] a, int rows, int columns, Complex[] b, int columnsB, Complex[] x, Complex[] work)
	{
		if (a == null)
		{
			throw new ArgumentNullException("a");
		}
		if (b == null)
		{
			throw new ArgumentNullException("b");
		}
		if (x == null)
		{
			throw new ArgumentNullException("x");
		}
		if (work == null)
		{
			throw new ArgumentNullException("work");
		}
		if (a.Length != rows * columns)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "a");
		}
		if (b.Length != rows * columnsB)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "b");
		}
		if (rows < columns)
		{
			throw new ArgumentException(Resources.RowsLessThanColumns);
		}
		if (x.Length != columns * columnsB)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "x");
		}
		if (work.Length < rows * rows)
		{
			ref Complex reference = ref work[0];
			reference = rows * rows;
			throw new ArgumentException(Resources.WorkArrayTooSmall, "work");
		}
		Complex[] array = new Complex[a.Length];
		a.Copy(array);
		Complex[] q = new Complex[rows * rows];
		QRFactor(array, rows, columns, q, work);
		QRSolveFactored(q, array, rows, columns, null, b, columnsB, x);
		ref Complex reference2 = ref work[0];
		reference2 = rows * rows;
	}

	public virtual void QRSolveFactored(Complex[] q, Complex[] r, int rowsR, int columnsR, Complex[] tau, Complex[] b, int columnsB, Complex[] x, Complex[] work)
	{
		QRSolveFactored(q, r, rowsR, columnsR, tau, b, columnsB, x);
	}

	public virtual void QRSolveFactored(Complex[] q, Complex[] r, int rowsR, int columnsR, Complex[] tau, Complex[] b, int columnsB, Complex[] x)
	{
		if (r == null)
		{
			throw new ArgumentNullException("r");
		}
		if (q == null)
		{
			throw new ArgumentNullException("q");
		}
		if (b == null)
		{
			throw new ArgumentNullException("q");
		}
		if (x == null)
		{
			throw new ArgumentNullException("q");
		}
		if (r.Length != rowsR * columnsR)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "r");
		}
		if (q.Length != rowsR * rowsR)
		{
			throw new ArgumentException(string.Format(Resources.ArgumentArrayWrongLength, "rowsR * rowsR"), "q");
		}
		if (b.Length != rowsR * columnsB)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "b");
		}
		if (x.Length != columnsR * columnsB)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "x");
		}
		if (rowsR < columnsR)
		{
			throw new ArgumentException(Resources.RowsLessThanColumns);
		}
		Complex[] sol = new Complex[b.Length];
		CommonParallel.For(0, b.Length, (int index) =>
		{
			ref Complex reference = ref sol[index];
			reference = b[index];
		});
		Complex[] column = new Complex[rowsR];
		for (int num = 0; num < columnsB; num++)
		{
			int jm = num * rowsR;
			CommonParallel.For(0, rowsR, (int k) =>
			{
				ref Complex reference = ref column[k];
				reference = sol[jm + k];
			});
			CommonParallel.For(0, rowsR, (int i) =>
			{
				int num8 = i * rowsR;
				Complex zero = Complex.Zero;
				for (int j = 0; j < rowsR; j++)
				{
					zero += q[num8 + j].Conjugate() * column[j];
				}
				sol[jm + i] = zero;
			});
		}
		for (int num2 = columnsR - 1; num2 >= 0; num2--)
		{
			int num3 = num2 * rowsR;
			for (int num4 = 0; num4 < columnsB; num4++)
			{
				sol[num4 * rowsR + num2] /= r[num3 + num2];
			}
			for (int num5 = 0; num5 < num2; num5++)
			{
				for (int num6 = 0; num6 < columnsB; num6++)
				{
					int num7 = num6 * rowsR;
					sol[num7 + num5] -= sol[num7 + num2] * r[num3 + num5];
				}
			}
		}
		CommonParallel.For(0, columnsR, (int row) =>
		{
			for (int i = 0; i < columnsB; i++)
			{
				ref Complex reference = ref x[i * columnsR + row];
				reference = sol[row + i * rowsR];
			}
		});
	}

	public virtual void SingularValueDecomposition(bool computeVectors, Complex[] a, int rowsA, int columnsA, Complex[] s, Complex[] u, Complex[] vt)
	{
		if (a == null)
		{
			throw new ArgumentNullException("a");
		}
		if (s == null)
		{
			throw new ArgumentNullException("s");
		}
		if (u == null)
		{
			throw new ArgumentNullException("u");
		}
		if (vt == null)
		{
			throw new ArgumentNullException("vt");
		}
		if (u.Length != rowsA * rowsA)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "u");
		}
		if (vt.Length != columnsA * columnsA)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "vt");
		}
		if (s.Length != Math.Min(rowsA, columnsA))
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "s");
		}
		Complex[] work = new Complex[rowsA];
		SingularValueDecomposition(computeVectors, a, rowsA, columnsA, s, u, vt, work);
	}

	public virtual void SingularValueDecomposition(bool computeVectors, Complex[] a, int rowsA, int columnsA, Complex[] s, Complex[] u, Complex[] vt, Complex[] work)
	{
		if (a == null)
		{
			throw new ArgumentNullException("a");
		}
		if (s == null)
		{
			throw new ArgumentNullException("s");
		}
		if (u == null)
		{
			throw new ArgumentNullException("u");
		}
		if (vt == null)
		{
			throw new ArgumentNullException("vt");
		}
		if (work == null)
		{
			throw new ArgumentNullException("work");
		}
		if (u.Length != rowsA * rowsA)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "u");
		}
		if (vt.Length != columnsA * columnsA)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "vt");
		}
		if (s.Length != Math.Min(rowsA, columnsA))
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "s");
		}
		if (work.Length == 0)
		{
			throw new ArgumentException(Resources.ArgumentSingleDimensionArray, "work");
		}
		if (work.Length < rowsA)
		{
			ref Complex reference = ref work[0];
			reference = rowsA;
			throw new ArgumentException(Resources.WorkArrayTooSmall, "work");
		}
		Complex[] array = new Complex[columnsA];
		Complex[] array2 = new Complex[vt.Length];
		Complex[] stemp = new Complex[Math.Min(rowsA + 1, columnsA)];
		double c = 0.0;
		double s2 = 0.0;
		int num = Math.Min(rowsA - 1, columnsA);
		int num2 = Math.Max(0, Math.Min(columnsA - 2, rowsA));
		int num3 = Math.Max(num, num2);
		for (int i = 0; i < num3; i++)
		{
			int num4 = i + 1;
			if (i < num)
			{
				double num5 = 0.0;
				for (int j = i; j < rowsA; j++)
				{
					num5 += a[i * rowsA + j].Magnitude * a[i * rowsA + j].Magnitude;
				}
				ref Complex reference2 = ref stemp[i];
				reference2 = Math.Sqrt(num5);
				if (stemp[i] != 0.0)
				{
					if (a[i * rowsA + i] != 0.0)
					{
						ref Complex reference3 = ref stemp[i];
						reference3 = stemp[i].Magnitude * (a[i * rowsA + i] / a[i * rowsA + i].Magnitude);
					}
					for (int j = i; j < rowsA; j++)
					{
						ref Complex reference4 = ref a[i * rowsA + j];
						reference4 = a[i * rowsA + j] * (1.0 / stemp[i]);
					}
					ref Complex reference5 = ref a[i * rowsA + i];
					reference5 = 1.0 + a[i * rowsA + i];
				}
				ref Complex reference6 = ref stemp[i];
				reference6 = -stemp[i];
			}
			for (int k = num4; k < columnsA; k++)
			{
				if (i < num && stemp[i] != 0.0)
				{
					Complex complex = 0.0;
					for (int j = i; j < rowsA; j++)
					{
						complex += a[i * rowsA + j].Conjugate() * a[k * rowsA + j];
					}
					complex = -complex / a[i * rowsA + i];
					for (int l = i; l < rowsA; l++)
					{
						a[k * rowsA + l] += complex * a[i * rowsA + l];
					}
				}
				ref Complex reference7 = ref array[k];
				reference7 = a[k * rowsA + i].Conjugate();
			}
			if (computeVectors && i < num)
			{
				for (int j = i; j < rowsA; j++)
				{
					ref Complex reference8 = ref u[i * rowsA + j];
					reference8 = a[i * rowsA + j];
				}
			}
			if (i >= num2)
			{
				continue;
			}
			double num6 = 0.0;
			for (int j = num4; j < array.Length; j++)
			{
				num6 += array[j].Magnitude * array[j].Magnitude;
			}
			ref Complex reference9 = ref array[i];
			reference9 = Math.Sqrt(num6);
			if (array[i] != 0.0)
			{
				if (array[num4] != 0.0)
				{
					ref Complex reference10 = ref array[i];
					reference10 = array[i].Magnitude * (array[num4] / array[num4].Magnitude);
				}
				for (int j = num4; j < array.Length; j++)
				{
					ref Complex reference11 = ref array[j];
					reference11 = array[j] * (1.0 / array[i]);
				}
				ref Complex reference12 = ref array[num4];
				reference12 = 1.0 + array[num4];
			}
			ref Complex reference13 = ref array[i];
			reference13 = -array[i].Conjugate();
			if (num4 < rowsA && array[i] != 0.0)
			{
				for (int j = num4; j < rowsA; j++)
				{
					ref Complex reference14 = ref work[j];
					reference14 = 0.0;
				}
				for (int k = num4; k < columnsA; k++)
				{
					for (int m = num4; m < rowsA; m++)
					{
						work[m] += array[k] * a[k * rowsA + m];
					}
				}
				for (int k = num4; k < columnsA; k++)
				{
					Complex complex2 = (-array[k] / array[num4]).Conjugate();
					for (int n = num4; n < rowsA; n++)
					{
						a[k * rowsA + n] += complex2 * work[n];
					}
				}
			}
			if (computeVectors)
			{
				for (int j = num4; j < columnsA; j++)
				{
					ref Complex reference15 = ref array2[i * columnsA + j];
					reference15 = array[j];
				}
			}
		}
		int num7 = Math.Min(columnsA, rowsA + 1);
		int num8 = num + 1;
		int num9 = num2 + 1;
		if (num < columnsA)
		{
			ref Complex reference16 = ref stemp[num8 - 1];
			reference16 = a[(num8 - 1) * rowsA + (num8 - 1)];
		}
		if (rowsA < num7)
		{
			ref Complex reference17 = ref stemp[num7 - 1];
			reference17 = 0.0;
		}
		if (num9 < num7)
		{
			ref Complex reference18 = ref array[num9 - 1];
			reference18 = a[(num7 - 1) * rowsA + (num9 - 1)];
		}
		ref Complex reference19 = ref array[num7 - 1];
		reference19 = 0.0;
		if (computeVectors)
		{
			for (int k = num8 - 1; k < rowsA; k++)
			{
				for (int j = 0; j < rowsA; j++)
				{
					ref Complex reference20 = ref u[k * rowsA + j];
					reference20 = 0.0;
				}
				ref Complex reference21 = ref u[k * rowsA + k];
				reference21 = 1.0;
			}
			for (int i = num - 1; i >= 0; i--)
			{
				if (stemp[i] != 0.0)
				{
					for (int k = i + 1; k < rowsA; k++)
					{
						Complex complex = 0.0;
						for (int j = i; j < rowsA; j++)
						{
							complex += u[i * rowsA + j].Conjugate() * u[k * rowsA + j];
						}
						complex = -complex / u[i * rowsA + i];
						for (int num10 = i; num10 < rowsA; num10++)
						{
							u[k * rowsA + num10] += complex * u[i * rowsA + num10];
						}
					}
					for (int j = i; j < rowsA; j++)
					{
						ref Complex reference22 = ref u[i * rowsA + j];
						reference22 = u[i * rowsA + j] * -1.0;
					}
					ref Complex reference23 = ref u[i * rowsA + i];
					reference23 = 1.0 + u[i * rowsA + i];
					for (int j = 0; j < i; j++)
					{
						ref Complex reference24 = ref u[i * rowsA + j];
						reference24 = 0.0;
					}
				}
				else
				{
					for (int j = 0; j < rowsA; j++)
					{
						ref Complex reference25 = ref u[i * rowsA + j];
						reference25 = 0.0;
					}
					ref Complex reference26 = ref u[i * rowsA + i];
					reference26 = 1.0;
				}
			}
		}
		if (computeVectors)
		{
			for (int i = columnsA - 1; i >= 0; i--)
			{
				int num4 = i + 1;
				if (i < num2 && array[i] != 0.0)
				{
					for (int k = num4; k < columnsA; k++)
					{
						Complex complex = 0.0;
						for (int j = num4; j < columnsA; j++)
						{
							complex += array2[i * columnsA + j].Conjugate() * array2[k * columnsA + j];
						}
						complex = -complex / array2[i * columnsA + num4];
						for (int num11 = i; num11 < columnsA; num11++)
						{
							array2[k * columnsA + num11] += complex * array2[i * columnsA + num11];
						}
					}
				}
				for (int j = 0; j < columnsA; j++)
				{
					ref Complex reference27 = ref array2[i * columnsA + j];
					reference27 = 0.0;
				}
				ref Complex reference28 = ref array2[i * columnsA + i];
				reference28 = 1.0;
			}
		}
		for (int j = 0; j < num7; j++)
		{
			Complex complex;
			Complex complex3;
			if (stemp[j] != 0.0)
			{
				complex = stemp[j].Magnitude;
				complex3 = stemp[j] / complex;
				stemp[j] = complex;
				if (j < num7 - 1)
				{
					ref Complex reference29 = ref array[j];
					reference29 = array[j] / complex3;
				}
				if (computeVectors)
				{
					for (int k = 0; k < rowsA; k++)
					{
						ref Complex reference30 = ref u[j * rowsA + k];
						reference30 = u[j * rowsA + k] * complex3;
					}
				}
			}
			if (j == num7 - 1)
			{
				break;
			}
			if (array[j] == 0.0)
			{
				continue;
			}
			complex = array[j].Magnitude;
			complex3 = complex / array[j];
			array[j] = complex;
			ref Complex reference31 = ref stemp[j + 1];
			reference31 = stemp[j + 1] * complex3;
			if (computeVectors)
			{
				for (int k = 0; k < columnsA; k++)
				{
					ref Complex reference32 = ref array2[(j + 1) * columnsA + k];
					reference32 = array2[(j + 1) * columnsA + k] * complex3;
				}
			}
		}
		int num12 = num7;
		int num13 = 0;
		while (num7 > 0)
		{
			if (num13 >= 1000)
			{
				throw new ArgumentException(Resources.ConvergenceFailed);
			}
			int i;
			for (i = num7 - 2; i >= 0; i--)
			{
				double num14 = stemp[i].Magnitude + stemp[i + 1].Magnitude;
				double a2 = num14 + array[i].Magnitude;
				if (a2.AlmostEqualInDecimalPlaces(num14, 15))
				{
					ref Complex reference33 = ref array[i];
					reference33 = 0.0;
					break;
				}
			}
			int num15;
			if (i == num7 - 2)
			{
				num15 = 4;
			}
			else
			{
				int num16;
				for (num16 = num7 - 1; num16 > i; num16--)
				{
					double num14 = 0.0;
					if (num16 != num7 - 1)
					{
						num14 += array[num16].Magnitude;
					}
					if (num16 != i + 1)
					{
						num14 += array[num16 - 1].Magnitude;
					}
					double a2 = num14 + stemp[num16].Magnitude;
					if (a2.AlmostEqualInDecimalPlaces(num14, 15))
					{
						ref Complex reference34 = ref stemp[num16];
						reference34 = 0.0;
						break;
					}
				}
				if (num16 == i)
				{
					num15 = 3;
				}
				else if (num16 == num7 - 1)
				{
					num15 = 1;
				}
				else
				{
					num15 = 2;
					i = num16;
				}
			}
			i++;
			switch (num15)
			{
			case 1:
			{
				double db = array[num7 - 2].Real;
				ref Complex reference53 = ref array[num7 - 2];
				reference53 = 0.0;
				for (int num26 = i; num26 < num7 - 1; num26++)
				{
					int num17 = num7 - 2 - num26 + i;
					double da = stemp[num17].Real;
					Drotg(ref da, ref db, ref c, ref s2);
					ref Complex reference54 = ref stemp[num17];
					reference54 = da;
					if (num17 != i)
					{
						db = (0.0 - s2) * array[num17 - 1].Real;
						ref Complex reference55 = ref array[num17 - 1];
						reference55 = c * array[num17 - 1];
					}
					if (computeVectors)
					{
						for (int j = 0; j < columnsA; j++)
						{
							Complex complex9 = c * array2[num17 * columnsA + j] + s2 * array2[(num7 - 1) * columnsA + j];
							ref Complex reference56 = ref array2[(num7 - 1) * columnsA + j];
							reference56 = c * array2[(num7 - 1) * columnsA + j] - s2 * array2[num17 * columnsA + j];
							array2[num17 * columnsA + j] = complex9;
						}
					}
				}
				break;
			}
			case 2:
			{
				double db = array[i - 1].Real;
				ref Complex reference40 = ref array[i - 1];
				reference40 = 0.0;
				for (int num17 = i; num17 < num7; num17++)
				{
					double da = stemp[num17].Real;
					Drotg(ref da, ref db, ref c, ref s2);
					ref Complex reference41 = ref stemp[num17];
					reference41 = da;
					db = (0.0 - s2) * array[num17].Real;
					ref Complex reference42 = ref array[num17];
					reference42 = c * array[num17];
					if (computeVectors)
					{
						for (int j = 0; j < rowsA; j++)
						{
							Complex complex6 = c * u[num17 * rowsA + j] + s2 * u[(i - 1) * rowsA + j];
							ref Complex reference43 = ref u[(i - 1) * rowsA + j];
							reference43 = c * u[(i - 1) * rowsA + j] - s2 * u[num17 * rowsA + j];
							u[num17 * rowsA + j] = complex6;
						}
					}
				}
				break;
			}
			case 3:
			{
				double val = 0.0;
				val = Math.Max(val, stemp[num7 - 1].Magnitude);
				val = Math.Max(val, stemp[num7 - 2].Magnitude);
				val = Math.Max(val, array[num7 - 2].Magnitude);
				val = Math.Max(val, stemp[i].Magnitude);
				val = Math.Max(val, array[i].Magnitude);
				double num18 = stemp[num7 - 1].Real / val;
				double num19 = stemp[num7 - 2].Real / val;
				double num20 = array[num7 - 2].Real / val;
				double num21 = stemp[i].Real / val;
				double num22 = array[i].Real / val;
				double num23 = ((num19 + num18) * (num19 - num18) + num20 * num20) / 2.0;
				double num24 = num18 * num20 * (num18 * num20);
				double num25 = 0.0;
				if (num23 != 0.0 || num24 != 0.0)
				{
					num25 = Math.Sqrt(num23 * num23 + num24);
					if (num23 < 0.0)
					{
						num25 = 0.0 - num25;
					}
					num25 = num24 / (num23 + num25);
				}
				double db = (num21 + num18) * (num21 - num18) + num25;
				double db2 = num21 * num22;
				for (int num17 = i; num17 < num7 - 1; num17++)
				{
					Drotg(ref db, ref db2, ref c, ref s2);
					if (num17 != i)
					{
						ref Complex reference44 = ref array[num17 - 1];
						reference44 = db;
					}
					db = c * stemp[num17].Real + s2 * array[num17].Real;
					ref Complex reference45 = ref array[num17];
					reference45 = c * array[num17] - s2 * stemp[num17];
					db2 = s2 * stemp[num17 + 1].Real;
					ref Complex reference46 = ref stemp[num17 + 1];
					reference46 = c * stemp[num17 + 1];
					if (computeVectors)
					{
						for (int j = 0; j < columnsA; j++)
						{
							Complex complex7 = c * array2[num17 * columnsA + j] + s2 * array2[(num17 + 1) * columnsA + j];
							ref Complex reference47 = ref array2[(num17 + 1) * columnsA + j];
							reference47 = c * array2[(num17 + 1) * columnsA + j] - s2 * array2[num17 * columnsA + j];
							array2[num17 * columnsA + j] = complex7;
						}
					}
					Drotg(ref db, ref db2, ref c, ref s2);
					ref Complex reference48 = ref stemp[num17];
					reference48 = db;
					db = c * array[num17].Real + s2 * stemp[num17 + 1].Real;
					ref Complex reference49 = ref stemp[num17 + 1];
					reference49 = -(s2 * array[num17]) + c * stemp[num17 + 1];
					db2 = s2 * array[num17 + 1].Real;
					ref Complex reference50 = ref array[num17 + 1];
					reference50 = c * array[num17 + 1];
					if (computeVectors && num17 < rowsA)
					{
						for (int j = 0; j < rowsA; j++)
						{
							Complex complex8 = c * u[num17 * rowsA + j] + s2 * u[(num17 + 1) * rowsA + j];
							ref Complex reference51 = ref u[(num17 + 1) * rowsA + j];
							reference51 = c * u[(num17 + 1) * rowsA + j] - s2 * u[num17 * rowsA + j];
							u[num17 * rowsA + j] = complex8;
						}
					}
				}
				ref Complex reference52 = ref array[num7 - 2];
				reference52 = db;
				num13++;
				break;
			}
			case 4:
				if (stemp[i].Real < 0.0)
				{
					ref Complex reference35 = ref stemp[i];
					reference35 = -stemp[i];
					if (computeVectors)
					{
						for (int j = 0; j < columnsA; j++)
						{
							ref Complex reference36 = ref array2[i * columnsA + j];
							reference36 = array2[i * columnsA + j] * -1.0;
						}
					}
				}
				for (; i != num12 - 1 && !(stemp[i].Real >= stemp[i + 1].Real); i++)
				{
					Complex complex = stemp[i];
					ref Complex reference37 = ref stemp[i];
					reference37 = stemp[i + 1];
					stemp[i + 1] = complex;
					if (computeVectors && i < columnsA)
					{
						for (int j = 0; j < columnsA; j++)
						{
							Complex complex4 = array2[i * columnsA + j];
							ref Complex reference38 = ref array2[i * columnsA + j];
							reference38 = array2[(i + 1) * columnsA + j];
							array2[(i + 1) * columnsA + j] = complex4;
						}
					}
					if (computeVectors && i < rowsA)
					{
						for (int j = 0; j < rowsA; j++)
						{
							Complex complex5 = u[i * rowsA + j];
							ref Complex reference39 = ref u[i * rowsA + j];
							reference39 = u[(i + 1) * rowsA + j];
							u[(i + 1) * rowsA + j] = complex5;
						}
					}
				}
				num13 = 0;
				num7--;
				break;
			}
		}
		if (computeVectors)
		{
			for (int j = 0; j < columnsA; j++)
			{
				for (int k = 0; k < columnsA; k++)
				{
					ref Complex reference57 = ref vt[k * columnsA + j];
					reference57 = array2[j * columnsA + k].Conjugate();
				}
			}
		}
		CommonParallel.For(0, Math.Min(rowsA, columnsA), (int index) =>
		{
			ref Complex reference59 = ref s[index];
			reference59 = stemp[index];
		});
		ref Complex reference58 = ref work[0];
		reference58 = rowsA;
	}

	public virtual void SvdSolve(Complex[] a, int rowsA, int columnsA, Complex[] b, int columnsB, Complex[] x)
	{
		if (a == null)
		{
			throw new ArgumentNullException("a");
		}
		if (b == null)
		{
			throw new ArgumentNullException("b");
		}
		if (x == null)
		{
			throw new ArgumentNullException("x");
		}
		if (b.Length != rowsA * columnsB)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "b");
		}
		if (x.Length != columnsA * columnsB)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "b");
		}
		Complex[] work = new Complex[rowsA];
		Complex[] s = new Complex[Math.Min(rowsA, columnsA)];
		Complex[] u = new Complex[rowsA * rowsA];
		Complex[] vt = new Complex[columnsA * columnsA];
		Complex[] array = new Complex[a.Length];
		a.Copy(array);
		SingularValueDecomposition(computeVectors: true, array, rowsA, columnsA, s, u, vt, work);
		SvdSolveFactored(rowsA, columnsA, s, u, vt, b, columnsB, x);
	}

	public virtual void SvdSolveFactored(int rowsA, int columnsA, Complex[] s, Complex[] u, Complex[] vt, Complex[] b, int columnsB, Complex[] x)
	{
		if (s == null)
		{
			throw new ArgumentNullException("s");
		}
		if (u == null)
		{
			throw new ArgumentNullException("u");
		}
		if (vt == null)
		{
			throw new ArgumentNullException("vt");
		}
		if (b == null)
		{
			throw new ArgumentNullException("b");
		}
		if (x == null)
		{
			throw new ArgumentNullException("x");
		}
		if (u.Length != rowsA * rowsA)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "u");
		}
		if (vt.Length != columnsA * columnsA)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "vt");
		}
		if (s.Length != Math.Min(rowsA, columnsA))
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "s");
		}
		if (b.Length != rowsA * columnsB)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "b");
		}
		if (x.Length != columnsA * columnsB)
		{
			throw new ArgumentException(Resources.ArgumentArraysSameLength, "b");
		}
		int num = Math.Min(rowsA, columnsA);
		Complex[] array = new Complex[columnsA];
		for (int i = 0; i < columnsB; i++)
		{
			for (int j = 0; j < columnsA; j++)
			{
				Complex zero = Complex.Zero;
				if (j < num)
				{
					for (int k = 0; k < rowsA; k++)
					{
						zero += u[j * rowsA + k].Conjugate() * b[i * rowsA + k];
					}
					zero /= s[j];
				}
				array[j] = zero;
			}
			for (int l = 0; l < columnsA; l++)
			{
				Complex zero2 = Complex.Zero;
				for (int m = 0; m < columnsA; m++)
				{
					zero2 += vt[l * columnsA + m].Conjugate() * array[m];
				}
				x[i * columnsA + l] = zero2;
			}
		}
	}
}
