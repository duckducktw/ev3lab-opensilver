using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Microsoft.Silverlight.Testing.Controls;

public class TreeViewItemIndentationConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is TreeViewItem item)
		{
			double result = 15.0;
			string text = parameter as string;
			if (string.IsNullOrEmpty(text) || double.TryParse(text, NumberStyles.Any, culture, out result))
			{
				try
				{
					double indentation = (double)item.GetDepth() * result;
					return WrapIndentation(indentation, targetType);
				}
				catch (ArgumentException)
				{
				}
			}
		}
		return WrapIndentation(0.0, targetType);
	}

	private static object WrapIndentation(double indentation, Type targetType)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		if ((object)targetType == typeof(Thickness))
		{
			return (object)new Thickness(indentation, 0.0, 0.0, 0.0);
		}
		if ((object)targetType == typeof(Point))
		{
			return (object)new Point(indentation, 0.0);
		}
		if ((object)targetType == typeof(Rect))
		{
			return (object)new Rect(indentation, 0.0, 0.0, 0.0);
		}
		if ((object)targetType == typeof(Size))
		{
			return (object)new Size(indentation, 0.0);
		}
		if ((object)targetType == typeof(GridLength))
		{
			return (object)new GridLength(indentation, (GridUnitType)1);
		}
		return indentation;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotSupportedException();
	}
}
