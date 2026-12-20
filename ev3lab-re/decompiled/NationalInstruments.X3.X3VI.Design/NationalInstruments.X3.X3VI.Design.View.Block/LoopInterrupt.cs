using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.X3.Base.View;

namespace NationalInstruments.X3.X3VI.Design.View.Block;

public partial class LoopInterrupt : UserControl
{
	public static readonly DependencyProperty LoopSelectedProperty = DependencyProperty.Register("LoopSelected", typeof(bool), typeof(LoopInterrupt), new PropertyMetadata((object)false, (PropertyChangedCallback)NewImagesPropertyChangedCallback));

	public static readonly DependencyProperty LoopDisabledProperty = DependencyProperty.Register("LoopDisabled", typeof(bool), typeof(LoopInterrupt), new PropertyMetadata((object)false, (PropertyChangedCallback)NewImagesPropertyChangedCallback));

	public static readonly DependencyProperty LoopDisabledOverlayProperty = DependencyProperty.Register("LoopDisabledOverlay", typeof(bool), typeof(LoopInterrupt), new PropertyMetadata((object)false, (PropertyChangedCallback)NewImagesPropertyChangedCallback));






	public bool LoopSelected
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(LoopSelectedProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(LoopSelectedProperty, (object)value);
		}
	}

	public bool LoopDisabled
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(LoopDisabledProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(LoopDisabledProperty, (object)value);
		}
	}

	public bool LoopDisabledOverlay
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(LoopDisabledOverlayProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(LoopDisabledOverlayProperty, (object)value);
		}
	}

	public LoopInterrupt()
	{
		InitializeComponent();
		Refresh();
	}

	private static void NewImagesPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		LoopInterrupt loopInterrupt = d as LoopInterrupt;
		loopInterrupt.Refresh();
	}

	private void Refresh()
	{
		string text = "LoopInterrupt";
		string empty = string.Empty;
		empty = X3ViewHelper.AppendIfTrue(empty, "_Disabled", (LoopDisabled && LoopSelected) || LoopDisabledOverlay);
		empty = X3ViewHelper.AppendIfTrue(empty, "_Highlighted", LoopSelected);
		Left.Source = X3ViewHelper.NameToImageSource(text + "Left" + empty);
		Middle.Source = X3ViewHelper.NameToImageSource(text + "Middle" + empty);
		Right.Source = X3ViewHelper.NameToImageSource(text + "Right" + empty);
	}

	[DebuggerNonUserCode]
	static LoopInterrupt()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected Obj, but got Unknown
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected Obj, but got Unknown
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected Obj, but got Unknown
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected Obj, but got Unknown
	}
}
