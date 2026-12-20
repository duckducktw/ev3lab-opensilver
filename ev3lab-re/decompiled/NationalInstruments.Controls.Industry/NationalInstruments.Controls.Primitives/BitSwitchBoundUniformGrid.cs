using System;
using System.Reflection;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace NationalInstruments.Controls.Primitives;

public class BitSwitchBoundUniformGrid : UniformGrid
{
	public BitSwitchBoundUniformGrid()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded += BitSwitchBoundUniformGrid_Loaded;
	}

	private void BitSwitchBoundUniformGrid_Loaded(object sender, RoutedEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected Obj, but got Unknown
		DependencyObject val = FindAncestorWithRowCountProperty((DependencyObject)(object)this);
		if (val != null)
		{
			Binding val2 = new Binding("RowCount");
			val2.Mode = (BindingMode)1;
			val2.Source = val;
			((FrameworkElement)this).SetBinding(UniformGrid.RowsProperty, val2);
		}
	}

	private static DependencyObject FindAncestorWithRowCountProperty(DependencyObject obj)
	{
		while (obj != null)
		{
			Type type = ((object)obj).GetType();
			PropertyInfo property = type.GetProperty("RowCount");
			if ((object)property != null)
			{
				return obj;
			}
			obj = VisualTreeHelper.GetParent(obj);
		}
		return null;
	}
}
