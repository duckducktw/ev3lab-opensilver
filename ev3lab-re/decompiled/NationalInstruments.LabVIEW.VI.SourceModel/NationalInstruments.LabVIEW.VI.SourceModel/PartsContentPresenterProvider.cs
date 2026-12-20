using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

[Export(typeof(IContentPresenterProvider))]
[PartCreationPolicy(CreationPolicy.NonShared)]
public class PartsContentPresenterProvider : IContentPresenterProvider
{
	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private XamlElement _owner;

	private Grid _contentPresenter;

	public FrameworkElement CreateEditingPresenter(FrameworkElement proxiedElement)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected Obj, but got Unknown
		if (_contentPresenter == null)
		{
			Grid val = new Grid();
			((FrameworkElement)val).HorizontalAlignment = (HorizontalAlignment)0;
			((FrameworkElement)val).VerticalAlignment = (VerticalAlignment)0;
			((Panel)val).Background = (Brush)(object)Brushes.Transparent;
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)val).Children).Add((UIElement)(object)proxiedElement);
			_contentPresenter = val;
		}
		return (FrameworkElement)(object)_contentPresenter;
	}

	public void Initialize(XamlElement ownerModel)
	{
		_owner = ownerModel;
	}

	public void AddPart(XamlElement partModel)
	{
		if (partModel.IsPureModel)
		{
			partModel.AddProxiedObject();
		}
		if (_contentPresenter != null)
		{
			UIElementCollection children = ((Panel)_contentPresenter).Children;
			object proxiedObject = partModel.ProxiedObject;
			((PresentationFrameworkCollection<UIElement>)(object)children).Add((UIElement)((proxiedObject is FrameworkElement) ? proxiedObject : null));
		}
	}
}
