using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using NationalInstruments.Core.Restricted;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.Base.View;

public abstract class IndexBasedValueConverter<ParentControlType, ControlType, ValueType> : IValueConverter where ParentControlType : FrameworkElement where ControlType : FrameworkElement
{
	public ValueType Default { get; set; }

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		ControlType val = (ControlType)((value is ControlType) ? value : null);
		if (val != null)
		{
			((FrameworkElement)val).Loaded += element_Loaded;
		}
		return Default;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}

	private void element_Loaded(object sender, RoutedEventArgs e)
	{
		ControlType val = (ControlType)sender;
		int index = -1;
		int collectionSize = 0;
		FindIndexAndSize((FrameworkElement)(object)val, ref index, ref collectionSize);
		if (index >= 0)
		{
			SetValue(val, index, collectionSize);
		}
	}

	private void FindIndexAndSize(FrameworkElement child, ref int index, ref int collectionSize)
	{
		X3Log.DebugLog.Assert((object)typeof(ParentControlType) == typeof(ItemsControl) || (object)typeof(ParentControlType) == typeof(ComboBox), "Warning: ParentControlType Invalid type.");
		if ((object)typeof(ParentControlType) == typeof(ItemsControl))
		{
			ItemsControl val = VisualTreeWalker.FindAncestorOfType<ItemsControl>((DependencyObject)(object)child);
			if (val != null)
			{
				DependencyObject val2 = val.ItemContainerGenerator.ContainerFromItem(child.DataContext);
				if (val2 != null)
				{
					index = val.ItemContainerGenerator.IndexFromContainer(val2);
					collectionSize = ((PresentationFrameworkCollection<object>)(object)val.Items).Count;
				}
			}
		}
		else
		{
			if ((object)typeof(ParentControlType) != typeof(ComboBox))
			{
				return;
			}
			FindParentAndOneBelowParent<StackPanel>(child, out StackPanel parent, out DependencyObject oneBelowParent);
			if (parent == null)
			{
				return;
			}
			collectionSize = VisualTreeHelper.GetChildrenCount((DependencyObject)(object)parent);
			for (int i = 0; i < collectionSize; i++)
			{
				if (VisualTreeHelper.GetChild((DependencyObject)(object)parent, i) == oneBelowParent)
				{
					index = i;
					break;
				}
			}
		}
	}

	private void FindParentAndOneBelowParent<TT>(FrameworkElement fe, out TT parent, out DependencyObject oneBelowParent) where TT : FrameworkElement
	{
		oneBelowParent = null;
		DependencyObject val = (DependencyObject)(object)fe;
		while ((val = VisualTreeHelper.GetParent(val)) != null)
		{
			if (val is TT)
			{
				parent = (TT)(object)val;
				return;
			}
			oneBelowParent = val;
		}
		oneBelowParent = null;
		parent = default;
	}

	protected abstract void SetValue(ControlType controlType, int index, int collectionSize);
}
