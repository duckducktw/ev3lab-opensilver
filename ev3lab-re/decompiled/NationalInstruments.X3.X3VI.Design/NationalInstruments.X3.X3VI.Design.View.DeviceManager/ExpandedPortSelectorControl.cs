using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.X3VI.Design.ViewModel.DeviceManager;

namespace NationalInstruments.X3.X3VI.Design.View.DeviceManager;

public partial class ExpandedPortSelectorControl : UserControl, IWeakEventListener
{
	private PortSelectorViewModel _viewModel;

	public static readonly DependencyProperty IsConfiguredProperty = DependencyProperty.Register("IsConfigured", typeof(bool), typeof(ExpandedPortSelectorControl), (PropertyMetadata)null);

	public static readonly DependencyProperty PortIDProperty = DependencyProperty.Register("PortID", typeof(string), typeof(ExpandedPortSelectorControl), (PropertyMetadata)null);

	public static readonly DependencyProperty HardwareValueProperty = DependencyProperty.Register("HardwareValue", typeof(string), typeof(ExpandedPortSelectorControl), new PropertyMetadata((PropertyChangedCallback)OnHardwareValueChange));










	public PortSelectorViewModel ViewModel
	{
		get
		{
			return _viewModel;
		}
		set
		{
			if (value != _viewModel)
			{
				_viewModel = value;
				PropertyChangedEventManager.AddListener(_viewModel, this, string.Empty);
				((FrameworkElement)PortSelectorBorder).DataContext = _viewModel;
			}
		}
	}

	public bool IsConfigured
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsConfiguredProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IsConfiguredProperty, (object)value);
		}
	}

	public string PortID
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(PortIDProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(PortIDProperty, (object)value);
		}
	}

	public string HardwareValue
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(HardwareValueProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(HardwareValueProperty, (object)value);
		}
	}

	private static void OnHardwareValueChange(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		ExpandedPortSelectorControl expandedPortSelectorControl = (ExpandedPortSelectorControl)(object)sender;
		if (args.NewValue != null)
		{
			string text = (string)args.NewValue;
			expandedPortSelectorControl.HardwareValueTextBlock.Text = text;
		}
	}

	public ExpandedPortSelectorControl()
	{
		InitializeComponent();
	}

	public void RefreshView()
	{
		if (ViewModel.IsAutoIDConfigured)
		{
			((FrameworkElement)LayoutRoot).Height = 119.0;
			StatusColorBar.Background = (Brush)(object)((ViewModel.PortDirection == PortDirection.Input) ? Brushes.Orange : Brushes.Green);
			IsConfigured = true;
		}
		else
		{
			((FrameworkElement)LayoutRoot).Height = 28.0;
			StatusColorBar.Background = (Brush)(object)Brushes.Gray;
			IsConfigured = false;
		}
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(PropertyChangedEventManager) && sender is PortSelectorViewModel)
		{
			ViewModelPropertyChanged(sender, (PropertyChangedEventArgs)e);
		}
		return true;
	}

	private void ViewModelPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "NEWSelectedHardware")
		{
			RefreshView();
		}
	}

	[DebuggerNonUserCode]
	static ExpandedPortSelectorControl()
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected Obj, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected Obj, but got Unknown
	}
}
