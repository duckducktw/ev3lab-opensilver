using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Markup;
using System.Xml;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

[ExportXamlElement("System.Windows.DataTemplate")]
public sealed class DataTemplateProxy : XamlElement, IXamlScope
{
	[PropertyUsage(ModelUsage.ModelOnly, XamlUsage.DesignOnly)]
	private static readonly PropertyIdentifier _contextIdIdentifier;

	private static Dictionary<DataTemplateProxyContext, WeakReference> _proxyIDs;

	private readonly DataTemplateProxyContext _proxyID;

	private List<XamlElement> _scopedElements = new List<XamlElement>();

	private List<DependencyObject> _pendingAttaches = new List<DependencyObject>();

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
	public static readonly DependencyProperty ContextIDProperty;

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
	public DataTemplateProxyContext ProxyID => _proxyID;

	public override Type ReflectedType => typeof(DataTemplate);

	public DataTemplate Template
	{
		get
		{
			object proxiedElement = ProxiedEntries.First().ProxiedElement;
			return (DataTemplate)((proxiedElement is DataTemplate) ? proxiedElement : null);
		}
	}

	public XamlElement VisualTree
	{
		get
		{
			return Children.FirstOrDefault() as XamlElement;
		}
		set
		{
			value.VerifyArgumentIsNotNull("value");
			VisualTree?.SetValueProperty(_contextIdIdentifier, null, useTransactions: true);
			Children.Clear();
			Children.Add(value);
			value.SetValueProperty(_contextIdIdentifier, _proxyID, useTransactions: true);
			if (!IsPureModel)
			{
				Regenerate(doTransactions: true);
			}
		}
	}

	public IEnumerable<XamlElement> ScopedElements => _scopedElements;

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "TODO")]
	static DataTemplateProxy()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected Obj, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected Obj, but got Unknown
		_contextIdIdentifier = new PropertyIdentifier("ContextID", typeof(DataTemplateProxy));
		ContextIDProperty = DependencyProperty.RegisterAttached("ContextID", typeof(DataTemplateProxyContext), typeof(DataTemplateProxy), new PropertyMetadata((PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
		{
			ScheduleAttach(sender, (DataTemplateProxyContext)e.NewValue);
		})));
		_proxyIDs = new Dictionary<DataTemplateProxyContext, WeakReference>();
	}

	public DataTemplateProxy()
	{
		_proxyID = new DataTemplateProxyContext();
		_proxyIDs.Add(_proxyID, new WeakReference(this));
	}

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
	public static DataTemplateProxyContext GetContextID(DependencyObject obj)
	{
		return (DataTemplateProxyContext)obj.GetValue(ContextIDProperty);
	}

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
	public static void SetContextID(DependencyObject obj, DataTemplateProxyContext value)
	{
		obj.SetValue(ContextIDProperty, (object)value);
	}

	public void SetTemplate(DataTemplate template, bool doTransactions)
	{
		DataTemplate template2 = Template;
		ProxiedObjectManager.ClearProxiedObjects();
		ProxiedElementEntry entry = CreateProxyEntry(template, fromTemplate: true, ProxiedObjectManager.ProxiedEntries.Count());
		ProxiedObjectManager.AddProxiedObject(entry);
		if (doTransactions)
		{
			TransactionRecruiter.EnlistPropertyItem(this, "Template", template2, template, (DataTemplate o, TransactionItemCallbackReason _) =>
			{
				SetTemplate(o, doTransactions: false);
			}, TransactionHints.Semantic);
		}
	}

	protected override ProxiedElementEntry CreateProxiedObject(int proxiedEntryId)
	{
		return CreateProxyEntry(GenerateTemplate(), fromTemplate: false, proxiedEntryId);
	}

	private static void CleanupDictionary()
	{
		List<DataTemplateProxyContext> list = new List<DataTemplateProxyContext>();
		foreach (DataTemplateProxyContext key in _proxyIDs.Keys)
		{
			WeakReference weakReference = _proxyIDs[key];
			if (!weakReference.IsAlive)
			{
				list.Remove(key);
			}
		}
		foreach (DataTemplateProxyContext item in list)
		{
			_proxyIDs.Remove(item);
		}
	}

	private static void ScheduleAttach(DependencyObject sender, DataTemplateProxyContext proxyID)
	{
		CleanupDictionary();
		if (proxyID == null || !_proxyIDs.TryGetValue(proxyID, out var value))
		{
			return;
		}
		DataTemplateProxy dataTemplateProxy = value.Target as DataTemplateProxy;
		if (value.IsAlive)
		{
			if (dataTemplateProxy.VisualTree == null)
			{
				dataTemplateProxy._pendingAttaches.Add(sender);
			}
			else
			{
				dataTemplateProxy.AttachGeneratedElementToModel(sender);
			}
		}
	}

	private void AttachGeneratedElementToModel(DependencyObject generated)
	{
		if (!VisualTree.ProxiedObjects.Contains(generated))
		{
			ProxiedElementEntry entry = VisualTree.CreateProxyEntry(generated, fromTemplate: true, ProxiedObjectManager.ProxiedEntries.Count());
			VisualTree.ProxiedObjectManager.AddProxiedObject(entry);
		}
	}

	public void Regenerate(bool doTransactions)
	{
		SetTemplate(GenerateTemplate(), doTransactions);
	}

	private DataTemplate GenerateTemplate()
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected Obj, but got Unknown
		DataTemplate result = null;
		if (VisualTree != null)
		{
			VisualTree.ClearTemplateProxiedEntries();
			XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
			xmlWriterSettings.Indent = true;
			xmlWriterSettings.IndentChars = "    ";
			xmlWriterSettings.OmitXmlDeclaration = true;
			xmlWriterSettings.ConformanceLevel = ConformanceLevel.Fragment;
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			StringWriter stringWriter2 = stringWriter;
			try
			{
				using XmlWriter xmlWriter = XmlWriter.Create(stringWriter, xmlWriterSettings);
				stringWriter2 = null;
				XamlModelGenerator exportedValue = Host.CompositionContainer.GetExportedValue<XamlModelGenerator>();
				exportedValue.Initialize(xmlWriter, XamlGeneratorOption.DesignTime, PropertyContext.EmptyContext);
				exportedValue.GenerateXamlElement(this, XamlGeneratingHints.WriteDescendantNamespaces | XamlGeneratingHints.DesignTime | XamlGeneratingHints.ForDesigntimeTemplate);
				xmlWriter.Flush();
				string xaml = stringWriter.ToString();
				result = LoadFromXAML<DataTemplate>(xaml);
			}
			finally
			{
				stringWriter2?.Dispose();
			}
		}
		else
		{
			result = new DataTemplate();
		}
		return result;
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM001:EventHandlerMethodsArePrivateOrProtected", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "XamlElement", Justification = "TODO")]
	public override void OnChildrenChanged(object sender, NotifyCollectionChangedEventArgs args)
	{
		Verifier.Verify(Children.Count <= 1, () =>
		{
			throw new NotSupportedException("more than one child not supported");
		});
		if (Children.Count == 1)
		{
			object obj = Children[0] as XamlElement;
			Verifier.Verify(obj is XamlElement, () =>
			{
				throw new NotSupportedException("child must not be null, and must be XamlElement");
			});
		}
		if (args.OldItems != null)
		{
			foreach (XamlElement oldItem in args.OldItems)
			{
				if (oldItem.TryGetValueProperty<DataTemplateProxyContext>(_contextIdIdentifier, out var value) && value == _proxyID)
				{
					oldItem.SetValueProperty(_contextIdIdentifier, null, useTransactions: false);
				}
			}
		}
		if (args.NewItems != null)
		{
			foreach (XamlElement newItem in args.NewItems)
			{
				if (!newItem.TryGetValueProperty<DataTemplateProxyContext>(_contextIdIdentifier, out var value2) || value2 != _proxyID)
				{
					newItem.SetValueProperty(_contextIdIdentifier, _proxyID, useTransactions: false);
					Regenerate(doTransactions: false);
				}
			}
		}
		if (args.Action == NotifyCollectionChangedAction.Add)
		{
			_pendingAttaches.ForEach((DependencyObject e) =>
			{
				AttachGeneratedElementToModel(e);
			});
			_pendingAttaches.Clear();
		}
	}

	internal static T LoadFromXAML<T>(string xaml) where T : class
	{
		return XamlReader.Load(xaml) as T;
	}

	public XamlElement FindName(string name)
	{
		return _scopedElements.FirstOrDefault((XamlElement xamlElement) => xamlElement.XamlName == name);
	}

	public void RegisterName(XamlElement element, string name)
	{
		if (FindName(name) == null)
		{
			_scopedElements.Add(element);
			TransactionRecruiter.EnlistListItem(this, _scopedElements, ListChangeTypes.Add, null, element, _scopedElements.Count - 1, TransactionHints.None);
			return;
		}
		throw new ArgumentException("An element with the specified name already exists.");
	}

	public void UnregisterName(string name)
	{
		XamlElement xamlElement = FindName(name);
		if (xamlElement != null)
		{
			int index = _scopedElements.IndexOf(xamlElement);
			_scopedElements.Remove(xamlElement);
			TransactionRecruiter.EnlistListItem(this, _scopedElements, ListChangeTypes.Remove, xamlElement, null, index, TransactionHints.None);
		}
	}

	public void UpdateName(string oldName, string newName)
	{
	}
}
