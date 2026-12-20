using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Media;

namespace NationalInstruments.Controls.Primitives;

public class PointerViewModel : DependencyObject
{
	public static readonly DependencyProperty RelativeValueProperty;

	public static readonly DependencyProperty BorderBrushProperty;

	public static readonly DependencyProperty ForegroundProperty;

	public static readonly DependencyProperty BorderThicknessProperty;

	public static readonly DependencyProperty BackgroundProperty;

	public static readonly DependencyProperty PointerBrushProperty;

	public double RelativeValue
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(RelativeValueProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(RelativeValueProperty, (object)value);
		}
	}

	public Brush BorderBrush
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(BorderBrushProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(BorderBrushProperty, (object)value);
		}
	}

	public Brush Foreground
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(ForegroundProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ForegroundProperty, (object)value);
		}
	}

	public Thickness BorderThickness
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Thickness)((DependencyObject)this).GetValue(BorderThicknessProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(BorderThicknessProperty, (object)value);
		}
	}

	public Brush Background
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(BackgroundProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(BackgroundProperty, (object)value);
		}
	}

	public Brush PointerBrush
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(PointerBrushProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(PointerBrushProperty, (object)value);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static PointerViewModel()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected Obj, but got Unknown
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected Obj, but got Unknown
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Expected Obj, but got Unknown
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Expected Obj, but got Unknown
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Expected Obj, but got Unknown
		RelativeValueProperty = DependencyProperty.Register("RelativeValue", typeof(double), typeof(PointerViewModel), new PropertyMetadata((object)0.0));
		BorderBrushProperty = DependencyProperty.Register("BorderBrush", typeof(Brush), typeof(PointerViewModel), new PropertyMetadata((object)null));
		ForegroundProperty = DependencyProperty.Register("Foreground", typeof(Brush), typeof(PointerViewModel), new PropertyMetadata((object)null));
		BorderThicknessProperty = DependencyProperty.Register("BorderThickness", typeof(Thickness), typeof(PointerViewModel), new PropertyMetadata((object)default(Thickness)));
		BackgroundProperty = DependencyProperty.Register("Background", typeof(Brush), typeof(PointerViewModel), new PropertyMetadata((object)null));
		PointerBrushProperty = DependencyProperty.Register("PointerBrush", typeof(Brush), typeof(PointerViewModel), new PropertyMetadata((object)null));
	}
}
