using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.SourceModel.Modeling;

public class DataRange
{
	public object HighValue { get; private set; }

	public object LowValue { get; private set; }

	public IDataType DataType
	{
		get
		{
			if (LowValue != null)
			{
				return LowValue.GetDataType();
			}
			if (HighValue != null)
			{
				return HighValue.GetDataType();
			}
			return null;
		}
	}

	public bool IsSingleValue => LowValue == HighValue;

	public bool IsRange => LowValue != HighValue;

	public bool IsBoundedRange
	{
		get
		{
			if (IsRange && !IsRangeToNegativeInfinity)
			{
				return !IsRangeToPositiveInfinity;
			}
			return false;
		}
	}

	public bool IsRangeToPositiveInfinity
	{
		get
		{
			if (IsRange)
			{
				return HighValue == null;
			}
			return false;
		}
	}

	public bool IsRangeToNegativeInfinity
	{
		get
		{
			if (IsRange)
			{
				return LowValue == null;
			}
			return false;
		}
	}

	private DataRange(object lowValue, object highValue)
	{
		Verifier.Verify(highValue != null || lowValue != null, ExceptionGenerator.Argument, "Both values are null");
		if (highValue != null && lowValue != null)
		{
			Verifier.Verify(highValue.GetDataType() == lowValue.GetDataType(), ExceptionGenerator.Argument, "Argument types do not match");
		}
		HighValue = highValue;
		LowValue = lowValue;
	}

	public override string ToString()
	{
		if (IsSingleValue)
		{
			return DataString(LowValue);
		}
		if (IsBoundedRange)
		{
			return DataString(LowValue) + ".." + DataString(HighValue);
		}
		if (IsRangeToNegativeInfinity)
		{
			return ".." + DataString(HighValue);
		}
		if (IsRangeToPositiveInfinity)
		{
			return DataString(LowValue) + "..";
		}
		return base.ToString();
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private string DataString(object data)
	{
		if (data is string)
		{
			return '"' + data.ToString() + '"';
		}
		return data.ToString();
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public override bool Equals(object obj)
	{
		if (obj is DataRange)
		{
			return Equals((DataRange)obj);
		}
		return false;
	}

	public bool Equals(DataRange other)
	{
		if (other == null)
		{
			return false;
		}
		if (DataEqual(HighValue, other.HighValue))
		{
			return DataEqual(LowValue, other.LowValue);
		}
		return false;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private bool DataEqual(object one, object two)
	{
		if (one == null && two == null)
		{
			return true;
		}
		if (one != null && two != null)
		{
			return one.Equals(two);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public static bool operator ==(DataRange left, DataRange right)
	{
		if (object.ReferenceEquals(left, right))
		{
			return true;
		}
		return left?.Equals(right) ?? ((object)right == null);
	}

	public static bool operator !=(DataRange left, DataRange right)
	{
		return !(left == right);
	}

	public static DataRange CreateSingleValueRange(object value)
	{
		value.VerifyArgumentIsNotNull("value");
		return new DataRange(value, value);
	}

	public static DataRange CreateBoundedRange(object lowValue, object highValue)
	{
		highValue.VerifyArgumentIsNotNull("highValue");
		lowValue.VerifyArgumentIsNotNull("lowValue");
		return new DataRange(lowValue, highValue);
	}

	public static DataRange CreatePositivelyUnboundedRange(object lowValue)
	{
		lowValue.VerifyArgumentIsNotNull("lowValue");
		return new DataRange(lowValue, null);
	}

	public static DataRange CreateNegativelyUnboundedRange(object highValue)
	{
		highValue.VerifyArgumentIsNotNull("highValue");
		return new DataRange(null, highValue);
	}

	public static DataRange ConvertDataRange(DataRange oldDataRange, IDataType targetType)
	{
		if (oldDataRange.IsRangeToNegativeInfinity)
		{
			object obj = ConvertValue(oldDataRange.HighValue, targetType);
			if (obj != null)
			{
				return CreateNegativelyUnboundedRange(obj);
			}
		}
		else if (oldDataRange.IsRangeToPositiveInfinity)
		{
			object obj2 = ConvertValue(oldDataRange.LowValue, targetType);
			if (obj2 != null)
			{
				return CreatePositivelyUnboundedRange(obj2);
			}
		}
		else if (oldDataRange.IsSingleValue)
		{
			object obj3 = ConvertValue(oldDataRange.LowValue, targetType);
			if (obj3 != null)
			{
				return CreateSingleValueRange(obj3);
			}
		}
		else
		{
			object obj4 = ConvertValue(oldDataRange.LowValue, targetType);
			object obj5 = ConvertValue(oldDataRange.HighValue, targetType);
			if (obj4 != null && obj5 != null)
			{
				return CreateBoundedRange(obj4, obj5);
			}
		}
		return null;
	}

	public static object ConvertValue(object dataToConvert, IDataType targetType)
	{
		if (dataToConvert == null)
		{
			return null;
		}
		IDataType dataType = dataToConvert.GetDataType();
		if (dataType == targetType)
		{
			return dataToConvert;
		}
		bool flag = dataType.IsInteger();
		bool flag2 = dataType == BuiltinDataType.String;
		bool flag3 = dataType == BuiltinDataType.Boolean;
		bool flag4 = targetType.IsInteger();
		bool flag5 = targetType == BuiltinDataType.String;
		bool flag6 = targetType == BuiltinDataType.Boolean;
		if ((!flag3 && !flag && !flag2) || (!flag6 && !flag4 && !flag5))
		{
			return null;
		}
		object obj = null;
		if (flag)
		{
			if (flag5)
			{
				obj = ((IConvertible)dataToConvert).ToString(CultureInfo.InvariantCulture);
			}
			else if (flag6)
			{
				object obj2 = NonPinningIntegerConvert(BuiltinDataType.Int32, dataToConvert);
				if (obj2 != null)
				{
					if ((int)obj2 == 0)
					{
						obj = false;
					}
					else if ((int)obj2 == 1)
					{
						obj = true;
					}
				}
			}
			else
			{
				obj = NonPinningIntegerConvert(targetType, dataToConvert);
			}
		}
		else if (flag3)
		{
			bool flag7 = (bool)dataToConvert;
			if (flag5)
			{
				return flag7.ToString(CultureInfo.InvariantCulture);
			}
			obj = NonPinningIntegerConvert(targetType, flag7 ? 1 : 0);
		}
		else
		{
			string text = (string)dataToConvert;
			if (flag6)
			{
				if (bool.TryParse(text, out var result))
				{
					obj = result;
				}
			}
			else
			{
				try
				{
					obj = targetType.ParseNumber(text);
				}
				catch (FormatException)
				{
				}
				catch (OverflowException)
				{
				}
			}
		}
		if (obj == null)
		{
			return null;
		}
		return obj;
	}

	private static object NonPinningIntegerConvert(IDataType targetType, object p)
	{
		try
		{
			switch (targetType.TypeCode)
			{
			case TypeCode.Byte:
				return Convert.ToByte(p, CultureInfo.InvariantCulture);
			case TypeCode.UInt16:
				return Convert.ToUInt16(p, CultureInfo.InvariantCulture);
			case TypeCode.UInt32:
				return Convert.ToUInt32(p, CultureInfo.InvariantCulture);
			case TypeCode.UInt64:
				return Convert.ToUInt64(p, CultureInfo.InvariantCulture);
			case TypeCode.SByte:
				return Convert.ToSByte(p, CultureInfo.InvariantCulture);
			case TypeCode.Int16:
				return Convert.ToInt16(p, CultureInfo.InvariantCulture);
			case TypeCode.Int32:
				return Convert.ToInt32(p, CultureInfo.InvariantCulture);
			case TypeCode.Int64:
				return Convert.ToInt64(p, CultureInfo.InvariantCulture);
			}
		}
		catch (OverflowException)
		{
		}
		return null;
	}
}
