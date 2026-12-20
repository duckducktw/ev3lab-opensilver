using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.PropertyEditing.Design;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Multi", Justification = "TODO")]
public class MultiPropertyValue : PropertyValue, IEqualityComparer<PropertyValue>
{
	private object _value;

	private bool _isMixed;

	private PropertyValueSource _source;

	public override bool IsMixed => _isMixed;

	public override PropertyValueSource PropertyValueSource => _source;

	public override bool IsCollection => false;

	public override PropertyValueCollection Collection => null;

	public MultiPropertyValue(PropertyEntry entry, IEnumerable<PropertyValue> values)
		: base(entry)
	{
		AccumulateValues(values);
		AccumulateSources(values);
	}

	internal void Refresh(IEnumerable<PropertyValue> values)
	{
		AccumulateValues(values);
		AccumulateSources(values);
		NotifyPropertyChanged("Value");
		NotifyPropertyChanged("IsMixed");
		NotifyPropertyChanged("PropertyValueSource");
	}

	private void AccumulateSources(IEnumerable<PropertyValue> values)
	{
		_source = values.First().PropertyValueSource;
		foreach (PropertyValue value in values)
		{
			_source |= value.PropertyValueSource;
		}
	}

	private void AccumulateValues(IEnumerable<PropertyValue> values)
	{
		IEnumerable<PropertyValue> source = values.Distinct(this);
		if (source.Count() == 1)
		{
			_isMixed = false;
			_value = source.First().Value;
		}
		else
		{
			_isMixed = true;
			_value = null;
		}
	}

	protected override object GetValueCore()
	{
		return _value;
	}

	protected override void SetValueCore(object value)
	{
		_value = value;
		if (_isMixed)
		{
			_isMixed = false;
			NotifyPropertyChanged("IsMixed");
		}
	}

	public bool Equals(PropertyValue x, PropertyValue y)
	{
		return object.Equals(x.Value, y.Value);
	}

	public int GetHashCode(PropertyValue obj)
	{
		if (obj.Value == null)
		{
			return 0;
		}
		return obj.Value.GetHashCode();
	}
}
