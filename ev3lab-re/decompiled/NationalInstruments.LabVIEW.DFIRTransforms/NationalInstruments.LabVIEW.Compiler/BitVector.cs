using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;

namespace NationalInstruments.LabVIEW.Compiler;

public class BitVector : IEquatable<BitVector>
{
	private const int NumberOfBitsPerElement = 32;

	private List<uint> _bits;

	public bool this[int bitIndex]
	{
		get
		{
			bitIndex.Verify(bitIndex >= 0, ExceptionGenerator.ArgumentOutOfRange, "bitIndex");
			int num = bitIndex / 32;
			if (num < _bits.Count)
			{
				uint num2 = (uint)(1 << bitIndex % 32);
				return (_bits[num] & num2) != 0;
			}
			return false;
		}
		set
		{
			if (value)
			{
				SetOneBit(bitIndex);
			}
			else
			{
				ClearOneBit(bitIndex);
			}
		}
	}

	public bool IsEmpty => !_bits.Any((uint b) => b != 0);

	public BitVector()
	{
		_bits = new List<uint>();
	}

	public BitVector(int bitIndex)
		: this()
	{
		SetOneBit(bitIndex);
	}

	public BitVector(BitVector source)
		: this()
	{
		Copy(source);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "rhs", Justification = "TODO")]
	public static bool operator ==(BitVector lhs, BitVector rhs)
	{
		if ((object)lhs == null)
		{
			if ((object)rhs == null)
			{
				return true;
			}
			return false;
		}
		return lhs.Equals(rhs);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "rhs", Justification = "TODO")]
	public static bool operator !=(BitVector lhs, BitVector rhs)
	{
		return !(lhs == rhs);
	}

	[SuppressMessage("Microsoft.Usage", "CA2225:OperatorOverloadsHaveNamedAlternates", Justification = "TODO:Thisshouldbelookedatagain")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "rhs", Justification = "TODO")]
	public static BitVector operator |(BitVector lhs, BitVector rhs)
	{
		lhs.VerifyArgumentIsNotNull("lhs");
		rhs.VerifyArgumentIsNotNull("rhs");
		BitVector bitVector = new BitVector(lhs);
		if (bitVector._bits.Count < rhs._bits.Count)
		{
			bitVector.ResizeBitsList(rhs._bits.Count);
		}
		for (int i = 0; i < rhs._bits.Count; i++)
		{
			bitVector._bits[i] |= rhs._bits[i];
		}
		return bitVector;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "rhs", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA2225:OperatorOverloadsHaveNamedAlternates", Justification = "TODO:Thisshouldbelookedatagain")]
	public static BitVector operator &(BitVector lhs, BitVector rhs)
	{
		lhs.VerifyArgumentIsNotNull("lhs");
		rhs.VerifyArgumentIsNotNull("rhs");
		int num = Math.Min(lhs._bits.Count, rhs._bits.Count);
		BitVector bitVector = new BitVector();
		for (int i = 0; i < num; i++)
		{
			bitVector._bits.Add(lhs._bits[i] & rhs._bits[i]);
		}
		return bitVector;
	}

	public void ClearOneBit(int bitIndex)
	{
		bitIndex.Verify(bitIndex >= 0, ExceptionGenerator.ArgumentOutOfRange, "bitIndex");
		int num = bitIndex / 32;
		if (num < _bits.Count)
		{
			uint num2 = (uint)(~(1 << bitIndex % 32));
			_bits[num] &= num2;
		}
	}

	public void Copy(BitVector source)
	{
		source.VerifyArgumentIsNotNull("source");
		ResizeBitsList(source._bits.Count);
		for (int i = 0; i < source._bits.Count; i++)
		{
			_bits[i] = source._bits[i];
		}
	}

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (!(obj is BitVector other))
		{
			return false;
		}
		return Equals(other);
	}

	public bool Equals(BitVector other)
	{
		if ((object)other == null)
		{
			return false;
		}
		int count = _bits.Count;
		int count2 = other._bits.Count;
		int num = Math.Min(count, count2);
		for (int i = num; i < count; i++)
		{
			if (_bits[i] != 0)
			{
				return false;
			}
		}
		for (int j = num; j < count2; j++)
		{
			if (other._bits[j] != 0)
			{
				return false;
			}
		}
		for (int k = 0; k < num; k++)
		{
			if (_bits[k] != other._bits[k])
			{
				return false;
			}
		}
		return true;
	}

	public override int GetHashCode()
	{
		return _bits.Aggregate(0, (int x, uint y) => (int)(x ^ y));
	}

	public BitVector Invert(int numberOfBits)
	{
		numberOfBits.Verify(numberOfBits >= 0, ExceptionGenerator.ArgumentOutOfRange, "numberOfBits");
		BitVector bitVector = new BitVector(this);
		int num = (numberOfBits + 32 - 1) / 32;
		bitVector.ResizeBitsList(num);
		int num2 = numberOfBits / 32;
		for (int i = 0; i < num2; i++)
		{
			bitVector._bits[i] = ~bitVector._bits[i];
		}
		if (num != num2)
		{
			int num3 = numberOfBits % 32;
			bitVector._bits[num2] = ~bitVector._bits[num2] & (uint)((1 << num3) - 1);
		}
		return bitVector;
	}

	public void MakeEmpty()
	{
		_bits.Clear();
	}

	private void ResizeBitsList(int count)
	{
		count.Verify(count >= 0, ExceptionGenerator.ArgumentOutOfRange, "count");
		int count2 = _bits.Count;
		for (int i = count2; i < count; i++)
		{
			_bits.Add(0u);
		}
		for (int j = count; j < count2; j++)
		{
			_bits.RemoveAt(_bits.Count - 1);
		}
	}

	public void SetOneBit(int bitIndex)
	{
		bitIndex.Verify(bitIndex >= 0, ExceptionGenerator.ArgumentOutOfRange, "bitIndex");
		int num = bitIndex / 32;
		uint num2 = (uint)(1 << bitIndex % 32);
		if (_bits.Count <= num)
		{
			ResizeBitsList(num + 1);
		}
		_bits[num] |= num2;
	}

	public void SetOnlyOneBit(int bitIndex)
	{
		for (int i = 0; i < _bits.Count; i++)
		{
			_bits[i] = 0u;
		}
		SetOneBit(bitIndex);
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (uint bit in _bits)
		{
			uint num = bit;
			for (int i = 0; i < 32; i++)
			{
				if ((num & 1) == 0)
				{
					stringBuilder.Append("0");
				}
				else
				{
					stringBuilder.Append("1");
				}
				num >>= 1;
			}
		}
		return stringBuilder.ToString();
	}
}
