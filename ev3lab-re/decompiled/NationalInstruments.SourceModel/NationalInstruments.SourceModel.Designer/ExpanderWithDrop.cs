using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Core.Platform.Restricted;

namespace NationalInstruments.SourceModel.Designer;

public class ExpanderWithDrop : Expander
{
	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private DesignerHierarchicalSingleBoxPalette InternalPalette
	{
		get
		{
			return (DesignerHierarchicalSingleBoxPalette)((DependencyObject)(object)this).GetInheritedValue(DesignerHierarchicalSingleBoxPalette.InternalPaletteProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(DesignerHierarchicalSingleBoxPalette.InternalPaletteProperty, (object)value);
		}
	}

	public ExpanderWithDrop()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected Obj, but got Unknown
		DragDrop.AllowDrop((DependencyObject)(object)this, value: true);
		((FrameworkElement)this).Loaded += ExpanderWithDrop_Loaded;
	}

	private void ExpanderWithDrop_Loaded(object sender, RoutedEventArgs e)
	{
		if (InternalPalette != null)
		{
			DragDrop.AddDropHandler((DependencyObject)(object)this, InternalPalette.CategoryDrop);
		}
	}
}
