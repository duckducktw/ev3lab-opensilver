using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.DFIR;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class AutoGrowList<T> where T : new()
{
	private List<T> _items;

	public T this[int index]
	{
		get
		{
			if (index >= Count)
			{
				for (int i = Count; i < index + 1; i++)
				{
					_items.Add(new T());
				}
			}
			return _items[index];
		}
		set
		{
			if (index >= Count)
			{
				for (int i = Count; i < index + 1; i++)
				{
					_items.Add(new T());
				}
			}
			_items[index] = value;
		}
	}

	public int Count => _items.Count;

	public AutoGrowList()
	{
		_items = new List<T>(64);
	}
}
