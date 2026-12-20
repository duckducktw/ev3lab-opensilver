using System;
using System.Numerics;
using MathNet.Numerics.LinearAlgebra.Complex;
using MathNet.Numerics.LinearAlgebra.Generic;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.LinearAlgebra.Single.Factorization;

public class DenseEvd : Evd
{
	public DenseEvd(DenseMatrix matrix)
	{
		if (matrix == null)
		{
			throw new ArgumentNullException("matrix");
		}
		if (matrix.RowCount != matrix.ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixSquare);
		}
		int rowCount = matrix.RowCount;
		MatrixEv = matrix.CreateMatrix(rowCount, rowCount);
		MatrixD = matrix.CreateMatrix(rowCount, rowCount);
		VectorEv = new MathNet.Numerics.LinearAlgebra.Complex.DenseVector(rowCount);
		IsSymmetric = true;
		for (int i = 0; (i < rowCount) & IsSymmetric; i++)
		{
			for (int j = 0; (j < rowCount) & IsSymmetric; j++)
			{
				IsSymmetric &= matrix[i, j] == matrix[j, i];
			}
		}
		float[] array = new float[rowCount];
		float[] array2 = new float[rowCount];
		if (IsSymmetric)
		{
			matrix.CopyTo(MatrixEv);
			array = MatrixEv.Row(rowCount - 1).ToArray();
			SymmetricTridiagonalize(((DenseMatrix)MatrixEv).Data, array, array2, rowCount);
			SymmetricDiagonalize(((DenseMatrix)MatrixEv).Data, array, array2, rowCount);
		}
		else
		{
			float[,] matrixH = matrix.ToArray();
			NonsymmetricReduceToHessenberg(((DenseMatrix)MatrixEv).Data, matrixH, rowCount);
			NonsymmetricReduceHessenberToRealSchur(((DenseMatrix)MatrixEv).Data, matrixH, array, array2, rowCount);
		}
		for (int k = 0; k < rowCount; k++)
		{
			MatrixD.At(k, k, array[k]);
			if (array2[k] > 0f)
			{
				MatrixD.At(k, k + 1, array2[k]);
			}
			else if (array2[k] < 0f)
			{
				MatrixD.At(k, k - 1, array2[k]);
			}
		}
		for (int l = 0; l < rowCount; l++)
		{
			VectorEv[l] = new System.Numerics.Complex(array[l], array2[l]);
		}
	}

	private static void SymmetricTridiagonalize(float[] a, float[] d, float[] e, int order)
	{
		for (int num = order - 1; num > 0; num--)
		{
			float num2 = 0f;
			float num3 = 0f;
			for (int i = 0; i < num; i++)
			{
				num2 += Math.Abs(d[i]);
			}
			if (num2 == 0f)
			{
				e[num] = d[num - 1];
				for (int j = 0; j < num; j++)
				{
					d[j] = a[j * order + num - 1];
					a[j * order + num] = 0f;
					a[num * order + j] = 0f;
				}
			}
			else
			{
				for (int k = 0; k < num; k++)
				{
					d[k] /= num2;
					num3 += d[k] * d[k];
				}
				float num4 = d[num - 1];
				float num5 = (float)Math.Sqrt(num3);
				if (num4 > 0f)
				{
					num5 = 0f - num5;
				}
				e[num] = num2 * num5;
				num3 -= num4 * num5;
				d[num - 1] = num4 - num5;
				for (int l = 0; l < num; l++)
				{
					e[l] = 0f;
				}
				for (int m = 0; m < num; m++)
				{
					num4 = (a[num * order + m] = d[m]);
					num5 = e[m] + a[m * order + m] * num4;
					for (int n = m + 1; n <= num - 1; n++)
					{
						num5 += a[m * order + n] * d[n];
						e[n] += a[m * order + n] * num4;
					}
					e[m] = num5;
				}
				num4 = 0f;
				for (int num6 = 0; num6 < num; num6++)
				{
					e[num6] /= num3;
					num4 += e[num6] * d[num6];
				}
				float num7 = num4 / (num3 + num3);
				for (int num8 = 0; num8 < num; num8++)
				{
					e[num8] -= num7 * d[num8];
				}
				for (int num9 = 0; num9 < num; num9++)
				{
					num4 = d[num9];
					num5 = e[num9];
					for (int num10 = num9; num10 <= num - 1; num10++)
					{
						a[num9 * order + num10] -= num4 * e[num10] + num5 * d[num10];
					}
					d[num9] = a[num9 * order + num - 1];
					a[num9 * order + num] = 0f;
				}
			}
			d[num] = num3;
		}
		for (int num11 = 0; num11 < order - 1; num11++)
		{
			a[num11 * order + order - 1] = a[num11 * order + num11];
			a[num11 * order + num11] = 1f;
			float num12 = d[num11 + 1];
			if (num12 != 0f)
			{
				for (int num13 = 0; num13 <= num11; num13++)
				{
					d[num13] = a[(num11 + 1) * order + num13] / num12;
				}
				for (int num14 = 0; num14 <= num11; num14++)
				{
					float num15 = 0f;
					for (int num16 = 0; num16 <= num11; num16++)
					{
						num15 += a[(num11 + 1) * order + num16] * a[num14 * order + num16];
					}
					for (int num17 = 0; num17 <= num11; num17++)
					{
						a[num14 * order + num17] -= num15 * d[num17];
					}
				}
			}
			for (int num18 = 0; num18 <= num11; num18++)
			{
				a[(num11 + 1) * order + num18] = 0f;
			}
		}
		for (int num19 = 0; num19 < order; num19++)
		{
			d[num19] = a[num19 * order + order - 1];
			a[num19 * order + order - 1] = 0f;
		}
		a[order * order - 1] = 1f;
		e[0] = 0f;
	}

	private static void SymmetricDiagonalize(float[] a, float[] d, float[] e, int order)
	{
		for (int i = 1; i < order; i++)
		{
			e[i - 1] = e[i];
		}
		e[order - 1] = 0f;
		float num = 0f;
		float num2 = 0f;
		double doubleMachinePrecision = Precision.DoubleMachinePrecision;
		for (int j = 0; j < order; j++)
		{
			num2 = Math.Max(num2, Math.Abs(d[j]) + Math.Abs(e[j]));
			int k;
			for (k = j; k < order && !((double)Math.Abs(e[k]) <= doubleMachinePrecision * (double)num2); k++)
			{
			}
			if (k > j)
			{
				int num3 = 0;
				do
				{
					num3++;
					float num4 = d[j];
					float num5 = (d[j + 1] - num4) / (2f * e[j]);
					float num6 = SpecialFunctions.Hypotenuse(num5, 1f);
					if (num5 < 0f)
					{
						num6 = 0f - num6;
					}
					d[j] = e[j] / (num5 + num6);
					d[j + 1] = e[j] * (num5 + num6);
					float num7 = d[j + 1];
					float num8 = num4 - d[j];
					for (int l = j + 2; l < order; l++)
					{
						d[l] -= num8;
					}
					num += num8;
					num5 = d[k];
					float num9 = 1f;
					float num10 = num9;
					float num11 = num9;
					float num12 = e[j + 1];
					float num13 = 0f;
					float num14 = 0f;
					for (int num15 = k - 1; num15 >= j; num15--)
					{
						num11 = num10;
						num10 = num9;
						num14 = num13;
						num4 = num9 * e[num15];
						num8 = num9 * num5;
						num6 = SpecialFunctions.Hypotenuse(num5, e[num15]);
						e[num15 + 1] = num13 * num6;
						num13 = e[num15] / num6;
						num9 = num5 / num6;
						num5 = num9 * d[num15] - num13 * num4;
						d[num15 + 1] = num8 + num13 * (num9 * num4 + num13 * d[num15]);
						for (int m = 0; m < order; m++)
						{
							num8 = a[(num15 + 1) * order + m];
							a[(num15 + 1) * order + m] = num13 * a[num15 * order + m] + num9 * num8;
							a[num15 * order + m] = num9 * a[num15 * order + m] - num13 * num8;
						}
					}
					num5 = (0f - num13) * num14 * num11 * num12 * e[j] / num7;
					e[j] = num13 * num5;
					d[j] = num9 * num5;
					if (num3 >= 1000)
					{
						throw new ArgumentException(Resources.ConvergenceFailed);
					}
				}
				while ((double)Math.Abs(e[j]) > doubleMachinePrecision * (double)num2);
			}
			d[j] += num;
			e[j] = 0f;
		}
		for (int n = 0; n < order - 1; n++)
		{
			int num16 = n;
			float num17 = d[n];
			for (int num18 = n + 1; num18 < order; num18++)
			{
				if (d[num18] < num17)
				{
					num16 = num18;
					num17 = d[num18];
				}
			}
			if (num16 != n)
			{
				d[num16] = d[n];
				d[n] = num17;
				for (int num19 = 0; num19 < order; num19++)
				{
					num17 = a[n * order + num19];
					a[n * order + num19] = a[num16 * order + num19];
					a[num16 * order + num19] = num17;
				}
			}
		}
	}

	private static void NonsymmetricReduceToHessenberg(float[] a, float[,] matrixH, int order)
	{
		float[] array = new float[order];
		for (int i = 1; i < order - 1; i++)
		{
			float num = 0f;
			for (int j = i; j < order; j++)
			{
				num += Math.Abs(matrixH[j, i - 1]);
			}
			if (num == 0f)
			{
				continue;
			}
			float num2 = 0f;
			for (int num3 = order - 1; num3 >= i; num3--)
			{
				array[num3] = matrixH[num3, i - 1] / num;
				num2 += array[num3] * array[num3];
			}
			float num4 = (float)Math.Sqrt(num2);
			if (array[i] > 0f)
			{
				num4 = 0f - num4;
			}
			num2 -= array[i] * num4;
			array[i] -= num4;
			for (int k = i; k < order; k++)
			{
				float num5 = 0f;
				for (int num6 = order - 1; num6 >= i; num6--)
				{
					num5 += array[num6] * matrixH[num6, k];
				}
				num5 /= num2;
				for (int l = i; l < order; l++)
				{
					matrixH[l, k] -= num5 * array[l];
				}
			}
			for (int m = 0; m < order; m++)
			{
				float num7 = 0f;
				for (int num8 = order - 1; num8 >= i; num8--)
				{
					num7 += array[num8] * matrixH[m, num8];
				}
				num7 /= num2;
				for (int n = i; n < order; n++)
				{
					matrixH[m, n] -= num7 * array[n];
				}
			}
			array[i] = num * array[i];
			matrixH[i, i - 1] = num * num4;
		}
		for (int num9 = 0; num9 < order; num9++)
		{
			for (int num10 = 0; num10 < order; num10++)
			{
				a[num10 * order + num9] = ((num9 == num10) ? 1f : 0f);
			}
		}
		for (int num11 = order - 2; num11 >= 1; num11--)
		{
			if (matrixH[num11, num11 - 1] != 0f)
			{
				for (int num12 = num11 + 1; num12 < order; num12++)
				{
					array[num12] = matrixH[num12, num11 - 1];
				}
				for (int num13 = num11; num13 < order; num13++)
				{
					float num14 = 0f;
					for (int num15 = num11; num15 < order; num15++)
					{
						num14 += array[num15] * a[num13 * order + num15];
					}
					num14 = num14 / array[num11] / matrixH[num11, num11 - 1];
					for (int num16 = num11; num16 < order; num16++)
					{
						a[num13 * order + num16] += num14 * array[num16];
					}
				}
			}
		}
	}

	private static void NonsymmetricReduceHessenberToRealSchur(float[] a, float[,] matrixH, float[] d, float[] e, int order)
	{
		int num = order - 1;
		float num2 = (float)Precision.SingleMachinePrecision;
		float num3 = 0f;
		float num4 = 0f;
		float num5 = 0f;
		float num6 = 0f;
		float num7 = 0f;
		float num8 = 0f;
		float num9 = 0f;
		for (int i = 0; i < order; i++)
		{
			for (int j = Math.Max(i - 1, 0); j < order; j++)
			{
				num9 += Math.Abs(matrixH[i, j]);
			}
		}
		int num10 = 0;
		while (num >= 0)
		{
			int num11;
			for (num11 = num; num11 > 0; num11--)
			{
				num7 = Math.Abs(matrixH[num11 - 1, num11 - 1]) + Math.Abs(matrixH[num11, num11]);
				if (num7 == 0f)
				{
					num7 = num9;
				}
				if (Math.Abs(matrixH[num11, num11 - 1]) < num2 * num7)
				{
					break;
				}
			}
			if (num11 == num)
			{
				matrixH[num, num] += num3;
				d[num] = matrixH[num, num];
				e[num] = 0f;
				num--;
				num10 = 0;
				continue;
			}
			float num13;
			float num12;
			if (num11 == num - 1)
			{
				num12 = matrixH[num, num - 1] * matrixH[num - 1, num];
				num4 = (matrixH[num - 1, num - 1] - matrixH[num, num]) / 2f;
				num5 = num4 * num4 + num12;
				num8 = (float)Math.Sqrt(Math.Abs(num5));
				matrixH[num, num] += num3;
				matrixH[num - 1, num - 1] += num3;
				num13 = matrixH[num, num];
				if (num5 >= 0f)
				{
					num8 = ((!(num4 >= 0f)) ? (num4 - num8) : (num4 + num8));
					d[num - 1] = num13 + num8;
					d[num] = d[num - 1];
					if (num8 != 0f)
					{
						d[num] = num13 - num12 / num8;
					}
					e[num - 1] = 0f;
					e[num] = 0f;
					num13 = matrixH[num, num - 1];
					num7 = Math.Abs(num13) + Math.Abs(num8);
					num4 = num13 / num7;
					num5 = num8 / num7;
					num6 = (float)Math.Sqrt(num4 * num4 + num5 * num5);
					num4 /= num6;
					num5 /= num6;
					for (int k = num - 1; k < order; k++)
					{
						num8 = matrixH[num - 1, k];
						matrixH[num - 1, k] = num5 * num8 + num4 * matrixH[num, k];
						matrixH[num, k] = num5 * matrixH[num, k] - num4 * num8;
					}
					for (int l = 0; l <= num; l++)
					{
						num8 = matrixH[l, num - 1];
						matrixH[l, num - 1] = num5 * num8 + num4 * matrixH[l, num];
						matrixH[l, num] = num5 * matrixH[l, num] - num4 * num8;
					}
					for (int m = 0; m < order; m++)
					{
						num8 = a[(num - 1) * order + m];
						a[(num - 1) * order + m] = num5 * num8 + num4 * a[num * order + m];
						a[num * order + m] = num5 * a[num * order + m] - num4 * num8;
					}
				}
				else
				{
					d[num - 1] = num13 + num4;
					d[num] = num13 + num4;
					e[num - 1] = num8;
					e[num] = 0f - num8;
				}
				num -= 2;
				num10 = 0;
				continue;
			}
			num13 = matrixH[num, num];
			float num14 = 0f;
			num12 = 0f;
			if (num11 < num)
			{
				num14 = matrixH[num - 1, num - 1];
				num12 = matrixH[num, num - 1] * matrixH[num - 1, num];
			}
			if (num10 == 10)
			{
				num3 += num13;
				for (int n = 0; n <= num; n++)
				{
					matrixH[n, n] -= num13;
				}
				num7 = Math.Abs(matrixH[num, num - 1]) + Math.Abs(matrixH[num - 1, num - 2]);
				num13 = (num14 = 0.75f * num7);
				num12 = -0.4375f * num7 * num7;
			}
			if (num10 == 30)
			{
				num7 = (num14 - num13) / 2f;
				num7 = num7 * num7 + num12;
				if (num7 > 0f)
				{
					num7 = (float)Math.Sqrt(num7);
					if (num14 < num13)
					{
						num7 = 0f - num7;
					}
					num7 = num13 - num12 / ((num14 - num13) / 2f + num7);
					for (int num15 = 0; num15 <= num; num15++)
					{
						matrixH[num15, num15] -= num7;
					}
					num3 += num7;
					num13 = (num14 = (num12 = 0.964f));
				}
			}
			num10++;
			int num16;
			for (num16 = num - 2; num16 >= num11; num16--)
			{
				num8 = matrixH[num16, num16];
				num6 = num13 - num8;
				num7 = num14 - num8;
				num4 = (num6 * num7 - num12) / matrixH[num16 + 1, num16] + matrixH[num16, num16 + 1];
				num5 = matrixH[num16 + 1, num16 + 1] - num8 - num6 - num7;
				num6 = matrixH[num16 + 2, num16 + 1];
				num7 = Math.Abs(num4) + Math.Abs(num5) + Math.Abs(num6);
				num4 /= num7;
				num5 /= num7;
				num6 /= num7;
				if (num16 == num11 || Math.Abs(matrixH[num16, num16 - 1]) * (Math.Abs(num5) + Math.Abs(num6)) < num2 * (Math.Abs(num4) * (Math.Abs(matrixH[num16 - 1, num16 - 1]) + Math.Abs(num8) + Math.Abs(matrixH[num16 + 1, num16 + 1]))))
				{
					break;
				}
			}
			for (int num17 = num16 + 2; num17 <= num; num17++)
			{
				matrixH[num17, num17 - 2] = 0f;
				if (num17 > num16 + 2)
				{
					matrixH[num17, num17 - 3] = 0f;
				}
			}
			for (int num18 = num16; num18 <= num - 1; num18++)
			{
				bool flag = num18 != num - 1;
				if (num18 != num16)
				{
					num4 = matrixH[num18, num18 - 1];
					num5 = matrixH[num18 + 1, num18 - 1];
					num6 = (flag ? matrixH[num18 + 2, num18 - 1] : 0f);
					num13 = Math.Abs(num4) + Math.Abs(num5) + Math.Abs(num6);
					if (num13 != 0f)
					{
						num4 /= num13;
						num5 /= num13;
						num6 /= num13;
					}
				}
				if (num13 == 0f)
				{
					break;
				}
				num7 = (float)Math.Sqrt(num4 * num4 + num5 * num5 + num6 * num6);
				if (num4 < 0f)
				{
					num7 = 0f - num7;
				}
				if (num7 == 0f)
				{
					continue;
				}
				if (num18 != num16)
				{
					matrixH[num18, num18 - 1] = (0f - num7) * num13;
				}
				else if (num11 != num16)
				{
					matrixH[num18, num18 - 1] = 0f - matrixH[num18, num18 - 1];
				}
				num4 += num7;
				num13 = num4 / num7;
				num14 = num5 / num7;
				num8 = num6 / num7;
				num5 /= num4;
				num6 /= num4;
				for (int num19 = num18; num19 < order; num19++)
				{
					num4 = matrixH[num18, num19] + num5 * matrixH[num18 + 1, num19];
					if (flag)
					{
						num4 += num6 * matrixH[num18 + 2, num19];
						matrixH[num18 + 2, num19] -= num4 * num8;
					}
					matrixH[num18, num19] -= num4 * num13;
					matrixH[num18 + 1, num19] -= num4 * num14;
				}
				for (int num20 = 0; num20 <= Math.Min(num, num18 + 3); num20++)
				{
					num4 = num13 * matrixH[num20, num18] + num14 * matrixH[num20, num18 + 1];
					if (flag)
					{
						num4 += num8 * matrixH[num20, num18 + 2];
						matrixH[num20, num18 + 2] -= num4 * num6;
					}
					matrixH[num20, num18] -= num4;
					matrixH[num20, num18 + 1] -= num4 * num5;
				}
				for (int num21 = 0; num21 < order; num21++)
				{
					num4 = num13 * a[num18 * order + num21] + num14 * a[(num18 + 1) * order + num21];
					if (flag)
					{
						num4 += num8 * a[(num18 + 2) * order + num21];
						a[(num18 + 2) * order + num21] -= num4 * num6;
					}
					a[num18 * order + num21] -= num4;
					a[(num18 + 1) * order + num21] -= num4 * num5;
				}
			}
		}
		if (num9 == 0f)
		{
			return;
		}
		for (num = order - 1; num >= 0; num--)
		{
			num4 = d[num];
			num5 = e[num];
			if (num5 == 0f)
			{
				int num22 = num;
				matrixH[num, num] = 1f;
				for (int num23 = num - 1; num23 >= 0; num23--)
				{
					float num12 = matrixH[num23, num23] - num4;
					num6 = 0f;
					for (int num24 = num22; num24 <= num; num24++)
					{
						num6 += matrixH[num23, num24] * matrixH[num24, num];
					}
					if (e[num23] < 0f)
					{
						num8 = num12;
						num7 = num6;
					}
					else
					{
						num22 = num23;
						float num25;
						if (e[num23] == 0f)
						{
							if (num12 != 0f)
							{
								matrixH[num23, num] = (0f - num6) / num12;
							}
							else
							{
								matrixH[num23, num] = (0f - num6) / (num2 * num9);
							}
						}
						else
						{
							float num13 = matrixH[num23, num23 + 1];
							float num14 = matrixH[num23 + 1, num23];
							num5 = (d[num23] - num4) * (d[num23] - num4) + e[num23] * e[num23];
							num25 = (matrixH[num23, num] = (num13 * num7 - num8 * num6) / num5);
							if (Math.Abs(num13) > Math.Abs(num8))
							{
								matrixH[num23 + 1, num] = (0f - num6 - num12 * num25) / num13;
							}
							else
							{
								matrixH[num23 + 1, num] = (0f - num7 - num14 * num25) / num8;
							}
						}
						num25 = Math.Abs(matrixH[num23, num]);
						if (num2 * num25 * num25 > 1f)
						{
							for (int num26 = num23; num26 <= num; num26++)
							{
								matrixH[num26, num] /= num25;
							}
						}
					}
				}
			}
			else if (num5 < 0f)
			{
				int num27 = num - 1;
				if (Math.Abs(matrixH[num, num - 1]) > Math.Abs(matrixH[num - 1, num]))
				{
					matrixH[num - 1, num - 1] = num5 / matrixH[num, num - 1];
					matrixH[num - 1, num] = (0f - (matrixH[num, num] - num4)) / matrixH[num, num - 1];
				}
				else
				{
					MathNet.Numerics.Complex32 complex = Cdiv(0f, 0f - matrixH[num - 1, num], matrixH[num - 1, num - 1] - num4, num5);
					matrixH[num - 1, num - 1] = complex.Real;
					matrixH[num - 1, num] = complex.Imaginary;
				}
				matrixH[num, num - 1] = 0f;
				matrixH[num, num] = 1f;
				for (int num28 = num - 2; num28 >= 0; num28--)
				{
					float num29 = 0f;
					float num30 = 0f;
					for (int num31 = num27; num31 <= num; num31++)
					{
						num29 += matrixH[num28, num31] * matrixH[num31, num - 1];
						num30 += matrixH[num28, num31] * matrixH[num31, num];
					}
					float num12 = matrixH[num28, num28] - num4;
					if (e[num28] < 0f)
					{
						num8 = num12;
						num6 = num29;
						num7 = num30;
					}
					else
					{
						num27 = num28;
						if (e[num28] == 0f)
						{
							MathNet.Numerics.Complex32 complex2 = Cdiv(0f - num29, 0f - num30, num12, num5);
							matrixH[num28, num - 1] = complex2.Real;
							matrixH[num28, num] = complex2.Imaginary;
						}
						else
						{
							float num13 = matrixH[num28, num28 + 1];
							float num14 = matrixH[num28 + 1, num28];
							float num32 = (d[num28] - num4) * (d[num28] - num4) + e[num28] * e[num28] - num5 * num5;
							float num33 = (d[num28] - num4) * 2f * num5;
							if (num32 == 0f && num33 == 0f)
							{
								num32 = num2 * num9 * (Math.Abs(num12) + Math.Abs(num5) + Math.Abs(num13) + Math.Abs(num14) + Math.Abs(num8));
							}
							MathNet.Numerics.Complex32 complex3 = Cdiv(num13 * num6 - num8 * num29 + num5 * num30, num13 * num7 - num8 * num30 - num5 * num29, num32, num33);
							matrixH[num28, num - 1] = complex3.Real;
							matrixH[num28, num] = complex3.Imaginary;
							if (Math.Abs(num13) > Math.Abs(num8) + Math.Abs(num5))
							{
								matrixH[num28 + 1, num - 1] = (0f - num29 - num12 * matrixH[num28, num - 1] + num5 * matrixH[num28, num]) / num13;
								matrixH[num28 + 1, num] = (0f - num30 - num12 * matrixH[num28, num] - num5 * matrixH[num28, num - 1]) / num13;
							}
							else
							{
								complex3 = Cdiv(0f - num6 - num14 * matrixH[num28, num - 1], 0f - num7 - num14 * matrixH[num28, num], num8, num5);
								matrixH[num28 + 1, num - 1] = complex3.Real;
								matrixH[num28 + 1, num] = complex3.Imaginary;
							}
						}
						float num25 = Math.Max(Math.Abs(matrixH[num28, num - 1]), Math.Abs(matrixH[num28, num]));
						if (num2 * num25 * num25 > 1f)
						{
							for (int num34 = num28; num34 <= num; num34++)
							{
								matrixH[num34, num - 1] /= num25;
								matrixH[num34, num] /= num25;
							}
						}
					}
				}
			}
		}
		for (int num35 = order - 1; num35 >= 0; num35--)
		{
			for (int num36 = 0; num36 < order; num36++)
			{
				num8 = 0f;
				for (int num37 = 0; num37 <= num35; num37++)
				{
					num8 += a[num37 * order + num36] * matrixH[num37, num35];
				}
				a[num35 * order + num36] = num8;
			}
		}
	}

	private static MathNet.Numerics.Complex32 Cdiv(float xreal, float ximag, float yreal, float yimag)
	{
		if (Math.Abs(yimag) < Math.Abs(yreal))
		{
			return new MathNet.Numerics.Complex32((xreal + ximag * (yimag / yreal)) / (yreal + yimag * (yimag / yreal)), (ximag - xreal * (yimag / yreal)) / (yreal + yimag * (yimag / yreal)));
		}
		return new MathNet.Numerics.Complex32((ximag + xreal * (yreal / yimag)) / (yimag + yreal * (yreal / yimag)), (0f - xreal + ximag * (yreal / yimag)) / (yimag + yreal * (yreal / yimag)));
	}

	public override void Solve(Matrix<float> input, Matrix<float> result)
	{
		if (input == null)
		{
			throw new ArgumentNullException("input");
		}
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (input.ColumnCount != result.ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixSameColumnDimension);
		}
		if (VectorEv.Count != input.RowCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixSameRowDimension);
		}
		if (VectorEv.Count != result.RowCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixSameColumnDimension);
		}
		if (IsSymmetric)
		{
			int count = VectorEv.Count;
			float[] array = new float[count];
			for (int i = 0; i < count; i++)
			{
				for (int j = 0; j < count; j++)
				{
					float num = 0f;
					if (j < count)
					{
						for (int k = 0; k < count; k++)
						{
							num += ((DenseMatrix)MatrixEv).Data[j * count + k] * input.At(k, i);
						}
						num /= (float)VectorEv[j].Real;
					}
					array[j] = num;
				}
				for (int l = 0; l < count; l++)
				{
					float num2 = 0f;
					for (int m = 0; m < count; m++)
					{
						num2 += ((DenseMatrix)MatrixEv).Data[m * count + l] * array[m];
					}
					result[l, i] = num2;
				}
			}
			return;
		}
		throw new ArgumentException(Resources.ArgumentMatrixSymmetric);
	}

	public override void Solve(MathNet.Numerics.LinearAlgebra.Generic.Vector<float> input, MathNet.Numerics.LinearAlgebra.Generic.Vector<float> result)
	{
		if (input == null)
		{
			throw new ArgumentNullException("input");
		}
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (VectorEv.Count != input.Count)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength);
		}
		if (VectorEv.Count != result.Count)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions);
		}
		if (IsSymmetric)
		{
			int count = VectorEv.Count;
			float[] array = new float[count];
			for (int i = 0; i < count; i++)
			{
				float num = 0f;
				if (i < count)
				{
					for (int j = 0; j < count; j++)
					{
						num += ((DenseMatrix)MatrixEv).Data[i * count + j] * input[j];
					}
					num /= (float)VectorEv[i].Real;
				}
				array[i] = num;
			}
			for (int k = 0; k < count; k++)
			{
				float num = 0f;
				for (int l = 0; l < count; l++)
				{
					num += ((DenseMatrix)MatrixEv).Data[l * count + k] * array[l];
				}
				result[k] = num;
			}
			return;
		}
		throw new ArgumentException(Resources.ArgumentMatrixSymmetric);
	}
}
