using System;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics;

[Serializable]
public class Permutation
{
	private readonly int[] _indices;

	public int Dimension => _indices.Length;

	public int this[int idx] => _indices[idx];

	public Permutation(int[] indices)
	{
		if (!CheckForProperPermutation(indices))
		{
			throw new ArgumentException(Resources.PermutationAsIntArrayInvalid, "indices");
		}
		_indices = (int[])indices.Clone();
	}

	public Permutation Inverse()
	{
		int[] array = new int[Dimension];
		for (int i = 0; i < array.Length; i++)
		{
			array[_indices[i]] = i;
		}
		return new Permutation(array);
	}

	public static Permutation FromInversions(int[] inv)
	{
		int[] array = new int[inv.Length];
		for (int i = 0; i < inv.Length; i++)
		{
			array[i] = i;
		}
		for (int num = inv.Length - 1; num >= 0; num--)
		{
			if (array[num] != inv[num])
			{
				int num2 = array[num];
				array[num] = array[inv[num]];
				array[inv[num]] = num2;
			}
		}
		return new Permutation(array);
	}

	public int[] ToInversions()
	{
		int[] array = (int[])_indices.Clone();
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] == i)
			{
				continue;
			}
			int num = -1;
			for (int j = i + 1; j < Dimension; j++)
			{
				if (array[j] == i)
				{
					num = j;
					break;
				}
			}
			int num2 = array[i];
			array[i] = num;
			array[num] = num2;
		}
		return array;
	}

	private static bool CheckForProperPermutation(int[] indices)
	{
		bool[] array = new bool[indices.Length];
		for (int i = 0; i < indices.Length; i++)
		{
			if (indices[i] >= indices.Length || indices[i] < 0)
			{
				return false;
			}
			array[indices[i]] = true;
		}
		for (int j = 0; j < indices.Length; j++)
		{
			if (!array[j])
			{
				return false;
			}
		}
		return true;
	}
}
