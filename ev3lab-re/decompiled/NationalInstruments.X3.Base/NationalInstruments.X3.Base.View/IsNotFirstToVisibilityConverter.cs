using System.Windows;
using System.Windows.Controls;

namespace NationalInstruments.X3.Base.View;

public class IsNotFirstToVisibilityConverter : IndexBasedValueConverter<ItemsControl, FrameworkElement, Visibility>
{
	public IsNotFirstToVisibilityConverter()
	{
		Default = (Visibility)1;
	}

	protected override void SetValue(FrameworkElement fe, int index, int collectionSize)
	{
		((UIElement)fe).Visibility = ((index == 0) ? Visibility.Collapsed : Visibility.Visible);
	}
}
