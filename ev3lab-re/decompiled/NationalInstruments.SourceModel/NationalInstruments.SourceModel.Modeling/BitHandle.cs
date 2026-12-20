using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace NationalInstruments.SourceModel.Modeling;

public struct BitHandle
{
	private static readonly Dictionary<Type, int> _bitCount = new Dictionary<Type, int>();

	private static readonly Dictionary<Type, Dictionary<object, int>> _bitData = new Dictionary<Type, Dictionary<object, int>>();

	private static readonly Dictionary<Type, Dictionary<string, BitHandle>> _bitNames = new Dictionary<Type, Dictionary<string, BitHandle>>();

	private int _bitId;

	private Type _objectType;

	public Type ObjectType
	{
		get
		{
			return _objectType;
		}
		set
		{
			_objectType = value;
		}
	}

	public int BitId
	{
		get
		{
			return _bitId;
		}
		set
		{
			_bitId = value;
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM007:DoNotThrowExceptionsDirectly", Justification = "TODO")]
	public static BitHandle RegisterBit(string bitName, Type classType)
	{
		if (!Enumerable.Contains(_bitCount.Keys, classType))
		{
			_bitCount.Add(classType, 0);
		}
		if (!Enumerable.Contains(_bitNames.Keys, classType))
		{
			_bitNames.Add(classType, new Dictionary<string, BitHandle>());
		}
		BitHandle bitHandle = new BitHandle
		{
			BitId = _bitCount[classType],
			ObjectType = classType
		};
		if (bitHandle.BitId == int.MaxValue)
		{
			throw new OverflowException("Overflowed integer variable in registering bits on an Element-derived class");
		}
		_bitCount[classType]++;
		_bitNames[classType].Add(bitName, bitHandle);
		return bitHandle;
	}

	public static bool GetBit(object value, BitHandle handle)
	{
		return GetBit(value, handle, value.GetType());
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM007:DoNotThrowExceptionsDirectly", Justification = "TODO")]
	private static bool GetBit(object obj, BitHandle handle, Type asType)
	{
		if (Enumerable.Contains(_bitNames.Keys, asType) && _bitNames[asType].Values.Contains(handle))
		{
			if (!Enumerable.Contains(_bitData.Keys, asType) || !Enumerable.Contains(_bitData[asType].Keys, obj))
			{
				return false;
			}
			return (_bitData[asType][obj] & (1 << handle.BitId)) != 0;
		}
		if ((object)asType.BaseType != null)
		{
			return GetBit(obj, handle, asType.BaseType);
		}
		throw new InvalidOperationException("Bit not registered");
	}

	public static void SetBit(object value, BitHandle handle, bool bitValue)
	{
		SetBit(value, handle, bitValue, value.GetType());
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM007:DoNotThrowExceptionsDirectly", Justification = "TODO")]
	private static void SetBit(object obj, BitHandle handle, bool bitValue, Type asType)
	{
		if (Enumerable.Contains(_bitNames.Keys, asType) && _bitNames[asType].Values.Contains(handle))
		{
			if (!Enumerable.Contains(_bitData.Keys, asType))
			{
				_bitData.Add(asType, new Dictionary<object, int>());
			}
			if (!Enumerable.Contains(_bitData[asType].Keys, obj))
			{
				_bitData[asType].Add(obj, 0);
			}
			_bitData[asType][obj] = (bitValue ? (_bitData[asType][obj] | (1 << handle.BitId)) : (_bitData[asType][obj] & ~(1 << handle.BitId)));
		}
		else
		{
			if ((object)asType.BaseType == null)
			{
				throw new InvalidOperationException("Bit not registered");
			}
			SetBit(obj, handle, bitValue, asType.BaseType);
		}
	}

	public static bool operator ==(BitHandle left, BitHandle right)
	{
		if (left._bitId == right._bitId)
		{
			return (object)left._objectType == right._objectType;
		}
		return false;
	}

	public static bool operator !=(BitHandle left, BitHandle right)
	{
		return !(left == right);
	}

	public override bool Equals(object obj)
	{
		return base.Equals(obj);
	}

	public override int GetHashCode()
	{
		return _bitId;
	}
}
