using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.ArrayUtilities;

public static class Rotate1DArray
{
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "dest", Justification = "TODO")]
	public static void RotateArrayPrimitiveTypes(Array sourceArray, Array destArray, int rotateAmount)
	{
		if (sourceArray == destArray)
		{
			throw new ArgumentException("RotateArrayPrimitiveTypes does not work when output is inplaced to input");
		}
		int length = sourceArray.GetLength(0);
		if (length > destArray.GetLength(0))
		{
			throw new ArgumentException("RotateArrayPrimitiveTypes:destArray array does not have sufficient space to store rotated source");
		}
		if (length != 0)
		{
			rotateAmount %= length;
			if (rotateAmount == 0 || length == 1)
			{
				Array.Copy(sourceArray, 0, destArray, 0, length);
			}
			else if (rotateAmount > 0)
			{
				int num = length - rotateAmount;
				Array.Copy(sourceArray, 0, destArray, rotateAmount, num);
				Array.Copy(sourceArray, num, destArray, 0, rotateAmount);
			}
			else
			{
				rotateAmount = -rotateAmount;
				int num2 = length - rotateAmount;
				Array.Copy(sourceArray, 0, destArray, num2, rotateAmount);
				Array.Copy(sourceArray, rotateAmount, destArray, 0, num2);
			}
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "dest", Justification = "TODO")]
	public static void RotateArray<T>(T[] sourceArray, T[] destArray, int rotateAmount) where T : struct
	{
		int length = sourceArray.GetLength(0);
		if (length != 0)
		{
			if (length > destArray.GetLength(0))
			{
				throw new ArgumentException("output array size does not match");
			}
			rotateAmount %= length;
			if (rotateAmount == 0 || length == 1)
			{
				sourceArray.ArrayCopyN(0, destArray, 0, length);
			}
			else if (rotateAmount > 0)
			{
				int num = length - rotateAmount;
				sourceArray.ArrayCopyN(0, destArray, rotateAmount, num);
				sourceArray.ArrayCopyN(num, destArray, 0, rotateAmount);
			}
			else
			{
				rotateAmount = -rotateAmount;
				int num2 = length - rotateAmount;
				sourceArray.ArrayCopyN(0, destArray, num2, rotateAmount);
				sourceArray.ArrayCopyN(rotateAmount, destArray, 0, num2);
			}
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Idx", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Inplace", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Elts", Justification = "TODO")]
	public static void RotateArrayInplace<T>(int rotateAmount, int totalArrayElts, T[] ar, int startIdx) where T : struct
	{
		if (totalArrayElts <= 1)
		{
			return;
		}
		rotateAmount %= totalArrayElts;
		if (rotateAmount == 0)
		{
			return;
		}
		int num;
		if (rotateAmount > 0)
		{
			num = 1;
		}
		else
		{
			rotateAmount = -rotateAmount;
			num = -1;
		}
		int num2 = totalArrayElts - rotateAmount;
		T[] array = new T[Math.Min(rotateAmount, 1024)];
		if (rotateAmount <= 1024)
		{
			if (num < 0)
			{
				ar.ArrayCopyN(startIdx, array, 0, rotateAmount);
				ar.ArrayCopyN(startIdx + rotateAmount, ar, startIdx, num2);
				array.ArrayCopyN(0, ar, startIdx + num2, rotateAmount);
			}
			else
			{
				ar.ArrayCopyN(startIdx + num2, array, 0, rotateAmount);
				ar.ArrayCopyN(startIdx, ar, startIdx + rotateAmount, num2);
				array.ArrayCopyN(0, ar, startIdx, rotateAmount);
			}
			return;
		}
		int num3 = num2 % rotateAmount;
		if (num < 0)
		{
			Swap(ar, startIdx, startIdx + rotateAmount, num2);
			if (num3 != 0)
			{
				RotateArrayInplace(num3, rotateAmount, ar, startIdx + num2);
			}
		}
		else
		{
			SwapRev(ar, startIdx, startIdx + rotateAmount, num2);
			if (num3 != 0)
			{
				RotateArrayInplace(rotateAmount - num3, rotateAmount, ar, startIdx);
			}
		}
	}

	private static void ArrayCopyN<T>(this T[] source, int sourceIdx, T[] destArray, int destIdx, int numElts) where T : struct
	{
		bool flag = false;
		if (destArray == source && sourceIdx < destIdx && sourceIdx + numElts > destIdx)
		{
			flag = true;
		}
		if (!flag)
		{
			for (int i = 0; i < numElts; i++)
			{
				destArray[destIdx++] = source[sourceIdx++];
			}
			return;
		}
		int num = sourceIdx + numElts - 1;
		int num2 = destIdx + numElts - 1;
		for (int j = 0; j < numElts; j++)
		{
			destArray[num2--] = source[num--];
		}
	}

	private static void Swap<T>(T[] a, int starIdx, int destIdx, int numElts) where T : struct
	{
		for (int i = 0; i < numElts; i++)
		{
			T val = a[starIdx + i];
			a[starIdx + i] = a[destIdx + i];
			a[destIdx + i] = val;
		}
	}

	private static void SwapRev<T>(T[] s, int startIndex, int destIndex, int n) where T : struct
	{
		int num = 0;
		int num2 = startIndex + n - 1;
		int num3 = destIndex + n - 1;
		while (num < n)
		{
			T val = s[num2];
			s[num2] = s[num3];
			s.SetValue(val, num3);
			num++;
			num2--;
			num3--;
		}
	}
}
