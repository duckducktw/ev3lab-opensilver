using System.Linq;
using System.Reflection;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

public class ModelExpression : PropertyExpression
{
	public XamlElement Model { get; set; }

	public override object CurrentValue => Model;

	public ModelExpression(XamlElement model)
	{
		Model = model;
	}

	public override void UpdateProxiedEntry(XamlElement owner, ProxiedElementEntry entry, PropertyIdentifier property, bool isNew)
	{
		bool flag = false;
		if (isNew)
		{
			object propertyObject = property.GetPropertyObject(Model.OwningXamlElement.ReflectedType, favorDependencyProperty: false);
			if (propertyObject is PropertyInfo propertyInfo && (!propertyInfo.CanWrite || propertyInfo.PropertyType.IsCollectionType()))
			{
				object obj = XamlElement.ExistingValue(propertyObject, entry.ProxiedElement);
				if (obj != null && Model.ReflectedType.IsInstanceOfType(obj) && !Model.ProxiedObjects.Contains(obj))
				{
					Model.AddProxiedObject(obj, fromTemplate: false, entry.Id);
					flag = true;
				}
			}
		}
		if (!flag)
		{
			owner.ProxiedObjectManager.PushPropertyToEntry(entry, new PropertyPushInfo
			{
				Property = property,
				Value = Model.GetProxiedEntryById(entry.Id, createIfNotExists: true).EditingElement,
				FavorDependencyProperty = false
			});
		}
	}

	public override object GetXamlWritableValue(XamlGeneratingHints hints)
	{
		return Model;
	}
}
