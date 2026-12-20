#define DEBUG
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using NationalInstruments.Data;

namespace NationalInstruments.Restricted;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class NIValidation
{
	public const string DebugBuildSymbol = "DEBUG";

	private const string NullObjectName = "<null>";

	private static readonly object[] EmptyObjects = new object[0];

	private static readonly string[] EmptyStrings = new string[0];

	public static void GuardCondition(bool condition, string format, params object[] args)
	{
		if (!condition)
		{
			string arg = format.FormatWithCurrentCulture(args);
			Exception ex = GuardExceptions.DefaultValueExceptionCreator(condition, "condition", arg);
			throw ex;
		}
	}

	public static Guard<T> GuardParam<T>(this T parameterValue, string parameterName)
	{
		return new Guard<T>(isParam: true, parameterValue, parameterName);
	}

	public static Guard<T> GuardValue<T>(this T variableValue, string variableDescription)
	{
		return new Guard<T>(isParam: false, variableValue, variableDescription);
	}

	public static Guard<int> NonNegative(this Guard<int> guard)
	{
		return guard.IsInRange(guard.Value >= 0, "Value must be non-negative.", new object[0]);
	}

	public static Guard<double> NonNegative(this Guard<double> guard)
	{
		return guard.IsInRange(guard.Value >= 0.0, "Value must be non-negative.", new object[0]);
	}

	public static Guard<int> IndexInRange(this Guard<int> guard, TraitScope scope)
	{
		int value = guard.Value;
		bool isInRange = scope.Contains(value);
		return guard.IsInRange(isInRange, "Index is not in the scope's range.", new object[0]);
	}

	public static Guard<int> IndexInRange(this Guard<int> guard, int count)
	{
		int value = guard.Value;
		bool isInRange = value >= 0 && value < count;
		return guard.IsInRange(isInRange, "Value must be non-negative and less than the size of the collection.", new object[0]);
	}

	public static Guard<int> CopyToSufficientSize(this Guard<int> guard, int collectionCount, int copyCount, string message = "Destination size and index must be large enough to hold all copied elements.")
	{
		int num = collectionCount - guard.Value;
		bool condition = copyCount <= num;
		return guard.Satisfies(condition, message, new object[0]);
	}

	public static Guard<T> NotNull<T>(this Guard<T> guard) where T : class
	{
		bool condition = guard.Value != null;
		if (!guard.IsParam)
		{
			return guard.Satisfies(condition, "Value cannot be null: {0}", guard.Name);
		}
		return guard.Satisfies(condition, GuardExceptions.CreateArgumentNullException, " ", new object[0]);
	}

	public static Guard<T> NotDisposed<T>(this Guard<T> guard) where T : IIndicateDisposed
	{
		bool condition = !guard.Value.IsDisposed;
		if (!guard.IsParam)
		{
			return guard.Satisfies(condition, GuardExceptions.CreateObjectDisposedException, " ", new object[0]);
		}
		return guard.Satisfies(condition, "Argument cannot be disposed: {0}", guard.Name);
	}

	public static Guard<T> NotEmpty<T>(this Guard<T> guard) where T : IEnumerable
	{
		bool condition = !guard.Value.IsEmpty();
		string text = (((object)typeof(T) == typeof(string)) ? "String" : "Collection");
		return guard.Satisfies(condition, "{0} cannot be empty: {1}", text, guard.Name);
	}

	public static Guard<T> ElementSatisfies<T>(this Guard<T> guard, int firstInvalidElement, string format, params object[] args) where T : IEnumerable
	{
		string text = " {0}[{1}]".FormatWithCurrentCulture(guard.Name, firstInvalidElement);
		return guard.Satisfies(firstInvalidElement < 0, format + text, args);
	}

	public static Guard<T> NoNullElements<T>(this Guard<T> guard) where T : IEnumerable
	{
		int firstInvalidElement = guard.Value.IndexOf((object item) => item == null);
		return guard.ElementSatisfies(firstInvalidElement, "Collection cannot contain null elements.", new object[0]);
	}

	public static Guard<double> NotSpecialValue(this Guard<double> guard)
	{
		bool flag = guard.Value.IsSpecialValue();
		return guard.IsInRange(!flag, "Value cannot be NaN, NegativeInfinity, or PositiveInfinity.", new object[0]);
	}

	public static Guard<T> IsEqualTo<T>(this Guard<T> guard, T expected, string format, params object[] args)
	{
		bool condition = object.Equals(guard.Value, expected);
		return guard.Satisfies(condition, format, args);
	}

	public static Guard<T> IsInRange<T>(this Guard<T> guard, bool isInRange, string format, params object[] args)
	{
		if (!guard.IsParam)
		{
			return guard.Satisfies(isInRange, format, args);
		}
		return guard.Satisfies(isInRange, GuardExceptions.CreateArgumentOutOfRangeException, format, args);
	}

	public static Guard<T> EnumIsDefined<T>(this Guard<T> guard) where T : struct
	{
		Enum value = guard.Value.AssertType<Enum>(new string[0]);
		bool condition = value.IsDefined();
		if (!guard.IsParam)
		{
			return guard.Satisfies(condition, "Undefined {0} enumeration value: {1}", typeof(T), guard.Value);
		}
		return guard.Satisfies(condition, GuardExceptions.CreateInvalidEnumArgumentException, " ", new object[0]);
	}

	public static Guard<string> FormatSuccessful(this Guard<string> guard)
	{
		bool condition = guard.Value != null;
		return guard.FormatSatisfies(condition, "Format specifier was invalid.", EmptyObjects);
	}

	public static Guard<string> FormatSatisfies(this Guard<string> guard, bool condition, string format, params object[] args)
	{
		return guard.Satisfies(condition, GuardExceptions.CreateFormatException, format, args);
	}

	public static Guard<T> ParseSuccessful<T>(this Guard<T> guard, string sourceValue, Type targetType)
	{
		bool condition = guard.Value != null;
		sourceValue.GuardParam("value").FormatSatisfies(condition, "Could not convert string value '{0}' to an instance of {1}.", sourceValue, targetType);
		return guard;
	}

	[Conditional("DEBUG")]
	public static void DebugCondition(bool condition, string format, params object[] args)
	{
		DebugConditionCore(condition, format, args, EmptyStrings);
	}

	[Conditional("DEBUG")]
	public static void DebugFail<T>(this T value, params string[] info)
	{
		DebugConditionCore(condition: false, "Unrecognized {0} value: {1}.", new object[2]
		{
			typeof(T),
			((object)value) ?? "<null>"
		}, info);
	}

	[Conditional("DEBUG")]
	public static void DebugNotNull<T>(this T value, params string[] info) where T : class
	{
		DebugNotNullCore(value, info);
	}

	[Conditional("DEBUG")]
	public static void DebugIsNull<T>(this T value, params string[] info) where T : class
	{
		bool condition = value == null;
		DebugConditionCore(condition, typeof(T).Name + " should be null.", EmptyObjects, info);
	}

	[Conditional("DEBUG")]
	public static void DebugNotNullOrEmpty<T>(this IEnumerable<T> value, params string[] info)
	{
		DebugNotNullCore(value, info);
		bool condition = !value.IsEmpty();
		DebugConditionCore(condition, value.GetType().Name + " should not be empty.", EmptyObjects, info);
	}

	[Conditional("DEBUG")]
	public static void DebugIsNullOrEmpty<T>(this IEnumerable<T> value, params string[] info)
	{
		bool condition = value?.IsEmpty() ?? true;
		DebugConditionCore(condition, typeof(T).Name + " should be empty.", EmptyObjects, info);
	}

	[Conditional("DEBUG")]
	public static void DebugNoNullElements<T>(this IEnumerable<T> value, params string[] info) where T : class
	{
		DebugNotNullCore(value, info);
		int num = value.IndexOf((T)null);
		DebugConditionCore(num < 0, "Collection contained unexpected null element at index {0}.", new object[1] { num }, info);
	}

	[Conditional("DEBUG")]
	public static void DebugEqualTo<T>(this T value, T expected, params string[] info)
	{
		bool condition = object.Equals(value, expected);
		DebugConditionCore(condition, "Expected {0} to equal value {1}, instead of {2}.", new object[3]
		{
			typeof(T).Name,
			((object)expected) ?? "<null>",
			((object)value) ?? "<null>"
		}, info);
	}

	[Conditional("DEBUG")]
	public static void DebugNotEqualTo<T>(this T value, T expected, params string[] info)
	{
		bool condition = !object.Equals(value, expected);
		DebugConditionCore(condition, "Expected {0} to not equal value {1}.", new object[2]
		{
			typeof(T).Name,
			((object)expected) ?? "<null>"
		}, info);
	}

	[Conditional("DEBUG")]
	public static void DebugNonNegative(this int value, params string[] info)
	{
		bool condition = value >= 0;
		DebugConditionCore(condition, "Expected {0} value {1} to be non-negative.", new object[2]
		{
			typeof(int).Name,
			value
		}, info);
	}

	[Conditional("DEBUG")]
	public static void DebugIndexInRange(this int index, int count, params string[] info)
	{
		DebugConditionCore(index >= 0 && index < count, "Index must be greater than zero and less than collection count {0}.", new object[1] { count }, info);
	}

	[Conditional("DEBUG")]
	public static void DebugAssignableTo(this Type type, Type expected, params string[] info)
	{
		DebugNotNullCore(type, info);
		DebugNotNullCore(expected, info);
		bool condition = CommonExtensions.IsAssignableTo(type, expected);
		DebugConditionCore(condition, "Expected {0} to be assignable to type {1}.", new object[2] { type, expected }, info);
	}

	internal static T AssertType<T>(this object value, params string[] info)
	{
		return (T)value;
	}

	internal static T AssertTypeOrNull<T>(this object value, params string[] info) where T : class
	{
		return (T)value;
	}

	[Conditional("DEBUG")]
	private static void AssertTypeCore<T>(object value, bool allowNull, string[] info)
	{
		if (!allowNull)
		{
			DebugNotNullCore(value, info);
		}
		if (value != null)
		{
			DebugConditionCore(value is T, "Expected {0} to have type {1}, but was {2}.", new object[3]
			{
				typeof(T).Name,
				typeof(T),
				value.GetType()
			}, info);
		}
	}

	private static void DebugConditionCore(bool condition, string format, object[] args, string[] info)
	{
		Debug.Assert(condition, string.Format(CultureInfo.InvariantCulture, format, args) + Environment.NewLine + Environment.NewLine + string.Join(Environment.NewLine, info));
	}

	private static void DebugNotNullCore<T>(T value, string[] info) where T : class
	{
		bool condition = value != null;
		DebugConditionCore(condition, typeof(T).Name + " should not be null.", EmptyObjects, info);
	}
}
