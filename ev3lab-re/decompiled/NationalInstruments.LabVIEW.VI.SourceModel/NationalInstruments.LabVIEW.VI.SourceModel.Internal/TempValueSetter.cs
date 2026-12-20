using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Windows;

namespace NationalInstruments.LabVIEW.VI.SourceModel.Internal;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT009:PublicTypesAreNotInInternalNamespaces", Justification = "TODO")]
public class TempValueSetter
{
	private DependencyObject _target;

	private Dictionary<DependencyProperty, object> _tempItems = new Dictionary<DependencyProperty, object>();

	public TempValueSetter(DependencyObject target)
	{
		_target = target;
	}

	public void SetValue(DependencyProperty property, object value)
	{
		if (!_tempItems.ContainsKey(property))
		{
			_tempItems[property] = _target.ReadLocalValue(property);
			_target.SetValue(property, value);
		}
	}

	public void RestoreValues()
	{
		foreach (KeyValuePair<DependencyProperty, object> tempItem in _tempItems)
		{
			if (tempItem.Value == DependencyProperty.UnsetValue)
			{
				_target.ClearValue(tempItem.Key);
			}
			else
			{
				_target.SetValue(tempItem.Key, tempItem.Value);
			}
		}
		_tempItems.Clear();
	}
}
