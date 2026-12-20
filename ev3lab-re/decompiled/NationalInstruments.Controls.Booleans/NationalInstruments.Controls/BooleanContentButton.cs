using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Media;

namespace NationalInstruments.Controls;

[DefaultProperty("Value")]
[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "LED", Justification = "LED is correct case")]
public abstract class BooleanContentButton : NIButton
{
	public static readonly DependencyProperty FalseContentProperty = DependencyProperty.Register("FalseContent", typeof(object), typeof(BooleanContentButton), (PropertyMetadata)null);

	public static readonly DependencyProperty TrueContentProperty = DependencyProperty.Register("TrueContent", typeof(object), typeof(BooleanContentButton), (PropertyMetadata)null);

	public static readonly DependencyProperty TrueBrushProperty = DependencyProperty.Register("TrueBrush", typeof(Brush), typeof(BooleanContentButton), (PropertyMetadata)null);

	public static readonly DependencyProperty FalseBrushProperty = DependencyProperty.Register("FalseBrush", typeof(Brush), typeof(BooleanContentButton), (PropertyMetadata)null);

	[Category("Appearance")]
	public object FalseContent
	{
		get
		{
			return ((DependencyObject)this).GetValue(FalseContentProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(FalseContentProperty, value);
		}
	}

	[Category("Appearance")]
	public object TrueContent
	{
		get
		{
			return ((DependencyObject)this).GetValue(TrueContentProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TrueContentProperty, value);
		}
	}

	[Category("Appearance")]
	public Brush TrueBrush
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(TrueBrushProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TrueBrushProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public Brush FalseBrush
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(FalseBrushProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(FalseBrushProperty, (object)value);
		}
	}
}
