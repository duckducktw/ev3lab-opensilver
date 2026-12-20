using System.Windows;
using System.Windows.Controls;

namespace NationalInstruments.X3.Base.View;

public class IsNotLastToVisibilityConverter : IndexBasedValueConverter<ItemsControl, FrameworkElement, Visibility>
{
	public IsNotLastToVisibilityConverter()
	{
		Default = (Visibility)1;
	}

	protected override void SetValue(FrameworkElement fe, int index, int collectionSize)
	{
		((UIElement)fe).Visibility = (Visibility)((index == collectionSize - 1) ? 1 : 0);
	}
}
