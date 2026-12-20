using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.X3VI.Design.View.Block;

public partial class CaseDefault : UserControl
{
	private bool _mouseIn;

	public static readonly DependencyProperty CheckedProperty = DependencyProperty.Register("Checked", typeof(bool), typeof(CaseDefault), new PropertyMetadata((object)false, (PropertyChangedCallback)CheckedPropertyChangedCallback));



	public bool Checked
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(CheckedProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(CheckedProperty, (object)value);
		}
	}

	public event EventHandler Pressed;

	public CaseDefault()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected Obj, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected Obj, but got Unknown
		InitializeComponent();
		Refresh();
		DesigntimeCanvas.AddMouseLeftButtonDown((DependencyObject)(object)this, OnMouseLeftButtonDown_Default);
		DesignerEditControl.AddSelectedMouseButtonDownHandler((DependencyObject)(object)this, OnSelectedMouseButtonDown_Default);
		DesigntimeCanvas.AddMouseEnter((DependencyObject)(object)this, OnMouseEnter);
		DesigntimeCanvas.AddMouseLeave((DependencyObject)(object)this, OnMouseLeave);
	}

	private void OnMouseEnter(object sender, MouseEventArgs e)
	{
		_mouseIn = true;
		Refresh();
	}

	private void OnMouseLeave(object sender, MouseEventArgs e)
	{
		_mouseIn = false;
		Refresh();
	}

	private void OnSelectedMouseButtonDown_Default(object sender, RoutedEventArgs e)
	{
		SelectedMouseButtonDownEventArgs e2 = (SelectedMouseButtonDownEventArgs)(object)e;
		X3Log.DebugLog.Assert(e2.MouseButtonEventArgs.Handled, "Warning: args.MouseButtonEventArgs.Handled expected to always be true in OnSelectedMouseButtonDown_Default");
		e2.MouseButtonEventArgs.Handled = false;
		OnMouseLeftButtonDown_Default(sender, e2.MouseButtonEventArgs);
		e2.MouseButtonEventArgs.Handled = true;
	}

	private void OnMouseLeftButtonDown_Default(object sender, MouseButtonEventArgs e)
	{
		if (!Checked && Pressed != null)
		{
			Pressed(this, new EventArgs());
		}
	}

	private static void CheckedPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		CaseDefault caseDefault = d as CaseDefault;
		caseDefault.Refresh();
	}

	private void Refresh()
	{
		string text = "CaseDefault";
		if (Checked)
		{
			text += "Checked";
		}
		else
		{
			text = ((!_mouseIn) ? (text + "Unchecked") : (text + "MouseOver"));
		}
		EntireImage.Source = X3ViewHelper.NameToImageSource(text);
	}

	[DebuggerNonUserCode]
	static CaseDefault()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
	}
}
