using System;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Shapes;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Base.View.Popup;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.Model.Block;
using NationalInstruments.X3.X3VI.Design.ViewModel.DeviceManager;

namespace NationalInstruments.X3.X3VI.Design.View.DeviceManager;

public partial class PortSelectorControl : UserControl, ICreatePopup<BlockDefinition>, IWeakEventListener
{
	public FrameworkElement ClickableUIElement => (FrameworkElement)(object)ClickRect;
	public FrameworkElement PositioningUIElement => (FrameworkElement)(object)ClickRect;

	private PortSelectorControlConfiguratorHelper _portSelectorControlConfiguratorHelper;

	private PortSelectorViewModel _viewModel;

	public static readonly DependencyProperty PortIDProperty = DependencyProperty.Register("PortID", typeof(string), typeof(PortSelectorControl), new PropertyMetadata((PropertyChangedCallback)OnPortIDChange));

	public static readonly DependencyProperty HardwareValueProperty = DependencyProperty.Register("HardwareValue", typeof(string), typeof(PortSelectorControl), new PropertyMetadata((PropertyChangedCallback)OnHardwareValueChange));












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
				((FrameworkElement)ButtonBorder).DataContext = _viewModel;
			}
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

	public ITransactionManager TransactionManager => null;



	public bool CanBeConfigured => true;

	public bool OnDiagramCanvas => false;

	private static void OnPortIDChange(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		PortSelectorControl portSelectorControl = (PortSelectorControl)(object)sender;
		if (args.NewValue != null)
		{
			string content = (string)args.NewValue;
			((ContentControl)portSelectorControl.PortResetButton).Content = content;
		}
	}

	private static void OnHardwareValueChange(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		PortSelectorControl portSelectorControl = (PortSelectorControl)(object)sender;
		if (args.NewValue != null)
		{
			string text = (string)args.NewValue;
			portSelectorControl.HardwareValueTextBlock.Text = text;
		}
	}

	public PortSelectorControl()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)this).Loaded += PortSelectorControl_FirstLoaded;
	}

	private void PortSelectorControl_FirstLoaded(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded -= PortSelectorControl_FirstLoaded;
		_portSelectorControlConfiguratorHelper = new PortSelectorControlConfiguratorHelper(this);
		if (!DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host.CompositionContainer.SatisfyImportsOnce(_portSelectorControlConfiguratorHelper);
		}
	}

	private void PortResetButton_Click(object sender, RoutedEventArgs e)
	{
		ViewModel.ResetPortCount();
	}

	private void LayoutRoot_MouseEnter(object sender, MouseEventArgs e)
	{
		((UIElement)HighlightBorder).Visibility = (Visibility)0;
	}

	private void LayoutRoot_MouseLeave(object sender, MouseEventArgs e)
	{
		((UIElement)HighlightBorder).Visibility = (Visibility)1;
	}

	public BlockDefinition GetCurrentValue()
	{
		return ViewModel.NEWSelectedHardware;
	}

	public void SetConfiguredValue(BlockDefinition configuredValue)
	{
		if (configuredValue != ViewModel.NEWSelectedHardware)
		{
			ViewModel.PortConfigurator.AddPortClaim(new PortClaim(ViewModel.PortID, PortClaimerPortStatus.ManuallyConfigured, configuredValue));
		}
	}

	public void OnMouseEnter()
	{
	}

	public void OnMouseLeave()
	{
	}

	public void OnMouseLeftButtonDown()
	{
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
	}

	[DebuggerNonUserCode]
	static PortSelectorControl()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
	}
}
