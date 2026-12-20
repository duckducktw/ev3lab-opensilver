using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using NationalInstruments.Controls.Converters;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

public static class Range
{
	private static readonly IGenericMaker<Func<object, object, IRange>> _rangeMaker = GenericMemberUtility.CreateTypeMaker<object, object, IRange>(new Type[1] { typeof(Range<>) });

	public static Range<TData> Create<TData>(TData minimum, TData maximum)
	{
		return new Range<TData>(minimum, maximum);
	}

	public static IRange Create(object minimum, object maximum)
	{
		minimum.GuardParam("minimum").NotNull();
		Type type = minimum.GetType();
		maximum.GuardParam("maximum").NotNull().Satisfies(CommonExtensions.IsAssignableTo(maximum.GetType(), type), "Minimum and maximum must have the same type.", new object[0]);
		Func<object, object, IRange> func = _rangeMaker.Make(type);
		return func(minimum, maximum);
	}

	public static Range<TData> Create<TData>(TData minimum, TData maximum, IOpComparison<TData> comparer)
	{
		return new Range<TData>(minimum, maximum, comparer);
	}

	public static bool TryCreate<TData>(TData minimum, TData maximum, out Range<TData> range)
	{
		return TryCreate(minimum, maximum, Default<TData>.Comparer, out range);
	}

	public static bool TryCreate<TData>(TData minimum, TData maximum, IOpComparison<TData> comparer, out Range<TData> range)
	{
		bool flag = comparer != null && comparer.Compare(minimum, maximum) <= 0;
		if (flag)
		{
			range = new Range<TData>(minimum, maximum, comparer);
		}
		else
		{
			range = default;
		}
		return flag;
	}
}
[TypeConverter(typeof(RangeConverter))]
public struct Range<TData> : IRange, IFormattable, IEquatable<Range<TData>>
{
	private const string SerializationFormat = "S";

	private const char EscapeChar = '\\';

	private static readonly IGenericMaker<Func<string, IFormatProvider, bool, Pair<bool, TData>>> _parseValueAndConvertMaker = GenericMemberUtility.CreateMethodMaker<string, IFormatProvider, bool, Pair<bool, TData>>(new Expression<Func<Pair<bool, TData>>>[1]
	{
		() => ParseValueAndConvert<double>(null, null, tryParse: false)
	});

	private readonly TData _privateBackingFieldForProperty_Minimum;

	private readonly TData _privateBackingFieldForProperty_Maximum;

	private readonly IOpComparison<TData> _privateBackingFieldForProperty_Comparer;

	public bool IsEmpty
	{
		get
		{
			IOpComparison<TData> comparer = Comparer;
			if (comparer != null)
			{
				return comparer.Compare(Minimum, Maximum) == 0;
			}
			return true;
		}
	}

	public bool IsInfinite
	{
		get
		{
			IOpComparison<TData> comparer = Comparer;
			if (comparer != null)
			{
				if (!comparer.IsInfinite(Minimum))
				{
					return comparer.IsInfinite(Maximum);
				}
				return true;
			}
			return false;
		}
	}

	Type IRange.DataType => typeof(TData);

	private IOpComparison<TData> SafeComparer => Comparer ?? Default<TData>.Comparer;

	public TData Minimum => _privateBackingFieldForProperty_Minimum;

	public TData Maximum => _privateBackingFieldForProperty_Maximum;

	public IOpComparison<TData> Comparer => _privateBackingFieldForProperty_Comparer;

	public bool Contains(TData value)
	{
		IOpComparison<TData> safeComparer = SafeComparer;
		if (safeComparer.Compare(value, Minimum) >= 0)
		{
			return safeComparer.Compare(value, Maximum) <= 0;
		}
		return false;
	}

	public TData Clip(TData value)
	{
		IOpComparison<TData> safeComparer = SafeComparer;
		if (safeComparer.Compare(value, Minimum) < 0)
		{
			return Minimum;
		}
		if (safeComparer.Compare(value, Maximum) > 0)
		{
			return Maximum;
		}
		return value;
	}

	public override string ToString()
	{
		return ToString(null, null);
	}

	public string ToString(string format)
	{
		return ToString(format, null);
	}

	public string ToString(IFormatProvider formatProvider)
	{
		return ToString(null, formatProvider);
	}

	public string ToString(string format, IFormatProvider formatProvider)
	{
		IOpFormat<TData> opFormat = (Comparer as IOpFormat<TData>) ?? Default<TData>.Formatter;
		bool flag = false;
		string text;
		if (format == null)
		{
			text = null;
		}
		else if (!"S".OrdinalEqual(format, ignoreCase: false))
		{
			text = ((format.Length <= 0 || format[0] != '\\') ? format : format.Substring(1));
		}
		else
		{
			text = opFormat.RoundTripFormat;
			flag = true;
		}
		string text2 = opFormat.ToString(Minimum, text, formatProvider);
		string text3 = opFormat.ToString(Maximum, text, formatProvider);
		string[] value = (flag ? new string[3]
		{
			text2,
			text3,
			typeof(TData).ToString()
		} : new string[2] { text2, text3 });
		string listSeparator = ConversionUtility.GetListSeparator(formatProvider);
		return string.Join(listSeparator + " ", value);
	}

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Parse methods are static.")]
	public static Range<TData> Parse(string value)
	{
		return Parse(value, null);
	}

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Parse methods are static.")]
	public static Range<TData> Parse(string value, IFormatProvider formatProvider)
	{
		ParseCore(value, formatProvider, out var range, tryParse: false);
		return range;
	}

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "TryParse methods are static.")]
	public static bool TryParse(string value, out Range<TData> range)
	{
		return TryParse(value, null, out range);
	}

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "TryParse methods are static.")]
	public static bool TryParse(string value, IFormatProvider formatProvider, out Range<TData> range)
	{
		return ParseCore(value, formatProvider, out range, tryParse: true);
	}

	object IRange.GetMinimum()
	{
		return Minimum;
	}

	object IRange.GetMaximum()
	{
		return Maximum;
	}

	private bool EqualsCore(Range<TData> other)
	{
		IOpComparison<TData> opComparison = other.Comparer ?? SafeComparer;
		if (opComparison.Compare(Minimum, other.Minimum) == 0)
		{
			return opComparison.Compare(Maximum, other.Maximum) == 0;
		}
		return false;
	}

	private static bool ParseCore(string value, IFormatProvider formatProvider, out Range<TData> range, bool tryParse)
	{
		Guard<string> guard = value.GuardParam("value").NotNull();
		string[] inputParts = RangeConverter.GetInputParts(value, formatProvider);
		bool flag;
		if (inputParts.Length != 2 && inputParts.Length != 3)
		{
			guard.FormatSatisfies(tryParse, "Input string was not in a correct format.", new object[0]);
			range = default;
			flag = false;
		}
		else
		{
			TData value2 = default;
			TData value3 = default;
			Type type = ((inputParts.Length < 3) ? typeof(TData) : ConversionUtility.GetNamedType(inputParts[2]));
			if ((object)type == null)
			{
				guard.FormatSatisfies(tryParse, "Could not find type named '{0}'.", inputParts[2]);
				flag = false;
			}
			else if ((object)type == typeof(TData))
			{
				IOpFormat<TData> formatter = Default<TData>.Formatter;
				flag = ParseValue(formatter, inputParts[0], formatProvider, out value2, tryParse) && ParseValue(formatter, inputParts[1], formatProvider, out value3, tryParse);
			}
			else
			{
				Func<string, IFormatProvider, bool, Pair<bool, TData>> func = _parseValueAndConvertMaker.Make(type);
				if (func == null)
				{
					guard.FormatSatisfies(tryParse, "Could not convert between declared type '{0}' and target type '{1}'.", type, typeof(TData));
					flag = false;
				}
				else
				{
					Pair<bool, TData> pair = func(inputParts[0], formatProvider, tryParse);
					Pair<bool, TData> pair2 = func(inputParts[1], formatProvider, tryParse);
					value2 = pair.Item2;
					value3 = pair2.Item2;
					flag = pair.Item1 && pair2.Item1;
				}
			}
			range = (flag ? new Range<TData>(value2, value3) : default(Range<TData>));
		}
		return flag;
	}

	private static bool ParseValue<T>(IOpFormat<T> formatter, string input, IFormatProvider formatProvider, out T value, bool tryParse)
	{
		input = input.Trim();
		bool flag = input.OrdinalStartsWith("min");
		if ((flag || input.OrdinalStartsWith("max")) && Default<T>.Descriptor is IOpBounded<T>)
		{
			IOpBounded<T> opBounded = (IOpBounded<T>)Default<T>.Descriptor;
			value = (flag ? opBounded.MinValue : opBounded.MaxValue);
			return true;
		}
		if (tryParse)
		{
			return formatter.TryParse(input, null, formatProvider, out value);
		}
		value = formatter.Parse(input, null, formatProvider);
		return true;
	}

	private static Pair<bool, TData> ParseValueAndConvert<T>(string input, IFormatProvider formatProvider, bool tryParse)
	{
		IOpFormat<T> formatter = Default<T>.Formatter;
		IOpConversion<T, TData> converter = DataTypeDescriptors.GetConverter<T, TData>();
		Pair<bool, TData> result;
		if (converter == null)
		{
			result = default;
		}
		else
		{
			TData result2 = default;
			bool item = ParseValue(formatter, input, formatProvider, out var value, tryParse) && converter.TryConvert(value, out result2) != ConversionResult.LossOfIdentity;
			result = Pair.Create(item, result2);
		}
		input.GuardParam("value").FormatSatisfies(tryParse || result.Item1, "Could not convert between declared type '{0}' and target type '{1}'.", typeof(T), typeof(TData));
		return result;
	}

	public Range(TData minimum, TData maximum, IOpComparison<TData> comparer)
	{
		comparer.GuardParam("comparer").NotNull();
		minimum.GuardParam("minimum").Satisfies(comparer.IsDefined(minimum), "Value of minimum must be defined.", new object[0]).IsInRange(comparer.Compare(minimum, maximum) <= 0, "Value of minimum must be less than or equal to the value of maximum.", new object[0]);
		maximum.GuardParam("maximum").Satisfies(comparer.IsDefined(maximum), "Value of maximum must be defined.", new object[0]);
		_privateBackingFieldForProperty_Minimum = minimum;
		_privateBackingFieldForProperty_Maximum = maximum;
		_privateBackingFieldForProperty_Comparer = comparer;
	}

	public Range(TData minimum, TData maximum)
		: this(minimum, maximum, Default<TData>.Comparer)
	{
	}

	public bool Equals(Range<TData> other)
	{
		return EqualsCore(other);
	}

	public static bool operator ==(Range<TData> left, Range<TData> right)
	{
		return EqualityComparer<Range<TData>>.Default.Equals(left, right);
	}

	public static bool operator !=(Range<TData> left, Range<TData> right)
	{
		return !EqualityComparer<Range<TData>>.Default.Equals(left, right);
	}

	public override bool Equals(object obj)
	{
		if (obj is Range<TData>)
		{
			return Equals((Range<TData>)obj);
		}
		return false;
	}

	public override int GetHashCode()
	{
		int hashCode = EqualityComparer<TData>.Default.GetHashCode(Minimum);
		return ((hashCode << 5) + hashCode) ^ EqualityComparer<TData>.Default.GetHashCode(Maximum);
	}
}
