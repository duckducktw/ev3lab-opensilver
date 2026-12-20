using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using NationalInstruments.PropertyEditing.Design;

namespace NationalInstruments.LabVIEW.VI.Designer;

[Export(typeof(IComparer<Category>))]
public class LVCategoryOrderer : IComparer<Category>
{
	private Dictionary<string, double> _categoryWeights = new Dictionary<string, double>
	{
		{ "Value", 0.0 },
		{ "Behavior", 1.0 },
		{ "Layout", 2.0 },
		{ "Appearance", 3.0 },
		{ "Animations", 4.0 },
		{ "Events", 5.0 }
	};

	public int Compare(Category x, Category y)
	{
		if (object.ReferenceEquals(x, y))
		{
			return 0;
		}
		if (!_categoryWeights.TryGetValue(x.CategoryName, out var value))
		{
			value = double.PositiveInfinity;
		}
		if (!_categoryWeights.TryGetValue(y.CategoryName, out var value2))
		{
			value2 = double.PositiveInfinity;
		}
		if (value < value2)
		{
			return -1;
		}
		if (value2 < value)
		{
			return 1;
		}
		return string.Compare(x.CategoryName, y.CategoryName, StringComparison.CurrentCulture);
	}
}
