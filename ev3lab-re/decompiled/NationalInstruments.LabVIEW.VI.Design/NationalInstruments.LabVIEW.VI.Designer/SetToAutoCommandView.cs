using System.Linq;
using System.Windows;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.LabVIEW.VI.Designer;

public class SetToAutoCommandView : BasePropertyCommandView
{
	public override string MenuText => "Set to Auto";

	public override bool IsChecked => false;

	public SetToAutoCommandView()
		: base(new SetToAutoCommand())
	{
	}

	public override bool AppliesToProperty(PropertyCommandTarget target)
	{
		string propertyName = target.Property.Parent.PropertyName;
		if (propertyName != "Width" && propertyName != "Height")
		{
			return false;
		}
		if (target.InspectedObjects.All((IPropertyEdit item) => item.ReflectedType.IsSubclassOf(typeof(FrameworkElement))))
		{
			return true;
		}
		return false;
	}
}
