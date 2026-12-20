using System.Windows.Media;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.PlatformFramework.Diagnostics.TreeInspectorWindow;

public class CacheModePropertyValue : PropertyValue
{
	private object _value;

	private PropertyValueSource _valueSource;

	public override bool IsMixed => false;

	public override PropertyValueSource PropertyValueSource => _valueSource;

	public override bool IsCollection => false;

	public override PropertyValueCollection Collection => null;

	public CacheModePropertyValue(PropertyEntry parent, object value, PropertyValueSource valueSource)
		: base(parent)
	{
		_value = value;
		_valueSource = valueSource;
	}

	protected override object GetValueCore()
	{
		return _value;
	}

	protected override void SetValueCore(object value)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		_value = value;
		((TreeItemCacheModeProperty)Parent).ParentCacheMode = (CacheMode)((!(bool)value) ? ((BitmapCache)null) : new BitmapCache());
	}
}
