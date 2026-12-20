using System;
using System.Collections.Generic;
using NationalInstruments.Data.Primitives;
using NationalInstruments.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Data;

public abstract class Unit : IFormattable, IEquatable<Unit>
{
	private enum ConversionSupport
	{
		NoConversion,
		ForwardConversion,
		AllConversion
	}

	private sealed class NoneUnit : Unit
	{
		public static readonly Unit Instance = new NoneUnit();

		private NoneUnit()
		{
		}

		protected override IUnitConverter<TData> CreateConverter<TData>(Unit to)
		{
			return new NoneUnitConverter<TData>(to);
		}

		protected override string ToStringCore(string format, IFormatProvider provider)
		{
			return "";
		}

		protected override bool EqualsCore(Unit other)
		{
			return object.ReferenceEquals(this, other);
		}

		protected override int GetHashCodeCore()
		{
			return 0;
		}
	}

	private sealed class NoneUnitConverter<TData> : IUnitConverter<TData>
	{
		private readonly Unit _to;

		public Unit From => None;

		public Unit To => _to;

		public bool CanConvert => true;

		public bool CanConvertBack => true;

		public NoneUnitConverter(Unit to)
		{
			_to = to;
		}

		public bool TryConvert(TData value, out TData result)
		{
			result = value;
			return true;
		}

		public bool TryConvertBack(TData value, out TData result)
		{
			result = value;
			return true;
		}
	}

	private const string LogCategory = "Unit";

	private const string DefaultFormat = "";

	private const string SymbolStandardFormat = "symbol";

	private const string SymbolAlternateFormat = "sym";

	private const string NameStandardFormat = "singular";

	private const string NameAlternateFormat = "sng";

	private const string PluralNameStandardFormat = "plural";

	private const string PluralNameAlternateFormat = "pl";

	public static Unit None => NoneUnit.Instance;

	public string Symbol => ToString("symbol", null);

	public string Name => ToString("singular", null);

	public string PluralName => ToString("plural", null);

	public bool CanConvert<TData>(Unit to)
	{
		IUnitConverter<TData> converter = GetConverter<TData>(to);
		return converter.CanConvert;
	}

	public bool TryConvert<TData>(Unit to, TData value, out TData result)
	{
		IUnitConverter<TData> converter = GetConverter<TData>(to);
		return converter.TryConvert(value, out result);
	}

	public IUnitConverter<TData> GetConverter<TData>(Unit to)
	{
		to.GuardParam("to").NotNull();
		return GetConverter<TData>(this, to);
	}

	protected abstract IUnitConverter<TData> CreateConverter<TData>(Unit to);

	public sealed override string ToString()
	{
		return ToString(null, null);
	}

	public string ToString(string format)
	{
		return ToString(format, null);
	}

	public string ToString(IFormatProvider provider)
	{
		return ToString(null, provider);
	}

	public string ToString(string format, IFormatProvider provider)
	{
		string text = ToStringCore(format, provider);
		text.GuardValue("format").FormatSuccessful();
		return text;
	}

	protected abstract string ToStringCore(string format, IFormatProvider provider);

	protected static T MatchStandardFormatArgument<T>(string format, T symbol, T name, T pluralName)
	{
		format = (format ?? "").Trim();
		switch (format)
		{
		case "":
		case "symbol":
		case "sym":
			return symbol;
		case "singular":
		case "sng":
			return name;
		case "plural":
		case "pl":
			return pluralName;
		default:
			return default;
		}
	}

	public sealed override bool Equals(object obj)
	{
		return EqualsCore(obj as Unit);
	}

	public sealed override int GetHashCode()
	{
		return GetHashCodeCore();
	}

	public bool Equals(Unit other)
	{
		return EqualsCore(other);
	}

	protected abstract bool EqualsCore(Unit other);

	protected abstract int GetHashCodeCore();

	public static bool operator ==(Unit left, Unit right)
	{
		return EqualityComparer<Unit>.Default.Equals(left, right);
	}

	public static bool operator !=(Unit left, Unit right)
	{
		return !EqualityComparer<Unit>.Default.Equals(left, right);
	}

	private static IUnitConverter<TData> GetConverter<TData>(Unit from, Unit to)
	{
		IUnitConverter<TData> unitConverter;
		if (from.Equals(to))
		{
			Log.Verbose("Unit", "Using trivial converter for equivalent units '{0}' and '{1}'.", from, to);
			unitConverter = new IdentityUnitConverter<TData>(from);
		}
		else
		{
			if (TryGetConverter(from, to, out IUnitConverter<TData> converter))
			{
				unitConverter = converter;
			}
			else
			{
				unitConverter = ((TryGetConverter(to, from, out IUnitConverter<TData> converter2) || converter == null) ? converter2 : converter);
			}
			if (unitConverter == null)
			{
				Log.Info("Unit", "Could not find valid converter from '{0}' to '{0}'.", from, to);
				unitConverter = new NoOpUnitConverter<TData>(from, to);
			}
			else if (to.Equals(unitConverter.From))
			{
				Log.Verbose("Unit", "Using reversed converter from '{0}' to '{1}': {2}", to, from, unitConverter);
				unitConverter = new ReversedUnitConverter<TData>(unitConverter);
			}
			else
			{
				Log.Verbose("Unit", "Using direct converter from '{0}' to '{1}': {2}", from, to, unitConverter);
			}
		}
		return unitConverter;
	}

	private static bool TryGetConverter<TData>(Unit from, Unit to, out IUnitConverter<TData> converter)
	{
		IUnitConverter<TData> converter2;
		switch (CreateConverter(from, to, out converter2))
		{
		case ConversionSupport.AllConversion:
			converter = converter2;
			return true;
		case ConversionSupport.ForwardConversion:
			converter = CombineConverters(from, to, converter2);
			return true;
		default:
			converter = converter2;
			return false;
		}
	}

	private static IUnitConverter<TData> CombineConverters<TData>(Unit from, Unit to, IUnitConverter<TData> fromConverter)
	{
		ConversionSupport conversionSupport = CreateConverter(to, from, out IUnitConverter<TData> converter);
		if (conversionSupport >= ConversionSupport.ForwardConversion)
		{
			Log.Verbose("Unit", "Combining converters into one: '{0}' converter '{1}', and '{2}' converter '{3}'", from, fromConverter, to, converter);
			return new CompositeUnitConverter<TData>(fromConverter, converter);
		}
		return fromConverter;
	}

	private static ConversionSupport CreateConverter<TData>(Unit from, Unit to, out IUnitConverter<TData> converter)
	{
		converter = from.CreateConverter<TData>(to);
		if (converter == null)
		{
			return ConversionSupport.NoConversion;
		}
		if (!from.Equals(converter.From) || !to.Equals(converter.To))
		{
			Log.Warning("Unit", "Expected CreateConverter<{0}> to return unit converter from '{1}' to '{2}', but received unusable converter from '{3}' to '{4}'.", typeof(TData).Name, from, to, converter.From, converter.To);
			converter = null;
			return ConversionSupport.NoConversion;
		}
		if (converter.CanConvert && converter.CanConvertBack)
		{
			return ConversionSupport.AllConversion;
		}
		if (converter.CanConvert)
		{
			return ConversionSupport.ForwardConversion;
		}
		return ConversionSupport.NoConversion;
	}
}
