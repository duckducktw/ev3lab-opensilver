using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

public sealed class ArrayElementIndex : IEquatable<ArrayElementIndex>
{
	private readonly ReadOnlyCollection<int> _privateBackingFieldForProperty_IndexData;

	[SuppressMessage("Microsoft.Security", "CA2104:DoNotDeclareReadOnlyMutableReferenceTypes", Justification = "Type is immutable.")]
	public static readonly ArrayElementIndex Empty = new ArrayElementIndex(Default<int>.EmptyArray);

	private readonly int[] _rawIndices;

	private string _toString;

	private int? _hashcode;

	public ReadOnlyCollection<int> IndexData => _privateBackingFieldForProperty_IndexData;

	public int Rank => _rawIndices.Length;

	public bool IsEmpty => Rank == 0;

	private ArrayElementIndex(ReadOnlyCollection<int> indexData)
	{
		_privateBackingFieldForProperty_IndexData = indexData;
	}

	public bool Equals(ArrayElementIndex other)
	{
		if (!object.ReferenceEquals(other, null))
		{
			return EqualsCore(other);
		}
		return false;
	}

	public static bool operator ==(ArrayElementIndex left, ArrayElementIndex right)
	{
		return EqualityComparer<ArrayElementIndex>.Default.Equals(left, right);
	}

	public static bool operator !=(ArrayElementIndex left, ArrayElementIndex right)
	{
		return !EqualityComparer<ArrayElementIndex>.Default.Equals(left, right);
	}

	public sealed override bool Equals(object obj)
	{
		return Equals(obj as ArrayElementIndex);
	}

	public sealed override int GetHashCode()
	{
		return GetHashCodeCore();
	}

	public ArrayElementIndex(IEnumerable<int> indexData)
		: this(GetIndices(indexData))
	{
	}

	private ArrayElementIndex(int[] rawIndices)
		: this(Array.AsReadOnly(rawIndices))
	{
		_rawIndices = rawIndices;
	}

	public override string ToString()
	{
		if (_toString == null)
		{
			string[] value = _rawIndices.Select((int i) => i.ToString(CultureInfo.CurrentCulture)).ToArray();
			_toString = "[" + string.Join(",", value) + "]";
		}
		return _toString;
	}

	public object GetArrayValue(Array array)
	{
		array.GuardParam("array").NotNull();
		this.GuardValue("this").Satisfies(!IsEmpty, "Cannot get array value with empty index.", new object[0]);
		return GetArrayValueInternal(array);
	}

	public void SetArrayValue(Array array, object elementValue)
	{
		array.GuardParam("array").NotNull();
		this.GuardValue("this").Satisfies(!IsEmpty, "Cannot set array value with empty index.", new object[0]);
		SetArrayValueInternal(array, elementValue);
	}

	public static ArrayElementIndex GetFirstIndex(Array array)
	{
		array.GuardParam("array").NotNull();
		int[] rawIndices = Enumerable.Repeat(0, array.Rank).ToArray();
		return new ArrayElementIndex(rawIndices);
	}

	public static ArrayElementIndex GetLastIndex(Array array)
	{
		array.GuardParam("array").NotNull();
		int[] rawIndices = (from i in Enumerable.Range(0, array.Rank)
			select array.GetLength(i) - 1).ToArray();
		return new ArrayElementIndex(rawIndices);
	}

	public static IEnumerable<ArrayElementIndex> EnumerateIndexBlock(ArrayElementIndex start, ArrayElementIndex end)
	{
		start.GuardParam("start").NotNull().Satisfies(!start.IsEmpty, "Cannot enumerate an emtpy index.", new object[0]);
		end.GuardParam("end").NotNull().Satisfies(end.Rank == start.Rank, "End index Rank ({0}) must be equal start index Rank ({1}).", end.Rank, start.Rank)
			.Satisfies(Enumerable.Range(0, start.Rank).All((int i) => start._rawIndices[i] <= end._rawIndices[i]), "End index ({0}) must be greater than or equal to start index ({1}).", end, start);
		return start.EnumerateIndexBlockInternal(end);
	}

	internal object GetArrayValueInternal(Array array)
	{
		return array.GetValue(_rawIndices);
	}

	internal void SetArrayValueInternal(Array array, object elementValue)
	{
		array.SetValue(elementValue, _rawIndices);
	}

	internal object GetDataForIndexInternal(Array array, IValueProvider valueProvider)
	{
		return IsIndexInArrayInternal(array) ? GetArrayValueInternal(array) : valueProvider.GetValueInstance();
	}

	internal bool IsIndexInArrayInternal(Array array)
	{
		if (IsEmpty || array == null || IndexData.Count != array.Rank)
		{
			return false;
		}
		return Enumerable.Range(0, array.Rank).All((int i) => IndexData[i] < array.GetLength(i));
	}

	internal IEnumerable<ArrayElementIndex> EnumerateIndexBlockInternal(ArrayElementIndex end)
	{
		int[] indices = _rawIndices.ToArray();
		bool carry = false;
		while (!carry)
		{
			yield return new ArrayElementIndex(indices.AsEnumerable());
			carry = true;
			int num = indices.Length;
			while (carry && num > 0)
			{
				int num2 = num - 1;
				int num3 = 1 + indices[num2];
				int num4 = end._rawIndices[num2];
				if (num3 <= num4)
				{
					carry = false;
				}
				else
				{
					num3 = _rawIndices[num2];
				}
				indices[num2] = num3;
				num--;
			}
		}
	}

	private static int[] GetIndices(IEnumerable<int> indexData)
	{
		indexData.GuardParam("indexData").NotNull().NotEmpty();
		return indexData.ToArray();
	}

	private bool EqualsCore(ArrayElementIndex other)
	{
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		if (GetHashCode() == other.GetHashCode())
		{
			return Enumerable.SequenceEqual(_rawIndices, other._rawIndices);
		}
		return false;
	}

	private int GetHashCodeCore()
	{
		if (!_hashcode.HasValue)
		{
			int hashCode = _rawIndices.FirstOrDefault().GetHashCode();
			_hashcode = _rawIndices.Skip(1).Aggregate(hashCode, (int hash, int index) => ((hash << 5) + hash) ^ index.GetHashCode());
		}
		return _hashcode.Value;
	}
}
