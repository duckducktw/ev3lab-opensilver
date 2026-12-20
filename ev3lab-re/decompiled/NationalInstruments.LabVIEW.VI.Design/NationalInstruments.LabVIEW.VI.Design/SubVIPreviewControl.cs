using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.LabVIEW.VI.SourceModel;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class SubVIPreviewControl : UserControl
{
	public static readonly DependencyProperty HighlightTerminalProperty = DependencyProperty.Register("HighlightTerminal", typeof(string), typeof(SubVIPreviewControl), (PropertyMetadata)null);

	public static readonly DependencyProperty ShowVINameProperty = DependencyProperty.Register("ShowVIName", typeof(bool), typeof(SubVIPreviewControl), new PropertyMetadata((object)true, (PropertyChangedCallback)HandleShowVINameChanged));

	public static readonly DependencyProperty ShowTerminalsProperty = DependencyProperty.Register("ShowTerminals", typeof(bool), typeof(SubVIPreviewControl), new PropertyMetadata((object)true, (PropertyChangedCallback)HandleShowTerminalsChanged));





	public string HighlightTerminal
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(HighlightTerminalProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(HighlightTerminalProperty, (object)value);
		}
	}

	public bool ShowVIName
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(ShowVINameProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ShowVINameProperty, (object)value);
		}
	}

	public bool ShowTerminals
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(ShowTerminalsProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ShowTerminalsProperty, (object)value);
		}
	}

	public SubVIPreviewControl()
	{
		InitializeComponent();
	}

	public SubVIPreviewControl(VirtualInstrument vi)
		: this()
	{
		((FrameworkElement)this).DataContext = vi;
	}

	private void TerminalTextLoaded(object sender, RoutedEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		TextBlock val = (TextBlock)((sender is TextBlock) ? sender : null);
		FontWeight fontWeight = FontWeights.Normal;
		if (HighlightTerminal == val.Text)
		{
			fontWeight = FontWeights.Bold;
		}
		val.FontWeight = fontWeight;
	}

	protected static void HandleShowVINameChanged(object sender, DependencyPropertyChangedEventArgs args)
	{
		SubVIPreviewControl subVIPreviewControl = (SubVIPreviewControl)sender;
		subVIPreviewControl.ShowVINameChanged();
	}

	public void ShowVINameChanged()
	{
		((UIElement)_name).Visibility = (!ShowVIName ? Visibility.Collapsed : Visibility.Visible);
	}

	protected static void HandleShowTerminalsChanged(object sender, DependencyPropertyChangedEventArgs args)
	{
		SubVIPreviewControl subVIPreviewControl = (SubVIPreviewControl)sender;
		subVIPreviewControl.ShowTerminalsChanged();
	}

	private void ShowTerminalsChanged()
	{
		((UIElement)_inputTerminals).Visibility = (!ShowTerminals ? Visibility.Collapsed : Visibility.Visible);
		((UIElement)_outputTerminals).Visibility = (!ShowTerminals ? Visibility.Collapsed : Visibility.Visible);
	}

	[DebuggerNonUserCode]
	static SubVIPreviewControl()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected Obj, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected Obj, but got Unknown
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected Obj, but got Unknown
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected Obj, but got Unknown
	}
}
