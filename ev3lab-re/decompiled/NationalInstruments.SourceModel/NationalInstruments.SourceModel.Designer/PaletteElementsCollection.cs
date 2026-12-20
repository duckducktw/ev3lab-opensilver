using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace NationalInstruments.SourceModel.Designer;

public class PaletteElementsCollection : ObservableCollection<PaletteElement>
{
	public IEnumerable<PaletteElementCategory> CategoryEnumerator
	{
		get
		{
			using IEnumerator<PaletteElement> enumerator = GetEnumerator();
			while (enumerator.MoveNext())
			{
				PaletteElement pe = enumerator.Current;
				if (pe is PaletteElementCategory pec)
				{
					yield return pec;
				}
			}
		}
	}

	public IEnumerable<PaletteElementLeaf> LeafEnumerator
	{
		get
		{
			using IEnumerator<PaletteElement> enumerator = GetEnumerator();
			while (enumerator.MoveNext())
			{
				PaletteElement pe = enumerator.Current;
				if (pe is PaletteElementLeaf pel)
				{
					yield return pel;
				}
			}
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors", Justification = "TODO")]
	public PaletteElementsCollection()
	{
		base.CollectionChanged += PaletteElementsCollection_CollectionChanged;
	}

	private void PaletteElementsCollection_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		OnPropertyChanged(new PropertyChangedEventArgs("CategoryEnumerator"));
		OnPropertyChanged(new PropertyChangedEventArgs("LeafEnumerator"));
	}

	public void AddRange(IEnumerable<PaletteElement> enumerable)
	{
		enumerable.VerifyArgumentIsNotNull("enumerable");
		PaletteElement[] array = enumerable.ToArray();
		PaletteElement[] array2 = array;
		foreach (PaletteElement item in array2)
		{
			Add(item);
		}
	}

	public new void Move(int oldIndex, int newIndex)
	{
		PaletteElement item = base[oldIndex];
		RemoveAt(oldIndex);
		Insert(newIndex, item);
	}

	internal void SortByWeightAscending()
	{
		ApplySort(Items.OrderBy((PaletteElement x) => x.Weight));
	}

	private void ApplySort(IEnumerable<PaletteElement> sortedItems)
	{
		List<PaletteElement> list = sortedItems.ToList();
		foreach (PaletteElement item in list)
		{
			Move(IndexOf(item), list.IndexOf(item));
		}
	}

	internal void MergeWithSortedCollection(PaletteElementsCollection toMerge)
	{
		if (toMerge == null || toMerge.Count == 0)
		{
			return;
		}
		IEnumerator<PaletteElement> enumerator = toMerge.ToArray().AsEnumerable().GetEnumerator();
		enumerator.MoveNext();
		int num = toMerge.Count + Count;
		for (int i = 0; i < num; i++)
		{
			if (i >= Count || enumerator.Current.Weight < base[i].Weight)
			{
				Insert(i, enumerator.Current);
				if (!enumerator.MoveNext())
				{
					break;
				}
			}
		}
	}

	internal void AddPaletteElement(PaletteElement element)
	{
		int i;
		for (i = 0; i < Count && base[i].Weight <= element.Weight; i++)
		{
		}
		Insert(i, element);
	}
}
