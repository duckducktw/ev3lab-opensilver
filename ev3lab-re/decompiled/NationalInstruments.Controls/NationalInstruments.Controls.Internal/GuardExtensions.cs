using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using NationalInstruments.Data;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Internal;

internal static class GuardExtensions
{
	public static Guard<T> ConversionSuccessful<T>(this Guard<T> guard, object sourceValue, Type targetType)
	{
		return guard.Satisfies(guard.Value != null, "Could not convert {0} value '{1}' to an instance of {2}.", ConversionUtility.GetType(sourceValue), sourceValue, targetType);
	}

	public static Guard<int> GreaterThanZero(this Guard<int> guard)
	{
		return guard.IsInRange(guard.Value > 0, "Value must be greater than zero.", new object[0]);
	}

	public static Guard<double> GreaterThanZero(this Guard<double> guard)
	{
		return guard.IsInRange(guard.Value > 0.0, "Value must be greater than zero.", new object[0]);
	}

	public static Guard<Size> NotEmpty(this Guard<Size> guard)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		Size value = guard.Value;
		return guard.Satisfies(!value.IsEmpty, "Size cannot be empty.", new object[0]);
	}

	public static Guard<int> InsertIndexInRange(this Guard<int> guard, int count)
	{
		int value = guard.Value;
		bool isInRange = value >= 0 && value <= count;
		return guard.IsInRange(isInRange, "Value must be within the bounds of the collection.", new object[0]);
	}

	public static Guard<T> ParentNotRegistered<T>(this Guard<T> guard) where T : class
	{
		bool condition = object.ReferenceEquals(guard.Value, null);
		return guard.Satisfies(condition, "Child is already registered with a {0} parent.", typeof(T).Name);
	}

	public static Guard<T> ParentIsRegistered<T>(this Guard<T> guard) where T : class
	{
		bool condition = !object.ReferenceEquals(guard.Value, null);
		return guard.Satisfies(condition, "Child is not registered with a {0} parent.", typeof(T).Name);
	}

	public static Guard<T> SameParentRegistered<T>(this Guard<T> guard, T givenParent) where T : class
	{
		bool condition = object.ReferenceEquals(guard.Value, givenParent);
		return guard.Satisfies(condition, "Child is not registered with the specified {0} parent.", typeof(T).Name);
	}

	public static void NoNullNewItems<T>(T[] newItems) where T : class
	{
		if (newItems.Length == 1)
		{
			newItems[0].GuardParam("item").NotNull();
		}
		else
		{
			newItems.GuardParam("newItems").NoNullElements();
		}
	}

	public static Guard<IList<IBuffer>> BufferTypesAndSizesMatch(this Guard<IList<IBuffer>> guard, params IList<Type>[] dataTypes)
	{
		IList<IBuffer> value = guard.Value;
		bool condition = value.Count == dataTypes[0].Count;
		guard.Satisfies(condition, "Value did not contain the required number of buffers.", new object[0]);
		bool flag = false;
		int size = value[0].Size;
		int num = 0;
		while (!flag && num < dataTypes.Length)
		{
			IList<Type> list = dataTypes[num];
			flag = true;
			int num2 = 0;
			while (flag && num2 < list.Count)
			{
				flag = size == value[num2].Size && (object)list[num2] == value[num2].DataType;
				num2++;
			}
			num++;
		}
		return guard.Satisfies(flag, "Buffers did not match the expected component data types.", new object[0]);
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "info", Justification = "Debug parameter")]
	internal static T AssertType<T>(this object value, params string[] info)
	{
		return (T)value;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "info", Justification = "Debug parameter")]
	internal static T AssertTypeOrNull<T>(this object value, params string[] info) where T : class
	{
		return (T)value;
	}

	[Conditional("DEBUG")]
	private static void AssertTypeCore<T>(object value, bool allowNull, string[] info)
	{
	}
}
