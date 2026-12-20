using System;
using System.Collections.Generic;
using NationalInstruments.Restricted;

namespace NationalInstruments.Data;

public struct TraitScope : IEquatable<TraitScope>
{
	private const int StreamLength = -2;

	private const int StreamIndex = -1;

	private const int BufferLength = -1;

	private const int BufferIndex = 0;

	private const int EmptyLength = 0;

	public static readonly TraitScope StreamScope = new TraitScope(-1, -2, null);

	public static readonly TraitScope BufferScope = new TraitScope(0, -1, null);

	private readonly int _index;

	private readonly int _length;

	public bool IsStreamScope => _length == -2;

	public bool IsBufferScope => _length == -1;

	public bool IsEmptyScope => _length == 0;

	public int? StartIndex
	{
		get
		{
			if (_index >= 0)
			{
				return _index;
			}
			return null;
		}
	}

	public int? Length
	{
		get
		{
			if (_length >= 0)
			{
				return _length;
			}
			return null;
		}
	}

	public int? EndIndex
	{
		get
		{
			if (_length > 0)
			{
				return StartIndex + Length - 1;
			}
			return null;
		}
	}

	public bool Equals(TraitScope other)
	{
		return EqualsCore(other);
	}

	public static bool operator ==(TraitScope left, TraitScope right)
	{
		return EqualityComparer<TraitScope>.Default.Equals(left, right);
	}

	public static bool operator !=(TraitScope left, TraitScope right)
	{
		return !EqualityComparer<TraitScope>.Default.Equals(left, right);
	}

	public override bool Equals(object obj)
	{
		if (obj is TraitScope)
		{
			return Equals((TraitScope)obj);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return GetHashCodeCore();
	}

	public TraitScope(int sampleIndex)
		: this(sampleIndex, 1, "sampleIndex")
	{
	}

	public TraitScope(int startIndex, int length)
		: this(startIndex, length, "startIndex")
	{
	}

	public override string ToString()
	{
		return (_length switch
		{
			-2 => "[Stream]", 
			-1 => "[Buffer]", 
			0 => "|{0}", 
			1 => "[{0}]", 
			_ => "[{0}–{1}]", 
		}).FormatWithCurrentCulture(StartIndex, EndIndex);
	}

	public static TraitScope Intersect(TraitScope left, TraitScope right)
	{
		if (left.IsStreamScope)
		{
			return right;
		}
		if (right.IsStreamScope)
		{
			return left;
		}
		if (left.IsBufferScope)
		{
			return right;
		}
		if (right.IsBufferScope)
		{
			return left;
		}
		return (left._index >= right._index) ? IntersectRangeScopes(left, right) : IntersectRangeScopes(right, left);
	}

	public bool Contains(int sampleIndex)
	{
		int num = ((_index >= 0) ? _index : 0);
		int num2 = ((_length < 0) ? int.MaxValue : _length);
		if (sampleIndex >= num)
		{
			return sampleIndex - num < num2;
		}
		return false;
	}

	public bool Contains(TraitScope scope)
	{
		int num = scope._index - _index;
		int num2 = ((_length < 0) ? int.MaxValue : (_length - num));
		int num3 = ((scope._length < 0) ? int.MaxValue : scope._length);
		if (num >= 0)
		{
			return num3 <= num2;
		}
		return false;
	}

	public bool Overlaps(TraitScope scope)
	{
		if (_length >= 0 && scope._length >= 0 && !Equals(scope) && !Contains(scope._index))
		{
			return scope.Contains(_index);
		}
		return true;
	}

	public static bool Compare(TraitScope left, TraitScope right, ScopeComparison scopeComparison)
	{
		scopeComparison.GuardParam("scopeComparison").EnumIsDefined();
		return scopeComparison switch
		{
			ScopeComparison.Overlaps => left.Overlaps(right), 
			ScopeComparison.Contains => left.Contains(right), 
			ScopeComparison.ContainedBy => right.Contains(left), 
			_ => left.Equals(right), 
		};
	}

	private TraitScope(int index, int length, string indexName)
	{
		if (!object.ReferenceEquals(indexName, null))
		{
			index.GuardParam(indexName).NonNegative();
			length.GuardParam("length").NonNegative();
		}
		_index = index;
		_length = length;
	}

	private static TraitScope IntersectRangeScopes(TraitScope earlier, TraitScope later)
	{
		int num = earlier._index - later._index;
		int num2 = Math.Min(earlier._length, later._length - num);
		return (num2 < 0) ? default(TraitScope) : new TraitScope(earlier._index, num2);
	}

	private bool EqualsCore(TraitScope other)
	{
		if (other._index == _index)
		{
			return other._length == _length;
		}
		return false;
	}

	private int GetHashCodeCore()
	{
		int index = _index;
		int hashCode = index.GetHashCode();
		int num = (hashCode << 5) + hashCode;
		int length = _length;
		return num ^ length.GetHashCode();
	}
}
