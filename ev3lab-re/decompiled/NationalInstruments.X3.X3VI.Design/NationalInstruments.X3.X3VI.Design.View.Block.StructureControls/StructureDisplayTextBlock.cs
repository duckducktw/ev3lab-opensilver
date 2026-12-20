using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls.ValueDisplay;

namespace NationalInstruments.X3.X3VI.Design.View.Block.StructureControls;

public partial class StructureDisplayTextBlock : UserControl, IValueDisplay
{
	public const string Identifier = "TextBlock";

	public static readonly DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(object), typeof(StructureDisplayTextBlock), new PropertyMetadata((PropertyChangedCallback)OnValuePropertyChanged));



	public string Value
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(ValueProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ValueProperty, (object)value);
		}
	}

	public StructureDisplayTextBlock()
	{
		InitializeComponent();
		RefreshDisplay();
	}

	private static void OnValuePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		StructureDisplayTextBlock structureDisplayTextBlock = (StructureDisplayTextBlock)(object)d;
		structureDisplayTextBlock.RefreshDisplay();
	}

	private void RefreshDisplay()
	{
		TextBlock.Text = Value;
	}

	public void SetValueBinding(Binding b)
	{
		if (b != null)
		{
			((FrameworkElement)this).SetBinding(ValueProperty, b);
		}
		else
		{
			((DependencyObject)this).ClearValue(ValueProperty);
		}
	}

	[DebuggerNonUserCode]
	static StructureDisplayTextBlock()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
	}
}
