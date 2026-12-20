using System.Diagnostics.CodeAnalysis;
using System.Windows;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

public class StaticResourceExpression : MarkupExtensionExpression
{
	public string Key { get; set; }

	public XamlElement CachedModel { get; set; }

	[SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors", Justification = "TODO")]
	public StaticResourceExpression(string key)
		: base(new MarkupExtension())
	{
		Expression.Name = "StaticResource";
		Expression.Properties[key] = string.Empty;
		Key = key;
		CachedModel = null;
	}

	public override void UpdateProxiedEntry(XamlElement owner, ProxiedElementEntry entry, PropertyIdentifier property, bool isNew)
	{
		string key = Key;
		if (owner.AncestorWithResource(key) is FrameworkElementModel frameworkElementModel)
		{
			IProxiedObjectManager proxiedObjectManager = owner.ProxiedObjectManager;
			PropertyPushInfo propertyPushInfo = new PropertyPushInfo
			{
				Property = property,
				FavorDependencyProperty = true
			};
			object proxiedElement = frameworkElementModel.GetProxiedEntryById(entry.Id, createIfNotExists: true).ProxiedElement;
			propertyPushInfo.Value = ((FrameworkElement)((proxiedElement is FrameworkElement) ? proxiedElement : null)).Resources[(object)key];
			proxiedObjectManager.PushPropertyToEntry(entry, propertyPushInfo);
		}
	}
}
