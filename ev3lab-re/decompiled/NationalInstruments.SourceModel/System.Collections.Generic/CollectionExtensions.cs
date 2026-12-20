using System.Diagnostics.CodeAnalysis;

namespace System.Collections.Generic;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT001:AllTypesAreInNationalInstrumentsNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT001:AllTypesAreInNationalInstrumentsNamespace", Justification = "TODO")]
public static class CollectionExtensions
{
	public static T AddNew<T>(this ICollection<T> collection) where T : new()
	{
		T val = new T();
		collection.Add(val);
		return val;
	}

	[SuppressMessage("Microsoft.Design", "CA1004:GenericMethodsShouldProvideTypeParameter", Justification = "Its needed")]
	public static TDerived AddNew<TDerived, TBase>(this ICollection<TBase> collection) where TDerived : TBase, new()
	{
		TDerived val = new TDerived();
		collection.Add((TBase)(object)val);
		return val;
	}

	public static T InsertNew<T>(this IList<T> list, int index) where T : new()
	{
		T val = new T();
		list.Insert(index, val);
		return val;
	}

	[SuppressMessage("Microsoft.Design", "CA1004:GenericMethodsShouldProvideTypeParameter", Justification = "Needed")]
	public static TDerived InsertNew<TDerived, TBase>(this IList<TBase> list, int index) where TDerived : TBase, new()
	{
		TDerived val = new TDerived();
		list.Insert(index, (TBase)(object)val);
		return val;
	}

	public static void PushRange<T>(this Stack<T> stack, IEnumerable<T> range)
	{
		foreach (T item in range)
		{
			stack.Push(item);
		}
	}
}
