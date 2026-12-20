using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using NationalInstruments.Composition;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

[PartCreationPolicy(CreationPolicy.Shared)]
[Export(typeof(XamlElementFactory))]
public class XamlElementFactory
{
	private abstract class XamlElementCreator
	{
		public abstract XamlElement Create();
	}

	private class NewXamlElementCreator : XamlElementCreator
	{
		public override XamlElement Create()
		{
			return new XamlElement();
		}
	}

	private class ExportedTypeCreator : XamlElementCreator
	{
		private Type _exportedType;

		[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
		private Type _xamlType;

		[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
		private ICompositionHost _host;

		[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
		private XamlElementFactory _factory;

		public ExportedTypeCreator(Type exportedType, Type xamlType, ICompositionHost host, XamlElementFactory factory)
		{
			_exportedType = exportedType;
			_xamlType = xamlType;
			_host = host;
			_factory = factory;
		}

		public override XamlElement Create()
		{
			return (XamlElement)Activator.CreateInstance(_exportedType);
		}
	}

	private enum CollectionType
	{
		List,
		Dictionary,
		ResourceDictionary
	}

	private class CollectionTypeCreator : XamlElementCreator
	{
		private CollectionType _collectionType;

		[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
		private ICompositionHost _host;

		public CollectionTypeCreator(CollectionType collectionType, ICompositionHost host)
		{
			_collectionType = collectionType;
			_host = host;
		}

		public override XamlElement Create()
		{
			return _collectionType switch
			{
				CollectionType.List => (XamlElement)new ListModelElement(), 
				CollectionType.Dictionary => new DictionaryModelElement(), 
				CollectionType.ResourceDictionary => new ResourceDictionaryModelElement(), 
				_ => throw new InvalidOperationException(), 
			};
		}
	}

	private Memo<Type, XamlElementCreator> _xamlElementCreators;

	private Memo<Type, IXamlElementInitializer> _xamlElementInitializers;

	private Memo<Type, Type> _proxiedObjectManagerTypes;

	private Collection<XamlElement> _allProxies = new Collection<XamlElement>();

	public bool KeepAllProxies { get; set; }

	public IEnumerable<XamlElement> AllProxies => _allProxies;

	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	[ImportMany]
	public IEnumerable<Lazy<XamlElement, IXamlElementMetadataView>> ProxyTypes { get; set; }

	[Import]
	public ICompositionHost Host { get; set; }

	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	[ImportMany]
	public IEnumerable<Lazy<IXamlElementInitializer, IXamlElementInitializerInfo>> ProxyInitializers { get; set; }

	[ImportMany]
	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Proxied", Justification = "TODO")]
	public IEnumerable<Lazy<IProxiedObjectManager, IProxiedObjectManagerMetadata>> ProxiedObjectManagers { get; set; }

	internal static ProxiedElementEntry CreateProxyInstance(XamlElement model, Type type)
	{
		return CreateProxyInstance(model, type, null);
	}

	internal static ProxiedElementEntry CreateProxyInstance(XamlElement model, Type type, object[] args)
	{
		object proxied = Activator.CreateInstance(type, args);
		return model.CreateProxyEntry(proxied, fromTemplate: false, model.ProxiedObjects.Count());
	}

	public void ClearAllProxies()
	{
		_allProxies.Clear();
	}

	public XamlElementFactory()
	{
		KeepAllProxies = false;
		_xamlElementCreators = new FuncMemo<Type, XamlElementCreator>(CreateXamlElementCreator);
		_xamlElementInitializers = new FuncMemo<Type, IXamlElementInitializer>(FindXamlElementInitializer);
		_proxiedObjectManagerTypes = new FuncMemo<Type, Type>(FindProxiedObjectManagerType);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "o", Justification = "TODO")]
	public XamlElement CreateModelElement(object o)
	{
		if (o == null)
		{
			return null;
		}
		Type type = o.GetType();
		XamlElementCreator xamlElementCreator = _xamlElementCreators[type];
		XamlElement xamlElement = xamlElementCreator.Create();
		InitializeDependencies(xamlElement, type);
		xamlElement.AddProxiedObject(o);
		return xamlElement;
	}

	private void InitializeDependencies(XamlElement xamlElement, Type receivedType)
	{
		xamlElement.ReceivedType = receivedType;
		xamlElement.Host = Host;
		xamlElement.Factory = this;
		xamlElement.ProxiedObjectManager = FindProxiedObjectManager(xamlElement.GetType());
		xamlElement.ProxiedObjectManager.Initialize(xamlElement);
	}

	private XamlElement CreateXamlElement(Type t, bool createProxiedObject, bool postInitialize, params object[] args)
	{
		XamlElementCreator xamlElementCreator = _xamlElementCreators[t];
		XamlElement xamlElement = xamlElementCreator.Create();
		InitializeDependencies(xamlElement, t);
		if (createProxiedObject)
		{
			xamlElement.AddProxiedObject(Activator.CreateInstance(t, args));
		}
		if (KeepAllProxies)
		{
			_allProxies.Add(xamlElement);
		}
		_xamlElementInitializers[xamlElement.GetType()]?.Initialize(xamlElement);
		if (postInitialize)
		{
			xamlElement.DoFinishInitializing();
		}
		return xamlElement;
	}

	internal XamlElement FromType(Type t, bool createProxiedObject, bool postInitialize, params object[] args)
	{
		return CreateXamlElement(t, createProxiedObject, postInitialize, args);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "t", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Proxied", Justification = "TODO")]
	public XamlElement FromType(Type t, bool createProxiedObject, params object[] args)
	{
		return CreateXamlElement(t, createProxiedObject, postInitialize: true, args);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "t", Justification = "TODO")]
	public XamlElement FromType(Type t, params object[] args)
	{
		return CreateXamlElement(t, createProxiedObject: true, postInitialize: true, args);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Proxied", Justification = "TODO")]
	public XamlElement FromModelType(Type modelType, bool createProxiedObject, params object[] args)
	{
		Lazy<XamlElement, IXamlElementMetadataView> lazy = ProxyTypes.FirstOrDefault((Lazy<XamlElement, IXamlElementMetadataView> ex) => (object)ex.Value.GetType() == modelType);
		if (lazy != null)
		{
			Type type = XamlHelpers.ResolveNamespaceQualifiedType(lazy.Metadata.XamlTypeName);
			if ((object)type != null)
			{
				return FromType(type, createProxiedObject, args);
			}
		}
		return null;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "t", Justification = "TODO")]
	public XamlElement FromXamlElement(XamlElement existingXamlElement, Type t, params object[] args)
	{
		XamlElement xamlElement = FromType(t, createProxiedObject: false, postInitialize: true, args);
		xamlElement.InitializeFromXamlElement(existingXamlElement);
		return xamlElement;
	}

	public StaticResourceModelElement CreateStaticResourceModel(string key)
	{
		StaticResourceModelElement staticResourceModelElement = new StaticResourceModelElement(key);
		InitializeDependencies(staticResourceModelElement, null);
		return staticResourceModelElement;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private bool TryFindCollectionType(Type xamlType, out CollectionType collectionType)
	{
		collectionType = CollectionType.List;
		if (xamlType.Name.StartsWith("List", StringComparison.Ordinal) && !xamlType.Name.StartsWith("ListBox", StringComparison.Ordinal))
		{
			collectionType = CollectionType.List;
			return true;
		}
		if ((object)xamlType == typeof(ResourceDictionary))
		{
			collectionType = CollectionType.ResourceDictionary;
			return true;
		}
		if (xamlType.IsListType())
		{
			collectionType = CollectionType.List;
			return true;
		}
		if (xamlType.IsDictionaryType())
		{
			collectionType = CollectionType.Dictionary;
			return true;
		}
		return false;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private T FindClosestTypeMatch<T>(Type typeToMatch, Func<Type, T> matcher) where T : class
	{
		Type type = typeToMatch;
		while ((object)type != null)
		{
			T val = matcher(type);
			if (val != null)
			{
				return val;
			}
			type = type.BaseType;
		}
		return null;
	}

	private XamlElementCreator CreateXamlElementCreator(Type xamlType)
	{
		if (TryFindCollectionType(xamlType, out var collectionType))
		{
			return new CollectionTypeCreator(collectionType, Host);
		}
		Lazy<XamlElement, IXamlElementMetadataView> lazy = FindClosestTypeMatch(xamlType, (Type type) => ProxyTypes.FirstOrDefault((Lazy<XamlElement, IXamlElementMetadataView> ex) => ex.Metadata.XamlTypeName == type.FullName));
		if (lazy != null)
		{
			return new ExportedTypeCreator(lazy.Value.GetType(), xamlType, Host, this);
		}
		return new NewXamlElementCreator();
	}

	private IXamlElementInitializer FindXamlElementInitializer(Type xamlElementType)
	{
		return FindClosestTypeMatch(xamlElementType, (Type type) => ProxyInitializers.FirstOrDefault((Lazy<IXamlElementInitializer, IXamlElementInitializerInfo> ex) => ex.Metadata.InitializedType.Equals(type)))?.Value;
	}

	private Type FindProxiedObjectManagerType(Type xamlElementType)
	{
		return FindClosestTypeMatch(xamlElementType, (Type type) => ProxiedObjectManagers.FirstOrDefault((Lazy<IProxiedObjectManager, IProxiedObjectManagerMetadata> ex) => ex.Metadata.ModelType.Equals(type)))?.Value.GetType();
	}

	private IProxiedObjectManager FindProxiedObjectManager(Type xamlElementType)
	{
		Type type = _proxiedObjectManagerTypes[xamlElementType];
		if ((object)type == null)
		{
			return null;
		}
		return Activator.CreateInstance(type) as IProxiedObjectManager;
	}
}
