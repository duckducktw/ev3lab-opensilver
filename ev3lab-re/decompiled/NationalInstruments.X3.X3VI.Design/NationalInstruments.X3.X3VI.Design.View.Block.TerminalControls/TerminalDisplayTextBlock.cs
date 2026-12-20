using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls.ValueDisplay;

namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls;

public partial class TerminalDisplayTextBlock : UserControl, IValueDisplay, IInMemoryValueDisplay
{
	public const string Identifier = "TextBlock";

	public static readonly DependencyProperty InMemoryConfiguredValueProperty = DependencyProperty.Register("InMemoryConfiguredValue", typeof(object), typeof(TerminalDisplayTextBlock), new PropertyMetadata((PropertyChangedCallback)OnConfiguredValuePropertyChanged));



	public object InMemoryConfiguredValue
	{
		get
		{
			return ((DependencyObject)this).GetValue(InMemoryConfiguredValueProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(InMemoryConfiguredValueProperty, value);
		}
	}

	public TerminalDisplayTextBlock()
	{
		InitializeComponent();
		RefreshDisplay();
	}

	private static void OnConfiguredValuePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		TerminalDisplayTextBlock terminalDisplayTextBlock = (TerminalDisplayTextBlock)(object)d;
		terminalDisplayTextBlock.RefreshDisplay();
	}

	private void RefreshDisplay()
	{
		TextBlock.Text = ConfiguredValueUtilities.GetUserValueString(InMemoryConfiguredValue);
	}

	public void SetValueBinding(Binding b)
	{
	}

	public void SetInMemoryValueBinding(Binding b)
	{
		if (b != null)
		{
			((FrameworkElement)this).SetBinding(InMemoryConfiguredValueProperty, b);
		}
		else
		{
			((DependencyObject)this).ClearValue(InMemoryConfiguredValueProperty);
		}
	}

	[DebuggerNonUserCode]
	static TerminalDisplayTextBlock()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
	}
}
