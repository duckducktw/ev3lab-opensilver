using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls.ValueDisplay;

namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls;

public partial class TerminalSpecialTextBlock : UserControl, IValueDisplay, IInMemoryValueDisplay
{
	public const string Identifier = "SpecialTextBlock";

	public static readonly DependencyProperty InMemoryValueProperty = DependencyProperty.Register("InMemoryValue", typeof(object), typeof(TerminalSpecialTextBlock), new PropertyMetadata((PropertyChangedCallback)OnConfiguredInMemoryValuePropertyChanged));





	public object InMemoryValue
	{
		get
		{
			return ((DependencyObject)this).GetValue(InMemoryValueProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(InMemoryValueProperty, value);
		}
	}

	public TerminalSpecialTextBlock()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected Obj, but got Unknown
		InitializeComponent();
		DesigntimeCanvas.AddPreviewMouseEnter((DependencyObject)(object)this, OnCanvasMouseEnter);
		DesigntimeCanvas.AddPreviewMouseLeave((DependencyObject)(object)this, OnCanvasMouseLeave);
		RefreshDisplay();
		((UIElement)this).MouseEnter += TerminalSpecialTextBlock_MouseEnter;
	}

	private void TerminalSpecialTextBlock_MouseEnter(object sender, MouseEventArgs e)
	{
		ToolTipHelper.ResetToolTip((DependencyObject)(object)this);
	}

	private static void OnConfiguredInMemoryValuePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		TerminalSpecialTextBlock terminalSpecialTextBlock = (TerminalSpecialTextBlock)(object)d;
		terminalSpecialTextBlock.RefreshDisplay();
	}

	private void RefreshDisplay()
	{
		TextBlock.Text = ConfiguredValueUtilities.GetUserValueString(InMemoryValue);
		if (InMemoryValue == WiredValue.Singleton)
		{
			((UIElement)TextBlock).Visibility = (Visibility)1;
			((UIElement)WiredImage).Visibility = (Visibility)0;
		}
		else
		{
			((UIElement)TextBlock).Visibility = (Visibility)0;
			((UIElement)WiredImage).Visibility = (Visibility)1;
		}
	}

	public void SetValueBinding(Binding b)
	{
	}

	public void SetInMemoryValueBinding(Binding b)
	{
		if (b != null)
		{
			b.Converter = (IValueConverter)(object)new IfFileGUIDRemoveConverter();
			((FrameworkElement)this).SetBinding(InMemoryValueProperty, b);
		}
		else
		{
			((DependencyObject)this).ClearValue(InMemoryValueProperty);
		}
	}

	private void OnCanvasMouseEnter(object sender, MouseEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		_background.BorderThickness = new Thickness(1.0);
	}

	private void OnCanvasMouseLeave(object sender, MouseEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		_background.BorderThickness = new Thickness(0.0);
	}

	[DebuggerNonUserCode]
	static TerminalSpecialTextBlock()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
	}
}
