using System.ComponentModel;
using System.Linq;
using System.Windows;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.LabVIEW.VI.Designer;

public class AccessFromDiagramCommandView : BasePropertyCommandView
{
	private XamlElement _element;

	private DataItem _dataItem;

	private PropertyEntry _entry;

	public override string MenuText => "Access from Diagram";

	public override bool IsChecked
	{
		get
		{
			DataItem dataItem = DataItem;
			return dataItem != null;
		}
	}

	private DataItem DataItem
	{
		get
		{
			return _dataItem;
		}
		set
		{
			_dataItem = value;
		}
	}

	public AccessFromDiagramCommandView()
		: base(new AccessFromDiagramCommand())
	{
	}

	public override void SetTarget(PropertyCommandTarget target)
	{
		base.SetTarget(target);
		_element = target.InspectedObjects.First() as XamlElement;
		_entry = target.Property.Parent;
		if (_element != null)
		{
			DataItem = _element.GetDataItemForBoundProperty(_element.PropertyIdentifierFromPropertyEntry(_entry));
		}
		else
		{
			DataItem = null;
		}
	}

	public override bool AppliesToProperty(PropertyCommandTarget target)
	{
		if (target.InspectedObjects.Count() != 1)
		{
			return false;
		}
		if (!(target.InspectedObjects.First() is XamlElement xamlElement))
		{
			return false;
		}
		if (!typeof(FrameworkElement).IsAssignableFrom(xamlElement.ReflectedType))
		{
			return false;
		}
		FrontPanel frontPanel = null;
		for (Element element = xamlElement; element != null; element = element.Parent)
		{
			frontPanel = element as FrontPanel;
			if (frontPanel != null)
			{
				break;
			}
		}
		if (frontPanel == null)
		{
			return false;
		}
		if (xamlElement != null && !(xamlElement.Parent is DataTemplateProxy))
		{
			return PropertyIsBindable(xamlElement, target.Property.Parent);
		}
		return false;
	}

	public static bool PropertyIsBindable(XamlElement element, PropertyEntry entry)
	{
		if (entry.Browsable == EditorBrowsableState.Always && !entry.IsReadOnly && element.IsDependencyProperty(entry.PropertyName))
		{
			return DataItemHelpers.IsTypeSupportedByBinding(BuiltinDataType.FromType(entry.PropertyType));
		}
		return false;
	}
}
