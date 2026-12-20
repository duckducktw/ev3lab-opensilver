using System;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using NationalInstruments.Data.Descriptors;

namespace NationalInstruments.Restricted;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class EnumUtility
{
	private static readonly IGenericMaker<Func<long>> GetFlagsEnumMaskCoreMaker = GenericMemberUtility.CreateMethodMaker<long>(() => GetFlagsEnumMaskCore<BindingFlags>()).DisableCaching();

	private static readonly LazyMap<Type, long> FlagsEnumMask = new LazyMap<Type, long>(GetFlagsEnumMask);

	public static bool IsExplicitlyDefined(this Enum value)
	{
		return Enum.IsDefined(value.GetType(), value);
	}

	public static bool IsDefined(this Enum value)
	{
		Type type = value.GetType();
		long num = FlagsEnumMask[type];
		if (num == 0)
		{
			return Enum.IsDefined(type, value);
		}
		long num2 = Convert.ToInt64(value);
		long num3 = num2 & num;
		return num3 == num2;
	}

	public static TEnum[] GetValues<TEnum>() where TEnum : struct
	{
		return (from field in typeof(TEnum).GetFields(BindingFlags.Static | BindingFlags.Public)
			select field.GetValue(null).AssertType<TEnum>(new string[0])).ToArray();
	}

	public static TEnum Parse<TEnum>(string value, bool ignoreCase = false)
	{
		return (TEnum)Enum.Parse(typeof(TEnum), value, ignoreCase);
	}

	private static long GetFlagsEnumMask(Type enumType)
	{
		bool inherit = false;
		if (enumType.GetCustomAttributes<FlagsAttribute>(inherit).Any())
		{
			Func<long> func = GetFlagsEnumMaskCoreMaker.Make(enumType);
			return func();
		}
		return 0L;
	}

	private static long GetFlagsEnumMaskCore<TEnum>() where TEnum : struct
	{
		long num = 0L;
		TEnum[] values = GetValues<TEnum>();
		TEnum[] array = values;
		foreach (TEnum val in array)
		{
			long num2 = Convert.ToInt64(val);
			num |= num2;
		}
		return num;
	}
}
