using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NationalInstruments.Restricted;

namespace NationalInstruments.Data.Primitives;

internal static class CommonDescriptorOperations
{
	public const int DoubleMaximumRoundDigits = 15;

	public static int GetLargestIntegralDigitPosition(double value)
	{
		int num = ((!double.IsNaN(value)) ? Math.Sign(value) : 0);
		double d = Truncate(Math.Abs(value));
		double num2 = 1.0 + Math.Log10(d);
		double num3 = Truncate((double)num * num2);
		if (!num3.IsSpecialValue())
		{
			return (int)num3;
		}
		return 0;
	}

	public static int GetLargestFractionalDigitPosition(double value)
	{
		double num = Math.Abs(value);
		double d = num - Truncate(num);
		double value2 = Math.Log10(d);
		double num2 = Math.Ceiling(Math.Abs(value2));
		if (!num2.IsSpecialValue())
		{
			return (int)num2;
		}
		return 0;
	}

	public static double Truncate(double value)
	{
		if (!(value < 0.0))
		{
			return Math.Floor(value);
		}
		return Math.Ceiling(value);
	}

	public static double Ratio(double value, double operand)
	{
		if (operand != 0.0)
		{
			return value / operand;
		}
		return 0.0;
	}

	public static Func<Buffer<TData>, object> GetCollectionComposer<TData, TCollection>()
	{
		Func<Buffer<TData>, object> func = null;
		if (typeof(Buffer<TData>).IsAssignableTo<TCollection>())
		{
			func = (Buffer<TData> b) => b.GetReadable();
		}
		else
		{
			var orderedEnumerable = from c in typeof(TCollection).GetConstructors()
				select new
				{
					Constructor = c,
					Parameters = c.GetParameters()
				} into c
				orderby c.Parameters.Length descending
				select c;
			foreach (var item in orderedEnumerable)
			{
				if (item.Parameters.Length == 0 && typeof(TCollection).IsAssignableTo<IList<TData>>())
				{
					func = (Buffer<TData> b) =>
					{
						IList<TData> list = Activator.CreateInstance(typeof(TCollection)).AssertType<IList<TData>>(new string[0]);
						list.AddRange(b);
						return list;
					};
					break;
				}
				if (item.Parameters.Length == 1 && item.Parameters[0].ParameterType.IsAssignableFrom(typeof(Buffer<TData>)))
				{
					func = (Buffer<TData> b) => Activator.CreateInstance(typeof(TCollection), b);
					break;
				}
			}
		}
		NIValidation.GuardCondition(func != null, "Could not construct an instance of type '{0}'.", typeof(TCollection));
		return func;
	}
}
