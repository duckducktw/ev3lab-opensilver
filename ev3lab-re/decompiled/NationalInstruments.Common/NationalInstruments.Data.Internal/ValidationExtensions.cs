using System;
using System.Collections.Generic;
using NationalInstruments.Restricted;

namespace NationalInstruments.Data.Internal;

internal static class ValidationExtensions
{
	public static Guard<TraitScope> NotEmpty(this Guard<TraitScope> guard)
	{
		bool isEmptyScope = guard.Value.IsEmptyScope;
		return guard.Satisfies(!isEmptyScope, "Scope cannot be empty.", new object[0]);
	}

	public static Guard<TraitScope> IsRangeScope(this Guard<TraitScope> guard)
	{
		bool hasValue = guard.Value.Length.HasValue;
		return guard.Satisfies(hasValue, "Scope must be a sample or range scope.", new object[0]);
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

	public static void CopyToValid(int sourceIndex, int sourceSize, int destinationIndex, int destinationSize, int length)
	{
		sourceIndex.GuardParam("sourceIndex").IndexInRange(sourceSize).CopyToSufficientSize(sourceSize, length, "Source size and index did not contain enough elements.");
		destinationIndex.GuardParam("destinationIndex").NonNegative().CopyToSufficientSize(destinationSize, length);
	}

	public static Guard<ScientificUnit> IsModifiableNamedUnit(this Guard<ScientificUnit> guard, bool modifyPrefix)
	{
		string text = (modifyPrefix ? "Prefix" : "Power");
		return guard.IsNotDegreeCelsius(text + " on Degree Celsius cannot be modified.");
	}

	public static Guard<ScientificUnit> IsCombinableNamedUnit(this Guard<ScientificUnit> guard)
	{
		return guard.IsNotDegreeCelsius("Degree Celsius cannot be combined with other units.");
	}

	private static Guard<ScientificUnit> IsNotDegreeCelsius(this Guard<ScientificUnit> guard, string message)
	{
		return guard.Satisfies(!object.ReferenceEquals(guard.Value, ScientificUnit.DegreeCelsius), message, new object[0]);
	}
}
