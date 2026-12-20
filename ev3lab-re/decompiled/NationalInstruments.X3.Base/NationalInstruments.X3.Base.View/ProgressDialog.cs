using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace NationalInstruments.X3.Base.View;

public partial class ProgressDialog : UserControl
{
	public static readonly DependencyProperty TextProperty = DependencyProperty.Register("Text", typeof(string), typeof(ProgressDialog), new PropertyMetadata((object)null, (PropertyChangedCallback)((DependencyObject s, DependencyPropertyChangedEventArgs e) =>
	{
		ProgressDialog progressDialog = s as ProgressDialog;
		progressDialog._progressBarStatus.Text = progressDialog.Text;
		((UIElement)progressDialog._progressBarStatus).Visibility = (Visibility)(string.IsNullOrWhiteSpace(progressDialog.Text) ? 1 : 0);
	})));

	public static readonly DependencyProperty OpaqueBackgroundProperty = DependencyProperty.Register("OpaqueBackground", typeof(bool), typeof(ProgressDialog), new PropertyMetadata((object)false, (PropertyChangedCallback)((DependencyObject s, DependencyPropertyChangedEventArgs e) =>
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected Obj, but got Unknown
		ProgressDialog progressDialog = (ProgressDialog)(object)s;
		Border progressBarGrid = progressDialog._progressBarGrid;
		SolidColorBrush val2;
		if (!(bool)e.NewValue)
		{
			Color val = default;
			val.A = 128;
			val.R = 184;
			val.G = 184;
			val.B = 184;
			val2 = new SolidColorBrush(val);
		}
		else
		{
			Color val3 = default;
			val3.A = byte.MaxValue;
			val3.R = 184;
			val3.G = 184;
			val3.B = 184;
			val2 = new SolidColorBrush(val3);
		}
		progressBarGrid.Background = (Brush)val2;
	})));





	public string Text
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(TextProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TextProperty, (object)value);
		}
	}

	public bool OpaqueBackground
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(OpaqueBackgroundProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(OpaqueBackgroundProperty, (object)value);
		}
	}

	public ProgressDialog()
	{
		InitializeComponent();
	}

	[DebuggerNonUserCode]
	static ProgressDialog()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected Obj, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected Obj, but got Unknown
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected Obj, but got Unknown
	}
}
