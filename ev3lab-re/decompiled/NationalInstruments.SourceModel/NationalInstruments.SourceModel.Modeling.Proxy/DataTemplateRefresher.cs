using System.Collections.Specialized;
using System.ComponentModel;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

public class DataTemplateRefresher
{
	private XamlElement _target;

	private PropertyIdentifier _property;

	private DataTemplateProxy _dataTemplate;

	public DataTemplateProxy DataTemplateProxy
	{
		get
		{
			return _dataTemplate;
		}
		set
		{
			DataTemplateProxy dataTemplate = _dataTemplate;
			_dataTemplate = value;
			OnDataTemplateProxyChanged(dataTemplate, _dataTemplate);
		}
	}

	public DataTemplateRefresher(XamlElement target, PropertyIdentifier property)
	{
		target.VerifyArgumentIsNotNull("target");
		_target = target;
		property.VerifyArgumentIsNotNull("property");
		_property = property;
	}

	private void OnDataTemplateProxyChanged(DataTemplateProxy oldProxy, DataTemplateProxy newProxy)
	{
		if (oldProxy != null)
		{
			oldProxy.Children.CollectionChanged -= ChildrenCollectionChanged;
			oldProxy.PropertyChanged -= RefreshTemplate;
		}
		if (newProxy != null)
		{
			newProxy.Children.CollectionChanged += ChildrenCollectionChanged;
			newProxy.PropertyChanged += RefreshTemplate;
		}
	}

	private void ChildrenCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		_target.RefreshProperty(_property);
	}

	private void RefreshTemplate(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "Template")
		{
			_target.RefreshProperty(_property);
		}
	}
}
