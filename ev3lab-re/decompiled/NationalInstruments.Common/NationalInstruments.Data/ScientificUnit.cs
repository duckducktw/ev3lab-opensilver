using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Text;
using NationalInstruments.Data.Internal;
using NationalInstruments.Data.Primitives;
using NationalInstruments.Restricted;

namespace NationalInstruments.Data;

public sealed class ScientificUnit : Unit, IEquatable<ScientificUnit>
{
	private enum StandardFormat
	{
		Unrecognized,
		Symbol,
		Name,
		PluralName
	}

	private enum PreOperator
	{
		None,
		Square,
		Cubic
	}

	private enum PostOperator
	{
		Multiply,
		Divide,
		Exponent,
		Squared,
		Cubed
	}

	private enum ParseKind : byte
	{
		Prefix,
		Unit,
		Integer,
		PreOperator,
		PostOperator
	}

	private struct ParseInfo
	{
		[Flags]
		private enum StateFlags
		{
			None = 0,
			Symbol = 1,
			LastCharacterOptional = 2
		}

		public static readonly ParseInfo Integer;

		private readonly int _code;

		private readonly string _match;

		private readonly ParseKind _kind;

		private readonly StateFlags _state;

		public ParseKind Kind => _kind;

		public bool IsSymbol => _state.HasFlag(StateFlags.Symbol);

		public bool IsLastCharacterOptional => _state.HasFlag(StateFlags.LastCharacterOptional);

		public int Code => _code;

		public string Match => _match;

		public ParseInfo(PreOperator op, string match, bool isSymbol)
			: this(ParseKind.PreOperator, (int)op, match, isSymbol, lastCharacterOptional: false)
		{
		}

		public ParseInfo(PostOperator op, string match, bool isSymbol)
			: this(ParseKind.PostOperator, (int)op, match, isSymbol, lastCharacterOptional: false)
		{
		}

		public ParseInfo(SIPrefix prefix, string match)
			: this(ParseKind.Prefix, (int)prefix, match, match.Length <= 2, lastCharacterOptional: false)
		{
		}

		public ParseInfo(NamedUnit unit, string match)
			: this(unit, match, isSymbol: true, lastCharacterOptional: false)
		{
		}

		public ParseInfo(NamedUnit unit, string match, bool lastCharacterOptional)
			: this(unit, match, isSymbol: false, lastCharacterOptional)
		{
		}

		private ParseInfo(NamedUnit unit, string match, bool isSymbol, bool lastCharacterOptional)
			: this(ParseKind.Unit, (int)unit, match, isSymbol, lastCharacterOptional)
		{
		}

		private ParseInfo(ParseKind kind, int code, string match, bool isSymbol, bool lastCharacterOptional)
		{
			this = default;
			_kind = kind;
			_code = code;
			_match = match;
			if (isSymbol)
			{
				_state |= StateFlags.Symbol;
			}
			if (lastCharacterOptional)
			{
				_state |= StateFlags.LastCharacterOptional;
			}
		}

		public bool MatchesCharacter(string input, int position, CultureInfo culture, int matchPosition)
		{
			if (position >= input.Length)
			{
				return false;
			}
			if (Kind == ParseKind.Integer)
			{
				return char.IsDigit(input, position) || EqualSubstring(input, position, culture.NumberFormat.PositiveSign, culture) || EqualSubstring(input, position, culture.NumberFormat.NegativeSign, culture);
			}
			return matchPosition < Match.Length && EqualCharacter(input, position, Match, matchPosition, culture);
		}

		public override string ToString()
		{
			string format = "{0}: '{1}'";
			string text;
			switch (_kind)
			{
			case ParseKind.Prefix:
				text = ((SIPrefix)_code).ToString();
				break;
			case ParseKind.Unit:
				text = ((NamedUnit)_code).ToString();
				break;
			case ParseKind.PreOperator:
				text = ((PreOperator)_code).ToString();
				break;
			case ParseKind.PostOperator:
				text = ((PostOperator)_code).ToString();
				break;
			case ParseKind.Integer:
				text = "Integer";
				format = "{0}";
				break;
			default:
				text = "UNKNOWN";
				break;
			}
			string text2 = (IsLastCharacterOptional ? (Match.Substring(0, Match.Length - 1) + "[" + Match[Match.Length - 1] + "]") : Match);
			return format.FormatWithCurrentCulture(text, text2);
		}

		static ParseInfo()
		{
			bool isSymbol = true;
			bool lastCharacterOptional = false;
			Integer = new ParseInfo(ParseKind.Integer, 0, null, isSymbol, lastCharacterOptional);
		}
	}

	private sealed class MatchInfo
	{
		private delegate ScientificUnit UnitModifier(ScientificUnit unit);

		public readonly ParseInfo ParseInfo;

		public readonly MatchInfo LastMatch;

		public readonly int Start;

		public int Position;

		public int? Result;

		private static readonly UnitModifier IdentityModifier = (ScientificUnit u) => u;

		public MatchInfo(ParseInfo parseInfo)
		{
			ParseInfo = parseInfo;
			LastMatch = null;
			Start = 0;
			Position = 1;
		}

		public MatchInfo(ParseInfo parseInfo, MatchInfo lastMatch, int start)
		{
			ParseInfo = parseInfo;
			LastMatch = lastMatch;
			Start = start;
			Position = 1;
		}

		public override string ToString()
		{
			string format = (Result.HasValue ? "Matched '{0}'" : "Matching '{0}' at {1}");
			return format.FormatWithCurrentCulture(ParseInfo, Position);
		}

		public bool HasMatchedOperator(PostOperator op)
		{
			if (ParseInfo.Kind == ParseKind.PostOperator && Result.HasValue)
			{
				return Result.Value == (int)op;
			}
			return false;
		}

		public bool FinalizeCurrentMatch(string input, int position, CultureInfo culture)
		{
			if (ParseInfo.Kind == ParseKind.Integer)
			{
				int length = position - Start;
				string s = input.Substring(Start, length);
				if (int.TryParse(s, NumberStyles.Any, culture, out var result))
				{
					Result = result;
				}
			}
			else if (IsSuccessfulMatch(input, position))
			{
				Result = ParseInfo.Code;
			}
			return Result.HasValue;
		}

		public ScientificUnit FinalizeUnitMatch()
		{
			bool flag = true;
			UnitModifier modifier = IdentityModifier;
			Stack<ScientificUnit> stack = new Stack<ScientificUnit>();
			MatchInfo match = this;
			while (flag && match != null)
			{
				flag = match.ParseInfo.Kind switch
				{
					ParseKind.Prefix => FinalizePrefixMatch(stack, (SIPrefix)match.Result.Value), 
					ParseKind.Unit => FinalizeUnitMatch(stack, (NamedUnit)match.Result.Value, ref modifier), 
					ParseKind.Integer => FinalizePowerMatch(stack, ref match, ref modifier), 
					ParseKind.PreOperator => FinalizeOperatorMatch(stack, (PreOperator)match.Result.Value), 
					ParseKind.PostOperator => FinalizeOperatorMatch(stack, (PostOperator)match.Result.Value, ref modifier), 
					_ => false, 
				};
				match = match.LastMatch;
			}
			List<ScientificUnit> list = new List<ScientificUnit>(stack.Count);
			foreach (ScientificUnit item in stack)
			{
				if (object.ReferenceEquals(item, One))
				{
					continue;
				}
				list.Add(item);
				int num = list.Count - 2;
				for (int i = 0; i < num; i++)
				{
					ScientificUnit scientificUnit = list[i];
					if (scientificUnit._namedUnit == item._namedUnit)
					{
						list = null;
						flag = false;
						break;
					}
				}
			}
			if (!flag || stack.Count == 0)
			{
				return null;
			}
			if (list.Count == 0)
			{
				return One;
			}
			if (list.Count == 1)
			{
				return list[0];
			}
			ReadOnlyCollection<ScientificUnit> components = SimplifyComponents(list);
			return new ScientificUnit(components);
		}

		private bool IsSuccessfulMatch(string input, int position)
		{
			bool flag = CompletedMatched();
			bool result = IsAtBoundary(input, position);
			if (flag)
			{
				return result;
			}
			return false;
		}

		private bool CompletedMatched()
		{
			int length = ParseInfo.Match.Length;
			if (Position != length)
			{
				if (Position == length - 1)
				{
					return ParseInfo.IsLastCharacterOptional;
				}
				return false;
			}
			return true;
		}

		private bool IsAtBoundary(string input, int position)
		{
			if (ParseInfo.Kind == ParseKind.Prefix)
			{
				return position < input.Length && char.IsLetterOrDigit(input, position);
			}
			UnicodeCategory unicodeCategory = GetUnicodeCategory(input, position - 1);
			UnicodeCategory unicodeCategory2 = GetUnicodeCategory(input, position);
			return unicodeCategory != unicodeCategory2;
		}

		private static UnicodeCategory GetUnicodeCategory(string input, int position)
		{
			UnicodeCategory unicodeCategory;
			if (position < input.Length)
			{
				unicodeCategory = char.GetUnicodeCategory(input, position);
				if (unicodeCategory == UnicodeCategory.UppercaseLetter || unicodeCategory == UnicodeCategory.TitlecaseLetter)
				{
					unicodeCategory = UnicodeCategory.LowercaseLetter;
				}
			}
			else
			{
				unicodeCategory = (UnicodeCategory)(-1);
			}
			return unicodeCategory;
		}

		private static bool FinalizePrefixMatch(Stack<ScientificUnit> units, SIPrefix prefix)
		{
			ScientificUnit scientificUnit = units.Pop();
			ScientificUnit item = scientificUnit.ChangePrefix(prefix);
			units.Push(item);
			return true;
		}

		private static bool FinalizeUnitMatch(Stack<ScientificUnit> units, NamedUnit namedUnit, ref UnitModifier modifier)
		{
			ScientificUnit unit = NamedUnits[namedUnit];
			ScientificUnit item = modifier(unit);
			units.Push(item);
			modifier = IdentityModifier;
			return true;
		}

		private static bool FinalizePowerMatch(Stack<ScientificUnit> units, ref MatchInfo match, ref UnitModifier modifier)
		{
			RationalInt32 power = match.Result.Value;
			match = match.LastMatch;
			bool flag = match.HasMatchedOperator(PostOperator.Divide);
			bool flag2 = !flag || power != RationalInt32.Zero;
			if (flag && flag2)
			{
				match = match.LastMatch;
				power = RationalInt32.Divide(match.Result.Value, power);
				match = match.LastMatch;
			}
			flag2 &= match.HasMatchedOperator(PostOperator.Exponent);
			UnitModifier currentModifier = modifier;
			modifier = (ScientificUnit u) => currentModifier(u).RaiseToPower(power);
			return flag2;
		}

		private static bool FinalizeOperatorMatch(Stack<ScientificUnit> units, PreOperator op)
		{
			ScientificUnit scientificUnit = units.Pop();
			ScientificUnit scientificUnit2 = op switch
			{
				PreOperator.Square => scientificUnit.RaiseToPower(2), 
				PreOperator.Cubic => scientificUnit.RaiseToPower(3), 
				_ => null, 
			};
			units.Push(scientificUnit2);
			return scientificUnit2 != null;
		}

		private static bool FinalizeOperatorMatch(Stack<ScientificUnit> units, PostOperator op, ref UnitModifier modifier)
		{
			UnitModifier currentModifier = modifier;
			switch (op)
			{
			case PostOperator.Divide:
			{
				ScientificUnit scientificUnit = units.Pop();
				ScientificUnit item = scientificUnit.RaiseToPower(RationalInt32.MinusOne);
				units.Push(item);
				return true;
			}
			case PostOperator.Squared:
				modifier = (ScientificUnit u) => currentModifier(u).RaiseToPower(2);
				return true;
			case PostOperator.Cubed:
				modifier = (ScientificUnit u) => currentModifier(u).RaiseToPower(3);
				return true;
			case PostOperator.Multiply:
				return true;
			default:
				return false;
			}
		}
	}

	private enum NamedUnit
	{
		compound_unit,
		Meter,
		Kilogram,
		Second,
		Ampere,
		Kelvin,
		Mole,
		Candela,
		Gram,
		One,
		Radian,
		Hertz,
		Joule,
		Newton,
		Ohm,
		Pascal,
		Volt,
		Watt,
		DegreeCelsius
	}

	private enum Dimension
	{
		Length = 1,
		Mass,
		Time,
		ElectricCurrent,
		ThermodynamicTemperature,
		AmountOfSubstance,
		LuminousIntensity
	}

	private enum PrecomposedUnit
	{
		MeterPerSecond,
		MeterPerSecondSquared
	}

	private const Dimension MinDimension = Dimension.Length;

	private const Dimension MaxDimension = Dimension.LuminousIntensity;

	private static readonly LazyMap<NamedUnit, ScientificUnit> NamedUnits = new LazyMap<NamedUnit, ScientificUnit>(CreateNamedUnit);

	private static readonly LazyMap<PrecomposedUnit, ScientificUnit> PrecomposedUnits = new LazyMap<PrecomposedUnit, ScientificUnit>(CreatePrecomposedUnit);

	private readonly NamedUnit _namedUnit;

	private readonly SIPrefix _prefix;

	private readonly RationalInt32 _power;

	private readonly ReadOnlyCollection<ScientificUnit> _components;

	private ReadOnlyCollection<ScientificUnit> _formula;

	private static readonly ParseInfo[] NoParseInfos = new ParseInfo[0];

	private static readonly LazyMap<char, ParseInfo[]> ParseInfoByCharacter = new LazyMap<char, ParseInfo[]>(GetParseInfosForCharacter)
	{
		KeyFilter = IsParseCharacter
	};

	public bool IsBaseUnit => object.ReferenceEquals(_components, null);

	public bool IsNamedUnit => _namedUnit != NamedUnit.compound_unit;

	public SIPrefix Prefix => _prefix;

	public RationalInt32 Power => _power;

	private static ReadOnlyCollection<ScientificUnit> NoComponents => One._components;

	public static ScientificUnit Meter => NamedUnits[NamedUnit.Meter];

	public static ScientificUnit Kilogram => NamedUnits[NamedUnit.Kilogram];

	public static ScientificUnit Second => NamedUnits[NamedUnit.Second];

	public static ScientificUnit Ampere => NamedUnits[NamedUnit.Ampere];

	public static ScientificUnit Kelvin => NamedUnits[NamedUnit.Kelvin];

	public static ScientificUnit Mole => NamedUnits[NamedUnit.Mole];

	public static ScientificUnit Candela => NamedUnits[NamedUnit.Candela];

	public static ScientificUnit One => NamedUnits[NamedUnit.One];

	public static ScientificUnit Radian => NamedUnits[NamedUnit.Radian];

	public static ScientificUnit Hertz => NamedUnits[NamedUnit.Hertz];

	public static ScientificUnit Joule => NamedUnits[NamedUnit.Joule];

	public static ScientificUnit Newton => NamedUnits[NamedUnit.Newton];

	public static ScientificUnit Ohm => NamedUnits[NamedUnit.Ohm];

	public static ScientificUnit Pascal => NamedUnits[NamedUnit.Pascal];

	public static ScientificUnit Volt => NamedUnits[NamedUnit.Volt];

	public static ScientificUnit Watt => NamedUnits[NamedUnit.Watt];

	public static ScientificUnit DegreeCelsius => NamedUnits[NamedUnit.DegreeCelsius];

	public static ScientificUnit MeterPerSecond => PrecomposedUnits[PrecomposedUnit.MeterPerSecond];

	public static ScientificUnit MeterPerSecondSquared => PrecomposedUnits[PrecomposedUnit.MeterPerSecondSquared];

	public ScientificUnit ChangePrefix(SIPrefix prefix)
	{
		prefix.GuardParam("prefix").EnumIsDefined();
		this.GuardValue("this").Satisfies(IsNamedUnit, "Prefix can only be assigned to named units.", new object[0]);
		if (prefix == Prefix)
		{
			return this;
		}
		if (IsUnmodifiedNamedUnit(_namedUnit, prefix, _power))
		{
			return NamedUnits[_namedUnit];
		}
		this.GuardValue("this").IsModifiableNamedUnit(modifyPrefix: true);
		return new ScientificUnit(_namedUnit, prefix, _power, GetComponentsForModifiedUnit());
	}

	public ScientificUnit RaiseToPower(RationalInt32 power)
	{
		if (power == RationalInt32.Zero)
		{
			return One;
		}
		if (power == RationalInt32.One || _namedUnit == NamedUnit.One)
		{
			return this;
		}
		if (IsNamedUnit)
		{
			this.GuardValue("this").IsModifiableNamedUnit(modifyPrefix: false);
			RationalInt32 power2 = RationalInt32.Normalize(_power * power);
			return IsUnmodifiedNamedUnit(_namedUnit, _prefix, power2) ? NamedUnits[_namedUnit] : new ScientificUnit(_namedUnit, _prefix, power2, GetComponentsForModifiedUnit());
		}
		ScientificUnit[] array = new ScientificUnit[_components.Count];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = _components[i].RaiseToPower(power);
		}
		Array.Sort(array, CompareNamedUnits);
		return new ScientificUnit(new ReadOnlyCollection<ScientificUnit>(array));
	}

	public ReadOnlyCollection<ScientificUnit> GetComponents()
	{
		return _components ?? NoComponents;
	}

	public ReadOnlyCollection<ScientificUnit> GetFormula()
	{
		if (_formula == null)
		{
			if (IsBaseNamedUnit(_namedUnit))
			{
				_formula = new ReadOnlyCollection<ScientificUnit>(new ScientificUnit[1] { this });
			}
			else if (IsUnmodifiedNamedUnit(_namedUnit, Prefix, Power) && _components.All((ScientificUnit u) => IsBaseNamedUnit(u._namedUnit)))
			{
				_formula = _components;
			}
			else
			{
				_formula = CreateFormula(_components, _prefix, _power);
			}
		}
		return _formula;
	}

	public static ScientificUnit Multiply(ScientificUnit left, ScientificUnit right)
	{
		left.GuardParam("left").NotNull();
		right.GuardParam("right").NotNull();
		if (object.ReferenceEquals(right, One))
		{
			return left;
		}
		if (object.ReferenceEquals(left, One))
		{
			return right;
		}
		List<ScientificUnit> list = new List<ScientificUnit>();
		if (left.IsNamedUnit)
		{
			left.GuardParam("left").IsCombinableNamedUnit();
			list.Add(left);
		}
		else
		{
			list.AddRange(left._components);
		}
		if (right.IsNamedUnit)
		{
			right.GuardParam("right").IsCombinableNamedUnit();
			list.Add(right);
		}
		else
		{
			list.AddRange(right._components);
		}
		list.Sort(CompareNamedUnits);
		ReadOnlyCollection<ScientificUnit> readOnlyCollection = SimplifyComponents(list);
		return (readOnlyCollection.Count == 1) ? readOnlyCollection[0] : new ScientificUnit(readOnlyCollection);
	}

	public static ScientificUnit Divide(ScientificUnit left, ScientificUnit right)
	{
		left.GuardParam("left").NotNull();
		right.GuardParam("right").NotNull().IsCombinableNamedUnit();
		ScientificUnit right2 = right.RaiseToPower(RationalInt32.MinusOne);
		return Multiply(left, right2);
	}

	public static ScientificUnit operator *(ScientificUnit left, ScientificUnit right)
	{
		return Multiply(left, right);
	}

	public static ScientificUnit operator /(ScientificUnit left, ScientificUnit right)
	{
		return Divide(left, right);
	}

	protected override string ToStringCore(string format, IFormatProvider provider)
	{
		StandardFormat standardFormat = Unit.MatchStandardFormatArgument(format, StandardFormat.Symbol, StandardFormat.Name, StandardFormat.PluralName);
		if (standardFormat == StandardFormat.Unrecognized)
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder();
		if (IsNamedUnit)
		{
			bool usePreferredNames = true;
			AppendUnitString(stringBuilder, standardFormat, _prefix, _namedUnit, _power, usePreferredNames);
		}
		else
		{
			int num = -1;
			int num2 = 0;
			int num3 = 0;
			bool flag = false;
			for (int i = 0; i < _components.Count; i++)
			{
				ScientificUnit scientificUnit = _components[i];
				if (scientificUnit.Power.Denominator == 1 && scientificUnit.Power.Numerator >= -3 && scientificUnit.Power.Numerator <= 3)
				{
					num2++;
				}
				flag = scientificUnit.Power.Numerator < 0;
				if (flag)
				{
					num3++;
				}
				else
				{
					num = i;
				}
			}
			bool flag2 = num3 switch
			{
				1 => flag, 
				0 => true, 
				_ => false, 
			};
			bool flag3 = flag2 && num2 == _components.Count;
			bool flag4 = standardFormat == StandardFormat.Symbol;
			for (int j = 0; j < _components.Count; j++)
			{
				ScientificUnit scientificUnit2 = _components[j];
				NamedUnit namedUnit = scientificUnit2._namedUnit;
				SIPrefix prefix = scientificUnit2._prefix;
				RationalInt32 power = scientificUnit2._power;
				StandardFormat format2;
				if (standardFormat != StandardFormat.PluralName)
				{
					format2 = standardFormat;
				}
				else
				{
					format2 = ((j == num) ? StandardFormat.PluralName : StandardFormat.Name);
				}
				bool flag5 = scientificUnit2.Power.Numerator < 0 && (flag3 || (flag2 && flag4));
				string value;
				if (j == 0)
				{
					value = "";
				}
				else if (flag5)
				{
					value = (flag4 ? "⁄" : " per ");
					power = new RationalInt32(-power.Numerator, power.Denominator);
				}
				else
				{
					value = (flag4 ? "\u202f" : " ");
				}
				stringBuilder.Append(value);
				AppendUnitString(stringBuilder, format2, prefix, namedUnit, power, flag3);
			}
		}
		return stringBuilder.ToString();
	}

	public static bool TryParse(string input, IFormatProvider provider, out ScientificUnit unit)
	{
		CultureInfo culture = (provider as CultureInfo) ?? CultureInfo.CurrentCulture;
		unit = AttemptParse(input ?? "", culture);
		return unit != null;
	}

	public static bool TryParse(string input, out ScientificUnit unit)
	{
		return TryParse(input, null, out unit);
	}

	public static ScientificUnit Parse(string input, IFormatProvider provider)
	{
		TryParse(input, provider, out var unit);
		unit.GuardParam("input").ParseSuccessful(input, typeof(ScientificUnit));
		return unit;
	}

	public static ScientificUnit Parse(string input)
	{
		return Parse(input, null);
	}

	protected override IUnitConverter<TData> CreateConverter<TData>(Unit to)
	{
		ScientificUnit other = to as ScientificUnit;
		return other.GetValueOrDefault((ScientificUnit o) => CreateConverter<TData>(this, other));
	}

	public bool Equals(ScientificUnit other)
	{
		bool flag;
		if (object.ReferenceEquals(null, other))
		{
			flag = false;
		}
		else if (object.ReferenceEquals(this, other))
		{
			flag = true;
		}
		else if (object.ReferenceEquals(this, DegreeCelsius) || object.ReferenceEquals(other, DegreeCelsius))
		{
			flag = false;
		}
		else
		{
			ReadOnlyCollection<ScientificUnit> formula = GetFormula();
			ReadOnlyCollection<ScientificUnit> formula2 = other.GetFormula();
			flag = formula.Count == formula2.Count;
			int num = 0;
			while (flag && num < formula.Count)
			{
				ScientificUnit scientificUnit = formula[num];
				ScientificUnit scientificUnit2 = formula2[num];
				flag = scientificUnit._namedUnit == scientificUnit2._namedUnit && scientificUnit._prefix == scientificUnit2._prefix && scientificUnit._power == scientificUnit2._power;
				num++;
			}
		}
		return flag;
	}

	protected override bool EqualsCore(Unit other)
	{
		return Equals(other as ScientificUnit);
	}

	protected override int GetHashCodeCore()
	{
		int num = _namedUnit.GetHashCode();
		ReadOnlyCollection<ScientificUnit> formula = GetFormula();
		foreach (ScientificUnit item in formula)
		{
			num = ((num << 5) + num) ^ item._namedUnit.GetHashCode();
			num = ((num << 5) + num) ^ item._prefix.GetHashCode();
			num = ((num << 5) + num) ^ item._power.GetHashCode();
		}
		return num;
	}

	private ScientificUnit(Dimension dimension)
	{
		_namedUnit = (NamedUnit)dimension;
		_prefix = GetNamedUnitPrefix(_namedUnit);
		_power = RationalInt32.One;
		_components = null;
		_formula = new ReadOnlyCollection<ScientificUnit>(new ScientificUnit[1] { this });
	}

	private ScientificUnit(NamedUnit namedUnit, params ScientificUnit[] components)
		: this(namedUnit, SIPrefix.None, RationalInt32.One, new ReadOnlyCollection<ScientificUnit>(components))
	{
	}

	private ScientificUnit(NamedUnit namedUnit, SIPrefix prefix, RationalInt32 power, ReadOnlyCollection<ScientificUnit> components)
	{
		_namedUnit = namedUnit;
		_prefix = prefix;
		_power = power;
		_components = components;
	}

	private ScientificUnit(ReadOnlyCollection<ScientificUnit> components)
	{
		_namedUnit = NamedUnit.compound_unit;
		_prefix = SIPrefix.None;
		_power = RationalInt32.One;
		_components = components;
	}

	private static bool IsBaseNamedUnit(NamedUnit namedUnit)
	{
		switch (namedUnit)
		{
		case NamedUnit.Meter:
		case NamedUnit.Kilogram:
		case NamedUnit.Second:
		case NamedUnit.Ampere:
		case NamedUnit.Kelvin:
		case NamedUnit.Mole:
		case NamedUnit.Candela:
			return true;
		default:
			return false;
		}
	}

	private static SIPrefix GetNamedUnitPrefix(NamedUnit namedUnit)
	{
		if (namedUnit != NamedUnit.Kilogram)
		{
			return SIPrefix.None;
		}
		return SIPrefix.Kilo;
	}

	private static bool IsUnmodifiedNamedUnit(NamedUnit namedUnit, SIPrefix prefix, RationalInt32 power)
	{
		SIPrefix namedUnitPrefix = GetNamedUnitPrefix(namedUnit);
		if (prefix == namedUnitPrefix)
		{
			return power == RationalInt32.One;
		}
		return false;
	}

	private static ScientificUnit CreateNamedUnit(NamedUnit namedUnit)
	{
		ScientificUnit scientificUnit;
		switch (namedUnit)
		{
		case NamedUnit.Meter:
		case NamedUnit.Kilogram:
		case NamedUnit.Second:
		case NamedUnit.Ampere:
		case NamedUnit.Kelvin:
		case NamedUnit.Mole:
		case NamedUnit.Candela:
			scientificUnit = new ScientificUnit((Dimension)namedUnit);
			break;
		case NamedUnit.Gram:
			scientificUnit = Kilogram.ChangePrefix(SIPrefix.None);
			break;
		case NamedUnit.One:
			scientificUnit = new ScientificUnit(namedUnit, new ScientificUnit[0]);
			scientificUnit._formula = scientificUnit._components;
			break;
		case NamedUnit.DegreeCelsius:
			scientificUnit = new ScientificUnit(namedUnit, Kelvin);
			break;
		case NamedUnit.Radian:
			scientificUnit = new ScientificUnit(namedUnit, Meter, Meter.RaiseToPower(-1));
			break;
		case NamedUnit.Hertz:
			scientificUnit = new ScientificUnit(namedUnit, Second.RaiseToPower(-1));
			break;
		case NamedUnit.Newton:
			scientificUnit = new ScientificUnit(namedUnit, Meter, Kilogram, Second.RaiseToPower(-2));
			break;
		case NamedUnit.Pascal:
			scientificUnit = new ScientificUnit(namedUnit, Newton, Meter.RaiseToPower(-2));
			break;
		case NamedUnit.Joule:
			scientificUnit = new ScientificUnit(namedUnit, Newton, Meter);
			break;
		case NamedUnit.Watt:
			scientificUnit = new ScientificUnit(namedUnit, Joule, Second.RaiseToPower(-1));
			break;
		case NamedUnit.Volt:
			scientificUnit = new ScientificUnit(namedUnit, Watt, Ampere.RaiseToPower(-1));
			break;
		case NamedUnit.Ohm:
			scientificUnit = new ScientificUnit(namedUnit, Volt, Ampere.RaiseToPower(-1));
			break;
		default:
			scientificUnit = One;
			break;
		}
		return scientificUnit;
	}

	private static ScientificUnit CreatePrecomposedUnit(PrecomposedUnit precomposedUnit)
	{
		return new ScientificUnit(new ReadOnlyCollection<ScientificUnit>(precomposedUnit switch
		{
			PrecomposedUnit.MeterPerSecond => (IList<ScientificUnit>)new ScientificUnit[2]
			{
				Meter,
				Second.RaiseToPower(-1)
			}, 
			PrecomposedUnit.MeterPerSecondSquared => new ScientificUnit[2]
			{
				Meter,
				Second.RaiseToPower(-2)
			}, 
			_ => new ScientificUnit[0], 
		}));
	}

	private ReadOnlyCollection<ScientificUnit> GetComponentsForModifiedUnit()
	{
		return new ReadOnlyCollection<ScientificUnit>(new ScientificUnit[1] { this });
	}

	private static int CompareNamedUnits(ScientificUnit left, ScientificUnit right)
	{
		int num = left._namedUnit.CompareTo(right._namedUnit);
		if (num != 0)
		{
			return num;
		}
		RationalInt32 power = left.Power;
		RationalInt32 power2 = right.Power;
		int num2 = Math.Sign(power.Numerator);
		int num3 = Math.Sign(power2.Numerator);
		int num4 = ((num2 == num3) ? power.CompareTo(power2) : num3.CompareTo(num2));
		if (num4 != 0)
		{
			return num4;
		}
		return left.Prefix.CompareTo(right.Prefix);
	}

	private static ReadOnlyCollection<ScientificUnit> CreateFormula(ReadOnlyCollection<ScientificUnit> components, SIPrefix outerPrefix, RationalInt32 outerPower)
	{
		List<ScientificUnit> list = new List<ScientificUnit>(components.SelectMany((ScientificUnit component) => component.GetFormula()));
		list.Sort(CompareNamedUnits);
		return SimplifyComponents(list, outerPrefix, outerPower);
	}

	private static ReadOnlyCollection<ScientificUnit> SimplifyComponents(List<ScientificUnit> units, SIPrefix outerPrefix, RationalInt32 outerPower)
	{
		for (int i = 0; i < units.Count; i++)
		{
			int j = i + 1;
			ScientificUnit scientificUnit;
			for (scientificUnit = units[i]; j < units.Count && scientificUnit._namedUnit == units[j]._namedUnit && scientificUnit.Prefix == units[j].Prefix; j++)
			{
			}
			int num = j - i;
			if (num == 1)
			{
				ScientificUnit value = scientificUnit.RaiseToPower(outerPower);
				units[i] = value;
				continue;
			}
			RationalInt32 zero = RationalInt32.Zero;
			RationalInt32 rationalInt = RationalInt32.MinValue;
			for (int k = i; k < j; k++)
			{
				ScientificUnit scientificUnit2 = units[k];
				RationalInt32 power = scientificUnit2.Power;
				zero += power;
				if (power > rationalInt)
				{
					rationalInt = power;
				}
			}
			units.RemoveRange(i, num);
			if (zero == RationalInt32.Zero && i == 0 && units.Count == 0)
			{
				RationalInt32 rationalInt2 = RationalInt32.Inverse(scientificUnit.Power);
				RationalInt32 power2 = rationalInt2 * rationalInt * outerPower;
				ScientificUnit scientificUnit3 = scientificUnit.RaiseToPower(power2);
				ScientificUnit item = scientificUnit3.RaiseToPower(RationalInt32.MinusOne);
				units.Insert(i, scientificUnit3);
				i++;
				units.Insert(i, item);
			}
			else if (zero != RationalInt32.Zero)
			{
				RationalInt32 rationalInt3 = RationalInt32.Inverse(scientificUnit.Power);
				RationalInt32 power3 = rationalInt3 * zero * outerPower;
				ScientificUnit item2 = scientificUnit.RaiseToPower(power3);
				units.Insert(i, item2);
			}
		}
		SIPrefix sIPrefix = outerPrefix;
		int num2 = 0;
		while (sIPrefix != SIPrefix.None && num2 < 3)
		{
			bool flag = num2 > 0;
			bool flag2 = num2 > 1;
			int num3 = 0;
			while (sIPrefix != SIPrefix.None && num3 < units.Count)
			{
				ScientificUnit scientificUnit4 = units[num3];
				SIPrefix sIPrefix2 = (SIPrefix)((int)scientificUnit4.Prefix + (int)sIPrefix);
				if ((flag || sIPrefix2 == sIPrefix) && (flag2 || sIPrefix2.IsDefined()))
				{
					RationalInt32 rationalInt4 = RationalInt32.Normalize(scientificUnit4.Power / outerPower);
					if (rationalInt4 == RationalInt32.One)
					{
						scientificUnit4 = scientificUnit4.ChangePrefix(sIPrefix);
						sIPrefix = SIPrefix.None;
					}
					else if (rationalInt4 == RationalInt32.MinusOne)
					{
						sIPrefix = (SIPrefix)(0 - sIPrefix);
						scientificUnit4 = scientificUnit4.ChangePrefix(sIPrefix);
						sIPrefix = SIPrefix.None;
					}
					units[num3] = scientificUnit4;
				}
				num3++;
			}
			num2++;
		}
		ScientificUnit[] array = new ScientificUnit[units.Count];
		units.CopyTo(array);
		return new ReadOnlyCollection<ScientificUnit>(array);
	}

	private static ReadOnlyCollection<ScientificUnit> SimplifyComponents(List<ScientificUnit> units)
	{
		return SimplifyComponents(units, SIPrefix.None, RationalInt32.One);
	}

	private static IUnitConverter<TData> CreateConverter<TData>(ScientificUnit from, ScientificUnit to)
	{
		IUnitConverter<TData> unitConverter;
		if (object.ReferenceEquals(from, DegreeCelsius) || object.ReferenceEquals(to, DegreeCelsius))
		{
			if ((from._namedUnit != NamedUnit.Kelvin && to._namedUnit != NamedUnit.Kelvin) || from._power != RationalInt32.One || to._power != RationalInt32.One)
			{
				unitConverter = null;
			}
			else
			{
				RationalInt32 power = (int)from.Prefix;
				RationalInt32 offset = new RationalInt32(-27315, 100);
				unitConverter = PowerOffsetUnitConverter.Create<TData>(from, to, power, offset);
				if (from._namedUnit != NamedUnit.Kelvin)
				{
					unitConverter = new ReversedUnitConverter<TData>(unitConverter);
				}
			}
		}
		else
		{
			ReadOnlyCollection<ScientificUnit> formula = from.GetFormula();
			GetConversionPowers(formula, out var conversionPower, out var dimensionPowers);
			ReadOnlyCollection<ScientificUnit> formula2 = to.GetFormula();
			GetConversionPowers(formula2, out var conversionPower2, out var dimensionPowers2);
			if (Enumerable.SequenceEqual(dimensionPowers, dimensionPowers2))
			{
				RationalInt32 power2 = conversionPower - conversionPower2;
				unitConverter = PowerOffsetUnitConverter.Create<TData>(from, to, power2);
			}
			else
			{
				unitConverter = null;
			}
		}
		return unitConverter;
	}

	private static void GetConversionPowers(ReadOnlyCollection<ScientificUnit> formula, out RationalInt32 conversionPower, out RationalInt32[] dimensionPowers)
	{
		conversionPower = 0;
		dimensionPowers = new RationalInt32[7];
		foreach (ScientificUnit item in formula)
		{
			Dimension namedUnit = (Dimension)item._namedUnit;
			int num = (int)(namedUnit - 1);
			dimensionPowers[num] += item.Power;
			int prefix = (int)item.Prefix;
			RationalInt32 rationalInt = prefix * item.Power;
			conversionPower += rationalInt;
		}
	}

	private static void AppendUnitString(StringBuilder result, StandardFormat format, SIPrefix prefix, NamedUnit namedUnit, RationalInt32 power, bool usePreferredNames)
	{
		if (format == StandardFormat.PluralName && power.Numerator < 0)
		{
			format = StandardFormat.Name;
		}
		string value;
		if (power == RationalInt32.One)
		{
			value = "";
		}
		else
		{
			int num = Math.Abs(power.Numerator);
			if (!usePreferredNames || format == StandardFormat.Symbol || power.Denominator != 1 || num > 3)
			{
				value = "^" + power.ToString();
			}
			else
			{
				if (power.Numerator < 0)
				{
					result.Append("per ");
				}
				if (num > 1)
				{
					if (namedUnit == NamedUnit.Meter)
					{
						result.Append((num == 2) ? "square " : "cubic ");
						value = "";
					}
					else
					{
						value = ((num == 2) ? " squared" : " cubed");
					}
				}
				else
				{
					value = "";
				}
			}
		}
		result.Append(GetString(prefix, format));
		result.Append(GetString(namedUnit, format));
		result.Append(value);
	}

	private static ScientificUnit AttemptParse(string input, CultureInfo culture)
	{
		int i;
		for (i = 0; i < input.Length && char.IsWhiteSpace(input, i); i++)
		{
		}
		char c = GetCurrentCharacter(input, i);
		ParseInfo[] source = ParseInfoByCharacter[c];
		List<MatchInfo> list = (from p in source
			where IsValidNextMatch(ParseKind.PostOperator, p.Kind)
			select new MatchInfo(p)).ToList();
		List<MatchInfo> list2 = new List<MatchInfo>();
		while (i < input.Length && list.Count + list2.Count > 0)
		{
			if (!char.IsWhiteSpace(c))
			{
				list2.Clear();
			}
			c = GetNextCharacter(input, ref i);
			for (int num = list.Count - 1; num >= 0; num--)
			{
				MatchInfo matchInfo = list[num];
				if (matchInfo.ParseInfo.MatchesCharacter(input, i, culture, matchInfo.Position))
				{
					matchInfo.Position++;
				}
				else
				{
					list.RemoveAt(num);
					if (matchInfo.FinalizeCurrentMatch(input, i, culture))
					{
						list2.Add(matchInfo);
					}
				}
			}
			if (list2.Count > 0)
			{
				UpdateWorkingSet(list, list2, c, i);
			}
		}
		IEnumerable<ScientificUnit> source2 = list2.Select((MatchInfo match) => match.FinalizeUnitMatch()).WhereNotNull().Distinct();
		return source2.FirstOrDefault();
	}

	private static void UpdateWorkingSet(List<MatchInfo> workingSet, List<MatchInfo> completed, char next, int position)
	{
		ParseInfo[] array = ParseInfoByCharacter[next];
		foreach (MatchInfo item in completed)
		{
			ParseKind kind = item.ParseInfo.Kind;
			bool isSymbol = item.ParseInfo.IsSymbol;
			if (item.HasMatchedOperator(PostOperator.Exponent))
			{
				workingSet.Add(new MatchInfo(ParseInfo.Integer, item, position));
				continue;
			}
			if (item.HasMatchedOperator(PostOperator.Divide) && item.LastMatch.ParseInfo.Kind == ParseKind.Integer)
			{
				workingSet.Add(new MatchInfo(ParseInfo.Integer, item, position));
			}
			ParseInfo[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				ParseInfo parseInfo = array2[i];
				if (IsValidNextMatch(kind, parseInfo.Kind) && parseInfo.IsSymbol == isSymbol)
				{
					workingSet.Add(new MatchInfo(parseInfo, item, position));
				}
			}
		}
	}

	private static char GetNextCharacter(string input, ref int position)
	{
		position++;
		return GetCurrentCharacter(input, position);
	}

	private static char GetCurrentCharacter(string input, int position)
	{
		return (position < input.Length) ? input[position] : '\0';
	}

	private static bool EqualCharacter(string left, int leftCharIndex, string right, int rightCharIndex, CultureInfo culture)
	{
		int num = string.Compare(left, leftCharIndex, right, rightCharIndex, 1, culture, CompareOptions.None);
		return num == 0;
	}

	private static bool EqualSubstring(string input, int inputIndex, string substring, CultureInfo culture)
	{
		int num = string.Compare(input, inputIndex, substring, 0, substring.Length, culture, CompareOptions.None);
		return num == 0;
	}

	private static bool IsValidNextMatch(ParseKind current, ParseKind next)
	{
		switch (current)
		{
		case ParseKind.Prefix:
			return next == ParseKind.Unit;
		case ParseKind.Unit:
		case ParseKind.Integer:
			switch (next)
			{
			case ParseKind.Prefix:
			case ParseKind.Unit:
			case ParseKind.PreOperator:
			case ParseKind.PostOperator:
				return true;
			default:
				return false;
			}
		case ParseKind.PreOperator:
			switch (next)
			{
			case ParseKind.Prefix:
			case ParseKind.Unit:
				return true;
			default:
				return false;
			}
		case ParseKind.PostOperator:
			switch (next)
			{
			case ParseKind.Prefix:
			case ParseKind.Unit:
			case ParseKind.PreOperator:
				return true;
			default:
				return false;
			}
		default:
			return false;
		}
	}

	private static bool IsParseCharacter(char c)
	{
		switch (c)
		{
		case '*':
		case '-':
		case '.':
		case '/':
		case '1':
		case 'A':
		case 'E':
		case 'G':
		case 'H':
		case 'J':
		case 'K':
		case 'M':
		case 'N':
		case 'P':
		case 'T':
		case 'V':
		case 'W':
		case 'Y':
		case 'Z':
		case '^':
		case 'a':
		case 'c':
		case 'd':
		case 'e':
		case 'f':
		case 'g':
		case 'h':
		case 'j':
		case 'k':
		case 'm':
		case 'n':
		case 'o':
		case 'p':
		case 'r':
		case 's':
		case 't':
		case 'u':
		case 'v':
		case 'w':
		case 'y':
		case 'z':
		case '°':
		case '·':
		case 'μ':
		case '⁄':
		case 'Ω':
			return true;
		default:
			return false;
		}
	}

	private static ParseInfo[] GetParseInfosForCharacter(char c)
	{
		switch (c)
		{
		case '-':
		{
			ParseInfo[] array = new ParseInfo[1];
			ref ParseInfo reference38 = ref array[0];
			bool lastCharacterOptional = false;
			reference38 = new ParseInfo(PostOperator.Multiply, "-", lastCharacterOptional);
			return array;
		}
		case '*':
		{
			ParseInfo[] array18 = new ParseInfo[2];
			ref ParseInfo reference36 = ref array18[0];
			bool isSymbol14 = true;
			reference36 = new ParseInfo(PostOperator.Multiply, "*", isSymbol14);
			ref ParseInfo reference37 = ref array18[1];
			bool isSymbol15 = false;
			reference37 = new ParseInfo(PostOperator.Multiply, "*", isSymbol15);
			return array18;
		}
		case '.':
		{
			ParseInfo[] array17 = new ParseInfo[2];
			ref ParseInfo reference34 = ref array17[0];
			bool isSymbol12 = true;
			reference34 = new ParseInfo(PostOperator.Multiply, ".", isSymbol12);
			ref ParseInfo reference35 = ref array17[1];
			bool isSymbol13 = false;
			reference35 = new ParseInfo(PostOperator.Multiply, ".", isSymbol13);
			return array17;
		}
		case '/':
		{
			ParseInfo[] array16 = new ParseInfo[2];
			ref ParseInfo reference32 = ref array16[0];
			bool isSymbol10 = true;
			reference32 = new ParseInfo(PostOperator.Divide, "/", isSymbol10);
			ref ParseInfo reference33 = ref array16[1];
			bool isSymbol11 = false;
			reference33 = new ParseInfo(PostOperator.Divide, "/", isSymbol11);
			return array16;
		}
		case '^':
		{
			ParseInfo[] array15 = new ParseInfo[2];
			ref ParseInfo reference30 = ref array15[0];
			bool isSymbol8 = true;
			reference30 = new ParseInfo(PostOperator.Exponent, "^", isSymbol8);
			ref ParseInfo reference31 = ref array15[1];
			bool isSymbol9 = false;
			reference31 = new ParseInfo(PostOperator.Exponent, "^", isSymbol9);
			return array15;
		}
		case '⁄':
		{
			ParseInfo[] array14 = new ParseInfo[2];
			ref ParseInfo reference28 = ref array14[0];
			bool isSymbol6 = true;
			reference28 = new ParseInfo(PostOperator.Divide, "⁄", isSymbol6);
			ref ParseInfo reference29 = ref array14[1];
			bool isSymbol7 = false;
			reference29 = new ParseInfo(PostOperator.Divide, "⁄", isSymbol7);
			return array14;
		}
		case '°':
			return new ParseInfo[1]
			{
				new ParseInfo(NamedUnit.DegreeCelsius, "°C")
			};
		case '·':
		{
			ParseInfo[] array13 = new ParseInfo[2];
			ref ParseInfo reference26 = ref array13[0];
			bool isSymbol4 = true;
			reference26 = new ParseInfo(PostOperator.Multiply, "·", isSymbol4);
			ref ParseInfo reference27 = ref array13[1];
			bool isSymbol5 = false;
			reference27 = new ParseInfo(PostOperator.Multiply, "·", isSymbol5);
			return array13;
		}
		case '1':
			return new ParseInfo[1]
			{
				new ParseInfo(NamedUnit.One, "1")
			};
		case 'a':
		{
			ParseInfo[] array12 = new ParseInfo[3]
			{
				new ParseInfo(SIPrefix.Atto, "a"),
				new ParseInfo(SIPrefix.Atto, "atto"),
				default
			};
			ref ParseInfo reference25 = ref array12[2];
			bool lastCharacterOptional14 = true;
			reference25 = new ParseInfo(NamedUnit.Ampere, "amperes", lastCharacterOptional14);
			return array12;
		}
		case 'A':
			return new ParseInfo[1]
			{
				new ParseInfo(NamedUnit.Ampere, "A")
			};
		case 'c':
		{
			ParseInfo[] array11 = new ParseInfo[6]
			{
				new ParseInfo(SIPrefix.Centi, "c"),
				new ParseInfo(NamedUnit.Candela, "cd"),
				new ParseInfo(SIPrefix.Centi, "centi"),
				default,
				default,
				default
			};
			ref ParseInfo reference22 = ref array11[3];
			bool isSymbol2 = false;
			reference22 = new ParseInfo(PreOperator.Cubic, "cubic", isSymbol2);
			ref ParseInfo reference23 = ref array11[4];
			bool isSymbol3 = false;
			reference23 = new ParseInfo(PostOperator.Cubed, "cubed", isSymbol3);
			ref ParseInfo reference24 = ref array11[5];
			bool lastCharacterOptional13 = true;
			reference24 = new ParseInfo(NamedUnit.Candela, "candelas", lastCharacterOptional13);
			return array11;
		}
		case 'd':
		{
			ParseInfo[] array10 = new ParseInfo[6]
			{
				new ParseInfo(SIPrefix.Deci, "d"),
				new ParseInfo(SIPrefix.Deca, "da"),
				new ParseInfo(SIPrefix.Deca, "deca"),
				new ParseInfo(SIPrefix.Deci, "deci"),
				default,
				default
			};
			ref ParseInfo reference20 = ref array10[4];
			bool lastCharacterOptional11 = false;
			reference20 = new ParseInfo(NamedUnit.DegreeCelsius, "degree Celsius", lastCharacterOptional11);
			ref ParseInfo reference21 = ref array10[5];
			bool lastCharacterOptional12 = false;
			reference21 = new ParseInfo(NamedUnit.DegreeCelsius, "degrees Celsius", lastCharacterOptional12);
			return array10;
		}
		case 'e':
			return new ParseInfo[1]
			{
				new ParseInfo(SIPrefix.Exa, "exa")
			};
		case 'E':
			return new ParseInfo[1]
			{
				new ParseInfo(SIPrefix.Exa, "E")
			};
		case 'f':
			return new ParseInfo[2]
			{
				new ParseInfo(SIPrefix.Femto, "f"),
				new ParseInfo(SIPrefix.Femto, "femto")
			};
		case 'g':
		{
			ParseInfo[] array9 = new ParseInfo[3]
			{
				new ParseInfo(NamedUnit.Gram, "g"),
				new ParseInfo(SIPrefix.Giga, "giga"),
				default
			};
			ref ParseInfo reference19 = ref array9[2];
			bool lastCharacterOptional10 = true;
			reference19 = new ParseInfo(NamedUnit.Gram, "grams", lastCharacterOptional10);
			return array9;
		}
		case 'G':
			return new ParseInfo[1]
			{
				new ParseInfo(SIPrefix.Giga, "G")
			};
		case 'h':
		{
			ParseInfo[] array8 = new ParseInfo[3]
			{
				new ParseInfo(SIPrefix.Hecto, "h"),
				new ParseInfo(SIPrefix.Hecto, "hecto"),
				default
			};
			ref ParseInfo reference18 = ref array8[2];
			bool lastCharacterOptional9 = false;
			reference18 = new ParseInfo(NamedUnit.Hertz, "hertz", lastCharacterOptional9);
			return array8;
		}
		case 'H':
			return new ParseInfo[1]
			{
				new ParseInfo(NamedUnit.Hertz, "Hz")
			};
		case 'j':
		{
			ParseInfo[] array7 = new ParseInfo[1];
			ref ParseInfo reference17 = ref array7[0];
			bool lastCharacterOptional8 = true;
			reference17 = new ParseInfo(NamedUnit.Joule, "joules", lastCharacterOptional8);
			return array7;
		}
		case 'J':
			return new ParseInfo[1]
			{
				new ParseInfo(NamedUnit.Joule, "J")
			};
		case 'k':
		{
			ParseInfo[] array6 = new ParseInfo[3]
			{
				new ParseInfo(SIPrefix.Kilo, "k"),
				new ParseInfo(SIPrefix.Kilo, "kilo"),
				default
			};
			ref ParseInfo reference16 = ref array6[2];
			bool lastCharacterOptional7 = true;
			reference16 = new ParseInfo(NamedUnit.Kelvin, "kelvins", lastCharacterOptional7);
			return array6;
		}
		case 'K':
			return new ParseInfo[1]
			{
				new ParseInfo(NamedUnit.Kelvin, "K")
			};
		case 'm':
		{
			ParseInfo[] array5 = new ParseInfo[8]
			{
				new ParseInfo(SIPrefix.Milli, "m"),
				new ParseInfo(NamedUnit.Meter, "m"),
				new ParseInfo(NamedUnit.Mole, "mol"),
				new ParseInfo(SIPrefix.Mega, "mega"),
				new ParseInfo(SIPrefix.Milli, "milli"),
				new ParseInfo(SIPrefix.Micro, "micro"),
				default,
				default
			};
			ref ParseInfo reference14 = ref array5[6];
			bool lastCharacterOptional5 = true;
			reference14 = new ParseInfo(NamedUnit.Mole, "moles", lastCharacterOptional5);
			ref ParseInfo reference15 = ref array5[7];
			bool lastCharacterOptional6 = true;
			reference15 = new ParseInfo(NamedUnit.Meter, "meters", lastCharacterOptional6);
			return array5;
		}
		case 'M':
			return new ParseInfo[1]
			{
				new ParseInfo(SIPrefix.Mega, "M")
			};
		case 'n':
		{
			ParseInfo[] array4 = new ParseInfo[3]
			{
				new ParseInfo(SIPrefix.Nano, "n"),
				new ParseInfo(SIPrefix.Nano, "nano"),
				default
			};
			ref ParseInfo reference13 = ref array4[2];
			bool lastCharacterOptional4 = true;
			reference13 = new ParseInfo(NamedUnit.Newton, "newtons", lastCharacterOptional4);
			return array4;
		}
		case 'N':
			return new ParseInfo[1]
			{
				new ParseInfo(NamedUnit.Newton, "N")
			};
		case 'o':
		{
			ParseInfo[] array3 = new ParseInfo[2];
			ref ParseInfo reference11 = ref array3[0];
			bool lastCharacterOptional2 = false;
			reference11 = new ParseInfo(NamedUnit.One, "one", lastCharacterOptional2);
			ref ParseInfo reference12 = ref array3[1];
			bool lastCharacterOptional3 = true;
			reference12 = new ParseInfo(NamedUnit.Ohm, "ohms", lastCharacterOptional3);
			return array3;
		}
		case 'p':
		{
			ParseInfo[] array2 = new ParseInfo[5]
			{
				new ParseInfo(SIPrefix.Pico, "p"),
				default,
				default,
				default,
				default
			};
			ref ParseInfo reference7 = ref array2[1];
			bool isSymbol = false;
			reference7 = new ParseInfo(PostOperator.Divide, "per", isSymbol);
			ref ParseInfo reference8 = ref array2[2];
			reference8 = new ParseInfo(SIPrefix.Peta, "peta");
			ref ParseInfo reference9 = ref array2[3];
			reference9 = new ParseInfo(SIPrefix.Pico, "pico");
			ref ParseInfo reference10 = ref array2[4];
			bool lastCharacterOptional = true;
			reference10 = new ParseInfo(NamedUnit.Pascal, "pascals", lastCharacterOptional);
			return array2;
		}
		case 'P':
			return new ParseInfo[2]
			{
				new ParseInfo(SIPrefix.Peta, "P"),
				new ParseInfo(NamedUnit.Pascal, "Pa")
			};
		case 'r':
		{
			ParseInfo[] array = new ParseInfo[2]
			{
				new ParseInfo(NamedUnit.Radian, "rad"),
				default
			};
			ref ParseInfo reference6 = ref array[1];
			bool lastCharacterOptional = true;
			reference6 = new ParseInfo(NamedUnit.Radian, "radians", lastCharacterOptional);
			return array;
		}
		case 's':
		{
			ParseInfo[] array = new ParseInfo[4]
			{
				new ParseInfo(NamedUnit.Second, "s"),
				default,
				default,
				default
			};
			ref ParseInfo reference3 = ref array[1];
			bool lastCharacterOptional = false;
			reference3 = new ParseInfo(PreOperator.Square, "square", lastCharacterOptional);
			ref ParseInfo reference4 = ref array[2];
			lastCharacterOptional = true;
			reference4 = new ParseInfo(NamedUnit.Second, "seconds", lastCharacterOptional);
			ref ParseInfo reference5 = ref array[3];
			lastCharacterOptional = false;
			reference5 = new ParseInfo(PostOperator.Squared, "squared", lastCharacterOptional);
			return array;
		}
		case 't':
			return new ParseInfo[1]
			{
				new ParseInfo(SIPrefix.Tera, "tera")
			};
		case 'T':
			return new ParseInfo[1]
			{
				new ParseInfo(SIPrefix.Tera, "T")
			};
		case 'u':
			return new ParseInfo[1]
			{
				new ParseInfo(SIPrefix.Micro, "u")
			};
		case 'v':
		{
			ParseInfo[] array = new ParseInfo[1];
			ref ParseInfo reference2 = ref array[0];
			bool lastCharacterOptional = true;
			reference2 = new ParseInfo(NamedUnit.Volt, "volts", lastCharacterOptional);
			return array;
		}
		case 'V':
			return new ParseInfo[1]
			{
				new ParseInfo(NamedUnit.Volt, "V")
			};
		case 'w':
		{
			ParseInfo[] array = new ParseInfo[1];
			ref ParseInfo reference = ref array[0];
			bool lastCharacterOptional = true;
			reference = new ParseInfo(NamedUnit.Watt, "watts", lastCharacterOptional);
			return array;
		}
		case 'W':
			return new ParseInfo[1]
			{
				new ParseInfo(NamedUnit.Watt, "W")
			};
		case 'y':
			return new ParseInfo[3]
			{
				new ParseInfo(SIPrefix.Yocto, "y"),
				new ParseInfo(SIPrefix.Yotta, "yotta"),
				new ParseInfo(SIPrefix.Yocto, "yocto")
			};
		case 'Y':
			return new ParseInfo[1]
			{
				new ParseInfo(SIPrefix.Yotta, "Y")
			};
		case 'z':
			return new ParseInfo[3]
			{
				new ParseInfo(SIPrefix.Zepto, "z"),
				new ParseInfo(SIPrefix.Zetta, "zetta"),
				new ParseInfo(SIPrefix.Zepto, "zepto")
			};
		case 'Z':
			return new ParseInfo[1]
			{
				new ParseInfo(SIPrefix.Zetta, "Z")
			};
		case 'μ':
			return new ParseInfo[1]
			{
				new ParseInfo(SIPrefix.Micro, "μ")
			};
		case 'Ω':
			return new ParseInfo[1]
			{
				new ParseInfo(NamedUnit.Ohm, "Ω")
			};
		default:
			return NoParseInfos;
		}
	}

	private static string GetString(SIPrefix prefix, StandardFormat format)
	{
		return prefix switch
		{
			SIPrefix.Yotta => (format == StandardFormat.Symbol) ? "Y" : "yotta", 
			SIPrefix.Zetta => (format == StandardFormat.Symbol) ? "Z" : "zetta", 
			SIPrefix.Exa => (format == StandardFormat.Symbol) ? "E" : "exa", 
			SIPrefix.Peta => (format == StandardFormat.Symbol) ? "P" : "peta", 
			SIPrefix.Tera => (format == StandardFormat.Symbol) ? "T" : "tera", 
			SIPrefix.Giga => (format == StandardFormat.Symbol) ? "G" : "giga", 
			SIPrefix.Mega => (format == StandardFormat.Symbol) ? "M" : "mega", 
			SIPrefix.Kilo => (format == StandardFormat.Symbol) ? "k" : "kilo", 
			SIPrefix.Hecto => (format == StandardFormat.Symbol) ? "h" : "hecto", 
			SIPrefix.Deca => (format == StandardFormat.Symbol) ? "da" : "deca", 
			SIPrefix.None => "", 
			SIPrefix.Deci => (format == StandardFormat.Symbol) ? "d" : "deci", 
			SIPrefix.Centi => (format == StandardFormat.Symbol) ? "c" : "centi", 
			SIPrefix.Milli => (format == StandardFormat.Symbol) ? "m" : "milli", 
			SIPrefix.Micro => (format == StandardFormat.Symbol) ? "μ" : "micro", 
			SIPrefix.Nano => (format == StandardFormat.Symbol) ? "n" : "nano", 
			SIPrefix.Pico => (format == StandardFormat.Symbol) ? "p" : "pico", 
			SIPrefix.Femto => (format == StandardFormat.Symbol) ? "f" : "femto", 
			SIPrefix.Atto => (format == StandardFormat.Symbol) ? "a" : "atto", 
			SIPrefix.Zepto => (format == StandardFormat.Symbol) ? "z" : "zepto", 
			SIPrefix.Yocto => (format == StandardFormat.Symbol) ? "y" : "yocto", 
			_ => "", 
		};
	}

	private static string GetString(NamedUnit unit, StandardFormat format)
	{
		switch (unit)
		{
		case NamedUnit.Meter:
			return format switch
			{
				StandardFormat.Symbol => "m", 
				StandardFormat.Name => "meter", 
				_ => "meters", 
			};
		case NamedUnit.Kilogram:
			return format switch
			{
				StandardFormat.Symbol => "g", 
				StandardFormat.Name => "gram", 
				_ => "grams", 
			};
		case NamedUnit.Second:
			return format switch
			{
				StandardFormat.Symbol => "s", 
				StandardFormat.Name => "second", 
				_ => "seconds", 
			};
		case NamedUnit.Ampere:
			return format switch
			{
				StandardFormat.Symbol => "A", 
				StandardFormat.Name => "ampere", 
				_ => "amperes", 
			};
		case NamedUnit.Kelvin:
			return format switch
			{
				StandardFormat.Symbol => "K", 
				StandardFormat.Name => "kelvin", 
				_ => "kelvins", 
			};
		case NamedUnit.Mole:
			return format switch
			{
				StandardFormat.Symbol => "mol", 
				StandardFormat.Name => "mole", 
				_ => "moles", 
			};
		case NamedUnit.Candela:
			return format switch
			{
				StandardFormat.Symbol => "cd", 
				StandardFormat.Name => "candela", 
				_ => "candelas", 
			};
		case NamedUnit.One:
			if (format == StandardFormat.Symbol)
			{
				return "1";
			}
			return "one";
		case NamedUnit.Radian:
			return format switch
			{
				StandardFormat.Symbol => "rad", 
				StandardFormat.Name => "radian", 
				_ => "radians", 
			};
		case NamedUnit.Hertz:
			if (format == StandardFormat.Symbol)
			{
				return "Hz";
			}
			return "hertz";
		case NamedUnit.Joule:
			return format switch
			{
				StandardFormat.Symbol => "J", 
				StandardFormat.Name => "joule", 
				_ => "joules", 
			};
		case NamedUnit.Newton:
			return format switch
			{
				StandardFormat.Symbol => "N", 
				StandardFormat.Name => "newton", 
				_ => "newtons", 
			};
		case NamedUnit.Ohm:
			return format switch
			{
				StandardFormat.Symbol => "Ω", 
				StandardFormat.Name => "ohm", 
				_ => "ohms", 
			};
		case NamedUnit.Pascal:
			return format switch
			{
				StandardFormat.Symbol => "Pa", 
				StandardFormat.Name => "pascal", 
				_ => "pascals", 
			};
		case NamedUnit.Volt:
			return format switch
			{
				StandardFormat.Symbol => "V", 
				StandardFormat.Name => "volt", 
				_ => "volts", 
			};
		case NamedUnit.Watt:
			return format switch
			{
				StandardFormat.Symbol => "W", 
				StandardFormat.Name => "watt", 
				_ => "watts", 
			};
		case NamedUnit.DegreeCelsius:
			return format switch
			{
				StandardFormat.Symbol => "°C", 
				StandardFormat.Name => "degree Celsius", 
				_ => "degrees Celsius", 
			};
		default:
			return "";
		}
	}
}
