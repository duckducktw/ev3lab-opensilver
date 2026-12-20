using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace NationalInstruments.X3.DataLogExperiment.Views.DataLoggingPortal;

public class DatalogConverters
{
	public abstract class AlternatingValueConverter<ControlType, ValueType> : IValueConverter where ControlType : FrameworkElement
	{
		public ValueType Normal { get; set; }

		public ValueType Alternating { get; set; }

		public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
		{
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Expected Obj, but got Unknown
			ControlType val = (ControlType)((value is ControlType) ? value : null);
			if (val != null)
			{
				((FrameworkElement)val).Loaded += Element_Loaded;
			}
			return Normal;
		}

		public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
		{
			throw new NotImplementedException();
		}

		private void Element_Loaded(object sender, RoutedEventArgs e)
		{
			ControlType val = (ControlType)sender;
			FindParentAndOneBelowParent<StackPanel>((FrameworkElement)(object)val, out StackPanel parent, out DependencyObject oneBelowParent);
			if (parent == null)
			{
				return;
			}
			for (int i = 0; i < VisualTreeHelper.GetChildrenCount((DependencyObject)(object)parent); i++)
			{
				if (VisualTreeHelper.GetChild((DependencyObject)(object)parent, i) == oneBelowParent)
				{
					ValueType valueType = ((i % 2 == 0) ? Normal : Alternating);
					SetValue(val, valueType);
					break;
				}
			}
		}

		protected abstract void SetValue(ControlType controlType, ValueType valueType);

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
	}

	public class AlternatingImageConverter : AlternatingValueConverter<Image, string>
	{
		protected override void SetValue(Image image, string imageSource)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			image.Source = (ImageSource)new BitmapImage(new Uri(imageSource));
		}
	}

	public class AlternatingBackgroundBorderColorConverter : AlternatingValueConverter<Border, Brush>
	{
		protected override void SetValue(Border border, Brush brush)
		{
			border.Background = brush;
		}
	}
}
