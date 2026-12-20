using System;
using System.Collections.Generic;
using System.Linq;

namespace NationalInstruments.PropertyEditing.Design;

public class CategoryCollection : SortedObservableCollection<Category>
{
	private class AlphabeticalCategoryOrderer : IComparer<Category>
	{
		public int Compare(Category x, Category y)
		{
			return string.Compare(x.CategoryName, y.CategoryName, StringComparison.CurrentCultureIgnoreCase);
		}
	}

	private static AlphabeticalCategoryOrderer _defaultOrder;

	private static AlphabeticalCategoryOrderer DefaultOrder
	{
		get
		{
			if (_defaultOrder == null)
			{
				_defaultOrder = new AlphabeticalCategoryOrderer();
			}
			return _defaultOrder;
		}
	}

	public CategoryCollection()
		: base((IComparer<Category>)DefaultOrder)
	{
	}

	public CategoryCollection(IComparer<Category> order)
		: base(order)
	{
	}

	public CategoryCollection(IComparer<Category> order, IEnumerable<Category> categories)
		: this(order)
	{
		AddMany(categories);
	}

	public Category FindCategory(string categoryName)
	{
		return this.FirstOrDefault((Category category) => category.CategoryName == categoryName);
	}
}
