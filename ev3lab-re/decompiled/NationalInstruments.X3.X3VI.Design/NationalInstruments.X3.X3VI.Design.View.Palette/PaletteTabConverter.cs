using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using NationalInstruments.X3.X3VI.Design.ViewModel;

namespace NationalInstruments.X3.X3VI.Design.View.Palette;

public class PaletteTabConverter : IValueConverter
{
	private DataTemplate _tabItemControlTemplate;

	private Style _tabHeaderStyle;

	public PaletteTabConverter(UserControl userControl)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		_tabItemControlTemplate = (DataTemplate)((FrameworkElement)userControl).Resources[(object)"TabItemControlTemplate"];
		_tabHeaderStyle = (Style)((FrameworkElement)userControl).Resources[(object)"PaletteTabItemStyle"];
	}

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is IEnumerable<PaletteElementCategoryViewModel> enumerable)
		{
			List<PaletteTabItem> list = new List<PaletteTabItem>();
			{
				foreach (PaletteElementCategoryViewModel item in enumerable)
				{
					PaletteTabItem paletteTabItem = new PaletteTabItem();
					paletteTabItem.ImageSource = GetImageSource(item.UniqueID, selected: false);
					paletteTabItem.ImageSourceSelected = GetImageSource(item.UniqueID, selected: true);
					((ContentControl)paletteTabItem).Content = item;
					((FrameworkElement)paletteTabItem).Style = _tabHeaderStyle;
					((ContentControl)paletteTabItem).ContentTemplate = _tabItemControlTemplate;
					PaletteTabItem paletteTabItem2 = paletteTabItem;
					ToolTipService.SetToolTip((DependencyObject)(object)paletteTabItem2, (object)item.ToolTip);
					list.Add(paletteTabItem2);
				}
				return list;
			}
		}
		return null;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}

	private static ImageSource GetImageSource(string p, bool selected)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		string text = null;
		text = "palette-" + p switch
		{
			"Action" => "action", 
			"FlowControl" => "flow", 
			"Sensor" => "sensor", 
			"DataOperations" => "data", 
			"Advanced" => "advanced", 
			"My" => "myblocks", 
			_ => "action", 
		} + (selected ? "-selected" : "-unselected");
		return (ImageSource)new BitmapImage(new Uri("Resources/" + text + ".png", UriKind.Relative));
	}
}
