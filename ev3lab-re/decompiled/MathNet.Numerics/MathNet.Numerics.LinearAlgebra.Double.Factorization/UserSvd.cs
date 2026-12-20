using System;
using MathNet.Numerics.LinearAlgebra.Generic;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.LinearAlgebra.Double.Factorization;

public class UserSvd : Svd
{
	public UserSvd(Matrix<double> matrix, bool computeVectors)
	{
		if (matrix == null)
		{
			throw new ArgumentNullException("matrix");
		}
		ComputeVectors = computeVectors;
		int num = Math.Min(matrix.RowCount + 1, matrix.ColumnCount);
		Matrix<double> matrix2 = matrix.Clone();
		VectorS = matrix2.CreateVector(num);
		MatrixU = matrix2.CreateMatrix(matrix2.RowCount, matrix2.RowCount);
		MatrixVT = matrix2.CreateMatrix(matrix2.ColumnCount, matrix2.ColumnCount);
		double[] array = new double[matrix2.ColumnCount];
		double[] array2 = new double[matrix2.RowCount];
		double c = 0.0;
		double s = 0.0;
		int rowCount = matrix2.RowCount;
		int num2 = Math.Min(matrix2.RowCount - 1, matrix2.ColumnCount);
		int num3 = Math.Max(0, Math.Min(matrix2.ColumnCount - 2, matrix2.RowCount));
		int num4 = Math.Max(num2, num3);
		for (int i = 0; i < num4; i++)
		{
			int num5 = i + 1;
			if (i < num2)
			{
				double value = Dnrm2Column(matrix2, matrix2.RowCount, i, i);
				VectorS[i] = value;
				if (VectorS[i] != 0.0)
				{
					if (matrix2.At(i, i) != 0.0)
					{
						VectorS[i] = Dsign(VectorS[i], matrix2.At(i, i));
					}
					DscalColumn(matrix2, matrix2.RowCount, i, i, 1.0 / VectorS[i]);
					matrix2.At(i, i, 1.0 + matrix2.At(i, i));
				}
				VectorS[i] = 0.0 - VectorS[i];
			}
			for (int j = num5; j < matrix2.ColumnCount; j++)
			{
				if (i < num2 && VectorS[i] != 0.0)
				{
					double num6 = (0.0 - Ddot(matrix2, matrix2.RowCount, i, j, i)) / matrix2.At(i, i);
					for (int k = i; k < matrix2.RowCount; k++)
					{
						matrix2.At(k, j, matrix2.At(k, j) + num6 * matrix2.At(k, i));
					}
				}
				array[j] = matrix2.At(i, j);
			}
			if (ComputeVectors && i < num2)
			{
				for (int l = i; l < matrix2.RowCount; l++)
				{
					MatrixU.At(l, i, matrix2.At(l, i));
				}
			}
			if (i >= num3)
			{
				continue;
			}
			double num7 = Dnrm2Vector(array, num5);
			array[i] = num7;
			if (array[i] != 0.0)
			{
				if (array[num5] != 0.0)
				{
					array[i] = Dsign(array[i], array[num5]);
				}
				DscalVector(array, num5, 1.0 / array[i]);
				array[num5] = 1.0 + array[num5];
			}
			array[i] = 0.0 - array[i];
			if (num5 < matrix2.RowCount && array[i] != 0.0)
			{
				for (int l = num5; l < matrix2.RowCount; l++)
				{
					array2[l] = 0.0;
				}
				for (int j = num5; j < matrix2.ColumnCount; j++)
				{
					for (int m = num5; m < matrix2.RowCount; m++)
					{
						array2[m] += array[j] * matrix2.At(m, j);
					}
				}
				for (int j = num5; j < matrix2.ColumnCount; j++)
				{
					double num8 = (0.0 - array[j]) / array[num5];
					for (int n = num5; n < matrix2.RowCount; n++)
					{
						matrix2.At(n, j, matrix2.At(n, j) + num8 * array2[n]);
					}
				}
			}
			if (ComputeVectors)
			{
				for (int l = num5; l < matrix2.ColumnCount; l++)
				{
					MatrixVT.At(l, i, array[l]);
				}
			}
		}
		int num9 = Math.Min(matrix2.ColumnCount, matrix2.RowCount + 1);
		int num10 = num2 + 1;
		int num11 = num3 + 1;
		if (num2 < matrix2.ColumnCount)
		{
			VectorS[num10 - 1] = matrix2.At(num10 - 1, num10 - 1);
		}
		if (matrix2.RowCount < num9)
		{
			VectorS[num9 - 1] = 0.0;
		}
		if (num11 < num9)
		{
			array[num11 - 1] = matrix2.At(num11 - 1, num9 - 1);
		}
		array[num9 - 1] = 0.0;
		if (ComputeVectors)
		{
			for (int j = num10 - 1; j < rowCount; j++)
			{
				for (int l = 0; l < matrix2.RowCount; l++)
				{
					MatrixU.At(l, j, 0.0);
				}
				MatrixU.At(j, j, 1.0);
			}
			for (int i = num2 - 1; i >= 0; i--)
			{
				if (VectorS[i] != 0.0)
				{
					for (int j = i + 1; j < rowCount; j++)
					{
						double num6 = (0.0 - Ddot(MatrixU, matrix2.RowCount, i, j, i)) / MatrixU.At(i, i);
						for (int num12 = i; num12 < matrix2.RowCount; num12++)
						{
							MatrixU.At(num12, j, MatrixU.At(num12, j) + num6 * MatrixU.At(num12, i));
						}
					}
					DscalColumn(MatrixU, matrix2.RowCount, i, i, -1.0);
					MatrixU.At(i, i, 1.0 + MatrixU.At(i, i));
					for (int l = 0; l < i; l++)
					{
						MatrixU.At(l, i, 0.0);
					}
				}
				else
				{
					for (int l = 0; l < matrix2.RowCount; l++)
					{
						MatrixU.At(l, i, 0.0);
					}
					MatrixU.At(i, i, 1.0);
				}
			}
		}
		if (ComputeVectors)
		{
			for (int i = matrix2.ColumnCount - 1; i >= 0; i--)
			{
				int num5 = i + 1;
				if (i < num3 && array[i] != 0.0)
				{
					for (int j = num5; j < matrix2.ColumnCount; j++)
					{
						double num6 = (0.0 - Ddot(MatrixVT, matrix2.ColumnCount, i, j, num5)) / MatrixVT.At(num5, i);
						for (int num13 = i; num13 < matrix2.ColumnCount; num13++)
						{
							MatrixVT.At(num13, j, MatrixVT.At(num13, j) + num6 * MatrixVT.At(num13, i));
						}
					}
				}
				for (int l = 0; l < matrix2.ColumnCount; l++)
				{
					MatrixVT.At(l, i, 0.0);
				}
				MatrixVT.At(i, i, 1.0);
			}
		}
		for (int l = 0; l < num9; l++)
		{
			if (VectorS[l] != 0.0)
			{
				double num6 = VectorS[l];
				double num14 = VectorS[l] / num6;
				VectorS[l] = num6;
				if (l < num9 - 1)
				{
					array[l] /= num14;
				}
				if (ComputeVectors)
				{
					DscalColumn(MatrixU, matrix2.RowCount, l, 0, num14);
				}
			}
			if (l == num9 - 1)
			{
				break;
			}
			if (array[l] != 0.0)
			{
				double num6 = array[l];
				double num14 = num6 / array[l];
				array[l] = num6;
				VectorS[l + 1] = VectorS[l + 1] * num14;
				if (ComputeVectors)
				{
					DscalColumn(MatrixVT, matrix2.ColumnCount, l + 1, 0, num14);
				}
			}
		}
		int num15 = num9;
		int num16 = 0;
		while (num9 > 0)
		{
			if (num16 >= 1000)
			{
				throw new ArgumentException(Resources.ConvergenceFailed);
			}
			int i;
			for (i = num9 - 2; i >= 0; i--)
			{
				double num17 = Math.Abs(VectorS[i]) + Math.Abs(VectorS[i + 1]);
				double a = num17 + Math.Abs(array[i]);
				if (a.AlmostEqualInDecimalPlaces(num17, 15))
				{
					array[i] = 0.0;
					break;
				}
			}
			int num18;
			if (i == num9 - 2)
			{
				num18 = 4;
			}
			else
			{
				int num19;
				for (num19 = num9 - 1; num19 > i; num19--)
				{
					double num17 = 0.0;
					if (num19 != num9 - 1)
					{
						num17 += Math.Abs(array[num19]);
					}
					if (num19 != i + 1)
					{
						num17 += Math.Abs(array[num19 - 1]);
					}
					double a = num17 + Math.Abs(VectorS[num19]);
					if (a.AlmostEqualInDecimalPlaces(num17, 15))
					{
						VectorS[num19] = 0.0;
						break;
					}
				}
				if (num19 == i)
				{
					num18 = 3;
				}
				else if (num19 == num9 - 1)
				{
					num18 = 1;
				}
				else
				{
					num18 = 2;
					i = num19;
				}
			}
			i++;
			switch (num18)
			{
			case 1:
			{
				double da = array[num9 - 2];
				array[num9 - 2] = 0.0;
				for (int num29 = i; num29 < num9 - 1; num29++)
				{
					int num28 = num9 - 2 - num29 + i;
					double da2 = VectorS[num28];
					Drotg(ref da2, ref da, ref c, ref s);
					VectorS[num28] = da2;
					if (num28 != i)
					{
						da = (0.0 - s) * array[num28 - 1];
						array[num28 - 1] = c * array[num28 - 1];
					}
					if (ComputeVectors)
					{
						Drot(MatrixVT, matrix2.ColumnCount, num28, num9 - 1, c, s);
					}
				}
				break;
			}
			case 2:
			{
				double da = array[i - 1];
				array[i - 1] = 0.0;
				for (int num28 = i; num28 < num9; num28++)
				{
					double da2 = VectorS[num28];
					Drotg(ref da2, ref da, ref c, ref s);
					VectorS[num28] = da2;
					da = (0.0 - s) * array[num28];
					array[num28] = c * array[num28];
					if (ComputeVectors)
					{
						Drot(MatrixU, matrix2.RowCount, num28, i - 1, c, s);
					}
				}
				break;
			}
			case 3:
			{
				double val = 0.0;
				val = Math.Max(val, Math.Abs(VectorS[num9 - 1]));
				val = Math.Max(val, Math.Abs(VectorS[num9 - 2]));
				val = Math.Max(val, Math.Abs(array[num9 - 2]));
				val = Math.Max(val, Math.Abs(VectorS[i]));
				val = Math.Max(val, Math.Abs(array[i]));
				double num20 = VectorS[num9 - 1] / val;
				double num21 = VectorS[num9 - 2] / val;
				double num22 = array[num9 - 2] / val;
				double num23 = VectorS[i] / val;
				double num24 = array[i] / val;
				double num25 = ((num21 + num20) * (num21 - num20) + num22 * num22) / 2.0;
				double num26 = num20 * num22 * (num20 * num22);
				double num27 = 0.0;
				if (num25 != 0.0 || num26 != 0.0)
				{
					num27 = Math.Sqrt(num25 * num25 + num26);
					if (num25 < 0.0)
					{
						num27 = 0.0 - num27;
					}
					num27 = num26 / (num25 + num27);
				}
				double da = (num23 + num20) * (num23 - num20) + num27;
				double db = num23 * num24;
				for (int num28 = i; num28 < num9 - 1; num28++)
				{
					Drotg(ref da, ref db, ref c, ref s);
					if (num28 != i)
					{
						array[num28 - 1] = da;
					}
					da = c * VectorS[num28] + s * array[num28];
					array[num28] = c * array[num28] - s * VectorS[num28];
					db = s * VectorS[num28 + 1];
					VectorS[num28 + 1] = c * VectorS[num28 + 1];
					if (ComputeVectors)
					{
						Drot(MatrixVT, matrix2.ColumnCount, num28, num28 + 1, c, s);
					}
					Drotg(ref da, ref db, ref c, ref s);
					VectorS[num28] = da;
					da = c * array[num28] + s * VectorS[num28 + 1];
					VectorS[num28 + 1] = (0.0 - s) * array[num28] + c * VectorS[num28 + 1];
					db = s * array[num28 + 1];
					array[num28 + 1] = c * array[num28 + 1];
					if (ComputeVectors && num28 < matrix2.RowCount)
					{
						Drot(MatrixU, matrix2.RowCount, num28, num28 + 1, c, s);
					}
				}
				array[num9 - 2] = da;
				num16++;
				break;
			}
			case 4:
				if (VectorS[i] < 0.0)
				{
					VectorS[i] = 0.0 - VectorS[i];
					if (ComputeVectors)
					{
						DscalColumn(MatrixVT, matrix2.ColumnCount, i, 0, -1.0);
					}
				}
				for (; i != num15 - 1 && !(VectorS[i] >= VectorS[i + 1]); i++)
				{
					double num6 = VectorS[i];
					VectorS[i] = VectorS[i + 1];
					VectorS[i + 1] = num6;
					if (ComputeVectors && i < matrix2.ColumnCount)
					{
						Dswap(MatrixVT, matrix2.ColumnCount, i, i + 1);
					}
					if (ComputeVectors && i < matrix2.RowCount)
					{
						Dswap(MatrixU, matrix2.RowCount, i, i + 1);
					}
				}
				num16 = 0;
				num9--;
				break;
			}
		}
		if (ComputeVectors)
		{
			MatrixVT = MatrixVT.Transpose();
		}
		if (matrix2.RowCount < matrix2.ColumnCount)
		{
			num--;
			Vector<double> vector = matrix2.CreateVector(num);
			for (int l = 0; l < num; l++)
			{
				vector[l] = VectorS[l];
			}
			VectorS = vector;
		}
	}

	private static double Dsign(double z1, double z2)
	{
		return Math.Abs(z1) * (z2 / Math.Abs(z2));
	}

	private static void Dswap(Matrix<double> a, int rowCount, int columnA, int columnB)
	{
		for (int i = 0; i < rowCount; i++)
		{
			double value = a.At(i, columnA);
			a.At(i, columnA, a.At(i, columnB));
			a.At(i, columnB, value);
		}
	}

	private static void DscalColumn(Matrix<double> a, int rowCount, int column, int rowStart, double z)
	{
		for (int i = rowStart; i < rowCount; i++)
		{
			a.At(i, column, a.At(i, column) * z);
		}
	}

	private static void DscalVector(double[] a, int start, double z)
	{
		for (int i = start; i < a.Length; i++)
		{
			a[i] *= z;
		}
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

	private static double Dnrm2Column(Matrix<double> a, int rowCount, int column, int rowStart)
	{
		double num = 0.0;
		for (int i = rowStart; i < rowCount; i++)
		{
			num += a.At(i, column) * a.At(i, column);
		}
		return Math.Sqrt(num);
	}

	private static double Dnrm2Vector(double[] a, int rowStart)
	{
		double num = 0.0;
		for (int i = rowStart; i < a.Length; i++)
		{
			num += a[i] * a[i];
		}
		return Math.Sqrt(num);
	}

	private static double Ddot(Matrix<double> a, int rowCount, int columnA, int columnB, int rowStart)
	{
		double num = 0.0;
		for (int i = rowStart; i < rowCount; i++)
		{
			num += a.At(i, columnB) * a.At(i, columnA);
		}
		return num;
	}

	private static void Drot(Matrix<double> a, int rowCount, int columnA, int columnB, double c, double s)
	{
		for (int i = 0; i < rowCount; i++)
		{
			double value = c * a.At(i, columnA) + s * a.At(i, columnB);
			double value2 = c * a.At(i, columnB) - s * a.At(i, columnA);
			a.At(i, columnB, value2);
			a.At(i, columnA, value);
		}
	}

	public override void Solve(Matrix<double> input, Matrix<double> result)
	{
		if (input == null)
		{
			throw new ArgumentNullException("input");
		}
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (!ComputeVectors)
		{
			throw new InvalidOperationException(Resources.SingularVectorsNotComputed);
		}
		if (input.ColumnCount != result.ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixSameColumnDimension);
		}
		if (MatrixU.RowCount != input.RowCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixSameRowDimension);
		}
		if (MatrixVT.ColumnCount != result.RowCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixSameColumnDimension);
		}
		int num = Math.Min(MatrixU.RowCount, MatrixVT.ColumnCount);
		int columnCount = input.ColumnCount;
		double[] array = new double[MatrixVT.ColumnCount];
		for (int i = 0; i < columnCount; i++)
		{
			for (int j = 0; j < MatrixVT.ColumnCount; j++)
			{
				double num2 = 0.0;
				if (j < num)
				{
					for (int k = 0; k < MatrixU.RowCount; k++)
					{
						num2 += MatrixU.At(k, j) * input.At(k, i);
					}
					num2 /= VectorS[j];
				}
				array[j] = num2;
			}
			for (int l = 0; l < MatrixVT.ColumnCount; l++)
			{
				double num3 = 0.0;
				for (int m = 0; m < MatrixVT.ColumnCount; m++)
				{
					num3 += MatrixVT.At(m, l) * array[m];
				}
				result[l, i] = num3;
			}
		}
	}

	public override void Solve(Vector<double> input, Vector<double> result)
	{
		if (input == null)
		{
			throw new ArgumentNullException("input");
		}
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (!ComputeVectors)
		{
			throw new InvalidOperationException(Resources.SingularVectorsNotComputed);
		}
		if (MatrixU.RowCount != input.Count)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength);
		}
		if (MatrixVT.ColumnCount != result.Count)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions);
		}
		int num = Math.Min(MatrixU.RowCount, MatrixVT.ColumnCount);
		double[] array = new double[MatrixVT.ColumnCount];
		for (int i = 0; i < MatrixVT.ColumnCount; i++)
		{
			double num2 = 0.0;
			if (i < num)
			{
				for (int j = 0; j < MatrixU.RowCount; j++)
				{
					num2 += MatrixU.At(j, i) * input[j];
				}
				num2 /= VectorS[i];
			}
			array[i] = num2;
		}
		for (int k = 0; k < MatrixVT.ColumnCount; k++)
		{
			double num2 = 0.0;
			for (int l = 0; l < MatrixVT.ColumnCount; l++)
			{
				num2 += MatrixVT.At(l, k) * array[l];
			}
			result[k] = num2;
		}
	}
}
