using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using NationalInstruments.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments;

public sealed class EngineeringFormatInfo : IFormatProvider, ICustomFormatter, ICloneable, ISerializable
{
	private class FormatDescriptor
	{
		private const string GroupFormat = "Format";

		private const string GroupDecimalPlaces = "DecimalPlaces";

		private const string GroupLiteral = "Literal";

		private const int DefaultDecimalPlaces = 3;

		private double _value;

		private double _base;

		private int _exponent;

		private string _formatBase;

		private int _decimalPlaces;

		private string _literalSuffix;

		private static readonly Regex FormatMatcher = new Regex(string.Format(CultureInfo.InvariantCulture, "^\\s*(?<Format>{0})(?<DecimalPlaces>\\d+)?('(?<Literal>[^']+)'|\"(?<Literal>[^\"]*)\")?\\s*$", new object[1] { string.Join("|", FormatBases) }));

		public double Value => _value;

		public double Base => _base;

		public int Exponent => _exponent;

		public string FormatBase => _formatBase;

		public int DecimalPlaces => _decimalPlaces;

		public string LiteralSuffix => _literalSuffix;

		public FormatDescriptor(string format, double value)
		{
			_value = value;
			if (_value != 0.0)
			{
				ToEngineeringNotation(Math.Abs(_value), out _base, out _exponent);
			}
			Match match = FormatMatcher.Match(format);
			_formatBase = match.Groups["Format"].Value;
			string value2 = match.Groups["DecimalPlaces"].Value;
			_decimalPlaces = ((value2.Length > 0) ? int.Parse(value2, CultureInfo.CurrentCulture) : 3);
			_literalSuffix = match.Groups["Literal"].Value;
		}

		public FormatDescriptor(string format)
		{
			Match match = FormatMatcher.Match(format);
			_formatBase = match.Groups["Format"].Value;
			string value = match.Groups["DecimalPlaces"].Value;
			_decimalPlaces = ((value.Length > 0) ? int.Parse(value, CultureInfo.CurrentCulture) : 3);
			_literalSuffix = match.Groups["Literal"].Value;
		}

		public static bool IsSupportedFormat(string format)
		{
			if (format != null)
			{
				return FormatMatcher.IsMatch(format);
			}
			return false;
		}

		public bool IsEngineeringNotation()
		{
			if (_formatBase != null && (_formatBase == "ee" || _formatBase == "EE" || _formatBase == "eee" || _formatBase == "EEE"))
			{
				return true;
			}
			return false;
		}

		private static void ToEngineeringNotation(double value, out double baseValue, out int exponentValue)
		{
			int num = (int)Math.Floor(Math.Log10(value));
			num = ((num < 0) ? (num + ((-num % 3 != 0) ? (-num % 3 - 3) : 0)) : (num - num % 3));
			double num2 = value * Math.Pow(10.0, -num);
			baseValue = num2;
			exponentValue = num;
		}
	}

	private enum SIExponent
	{
		Yotta = 24,
		Zetta = 21,
		Exa = 18,
		Peta = 15,
		Tera = 12,
		Giga = 9,
		Mega = 6,
		Kilo = 3,
		Milli = -3,
		Micro = -6,
		Nano = -9,
		Pico = -12,
		Femto = -15,
		Atto = -18,
		Zepto = -21,
		Yocto = -24
	}

	private sealed class SIUnit : IComparable, ISerializable, ICloneable
	{
		private const string PrefixKey = "Prefix";

		private const string SymbolKey = "Symbol";

		private const string ExponentKey = "Exponent";

		private string _prefix;

		private string _symbol;

		private int _exponent;

		public string Prefix
		{
			get
			{
				return _prefix;
			}
			set
			{
				_prefix = value;
			}
		}

		public string Symbol
		{
			get
			{
				return _symbol;
			}
			set
			{
				_symbol = value;
			}
		}

		public int Exponent => _exponent;

		public SIUnit(string prefix, string symbol, int exponent)
		{
			_prefix = prefix;
			_symbol = symbol;
			_exponent = exponent;
		}

		private SIUnit(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw ExceptionBuilderBase.ArgumentNull("info");
			}
			_prefix = info.GetString("Prefix");
			_symbol = info.GetString("Symbol");
			_exponent = info.GetInt32("Exponent");
		}

		[SecurityCritical]
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw ExceptionBuilderBase.ArgumentNull("info");
			}
		}

		public object Clone()
		{
			return new SIUnit(_prefix, _symbol, _exponent);
		}

		public int CompareTo(object obj)
		{
			if (!(obj is SIUnit))
			{
				throw ExceptionBuilderBase.InvalidArgument("obj");
			}
			return Exponent.CompareTo(((SIUnit)obj).Exponent);
		}
	}

	private const string FormatBaseEngineeringAbbreviatedLower = "ee";

	private const string FormatBaseEngineeringAbbreviatedUpper = "EE";

	private const string FormatBaseEngineeringLower = "eee";

	private const string FormatBaseEngineeringUpper = "EEE";

	private const string FormatBaseSIPrefixAbbreviated = "ss";

	private const string FormatBaseSISymbolAbbreviated = "s";

	private const string FormatBaseSIPrefix = "SS";

	private const string FormatBaseSISymbol = "S";

	private const string IsReadOnlyKey = "IsReadOnly";

	private const string UnitsKey = "Units";

	private bool _isReadOnly;

	private Hashtable _units;

	private static EngineeringFormatInfo _defaultFormat = null;

	private static readonly string[] FormatBases = new string[8] { "ee", "EE", "eee", "EEE", "ss", "s", "SS", "S" };

	public bool IsReadOnly => _isReadOnly;

	public string YottaPrefix
	{
		get
		{
			return GetUnitPrefix(SIExponent.Yotta);
		}
		set
		{
			SetUnitPrefix(SIExponent.Yotta, value);
		}
	}

	public string YottaSymbol
	{
		get
		{
			return GetUnitSymbol(SIExponent.Yotta);
		}
		set
		{
			SetUnitSymbol(SIExponent.Yotta, value);
		}
	}

	public string ZettaPrefix
	{
		get
		{
			return GetUnitPrefix(SIExponent.Zetta);
		}
		set
		{
			SetUnitPrefix(SIExponent.Zetta, value);
		}
	}

	public string ZettaSymbol
	{
		get
		{
			return GetUnitSymbol(SIExponent.Zetta);
		}
		set
		{
			SetUnitSymbol(SIExponent.Zetta, value);
		}
	}

	public string ExaPrefix
	{
		get
		{
			return GetUnitPrefix(SIExponent.Exa);
		}
		set
		{
			SetUnitPrefix(SIExponent.Exa, value);
		}
	}

	public string ExaSymbol
	{
		get
		{
			return GetUnitSymbol(SIExponent.Exa);
		}
		set
		{
			SetUnitSymbol(SIExponent.Exa, value);
		}
	}

	public string PetaPrefix
	{
		get
		{
			return GetUnitPrefix(SIExponent.Peta);
		}
		set
		{
			SetUnitPrefix(SIExponent.Peta, value);
		}
	}

	public string PetaSymbol
	{
		get
		{
			return GetUnitSymbol(SIExponent.Peta);
		}
		set
		{
			SetUnitSymbol(SIExponent.Peta, value);
		}
	}

	public string TeraPrefix
	{
		get
		{
			return GetUnitPrefix(SIExponent.Tera);
		}
		set
		{
			SetUnitPrefix(SIExponent.Tera, value);
		}
	}

	public string TeraSymbol
	{
		get
		{
			return GetUnitSymbol(SIExponent.Tera);
		}
		set
		{
			SetUnitSymbol(SIExponent.Tera, value);
		}
	}

	public string GigaPrefix
	{
		get
		{
			return GetUnitPrefix(SIExponent.Giga);
		}
		set
		{
			SetUnitPrefix(SIExponent.Giga, value);
		}
	}

	public string GigaSymbol
	{
		get
		{
			return GetUnitSymbol(SIExponent.Giga);
		}
		set
		{
			SetUnitSymbol(SIExponent.Giga, value);
		}
	}

	public string MegaPrefix
	{
		get
		{
			return GetUnitPrefix(SIExponent.Mega);
		}
		set
		{
			SetUnitPrefix(SIExponent.Mega, value);
		}
	}

	public string MegaSymbol
	{
		get
		{
			return GetUnitSymbol(SIExponent.Mega);
		}
		set
		{
			SetUnitSymbol(SIExponent.Mega, value);
		}
	}

	public string KiloPrefix
	{
		get
		{
			return GetUnitPrefix(SIExponent.Kilo);
		}
		set
		{
			SetUnitPrefix(SIExponent.Kilo, value);
		}
	}

	public string KiloSymbol
	{
		get
		{
			return GetUnitSymbol(SIExponent.Kilo);
		}
		set
		{
			SetUnitSymbol(SIExponent.Kilo, value);
		}
	}

	public string MilliPrefix
	{
		get
		{
			return GetUnitPrefix(SIExponent.Milli);
		}
		set
		{
			SetUnitPrefix(SIExponent.Milli, value);
		}
	}

	public string MilliSymbol
	{
		get
		{
			return GetUnitSymbol(SIExponent.Milli);
		}
		set
		{
			SetUnitSymbol(SIExponent.Milli, value);
		}
	}

	public string MicroPrefix
	{
		get
		{
			return GetUnitPrefix(SIExponent.Micro);
		}
		set
		{
			SetUnitPrefix(SIExponent.Micro, value);
		}
	}

	public string MicroSymbol
	{
		get
		{
			return GetUnitSymbol(SIExponent.Micro);
		}
		set
		{
			SetUnitSymbol(SIExponent.Micro, value);
		}
	}

	public string NanoPrefix
	{
		get
		{
			return GetUnitPrefix(SIExponent.Nano);
		}
		set
		{
			SetUnitPrefix(SIExponent.Nano, value);
		}
	}

	public string NanoSymbol
	{
		get
		{
			return GetUnitSymbol(SIExponent.Nano);
		}
		set
		{
			SetUnitSymbol(SIExponent.Nano, value);
		}
	}

	public string PicoPrefix
	{
		get
		{
			return GetUnitPrefix(SIExponent.Pico);
		}
		set
		{
			SetUnitPrefix(SIExponent.Pico, value);
		}
	}

	public string PicoSymbol
	{
		get
		{
			return GetUnitSymbol(SIExponent.Pico);
		}
		set
		{
			SetUnitSymbol(SIExponent.Pico, value);
		}
	}

	public string FemtoPrefix
	{
		get
		{
			return GetUnitPrefix(SIExponent.Femto);
		}
		set
		{
			SetUnitPrefix(SIExponent.Femto, value);
		}
	}

	public string FemtoSymbol
	{
		get
		{
			return GetUnitSymbol(SIExponent.Femto);
		}
		set
		{
			SetUnitSymbol(SIExponent.Femto, value);
		}
	}

	public string AttoPrefix
	{
		get
		{
			return GetUnitPrefix(SIExponent.Atto);
		}
		set
		{
			SetUnitPrefix(SIExponent.Atto, value);
		}
	}

	public string AttoSymbol
	{
		get
		{
			return GetUnitSymbol(SIExponent.Atto);
		}
		set
		{
			SetUnitSymbol(SIExponent.Atto, value);
		}
	}

	public string ZeptoPrefix
	{
		get
		{
			return GetUnitPrefix(SIExponent.Zepto);
		}
		set
		{
			SetUnitPrefix(SIExponent.Zepto, value);
		}
	}

	public string ZeptoSymbol
	{
		get
		{
			return GetUnitSymbol(SIExponent.Zepto);
		}
		set
		{
			SetUnitSymbol(SIExponent.Zepto, value);
		}
	}

	public string YoctoPrefix
	{
		get
		{
			return GetUnitPrefix(SIExponent.Yocto);
		}
		set
		{
			SetUnitPrefix(SIExponent.Yocto, value);
		}
	}

	public string YoctoSymbol
	{
		get
		{
			return GetUnitSymbol(SIExponent.Yocto);
		}
		set
		{
			SetUnitSymbol(SIExponent.Yocto, value);
		}
	}

	public static EngineeringFormatInfo Default
	{
		get
		{
			if (_defaultFormat == null)
			{
				_defaultFormat = new EngineeringFormatInfo();
				_defaultFormat._isReadOnly = true;
			}
			return _defaultFormat;
		}
	}

	public EngineeringFormatInfo()
	{
		_isReadOnly = false;
		_units = new Hashtable();
		AddUnitEntry(SIExponent.Yotta, "yotta", "Y");
		AddUnitEntry(SIExponent.Zetta, "zetta", "Z");
		AddUnitEntry(SIExponent.Exa, "exa", "E");
		AddUnitEntry(SIExponent.Peta, "peta", "P");
		AddUnitEntry(SIExponent.Tera, "tera", "T");
		AddUnitEntry(SIExponent.Giga, "giga", "G");
		AddUnitEntry(SIExponent.Mega, "mega", "M");
		AddUnitEntry(SIExponent.Kilo, "kilo", "k");
		AddUnitEntry(SIExponent.Milli, "milli", "m");
		AddUnitEntry(SIExponent.Micro, "micro", "µ");
		AddUnitEntry(SIExponent.Nano, "nano", "n");
		AddUnitEntry(SIExponent.Pico, "pico", "p");
		AddUnitEntry(SIExponent.Femto, "femto", "f");
		AddUnitEntry(SIExponent.Atto, "atto", "a");
		AddUnitEntry(SIExponent.Zepto, "zepto", "z");
		AddUnitEntry(SIExponent.Yocto, "yocto", "y");
	}

	private EngineeringFormatInfo(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("info");
		}
		_isReadOnly = info.GetBoolean("IsReadOnly");
		_units = (Hashtable)info.GetValue("Units", typeof(Hashtable));
	}

	private EngineeringFormatInfo(EngineeringFormatInfo efi)
	{
		_isReadOnly = false;
		_units = new Hashtable();
		foreach (SIExponent key in efi._units.Keys)
		{
			_units.Add(key, ((SIUnit)efi._units[key]).Clone());
		}
	}

	[SecurityCritical]
	void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("info");
		}
	}

	private void AddUnitEntry(SIExponent exponent, string prefix, string symbol)
	{
		_units.Add(exponent, new SIUnit(prefix, symbol, (int)exponent));
	}

	private string GetUnitPrefix(SIExponent exponent)
	{
		return ((SIUnit)_units[exponent]).Prefix;
	}

	private void SetUnitPrefix(SIExponent exponent, string value)
	{
		VerifyWritable();
		if (value == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("value");
		}
		((SIUnit)_units[exponent]).Prefix = value;
	}

	private string GetUnitSymbol(SIExponent exponent)
	{
		return ((SIUnit)_units[exponent]).Symbol;
	}

	private void SetUnitSymbol(SIExponent exponent, string value)
	{
		VerifyWritable();
		if (value == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("value");
		}
		((SIUnit)_units[exponent]).Symbol = value;
	}

	public static EngineeringFormatInfo GetInstance(IFormatProvider provider)
	{
		EngineeringFormatInfo engineeringFormatInfo = null;
		if (provider != null)
		{
			engineeringFormatInfo = provider.GetFormat(typeof(EngineeringFormatInfo)) as EngineeringFormatInfo;
		}
		if (engineeringFormatInfo == null)
		{
			engineeringFormatInfo = Default;
		}
		return engineeringFormatInfo;
	}

	public static EngineeringFormatInfo ReadOnly(EngineeringFormatInfo efi)
	{
		if (efi == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("efi");
		}
		EngineeringFormatInfo engineeringFormatInfo = null;
		if (efi.IsReadOnly)
		{
			engineeringFormatInfo = efi;
		}
		else
		{
			engineeringFormatInfo = efi.Clone() as EngineeringFormatInfo;
			engineeringFormatInfo._isReadOnly = true;
		}
		return engineeringFormatInfo;
	}

	public object GetFormat(Type formatType)
	{
		if ((object)formatType != typeof(ICustomFormatter))
		{
			return Thread.CurrentThread.CurrentCulture.GetFormat(formatType);
		}
		return this;
	}

	public object Clone()
	{
		return new EngineeringFormatInfo(this);
	}

	public bool TryParse(string format, string s, IFormatProvider formatProvider, out double value)
	{
		bool result = false;
		value = 0.0;
		if (FormatDescriptor.IsSupportedFormat(format))
		{
			FormatDescriptor formatDescriptor = new FormatDescriptor(format);
			result = ((!formatDescriptor.IsEngineeringNotation()) ? ParseSIFormat(formatDescriptor, s, formatProvider, out value) : ParseEngineeringFormat(formatDescriptor, s, formatProvider, out value));
		}
		return result;
	}

	public double Parse(string format, string s)
	{
		return Parse(format, s, Default);
	}

	public double Parse(string format, string s, IFormatProvider formatProvider)
	{
		if (format == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("format");
		}
		if (s == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("s");
		}
		if (!FormatDescriptor.IsSupportedFormat(format))
		{
			throw ExceptionBuilder.InvalidEngineeringFormatString();
		}
		double value = 0.0;
		if (!TryParse(format, s, formatProvider, out value))
		{
			throw ExceptionBuilder.InvalidEngineeringFormat(s);
		}
		return value;
	}

	private bool ParseEngineeringFormat(FormatDescriptor descriptor, string s, IFormatProvider formatProvider, out double value)
	{
		bool result = false;
		value = 0.0;
		CultureInfo cultureInfo = ((formatProvider is CultureInfo) ? ((CultureInfo)formatProvider) : Thread.CurrentThread.CurrentCulture);
		NumberFormatInfo numberFormatInfo = ((cultureInfo.NumberFormat != null) ? cultureInfo.NumberFormat : NumberFormatInfo.CurrentInfo);
		Regex regex = ((descriptor.LiteralSuffix.Length <= 0) ? new Regex(string.Format(CultureInfo.InvariantCulture, "^\\s*(?<Value>[0-9{0}{1}{2}eE]*)\\s*$", new object[3]
		{
			Regex.Escape(numberFormatInfo.PositiveSign),
			Regex.Escape(numberFormatInfo.NegativeSign),
			Regex.Escape(numberFormatInfo.NumberDecimalSeparator)
		})) : new Regex(string.Format(CultureInfo.InvariantCulture, "^\\s*(?<Value>[0-9{0}{1}{2}eE]*)\\s*(?<Literal>({3})?)\\s*$", new object[4]
		{
			Regex.Escape(numberFormatInfo.PositiveSign),
			Regex.Escape(numberFormatInfo.NegativeSign),
			Regex.Escape(numberFormatInfo.NumberDecimalSeparator),
			CreateExpandableRegex(descriptor.LiteralSuffix)
		})));
		Match match = regex.Match(s);
		if (match.Success)
		{
			string text = match.Groups["Value"].Value;
			try
			{
				if (text.Length > 0)
				{
					if (text.ToUpper(CultureInfo.InvariantCulture).EndsWith("E", StringComparison.Ordinal))
					{
						text = text.Remove(text.Length - 1, 1);
					}
					if (text.ToUpper(CultureInfo.InvariantCulture).EndsWith(string.Format(CultureInfo.InvariantCulture, "E{0}", new object[1] { numberFormatInfo.PositiveSign }), StringComparison.Ordinal) || text.ToUpper(CultureInfo.InvariantCulture).EndsWith(string.Format(CultureInfo.InvariantCulture, "E{0}", new object[1] { numberFormatInfo.NegativeSign }), StringComparison.Ordinal))
					{
						text = text.Remove(text.Length - 2, 2);
					}
					if (text == string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { numberFormatInfo.NumberDecimalSeparator }))
					{
						value = 0.0;
					}
					else
					{
						value = double.Parse(text, NumberStyles.Number | NumberStyles.AllowExponent, formatProvider);
					}
				}
				result = true;
			}
			catch (FormatException)
			{
				result = false;
			}
		}
		return result;
	}

	private bool ParseSIFormat(FormatDescriptor descriptor, string s, IFormatProvider formatProvider, out double value)
	{
		bool result = false;
		value = 0.0;
		EngineeringFormatInfo instance = GetInstance(formatProvider);
		CultureInfo cultureInfo = ((formatProvider is CultureInfo) ? ((CultureInfo)formatProvider) : Thread.CurrentThread.CurrentCulture);
		NumberFormatInfo numberFormatInfo = ((cultureInfo.NumberFormat != null) ? cultureInfo.NumberFormat : NumberFormatInfo.CurrentInfo);
		bool flag = true;
		StringBuilder stringBuilder = new StringBuilder();
		foreach (object key in instance._units.Keys)
		{
			if (instance._units[key] is SIUnit sIUnit)
			{
				if (!flag)
				{
					stringBuilder.Append("|");
				}
				stringBuilder.Append(CreateExpandableRegex(sIUnit.Prefix));
				stringBuilder.Append("|");
				stringBuilder.Append(CreateExpandableRegex(sIUnit.Symbol));
				flag = false;
			}
		}
		Regex regex = new Regex(string.Format(CultureInfo.InvariantCulture, "^\\s*(?<Value>({0}|{1})?[0-9{2}]*)\\s*(?<SIUnit>({3})?)\\s*(?<Literal>({4}))\\s*$", new object[5]
		{
			Regex.Escape(numberFormatInfo.PositiveSign),
			Regex.Escape(numberFormatInfo.NegativeSign),
			Regex.Escape(numberFormatInfo.NumberDecimalSeparator),
			stringBuilder.ToString(),
			CreateExpandableRegex(descriptor.LiteralSuffix)
		}));
		Regex regex2 = new Regex(string.Format(CultureInfo.InvariantCulture, "^\\s*(?<Value>({0}|{1})?[0-9{2}]*)\\s*(?<SIUnit>({3})?)\\s*$", new object[4]
		{
			Regex.Escape(numberFormatInfo.PositiveSign),
			Regex.Escape(numberFormatInfo.NegativeSign),
			Regex.Escape(numberFormatInfo.NumberDecimalSeparator),
			stringBuilder.ToString()
		}));
		Match match;
		if (descriptor.LiteralSuffix.Length > 0)
		{
			match = regex.Match(s);
			if (!match.Success)
			{
				match = regex2.Match(s);
			}
		}
		else
		{
			match = regex2.Match(s);
		}
		if (match.Success)
		{
			string value2 = match.Groups["Value"].Value;
			string value3 = match.Groups["SIUnit"].Value;
			try
			{
				if (value2.Length > 0)
				{
					if (value2 == string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { numberFormatInfo.NumberDecimalSeparator }))
					{
						value = 0.0;
					}
					else
					{
						value = double.Parse(value2, NumberStyles.Number, formatProvider);
					}
				}
				int sIUnitExponent = GetSIUnitExponent(value3, formatProvider);
				value *= Math.Pow(10.0, sIUnitExponent);
				result = true;
			}
			catch (FormatException)
			{
				result = false;
			}
		}
		return result;
	}

	private int GetSIUnitExponent(string SIUnitString, IFormatProvider formatProvider)
	{
		int result = 0;
		if (SIUnitString.Length > 0)
		{
			EngineeringFormatInfo instance = GetInstance(formatProvider);
			foreach (object key in instance._units.Keys)
			{
				SIUnit sIUnit = instance._units[key] as SIUnit;
				if (sIUnit.Prefix == SIUnitString || sIUnit.Symbol == SIUnitString)
				{
					result = sIUnit.Exponent;
				}
			}
		}
		return result;
	}

	private string CreateExpandableRegex(string matchString)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < matchString.Length; i++)
		{
			if (i > 0)
			{
				stringBuilder.Append("|");
			}
			stringBuilder.Append(matchString.Substring(0, i + 1));
		}
		return stringBuilder.ToString();
	}

	public string Format(string format, object arg, IFormatProvider formatProvider)
	{
		string result = null;
		if (DataConverter.CanConvert(arg, typeof(double)) && FormatDescriptor.IsSupportedFormat(format) && !double.IsNaN((double)DataConverter.Convert(arg, typeof(double))) && !double.IsInfinity((double)DataConverter.Convert(arg, typeof(double))))
		{
			StringBuilder stringBuilder = new StringBuilder();
			FormatDescriptor descriptor = new FormatDescriptor(format, (double)DataConverter.Convert(arg, typeof(double)));
			AppendBaseValue(formatProvider, stringBuilder, descriptor);
			AppendFormatBase(formatProvider, stringBuilder, descriptor);
			AppendLiteralSuffix(stringBuilder, descriptor);
			result = stringBuilder.ToString();
		}
		else if (arg is IFormattable)
		{
			result = ((IFormattable)arg).ToString(format, formatProvider);
		}
		else if (arg != null)
		{
			result = arg.ToString();
		}
		return result;
	}

	private void AppendBaseValue(IFormatProvider formatProvider, StringBuilder buffer, FormatDescriptor descriptor)
	{
		if (descriptor.Value < 0.0)
		{
			buffer.Append('-');
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("{0");
		if (descriptor.DecimalPlaces > 0)
		{
			stringBuilder.Append(":0.");
			stringBuilder.Append(new string('0', descriptor.DecimalPlaces));
		}
		stringBuilder.Append("}");
		string format = stringBuilder.ToString();
		buffer.AppendFormat(formatProvider, format, new object[1] { descriptor.Base });
	}

	private void AppendFormatBase(IFormatProvider formatProvider, StringBuilder buffer, FormatDescriptor descriptor)
	{
		switch (descriptor.FormatBase)
		{
		case "ee":
			AppendExponentFormat(formatProvider, buffer, descriptor.Exponent, lower: true, abbreviated: true);
			break;
		case "EE":
			AppendExponentFormat(formatProvider, buffer, descriptor.Exponent, lower: false, abbreviated: true);
			break;
		case "eee":
			AppendExponentFormat(formatProvider, buffer, descriptor.Exponent, lower: true, abbreviated: false);
			break;
		case "EEE":
			AppendExponentFormat(formatProvider, buffer, descriptor.Exponent, lower: false, abbreviated: false);
			break;
		case "ss":
		case "s":
		case "S":
		case "SS":
			if (_units.ContainsKey((SIExponent)descriptor.Exponent))
			{
				SIUnit sIUnit = (SIUnit)_units[(SIExponent)descriptor.Exponent];
				switch (descriptor.FormatBase)
				{
				case "ss":
					AppendSIFormat(buffer, sIUnit.Prefix, abbreviated: true);
					break;
				case "s":
					AppendSIFormat(buffer, sIUnit.Symbol, abbreviated: true);
					break;
				case "SS":
					AppendSIFormat(buffer, sIUnit.Prefix, abbreviated: false);
					break;
				case "S":
					AppendSIFormat(buffer, sIUnit.Symbol, abbreviated: false);
					break;
				}
			}
			else if (descriptor.Exponent != 0)
			{
				AppendExponentFormat(formatProvider, buffer, descriptor.Exponent, lower: true, abbreviated: true);
			}
			break;
		}
	}

	private void AppendLiteralSuffix(StringBuilder buffer, FormatDescriptor descriptor)
	{
		string literalSuffix = descriptor.LiteralSuffix;
		if (literalSuffix != null && descriptor.LiteralSuffix.Length > 0)
		{
			buffer.Append(literalSuffix);
		}
	}

	private void AppendExponentFormat(IFormatProvider formatProvider, StringBuilder buffer, int exponentValue, bool lower, bool abbreviated)
	{
		buffer.Append(lower ? 'e' : 'E');
		if (exponentValue >= 0)
		{
			buffer.Append(string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { NumberFormatInfo.CurrentInfo.PositiveSign }));
		}
		if (abbreviated)
		{
			buffer.Append(exponentValue);
			return;
		}
		buffer.AppendFormat(formatProvider, "{0:000}", new object[1] { exponentValue });
	}

	private void AppendSIFormat(StringBuilder buffer, string suffix, bool abbreviated)
	{
		if (!abbreviated)
		{
			buffer.Append(' ');
		}
		buffer.Append(suffix);
	}

	private void VerifyWritable()
	{
		if (IsReadOnly)
		{
			throw ExceptionBuilder.EngineeringFormatInfoReadOnly();
		}
	}
}
