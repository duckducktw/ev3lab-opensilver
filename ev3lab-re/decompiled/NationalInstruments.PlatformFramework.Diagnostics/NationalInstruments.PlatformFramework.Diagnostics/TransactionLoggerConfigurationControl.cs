using System;
using System.ComponentModel.Composition;
using System.ComponentModel.Composition.Hosting;
using System.ComponentModel.Composition.Primitives;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.PlatformFramework.Diagnostics;

public partial class TransactionLoggerConfigurationControl : UserControl
{
	private bool _loaded;

	private DefaultTransactionLogger _defaultLogger;

	private ConfigurableTransactionLogger _configurableLogger;

	private ComposablePart _oldPart;





	[Import]
	public ICompositionHost Host { get; set; }

	public bool LoggingEnabled
	{
		get
		{
			return ((ToggleButton)_cbEnableLogging).IsChecked.Value;
		}
		set
		{
			((ToggleButton)_cbEnableLogging).IsChecked = value;
		}
	}

	public TransactionLoggerConfigurationControl()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected Obj, but got Unknown
		InitializeComponent();
		Binding val = new Binding("IsChecked");
		val.Source = _cbEnableLogging;
		((FrameworkElement)_conditionsTab).SetBinding(Control.IsEnabledProperty, val);
		((FrameworkElement)_diagnosticsTab).SetBinding(Control.IsEnabledProperty, val);
		((FrameworkElement)this).Loaded += ConfigurationControlLoaded;
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM001:EventHandlerMethodsArePrivateOrProtected", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM001:EventHandlerMethodsArePrivateOrProtected", Justification = "TODO")]
	public void ConfigurationControlLoaded(object sender, RoutedEventArgs e)
	{
		if (!_loaded)
		{
			_defaultLogger = Host.CompositionContainer.CreateInstance<DefaultTransactionLogger>();
			_configurableLogger = Host.CompositionContainer.CreateInstance<ConfigurableTransactionLogger>();
			CompositionBatch batch = new CompositionBatch();
			_oldPart = batch.AddPart(_defaultLogger);
			Host.CompositionContainer.Compose(batch);
			_loaded = true;
		}
	}

	private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (_configurableLogger == null)
		{
			return;
		}
		ComboBox val = (ComboBox)((sender is ComboBox) ? sender : null);
		if (val != null)
		{
			object selectedItem = ((Selector)val).SelectedItem;
			ComboBoxItem val2 = (ComboBoxItem)((selectedItem is ComboBoxItem) ? selectedItem : null);
			if (val2 != null)
			{
				string text = ((ContentControl)val2).Content as string;
				_configurableLogger.PassAllConditions = text == "all";
			}
		}
	}

	private void EnableLogging(bool? enable)
	{
		object obj;
		if (!enable.Value)
		{
			ITransactionLogger defaultLogger = _defaultLogger;
			obj = defaultLogger;
		}
		else
		{
			obj = _configurableLogger;
		}
		ITransactionLogger transactionLogger = (ITransactionLogger)obj;
		CompositionBatch compositionBatch = new CompositionBatch();
		compositionBatch.RemovePart(_oldPart);
		_oldPart = compositionBatch.AddPart(transactionLogger);
		Host.CompositionContainer.Compose(compositionBatch);
		((FrameworkElement)this).DataContext = transactionLogger;
	}

	private void CheckBox_Checked(object sender, RoutedEventArgs e)
	{
		CheckBox val = (CheckBox)((sender is CheckBox) ? sender : null);
		if (val != null)
		{
			EnableLogging(((ToggleButton)val).IsChecked);
		}
	}

	private void ShowTimings_Click(object sender, RoutedEventArgs e)
	{
		if (((FrameworkElement)this).DataContext is ConfigurableTransactionLogger configurableTransactionLogger)
		{
			configurableTransactionLogger.LogRuleTimes();
		}
	}

	private void ResetTimings_Click(object sender, RoutedEventArgs e)
	{
		if (((FrameworkElement)this).DataContext is ConfigurableTransactionLogger configurableTransactionLogger)
		{
			configurableTransactionLogger.ResetRuleTimes();
		}
	}

	private void ComboBox_SelectionChanged_1(object sender, SelectionChangedEventArgs e)
	{
		if (_configurableLogger == null)
		{
			return;
		}
		ComboBox val = (ComboBox)((sender is ComboBox) ? sender : null);
		if (val == null)
		{
			return;
		}
		object selectedItem = ((Selector)val).SelectedItem;
		ComboBoxItem val2 = (ComboBoxItem)((selectedItem is ComboBoxItem) ? selectedItem : null);
		if (val2 == null)
		{
			return;
		}
		string text = ((ContentControl)val2).Content.ToString();
		if (text == "Output Window")
		{
			_configurableLogger.LogMessageAction = (string msg) =>
			{
				DebugHostSupport.LogMessage(msg + "\n");
			};
		}
		else
		{
			_configurableLogger.LogMessageAction = (string msg) =>
			{
			};
		}
	}

}
