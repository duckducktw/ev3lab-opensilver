using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Data;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

public class BindingExpression : MarkupExtensionExpression
{
	private string _elementName;

	private string _path;

	public string ElementName
	{
		get
		{
			return _elementName;
		}
		set
		{
			_elementName = value;
			if (!string.IsNullOrEmpty(value))
			{
				Expression.Properties["ElementName"] = value;
			}
			else
			{
				Expression.Properties.Remove("ElementName");
			}
		}
	}

	public string Path
	{
		get
		{
			return _path;
		}
		set
		{
			_path = value;
			if (!string.IsNullOrEmpty(value))
			{
				Expression.Properties["Path"] = value;
			}
			else
			{
				Expression.Properties.Remove("Path");
			}
		}
	}

	public XamlElement BindingSource { get; set; }

	[SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors", Justification = "TODO")]
	public BindingExpression(string elementName, string path)
		: base(new MarkupExtension())
	{
		Expression.Name = "Binding";
		ElementName = elementName;
		Path = path;
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public override void UpdateProxiedEntry(XamlElement owner, ProxiedElementEntry entry, PropertyIdentifier property, bool isNew)
	{
		if (BindingSource != null)
		{
			object propertyObject = property.GetPropertyObject(owner.ReflectedType, favorDependencyProperty: true);
			if (propertyObject is DependencyProperty)
			{
				SetElementNameBinding(entry, (propertyObject is DependencyProperty) ? propertyObject : null);
			}
		}
	}

	private void SetElementNameBinding(ProxiedElementEntry entry, object property)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected Obj, but got Unknown
		object proxiedElement = entry.ProxiedElement;
		FrameworkElement val = (FrameworkElement)((proxiedElement is FrameworkElement) ? proxiedElement : null);
		if (BindingSource != null && !BindingSource.IsPureModel)
		{
			Binding val2 = new Binding();
			val2.Source = BindingSource.GetProxiedEntryById(entry.Id).ProxiedElement;
			val2.Path = new PropertyPath(Path.Trim(new char[2] { '(', ')' }), new object[0]);
			val.SetBinding((DependencyProperty)((property is DependencyProperty) ? property : null), val2);
		}
	}
}
