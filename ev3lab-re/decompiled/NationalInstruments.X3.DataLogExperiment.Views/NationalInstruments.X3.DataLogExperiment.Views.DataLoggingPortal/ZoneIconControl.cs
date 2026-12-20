using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace NationalInstruments.X3.DataLogExperiment.Views.DataLoggingPortal;

public partial class ZoneIconControl : UserControl
{
	private string _symbol;

	private SolidColorBrush _color;






	public string Symbol
	{
		get
		{
			return _symbol;
		}
		set
		{
			if (value != _symbol)
			{
				_symbol = value;
				switch (value)
				{
				case "Zone0":
					((UIElement)Zone0Symbol).Visibility = (Visibility)0;
					((UIElement)Zone1Symbol).Visibility = (Visibility)1;
					((UIElement)Zone2Symbol).Visibility = (Visibility)1;
					break;
				case "Zone1":
					((UIElement)Zone0Symbol).Visibility = (Visibility)1;
					((UIElement)Zone1Symbol).Visibility = (Visibility)0;
					((UIElement)Zone2Symbol).Visibility = (Visibility)1;
					break;
				case "Zone2":
					((UIElement)Zone0Symbol).Visibility = (Visibility)1;
					((UIElement)Zone1Symbol).Visibility = (Visibility)1;
					((UIElement)Zone2Symbol).Visibility = (Visibility)0;
					break;
				default:
					((UIElement)Zone0Symbol).Visibility = (Visibility)1;
					((UIElement)Zone1Symbol).Visibility = (Visibility)1;
					((UIElement)Zone2Symbol).Visibility = (Visibility)1;
					break;
				}
			}
		}
	}

	public SolidColorBrush Color
	{
		get
		{
			return _color;
		}
		set
		{
			if (value != _color)
			{
				_color = value;
				((Shape)Zone0Symbol).Fill = (Brush)(object)value;
				((Shape)Zone1Symbol).Fill = (Brush)(object)value;
				((Shape)Zone2Symbol).Fill = (Brush)(object)value;
			}
		}
	}

	public ZoneIconControl()
	{
		InitializeComponent();
	}

}
