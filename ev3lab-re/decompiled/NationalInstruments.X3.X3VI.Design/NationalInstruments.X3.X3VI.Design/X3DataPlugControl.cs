using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using NationalInstruments.X3.Model;

namespace NationalInstruments.X3.X3VI.Design;

public partial class X3DataPlugControl : UserControl
{
	public static readonly DependencyProperty X3TypeProperty = DependencyProperty.Register("X3Type", typeof(X3Type), typeof(X3DataPlugControl), new PropertyMetadata((object)X3Type.X3Unknown, (PropertyChangedCallback)X3TypePropertyChanged));

	public static readonly DependencyProperty ShadowProperty = DependencyProperty.Register("Shadow", typeof(bool), typeof(X3DataPlugControl), new PropertyMetadata((object)false, (PropertyChangedCallback)ShadowPropertyChanged));

	public static readonly DependencyProperty NubSideProperty = DependencyProperty.Register("NubSide", typeof(Dock), typeof(X3DataPlugControl), new PropertyMetadata((object)Dock.Bottom, (PropertyChangedCallback)NubSidePropertyChanged));




	public X3Type X3Type
	{
		get
		{
			return (X3Type)((DependencyObject)this).GetValue(X3TypeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(X3TypeProperty, (object)value);
		}
	}

	public bool Shadow
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(ShadowProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ShadowProperty, (object)value);
		}
	}

	public Dock NubSide
	{
		get
		{
			return (Dock)((DependencyObject)this).GetValue(NubSideProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(NubSideProperty, (object)value);
		}
	}

	public X3DataPlugControl()
	{
		InitializeComponent();
	}

	private static void X3TypePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		X3DataPlugControl x3DataPlugControl = (X3DataPlugControl)(object)d;
		x3DataPlugControl.RefreshImages();
	}

	private static void ShadowPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		X3DataPlugControl x3DataPlugControl = (X3DataPlugControl)(object)d;
		x3DataPlugControl.RefreshImages();
	}

	private void RefreshImages()
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected Obj, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Expected Obj, but got Unknown
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Expected Obj, but got Unknown
		double angle = 0.0;
		switch (NubSide)
		{
		case Dock.Left:
			angle = 90.0;
			break;
		case Dock.Right:
			angle = 270.0;
			break;
		case Dock.Bottom:
			angle = 180.0;
			break;
		case Dock.Top:
			angle = 0.0;
			break;
		}
		TransformGroup val = new TransformGroup();
		RotateTransform val2 = new RotateTransform();
		val2.Angle = angle;
		val2.CenterX = ((FrameworkElement)this).Width / 2.0;
		val2.CenterY = ((FrameworkElement)this).Height / 2.0;
		((PresentationFrameworkCollection<Transform>)(object)val.Children).Add((Transform)(object)val2);
		if (Shadow)
		{
			TranslateTransform val3 = new TranslateTransform();
			val3.Y = 0.5;
			((PresentationFrameworkCollection<Transform>)(object)val.Children).Add((Transform)(object)val3);
		}
		((UIElement)TerminalGrid).RenderTransform = (Transform)(object)val;
		string empty = string.Empty;
		Dock nubSide = NubSide;
		empty = ((nubSide != Dock.Bottom) ? (empty + "Input") : (empty + "Output"));
		empty = X3Type switch
		{
			X3Type.X3Boolean => empty + "Boolean", 
			X3Type.X3Numeric => empty + "Numeric", 
			X3Type.X3String => empty + "String", 
			X3Type.X3BooleanArray => empty + "BooleanArray", 
			X3Type.X3NumericArray => empty + "NumericArray", 
			_ => empty + "Unknown", 
		};
		bool shadow = Shadow;
		if (shadow && NubSide != Dock.Bottom)
		{
			empty += "Shadow";
		}
		empty += ".png";
		TerminalImage.Source = (ImageSource)new BitmapImage(new Uri("Resources/" + empty, UriKind.Relative));
	}

	private static void NubSidePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		X3DataPlugControl x3DataPlugControl = (X3DataPlugControl)(object)d;
		x3DataPlugControl.RefreshImages();
	}

	[DebuggerNonUserCode]
	static X3DataPlugControl()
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
