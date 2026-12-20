using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace NationalInstruments.X3.X3VI.Design;

public partial class ProbeControl : UserControl
{
	public static readonly DependencyProperty LeftProperty = DependencyProperty.Register("Left", typeof(double), typeof(ProbeControl), new PropertyMetadata((object)0.0));

	public static readonly DependencyProperty TopProperty = DependencyProperty.Register("Top", typeof(double), typeof(ProbeControl), new PropertyMetadata((object)0.0));





	public double Left
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(LeftProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(LeftProperty, (object)value);
		}
	}

	public double Top
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(TopProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TopProperty, (object)value);
		}
	}

	public ProbeControl()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected Obj, but got Unknown
		InitializeComponent();
		Binding val = new Binding("Left");
		val.Source = this;
		((FrameworkElement)_probeBorder).SetBinding(Canvas.LeftProperty, val);
		Binding val2 = new Binding("Top");
		val2.Source = this;
		((FrameworkElement)_probeBorder).SetBinding(Canvas.TopProperty, val2);
	}

	[DebuggerNonUserCode]
	static ProbeControl()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected Obj, but got Unknown
	}
}
