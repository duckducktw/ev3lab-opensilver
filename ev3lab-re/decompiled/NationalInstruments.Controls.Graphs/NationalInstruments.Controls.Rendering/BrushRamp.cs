using System;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Rendering;

public class BrushRamp : ColorRamp
{
	public static readonly DependencyProperty BrushProperty;

	private bool _privateBackingFieldForProperty_Brush_RevertingDependencyPropertyChange_SL;

	public Brush Brush
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(BrushProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(BrushProperty, (object)value);
		}
	}

	public static BrushRamp CreateSingleGradientBrushRamp(Color startColor, Color endColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected Obj, but got Unknown
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected Obj, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		GradientStopCollection val = new GradientStopCollection();
		GradientStop val2 = new GradientStop();
		val2.Color = startColor;
		val2.Offset = 0.0;
		((PresentationFrameworkCollection<GradientStop>)(object)val).Add(val2);
		GradientStop val3 = new GradientStop();
		val3.Color = endColor;
		val3.Offset = 1.0;
		((PresentationFrameworkCollection<GradientStop>)(object)val).Add(val3);
		LinearGradientBrush val4 = new LinearGradientBrush(val, 0.0);
		val4.StartPoint = new Point(0.0, 0.0);
		val4.EndPoint = new Point(0.0, 1.0);
		BrushRamp brushRamp = new BrushRamp();
		brushRamp.Brush = (Brush)(object)val4;
		return brushRamp;
	}

	public override void GetColorData(int[] colorData)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected Obj, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected Obj, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected Obj, but got Unknown
		int num = colorData.Length;
		Rectangle val = new Rectangle();
		((FrameworkElement)val).Width = 1.0;
		((FrameworkElement)val).Height = num;
		((Shape)val).Fill = Brush;
		((UIElement)val).Measure(new Size(1.0, (double)num));
		((UIElement)val).Arrange(new Rect(0.0, 0.0, 1.0, (double)num));
		WriteableBitmap val2 = new WriteableBitmap(1, num);
		val2.Render((UIElement)(object)val, (Transform)new MatrixTransform());
		val2.Invalidate();
		for (int i = 0; i < num; i++)
		{
			colorData[i] = val2.Pixels[i];
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static BrushRamp()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		BrushProperty = DependencyProperty.Register("Brush", typeof(Brush), typeof(BrushRamp), new PropertyMetadata((object)null, (PropertyChangedCallback)BrushChangedShim));
	}

	private static void BrushChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		BrushRamp brushRamp = (BrushRamp)(object)d;
		if (!brushRamp._privateBackingFieldForProperty_Brush_RevertingDependencyPropertyChange_SL)
		{
			if (brushRamp.IsFrozen)
			{
				brushRamp._privateBackingFieldForProperty_Brush_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)brushRamp).SetValue(BrushProperty, e.OldValue);
				brushRamp._privateBackingFieldForProperty_Brush_RevertingDependencyPropertyChange_SL = false;
				brushRamp.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", brushRamp);
			}
			e.OldValue.SafeSubpropertyChanged(brushRamp.BrushSubpropertyChanged_SL, subscribe: false);
			e.NewValue.SafeSubpropertyChanged(brushRamp.BrushSubpropertyChanged_SL, subscribe: true);
			brushRamp.OnSubpropertyChanged();
		}
	}

	private void BrushSubpropertyChanged_SL(object sender, EventArgs e)
	{
		OnSubpropertyChanged();
	}

	protected override void FreezeProperties()
	{
		base.FreezeProperties();
		Brush.SafeFreeze<Brush>();
	}
}
