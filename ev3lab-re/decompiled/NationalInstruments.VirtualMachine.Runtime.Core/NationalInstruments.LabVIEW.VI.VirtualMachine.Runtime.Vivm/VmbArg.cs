using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.Vivm;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Vmb", Justification = "TODO")]
public struct VmbArg
{
	private long _value;

	private ArgType _argType;

	public ArgType ArgType => _argType;

	public ConditionCode ConditionCodeValue
	{
		get
		{
			if (_argType == ArgType.ConditionCode)
			{
				return (ConditionCode)_value;
			}
			throw new InvalidOperationException("Vivm: can't cast to condition code.");
		}
	}

	public float Float32Value
	{
		get
		{
			if (_argType == ArgType.FloatingPoint32 || _argType == ArgType.FloatingPoint64)
			{
				return (float)BitConverter.Int64BitsToDouble(_value);
			}
			throw new InvalidOperationException("Vivm: can't cast int to double.");
		}
	}

	public double Float64Value
	{
		get
		{
			if (_argType == ArgType.FloatingPoint64)
			{
				return BitConverter.Int64BitsToDouble(_value);
			}
			throw new InvalidOperationException("Vivm: can't cast int to double.");
		}
	}

	public int IntegerValue
	{
		get
		{
			if (_argType != ArgType.FloatingPoint64 && _argType != ArgType.FloatingPoint32)
			{
				return (int)_value;
			}
			throw new InvalidOperationException("Vivm: value is not an int.");
		}
	}

	public VmbArg(ConditionCode value)
		: this((int)value, ArgType.ConditionCode)
	{
	}

	public VmbArg(int value)
		: this(value, ArgType.Integer)
	{
	}

	public VmbArg(float value)
	{
		_argType = ArgType.FloatingPoint32;
		_value = BitConverter.DoubleToInt64Bits(value);
	}

	public VmbArg(double value)
	{
		_argType = ArgType.FloatingPoint64;
		_value = BitConverter.DoubleToInt64Bits(value);
	}

	public VmbArg(long value, ArgType type)
	{
		_value = value;
		_argType = type;
	}
}
