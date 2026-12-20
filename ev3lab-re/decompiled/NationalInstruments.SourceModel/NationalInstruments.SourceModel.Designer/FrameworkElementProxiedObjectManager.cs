using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.SourceModel.Designer;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Proxied", Justification = "TODO")]
[ExportMetadata("ModelType", typeof(FrameworkElementModel))]
[PartCreationPolicy(CreationPolicy.NonShared)]
[Export(typeof(IProxiedObjectManager))]
public class FrameworkElementProxiedObjectManager : ProxiedObjectManager
{
	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private Dictionary<int, DesignerEditControl> _idToDesigner = new Dictionary<int, DesignerEditControl>();

	public override void AddProxiedObject(ProxiedElementEntry entry)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected Obj, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		object proxiedElement = entry.ProxiedElement;
		FrameworkElement val = (FrameworkElement)((proxiedElement is FrameworkElement) ? proxiedElement : null);
		if (!entry.GeneratedFromTemplate)
		{
			object editingElement = entry.EditingElement;
			FrameworkElement val2 = (FrameworkElement)((editingElement is FrameworkElement) ? editingElement : null);
			val2.Loaded += ElementLoaded;
		}
		DesignerNodeProperties.SetLocalModelElement((DependencyObject)entry.EditingElement, Owner);
		if (val != null && !(Owner.Parent is DataTemplateProxy))
		{
			val.DataContext = null;
			((FrameworkElement)entry.EditingElement).DataContext = null;
		}
		base.AddProxiedObject(entry);
	}

	public override void OnAddedToVisualTree()
	{
		foreach (ProxiedElementEntry proxiedEntry in ProxiedEntries)
		{
			object editingElement = proxiedEntry.EditingElement;
			FrameworkElement source = (FrameworkElement)((editingElement is FrameworkElement) ? editingElement : null);
			ModelVisualAddedEventArgs args = new ModelVisualAddedEventArgs((DependencyObject)(object)source, null);
			((UIElement)(object)source).RaiseEvent(args);
		}
	}

	public override void OnRemovedFromVisualTree()
	{
		foreach (ProxiedElementEntry proxiedEntry in ProxiedEntries)
		{
			object editingElement = proxiedEntry.EditingElement;
			FrameworkElement source = (FrameworkElement)((editingElement is FrameworkElement) ? editingElement : null);
			ModelVisualRemovingEventArgs args = new ModelVisualRemovingEventArgs((DependencyObject)(object)source, reAdd: false);
			((UIElement)(object)source).RaiseEvent(args);
		}
	}

	protected override void RemoveProxiedEntry(ProxiedElementEntry entry)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		object editingElement = entry.EditingElement;
		FrameworkElement val = (FrameworkElement)((editingElement is FrameworkElement) ? editingElement : null);
		val.Loaded -= ElementLoaded;
		ModelVisualRemovingEventArgs args = new ModelVisualRemovingEventArgs((DependencyObject)(object)val, reAdd: false);
		((UIElement)(object)val).RaiseEvent(args);
		base.RemoveProxiedEntry(entry);
	}

	private void ElementLoaded(object sender, RoutedEventArgs e)
	{
		FrameworkElement val = (FrameworkElement)((sender is FrameworkElement) ? sender : null);
		DesignerEditControl designer = DesignerEditControl.GetDesigner((DependencyObject)(object)val);
		if (designer != null && designer.TryGetVisualForModel(Owner) != val)
		{
			((UIElement)(object)val).RaiseEvent(new ModelVisualAddedEventArgs((DependencyObject)(object)val, null));
		}
	}
}
