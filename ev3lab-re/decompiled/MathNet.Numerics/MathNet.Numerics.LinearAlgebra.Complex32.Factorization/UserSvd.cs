using System;
using MathNet.Numerics.LinearAlgebra.Generic;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.LinearAlgebra.Complex32.Factorization;

public class UserSvd : Svd
{
	public UserSvd(Matrix<MathNet.Numerics.Complex32> matrix, bool computeVectors)
	{
		if (matrix == null)
		{
			throw new ArgumentNullException("matrix");
		}
		ComputeVectors = computeVectors;
		int num = Math.Min(matrix.RowCount + 1, matrix.ColumnCount);
		Matrix<MathNet.Numerics.Complex32> matrix2 = matrix.Clone();
		VectorS = matrix2.CreateVector(num);
		MatrixU = matrix2.CreateMatrix(matrix2.RowCount, matrix2.RowCount);
		MatrixVT = matrix2.CreateMatrix(matrix2.ColumnCount, matrix2.ColumnCount);
		MathNet.Numerics.Complex32[] array = new MathNet.Numerics.Complex32[matrix2.ColumnCount];
		MathNet.Numerics.Complex32[] array2 = new MathNet.Numerics.Complex32[matrix2.RowCount];
		float c = 0f;
		float s = 0f;
		int rowCount = matrix2.RowCount;
		int num2 = Math.Min(matrix2.RowCount - 1, matrix2.ColumnCount);
		int num3 = Math.Max(0, Math.Min(matrix2.ColumnCount - 2, matrix2.RowCount));
		int num4 = Math.Max(num2, num3);
		for (int i = 0; i < num4; i++)
		{
			int num5 = i + 1;
			if (i < num2)
			{
				VectorS[i] = Cnrm2Column(matrix2, matrix2.RowCount, i, i);
				if (VectorS[i].Magnitude != 0f)
				{
					if (matrix2.At(i, i).Magnitude != 0f)
					{
						VectorS[i] = Csign(VectorS[i], matrix2.At(i, i));
					}
					CscalColumn(matrix2, matrix2.RowCount, i, i, 1f / VectorS[i]);
					matrix2.At(i, i, MathNet.Numerics.Complex32.One + matrix2.At(i, i));
				}
				VectorS[i] = -VectorS[i];
			}
			for (int j = num5; j < matrix2.ColumnCount; j++)
			{
				if (i < num2 && VectorS[i].Magnitude != 0f)
				{
					MathNet.Numerics.Complex32 complex = -Cdotc(matrix2, matrix2.RowCount, i, j, i) / matrix2.At(i, i);
					if (complex != MathNet.Numerics.Complex32.Zero)
					{
						for (int k = i; k < matrix2.RowCount; k++)
						{
							matrix2.At(k, j, matrix2.At(k, j) + complex * matrix2.At(k, i));
						}
					}
				}
				ref MathNet.Numerics.Complex32 reference = ref array[j];
				reference = matrix2.At(i, j).Conjugate();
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
			float num6 = Cnrm2Vector(array, num5);
			ref MathNet.Numerics.Complex32 reference2 = ref array[i];
			reference2 = num6;
			if (array[i].Magnitude != 0f)
			{
				if (array[num5].Magnitude != 0f)
				{
					ref MathNet.Numerics.Complex32 reference3 = ref array[i];
					reference3 = Csign(array[i], array[num5]);
				}
				CscalVector(array, num5, 1f / array[i]);
				ref MathNet.Numerics.Complex32 reference4 = ref array[num5];
				reference4 = MathNet.Numerics.Complex32.One + array[num5];
			}
			ref MathNet.Numerics.Complex32 reference5 = ref array[i];
			reference5 = -array[i].Conjugate();
			if (num5 < matrix2.RowCount && array[i].Magnitude != 0f)
			{
				for (int l = num5; l < matrix2.RowCount; l++)
				{
					ref MathNet.Numerics.Complex32 reference6 = ref array2[l];
					reference6 = MathNet.Numerics.Complex32.Zero;
				}
				for (int j = num5; j < matrix2.ColumnCount; j++)
				{
					if (array[j] != MathNet.Numerics.Complex32.Zero)
					{
						for (int m = num5; m < matrix2.RowCount; m++)
						{
							array2[m] += array[j] * matrix2.At(m, j);
						}
					}
				}
				for (int j = num5; j < matrix2.ColumnCount; j++)
				{
					MathNet.Numerics.Complex32 complex2 = (-array[j] / array[num5]).Conjugate();
					if (complex2 != MathNet.Numerics.Complex32.Zero)
					{
						for (int n = num5; n < matrix2.RowCount; n++)
						{
							matrix2.At(n, j, matrix2.At(n, j) + complex2 * array2[n]);
						}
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
		int num7 = Math.Min(matrix2.ColumnCount, matrix2.RowCount + 1);
		int num8 = num2 + 1;
		int num9 = num3 + 1;
		if (num2 < matrix2.ColumnCount)
		{
			VectorS[num8 - 1] = matrix2.At(num8 - 1, num8 - 1);
		}
		if (matrix2.RowCount < num7)
		{
			VectorS[num7 - 1] = MathNet.Numerics.Complex32.Zero;
		}
		if (num9 < num7)
		{
			ref MathNet.Numerics.Complex32 reference7 = ref array[num9 - 1];
			reference7 = matrix2.At(num9 - 1, num7 - 1);
		}
		ref MathNet.Numerics.Complex32 reference8 = ref array[num7 - 1];
		reference8 = MathNet.Numerics.Complex32.Zero;
		if (ComputeVectors)
		{
			for (int j = num8 - 1; j < rowCount; j++)
			{
				for (int l = 0; l < matrix2.RowCount; l++)
				{
					MatrixU.At(l, j, MathNet.Numerics.Complex32.Zero);
				}
				MatrixU.At(j, j, MathNet.Numerics.Complex32.One);
			}
			for (int i = num2 - 1; i >= 0; i--)
			{
				if (VectorS[i].Magnitude != 0f)
				{
					for (int j = i + 1; j < rowCount; j++)
					{
						MathNet.Numerics.Complex32 complex = -Cdotc(MatrixU, matrix2.RowCount, i, j, i) / MatrixU.At(i, i);
						if (complex != MathNet.Numerics.Complex32.Zero)
						{
							for (int num10 = i; num10 < matrix2.RowCount; num10++)
							{
								MatrixU.At(num10, j, MatrixU.At(num10, j) + complex * MatrixU.At(num10, i));
							}
						}
					}
					CscalColumn(MatrixU, matrix2.RowCount, i, i, -1f);
					MatrixU.At(i, i, MathNet.Numerics.Complex32.One + MatrixU.At(i, i));
					for (int l = 0; l < i; l++)
					{
						MatrixU.At(l, i, MathNet.Numerics.Complex32.Zero);
					}
				}
				else
				{
					for (int l = 0; l < matrix2.RowCount; l++)
					{
						MatrixU.At(l, i, MathNet.Numerics.Complex32.Zero);
					}
					MatrixU.At(i, i, MathNet.Numerics.Complex32.One);
				}
			}
		}
		if (ComputeVectors)
		{
			for (int i = matrix2.ColumnCount - 1; i >= 0; i--)
			{
				int num5 = i + 1;
				if (i < num3 && array[i].Magnitude != 0f)
				{
					for (int j = num5; j < matrix2.ColumnCount; j++)
					{
						MathNet.Numerics.Complex32 complex = -Cdotc(MatrixVT, matrix2.ColumnCount, i, j, num5) / MatrixVT.At(num5, i);
						if (complex != MathNet.Numerics.Complex32.Zero)
						{
							for (int num11 = i; num11 < matrix2.ColumnCount; num11++)
							{
								MatrixVT.At(num11, j, MatrixVT.At(num11, j) + complex * MatrixVT.At(num11, i));
							}
						}
					}
				}
				for (int l = 0; l < matrix2.ColumnCount; l++)
				{
					MatrixVT.At(l, i, MathNet.Numerics.Complex32.Zero);
				}
				MatrixVT.At(i, i, MathNet.Numerics.Complex32.One);
			}
		}
		for (int l = 0; l < num7; l++)
		{
			if (VectorS[l].Magnitude != 0f)
			{
				MathNet.Numerics.Complex32 complex = VectorS[l].Magnitude;
				MathNet.Numerics.Complex32 complex3 = VectorS[l] / complex;
				VectorS[l] = complex;
				if (l < num7 - 1)
				{
					ref MathNet.Numerics.Complex32 reference9 = ref array[l];
					reference9 = array[l] / complex3;
				}
				if (ComputeVectors)
				{
					CscalColumn(MatrixU, matrix2.RowCount, l, 0, complex3);
				}
			}
			if (l == num7 - 1)
			{
				break;
			}
			if (array[l].Magnitude != 0f)
			{
				MathNet.Numerics.Complex32 complex = array[l].Magnitude;
				MathNet.Numerics.Complex32 complex3 = complex / array[l];
				array[l] = complex;
				VectorS[l + 1] = VectorS[l + 1] * complex3;
				if (ComputeVectors)
				{
					CscalColumn(MatrixVT, matrix2.ColumnCount, l + 1, 0, complex3);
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
				float num14 = VectorS[i].Magnitude + VectorS[i + 1].Magnitude;
				float a = num14 + array[i].Magnitude;
				if (a.AlmostEqualInDecimalPlaces(num14, 7))
				{
					ref MathNet.Numerics.Complex32 reference10 = ref array[i];
					reference10 = MathNet.Numerics.Complex32.Zero;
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
					float a = num14 + VectorS[num16].Magnitude;
					if (a.AlmostEqualInDecimalPlaces(num14, 7))
					{
						VectorS[num16] = MathNet.Numerics.Complex32.Zero;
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
				float da = array[num7 - 2].Real;
				ref MathNet.Numerics.Complex32 reference15 = ref array[num7 - 2];
				reference15 = MathNet.Numerics.Complex32.Zero;
				for (int num26 = i; num26 < num7 - 1; num26++)
				{
					int num25 = num7 - 2 - num26 + i;
					float da2 = VectorS[num25].Real;
					Srotg(ref da2, ref da, ref c, ref s);
					VectorS[num25] = da2;
					if (num25 != i)
					{
						da = (0f - s) * array[num25 - 1].Real;
						ref MathNet.Numerics.Complex32 reference16 = ref array[num25 - 1];
						reference16 = c * array[num25 - 1];
					}
					if (ComputeVectors)
					{
						Csrot(MatrixVT, matrix2.ColumnCount, num25, num7 - 1, c, s);
					}
				}
				break;
			}
			case 2:
			{
				float da = array[i - 1].Real;
				ref MathNet.Numerics.Complex32 reference17 = ref array[i - 1];
				reference17 = MathNet.Numerics.Complex32.Zero;
				for (int num25 = i; num25 < num7; num25++)
				{
					float da2 = VectorS[num25].Real;
					Srotg(ref da2, ref da, ref c, ref s);
					VectorS[num25] = da2;
					da = (0f - s) * array[num25].Real;
					ref MathNet.Numerics.Complex32 reference18 = ref array[num25];
					reference18 = c * array[num25];
					if (ComputeVectors)
					{
						Csrot(MatrixU, matrix2.RowCount, num25, i - 1, c, s);
					}
				}
				break;
			}
			case 3:
			{
				float val = 0f;
				val = Math.Max(val, VectorS[num7 - 1].Magnitude);
				val = Math.Max(val, VectorS[num7 - 2].Magnitude);
				val = Math.Max(val, array[num7 - 2].Magnitude);
				val = Math.Max(val, VectorS[i].Magnitude);
				val = Math.Max(val, array[i].Magnitude);
				float num17 = VectorS[num7 - 1].Real / val;
				float num18 = VectorS[num7 - 2].Real / val;
				float num19 = array[num7 - 2].Real / val;
				float num20 = VectorS[i].Real / val;
				float num21 = array[i].Real / val;
				float num22 = ((num18 + num17) * (num18 - num17) + num19 * num19) / 2f;
				float num23 = num17 * num19 * (num17 * num19);
				float num24 = 0f;
				if (num22 != 0f || num23 != 0f)
				{
					num24 = (float)Math.Sqrt(num22 * num22 + num23);
					if (num22 < 0f)
					{
						num24 = 0f - num24;
					}
					num24 = num23 / (num22 + num24);
				}
				float da = (num20 + num17) * (num20 - num17) + num24;
				float db = num20 * num21;
				for (int num25 = i; num25 < num7 - 1; num25++)
				{
					Srotg(ref da, ref db, ref c, ref s);
					if (num25 != i)
					{
						ref MathNet.Numerics.Complex32 reference11 = ref array[num25 - 1];
						reference11 = da;
					}
					da = c * VectorS[num25].Real + s * array[num25].Real;
					ref MathNet.Numerics.Complex32 reference12 = ref array[num25];
					reference12 = c * array[num25] - s * VectorS[num25];
					db = s * VectorS[num25 + 1].Real;
					VectorS[num25 + 1] = c * VectorS[num25 + 1];
					if (ComputeVectors)
					{
						Csrot(MatrixVT, matrix2.ColumnCount, num25, num25 + 1, c, s);
					}
					Srotg(ref da, ref db, ref c, ref s);
					VectorS[num25] = da;
					da = c * array[num25].Real + s * VectorS[num25 + 1].Real;
					VectorS[num25 + 1] = (0f - s) * array[num25] + c * VectorS[num25 + 1];
					db = s * array[num25 + 1].Real;
					ref MathNet.Numerics.Complex32 reference13 = ref array[num25 + 1];
					reference13 = c * array[num25 + 1];
					if (ComputeVectors && num25 < matrix2.RowCount)
					{
						Csrot(MatrixU, matrix2.RowCount, num25, num25 + 1, c, s);
					}
				}
				ref MathNet.Numerics.Complex32 reference14 = ref array[num7 - 2];
				reference14 = da;
				num13++;
				break;
			}
			case 4:
				if (VectorS[i].Real < 0f)
				{
					VectorS[i] = -VectorS[i];
					if (ComputeVectors)
					{
						CscalColumn(MatrixVT, matrix2.ColumnCount, i, 0, -1f);
					}
				}
				for (; i != num12 - 1 && !(VectorS[i].Real >= VectorS[i + 1].Real); i++)
				{
					MathNet.Numerics.Complex32 complex = VectorS[i];
					VectorS[i] = VectorS[i + 1];
					VectorS[i + 1] = complex;
					if (ComputeVectors && i < matrix2.ColumnCount)
					{
						Swap(MatrixVT, matrix2.ColumnCount, i, i + 1);
					}
					if (ComputeVectors && i < matrix2.RowCount)
					{
						Swap(MatrixU, matrix2.RowCount, i, i + 1);
					}
				}
				num13 = 0;
				num7--;
				break;
			}
		}
		if (ComputeVectors)
		{
			MatrixVT = MatrixVT.ConjugateTranspose();
		}
		if (matrix2.RowCount < matrix2.ColumnCount)
		{
			num--;
			Vector<MathNet.Numerics.Complex32> vector = matrix2.CreateVector(num);
			for (int l = 0; l < num; l++)
			{
				vector[l] = VectorS[l];
			}
			VectorS = vector;
		}
	}

	private static MathNet.Numerics.Complex32 Csign(MathNet.Numerics.Complex32 z1, MathNet.Numerics.Complex32 z2)
	{
		return z1.Magnitude * (z2 / z2.Magnitude);
	}

	private static void Swap(Matrix<MathNet.Numerics.Complex32> a, int rowCount, int columnA, int columnB)
	{
		for (int i = 0; i < rowCount; i++)
		{
			MathNet.Numerics.Complex32 value = a.At(i, columnA);
			a.At(i, columnA, a.At(i, columnB));
			a.At(i, columnB, value);
		}
	}

	private static void CscalColumn(Matrix<MathNet.Numerics.Complex32> a, int rowCount, int column, int rowStart, MathNet.Numerics.Complex32 z)
	{
		for (int i = rowStart; i < rowCount; i++)
		{
			a.At(i, column, a.At(i, column) * z);
		}
	}

	private static void CscalVector(MathNet.Numerics.Complex32[] a, int start, MathNet.Numerics.Complex32 z)
	{
		for (int i = start; i < a.Length; i++)
		{
			ref MathNet.Numerics.Complex32 reference = ref a[i];
			reference = a[i] * z;
		}
	}

	private static void Srotg(ref float da, ref float db, ref float c, ref float s)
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
		if (num4 == 0f)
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
			if (num < 0f)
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
			if (num3 >= num2 && c != 0f)
			{
				num6 = 1f / c;
			}
		}
		da = num5;
		db = num6;
	}

	private static float Cnrm2Column(Matrix<MathNet.Numerics.Complex32> a, int rowCount, int column, int rowStart)
	{
		float num = 0f;
		for (int i = rowStart; i < rowCount; i++)
		{
			num += a.At(i, column).Magnitude * a.At(i, column).Magnitude;
		}
		return (float)Math.Sqrt(num);
	}

	private static float Cnrm2Vector(MathNet.Numerics.Complex32[] a, int rowStart)
	{
		float num = 0f;
		for (int i = rowStart; i < a.Length; i++)
		{
			num += a[i].Magnitude * a[i].Magnitude;
		}
		return (float)Math.Sqrt(num);
	}

	private static MathNet.Numerics.Complex32 Cdotc(Matrix<MathNet.Numerics.Complex32> a, int rowCount, int columnA, int columnB, int rowStart)
	{
		MathNet.Numerics.Complex32 zero = MathNet.Numerics.Complex32.Zero;
		for (int i = rowStart; i < rowCount; i++)
		{
			zero += a.At(i, columnA).Conjugate() * a.At(i, columnB);
		}
		return zero;
	}

	private static void Csrot(Matrix<MathNet.Numerics.Complex32> a, int rowCount, int columnA, int columnB, float c, float s)
	{
		for (int i = 0; i < rowCount; i++)
		{
			MathNet.Numerics.Complex32 value = c * a.At(i, columnA) + s * a.At(i, columnB);
			MathNet.Numerics.Complex32 value2 = c * a.At(i, columnB) - s * a.At(i, columnA);
			a.At(i, columnB, value2);
			a.At(i, columnA, value);
		}
	}

	public override void Solve(Matrix<MathNet.Numerics.Complex32> input, Matrix<MathNet.Numerics.Complex32> result)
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
		MathNet.Numerics.Complex32[] array = new MathNet.Numerics.Complex32[MatrixVT.ColumnCount];
		for (int i = 0; i < columnCount; i++)
		{
			for (int j = 0; j < MatrixVT.ColumnCount; j++)
			{
				MathNet.Numerics.Complex32 zero = MathNet.Numerics.Complex32.Zero;
				if (j < num)
				{
					for (int k = 0; k < MatrixU.RowCount; k++)
					{
						zero += MatrixU.At(k, j).Conjugate() * input.At(k, i);
					}
					zero /= VectorS[j];
				}
				array[j] = zero;
			}
			for (int l = 0; l < MatrixVT.ColumnCount; l++)
			{
				MathNet.Numerics.Complex32 zero2 = MathNet.Numerics.Complex32.Zero;
				for (int m = 0; m < MatrixVT.ColumnCount; m++)
				{
					zero2 += MatrixVT.At(m, l).Conjugate() * array[m];
				}
				result[l, i] = zero2;
			}
		}
	}

	public override void Solve(Vector<MathNet.Numerics.Complex32> input, Vector<MathNet.Numerics.Complex32> result)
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
		MathNet.Numerics.Complex32[] array = new MathNet.Numerics.Complex32[MatrixVT.ColumnCount];
		for (int i = 0; i < MatrixVT.ColumnCount; i++)
		{
			MathNet.Numerics.Complex32 zero = MathNet.Numerics.Complex32.Zero;
			if (i < num)
			{
				for (int j = 0; j < MatrixU.RowCount; j++)
				{
					zero += MatrixU.At(j, i).Conjugate() * input[j];
				}
				zero /= VectorS[i];
			}
			array[i] = zero;
		}
		for (int k = 0; k < MatrixVT.ColumnCount; k++)
		{
			MathNet.Numerics.Complex32 zero2 = MathNet.Numerics.Complex32.Zero;
			for (int l = 0; l < MatrixVT.ColumnCount; l++)
			{
				zero2 += MatrixVT.At(l, k).Conjugate() * array[l];
			}
			result[k] = zero2;
		}
	}
}
