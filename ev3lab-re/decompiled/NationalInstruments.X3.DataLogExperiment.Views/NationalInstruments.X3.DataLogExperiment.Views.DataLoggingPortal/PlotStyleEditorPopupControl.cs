using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Shapes;
using NationalInstruments.X3.Base.View.Popup;
using NationalInstruments.X3.DataLogExperiment.DataServices;

namespace NationalInstruments.X3.DataLogExperiment.Views.DataLoggingPortal;

public partial class PlotStyleEditorPopupControl : UserControl, IPopupControl<DatalogPlotStyle>, INotifyPropertyChanged
{
	private bool _originalValueFlag = true;

	private DatalogPlotStyle _originalStyle;

	private PlotStyleEditorControl _plotStyleEditorControl;

	private DatalogPlotStyle _controlValue;





















































































	public DatalogPlotStyle ControlValue
	{
		get
		{
			return _controlValue;
		}
		set
		{
			if (_originalValueFlag)
			{
				_originalValueFlag = false;
				_originalStyle = value;
			}
			if (value != _controlValue)
			{
				_controlValue = value;
				SetColorRadioButton(value.PlotColorIndex);
				SetPlotPointShape(value.PlotPointShape);
				NotifyPropertyChanged("ControlValue");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public PlotStyleEditorPopupControl(PlotStyleEditorControl plotStyleEditorControl)
	{
		InitializeComponent();
		_plotStyleEditorControl = plotStyleEditorControl;
		_controlValue = new DatalogPlotStyle();
	}

	private DatalogPlotColorIndex MapColorRadioButtonToPlotColorIndex(string buttonName)
	{
		return buttonName.Substring(0, 7) switch
		{
			"ColorA0" => DatalogPlotColorIndex.Black0, 
			"ColorA1" => DatalogPlotColorIndex.Red0, 
			"ColorA2" => DatalogPlotColorIndex.Purple0, 
			"ColorA3" => DatalogPlotColorIndex.Magenta0, 
			"ColorA4" => DatalogPlotColorIndex.Yellow0, 
			"ColorA5" => DatalogPlotColorIndex.Orange0, 
			"ColorA6" => DatalogPlotColorIndex.Brown0, 
			"ColorA7" => DatalogPlotColorIndex.Blue0, 
			"ColorA8" => DatalogPlotColorIndex.Green0, 
			"ColorB0" => DatalogPlotColorIndex.Black1, 
			"ColorB1" => DatalogPlotColorIndex.Red1, 
			"ColorB2" => DatalogPlotColorIndex.Purple1, 
			"ColorB3" => DatalogPlotColorIndex.Magenta1, 
			"ColorB4" => DatalogPlotColorIndex.Yellow1, 
			"ColorB5" => DatalogPlotColorIndex.Orange1, 
			"ColorB6" => DatalogPlotColorIndex.Brown1, 
			"ColorB7" => DatalogPlotColorIndex.Blue1, 
			"ColorB8" => DatalogPlotColorIndex.Green1, 
			"ColorC0" => DatalogPlotColorIndex.Black2, 
			"ColorC1" => DatalogPlotColorIndex.Red2, 
			"ColorC2" => DatalogPlotColorIndex.Purple2, 
			"ColorC3" => DatalogPlotColorIndex.Magenta2, 
			"ColorC4" => DatalogPlotColorIndex.Yellow2, 
			"ColorC5" => DatalogPlotColorIndex.Orange2, 
			"ColorC6" => DatalogPlotColorIndex.Brown2, 
			"ColorC7" => DatalogPlotColorIndex.Blue2, 
			"ColorC8" => DatalogPlotColorIndex.Green2, 
			"ColorD0" => DatalogPlotColorIndex.Black3, 
			"ColorD1" => DatalogPlotColorIndex.Red3, 
			"ColorD2" => DatalogPlotColorIndex.Purple3, 
			"ColorD3" => DatalogPlotColorIndex.Magenta3, 
			"ColorD4" => DatalogPlotColorIndex.Yellow3, 
			"ColorD5" => DatalogPlotColorIndex.Orange3, 
			"ColorD6" => DatalogPlotColorIndex.Brown3, 
			"ColorD7" => DatalogPlotColorIndex.Blue3, 
			"ColorD8" => DatalogPlotColorIndex.Green3, 
			_ => DatalogPlotColorIndex.Black0, 
		};
	}

	private void SetColorRadioButton(DatalogPlotColorIndex index)
	{
		RadioButton val = index switch
		{
			DatalogPlotColorIndex.Black0 => ColorA0RadioButton, 
			DatalogPlotColorIndex.Black1 => ColorB0RadioButton, 
			DatalogPlotColorIndex.Black2 => ColorC0RadioButton, 
			DatalogPlotColorIndex.Black3 => ColorD0RadioButton, 
			DatalogPlotColorIndex.Red0 => ColorA1RadioButton, 
			DatalogPlotColorIndex.Red1 => ColorB1RadioButton, 
			DatalogPlotColorIndex.Red2 => ColorC1RadioButton, 
			DatalogPlotColorIndex.Red3 => ColorD1RadioButton, 
			DatalogPlotColorIndex.Purple0 => ColorA2RadioButton, 
			DatalogPlotColorIndex.Purple1 => ColorB2RadioButton, 
			DatalogPlotColorIndex.Purple2 => ColorC2RadioButton, 
			DatalogPlotColorIndex.Purple3 => ColorC2RadioButton, 
			DatalogPlotColorIndex.Magenta0 => ColorA3RadioButton, 
			DatalogPlotColorIndex.Magenta1 => ColorB3RadioButton, 
			DatalogPlotColorIndex.Magenta2 => ColorC3RadioButton, 
			DatalogPlotColorIndex.Magenta3 => ColorD3RadioButton, 
			DatalogPlotColorIndex.Yellow0 => ColorA4RadioButton, 
			DatalogPlotColorIndex.Yellow1 => ColorB4RadioButton, 
			DatalogPlotColorIndex.Yellow2 => ColorC4RadioButton, 
			DatalogPlotColorIndex.Yellow3 => ColorD4RadioButton, 
			DatalogPlotColorIndex.Orange0 => ColorA5RadioButton, 
			DatalogPlotColorIndex.Orange1 => ColorB5RadioButton, 
			DatalogPlotColorIndex.Orange2 => ColorC5RadioButton, 
			DatalogPlotColorIndex.Orange3 => ColorD5RadioButton, 
			DatalogPlotColorIndex.Brown0 => ColorA6RadioButton, 
			DatalogPlotColorIndex.Brown1 => ColorB6RadioButton, 
			DatalogPlotColorIndex.Brown2 => ColorC6RadioButton, 
			DatalogPlotColorIndex.Brown3 => ColorD6RadioButton, 
			DatalogPlotColorIndex.Blue0 => ColorA7RadioButton, 
			DatalogPlotColorIndex.Blue1 => ColorB7RadioButton, 
			DatalogPlotColorIndex.Blue2 => ColorC7RadioButton, 
			DatalogPlotColorIndex.Blue3 => ColorD7RadioButton, 
			DatalogPlotColorIndex.Green0 => ColorA8RadioButton, 
			DatalogPlotColorIndex.Green1 => ColorB8RadioButton, 
			DatalogPlotColorIndex.Green2 => ColorC8RadioButton, 
			DatalogPlotColorIndex.Green3 => ColorD8RadioButton, 
			_ => ColorA0RadioButton, 
		};
		((ToggleButton)val).IsChecked = true;
		((Shape)PlotStylePath).Stroke = ((Control)val).Background;
		((Shape)OpenSquare1).Stroke = ((Control)val).Background;
		((Shape)OpenSquare2).Stroke = ((Control)val).Background;
		((Shape)OpenSquare3).Stroke = ((Control)val).Background;
		((Shape)OpenSquare4).Stroke = ((Control)val).Background;
		((Shape)FilledSquare1).Stroke = ((Control)val).Background;
		((Shape)FilledSquare2).Stroke = ((Control)val).Background;
		((Shape)FilledSquare3).Stroke = ((Control)val).Background;
		((Shape)FilledSquare4).Stroke = ((Control)val).Background;
		((Shape)FilledSquare1).Fill = ((Control)val).Background;
		((Shape)FilledSquare2).Fill = ((Control)val).Background;
		((Shape)FilledSquare3).Fill = ((Control)val).Background;
		((Shape)FilledSquare4).Fill = ((Control)val).Background;
		((Shape)Plus1).Fill = ((Control)val).Background;
		((Shape)Plus2).Fill = ((Control)val).Background;
		((Shape)Plus3).Fill = ((Control)val).Background;
		((Shape)Plus4).Fill = ((Control)val).Background;
		((Shape)OpenCircle1).Stroke = ((Control)val).Background;
		((Shape)OpenCircle2).Stroke = ((Control)val).Background;
		((Shape)OpenCircle3).Stroke = ((Control)val).Background;
		((Shape)OpenCircle4).Stroke = ((Control)val).Background;
		((Shape)X1).Fill = ((Control)val).Background;
		((Shape)X2).Fill = ((Control)val).Background;
		((Shape)X3).Fill = ((Control)val).Background;
		((Shape)X4).Fill = ((Control)val).Background;
		((Shape)FilledCircle1).Stroke = ((Control)val).Background;
		((Shape)FilledCircle2).Stroke = ((Control)val).Background;
		((Shape)FilledCircle3).Stroke = ((Control)val).Background;
		((Shape)FilledCircle4).Stroke = ((Control)val).Background;
		((Shape)FilledCircle1).Fill = ((Control)val).Background;
		((Shape)FilledCircle2).Fill = ((Control)val).Background;
		((Shape)FilledCircle3).Fill = ((Control)val).Background;
		((Shape)FilledCircle4).Fill = ((Control)val).Background;
	}

	private void SetPlotPointShape(DatalogPointShape shape)
	{
		((UIElement)OpenSquareGrid).Visibility = (Visibility)1;
		((UIElement)FilledSquareGrid).Visibility = (Visibility)1;
		((UIElement)PlusGrid).Visibility = (Visibility)1;
		((UIElement)OpenCircleGrid).Visibility = (Visibility)1;
		((UIElement)XGrid).Visibility = (Visibility)1;
		((UIElement)FilledCircleGrid).Visibility = (Visibility)1;
		switch (shape)
		{
		case DatalogPointShape.OpenCircle:
			((ToggleButton)OpenCircleRadioButton).IsChecked = true;
			((UIElement)OpenCircleGrid).Visibility = (Visibility)0;
			break;
		case DatalogPointShape.FilledCircle:
			((ToggleButton)FilledCircleRadioButton).IsChecked = true;
			((UIElement)FilledCircleGrid).Visibility = (Visibility)0;
			break;
		case DatalogPointShape.OpenSquare:
			((ToggleButton)OpenSquareRadioButton).IsChecked = true;
			((UIElement)OpenSquareGrid).Visibility = (Visibility)0;
			break;
		case DatalogPointShape.FilledSquare:
			((ToggleButton)FilledSquareRadioButton).IsChecked = true;
			((UIElement)FilledSquareGrid).Visibility = (Visibility)0;
			break;
		case DatalogPointShape.Plus:
			((ToggleButton)PlusRadioButton).IsChecked = true;
			((UIElement)PlusGrid).Visibility = (Visibility)0;
			break;
		case DatalogPointShape.X:
			((ToggleButton)XRadioButton).IsChecked = true;
			((UIElement)XGrid).Visibility = (Visibility)0;
			break;
		default:
			((ToggleButton)NoStyleRadioButton).IsChecked = true;
			break;
		}
	}

	private void PlotStyleRadioButton_Click(object sender, RoutedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RadioButton val = (RadioButton)sender;
		switch (((FrameworkElement)val).Name)
		{
		case "NoStyleRadioButton":
			ControlValue = new DatalogPlotStyle
			{
				PlotPointShape = DatalogPointShape.NoStyle,
				PlotColorIndex = ControlValue.PlotColorIndex
			};
			break;
		case "OpenSquareRadioButton":
			ControlValue = new DatalogPlotStyle
			{
				PlotPointShape = DatalogPointShape.OpenSquare,
				PlotColorIndex = ControlValue.PlotColorIndex
			};
			break;
		case "FilledSquareRadioButton":
			ControlValue = new DatalogPlotStyle
			{
				PlotPointShape = DatalogPointShape.FilledSquare,
				PlotColorIndex = ControlValue.PlotColorIndex
			};
			break;
		case "PlusRadioButton":
			ControlValue = new DatalogPlotStyle
			{
				PlotPointShape = DatalogPointShape.Plus,
				PlotColorIndex = ControlValue.PlotColorIndex
			};
			break;
		case "OpenCircleRadioButton":
			ControlValue = new DatalogPlotStyle
			{
				PlotPointShape = DatalogPointShape.OpenCircle,
				PlotColorIndex = ControlValue.PlotColorIndex
			};
			break;
		case "XRadioButton":
			ControlValue = new DatalogPlotStyle
			{
				PlotPointShape = DatalogPointShape.X,
				PlotColorIndex = ControlValue.PlotColorIndex
			};
			break;
		case "FilledCircleRadioButton":
			ControlValue = new DatalogPlotStyle
			{
				PlotPointShape = DatalogPointShape.FilledCircle,
				PlotColorIndex = ControlValue.PlotColorIndex
			};
			break;
		}
	}

	private void ColorRadioButton_Click(object sender, RoutedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RadioButton val = (RadioButton)sender;
		ControlValue = new DatalogPlotStyle
		{
			PlotPointShape = ControlValue.PlotPointShape,
			PlotColorIndex = MapColorRadioButtonToPlotColorIndex(((FrameworkElement)val).Name)
		};
	}

	private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		e.Handled = true;
	}

	private void OKButton_Click(object sender, RoutedEventArgs e)
	{
		((X3PopupOverlay)(object)((FrameworkElement)this).Parent).ClosePopup();
	}

	private void CancelButton_Click(object sender, RoutedEventArgs e)
	{
		ControlValue = _originalStyle;
		((X3PopupOverlay)(object)((FrameworkElement)this).Parent).ClosePopup();
	}

	public void NotifyPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}

}
