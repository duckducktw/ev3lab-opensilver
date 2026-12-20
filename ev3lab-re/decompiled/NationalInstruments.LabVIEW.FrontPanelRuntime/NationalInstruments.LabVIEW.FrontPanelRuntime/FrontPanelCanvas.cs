using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;

namespace NationalInstruments.LabVIEW.FrontPanelRuntime;

public class FrontPanelCanvas : Canvas, INotifyPropertyChanged
{
	public static readonly DependencyProperty ControlSkinProperty = DependencyProperty.Register("ControlSkin", typeof(string), typeof(FrontPanelCanvas), (PropertyMetadata)null);

	public static readonly DependencyProperty FrontPanelResizeModeProperty = DependencyProperty.Register("FrontPanelResizeMode", typeof(FrontPanelResizeMode), typeof(FrontPanelCanvas), new PropertyMetadata((object)FrontPanelResizeMode.FixedSize));

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public FrontPanelResizeMode FrontPanelResizeMode
	{
		get
		{
			return (FrontPanelResizeMode)((DependencyObject)this).GetValue(FrontPanelResizeModeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(FrontPanelResizeModeProperty, (object)value);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public string ControlSkin
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(ControlSkinProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ControlSkinProperty, (object)value);
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	public FrontPanelCanvas()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected Obj, but got Unknown
		((UIElement)(object)this).SetFocusable(focusable: true);
		((UIElement)this).MouseLeftButtonDown += HandleMouseLeftButtonDown;
		((FrameworkElement)this).Width = 640.0;
		((FrameworkElement)this).Height = 480.0;
		((FrameworkElement)this).HorizontalAlignment = (HorizontalAlignment)1;
		((FrameworkElement)this).VerticalAlignment = (VerticalAlignment)1;
		((Panel)this).Background = (Brush)(object)System.Windows.Media.Brushes.White;
		UIHelpers.SetClipToBounds((DependencyObject)(object)this, clipToBounds: true);
	}

	private void HandleMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		object focusedElement = KeyboardHelpers.FocusedElement;
		DependencyObject val = (DependencyObject)((focusedElement is DependencyObject) ? focusedElement : null);
		if (val != null && (!((DependencyObject)(object)this).IsAncestorOf(val) || !(((RoutedEventArgs)e).OriginalSource is Panel)))
		{
			return;
		}
		for (DependencyObject parent = VisualTreeHelper.GetParent((DependencyObject)(object)this); parent != null; parent = VisualTreeHelper.GetParent(parent))
		{
			Control val2 = (Control)(object)((parent is Control) ? parent : null);
			if (val2 != null && val2.IsTabStop)
			{
				val2.Focus();
				e.Handled = true;
				break;
			}
		}
	}

	private void NotifyPropertyChanged(string name)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(name));
		}
	}

	static FrontPanelCanvas()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
	}
}
