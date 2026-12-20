using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Media;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

public class Tank<TData> : LinearNumericPointer<TData, TData>
{
	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty BubbleCountProperty;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty BubbleVisibilityProperty;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty BubbleSizeProperty;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty BubbleBrushProperty;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty BubbleGrowTimeProperty;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty BubbleRiseTimeProperty;

	private bool _privateBackingFieldForProperty_BubbleCount_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_BubbleVisibility_RevertingDependencyPropertyChange_SL;

	[Category("Appearance")]
	public int BubbleCount
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(BubbleCountProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(BubbleCountProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public Visibility BubbleVisibility
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Visibility)((DependencyObject)this).GetValue(BubbleVisibilityProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(BubbleVisibilityProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public double BubbleSize
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(BubbleSizeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(BubbleSizeProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public Brush BubbleBrush
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(BubbleBrushProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(BubbleBrushProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public int BubbleGrowTime
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(BubbleGrowTimeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(BubbleGrowTimeProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public int BubbleRiseTime
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(BubbleRiseTimeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(BubbleRiseTimeProperty, (object)value);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static Tank()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected Obj, but got Unknown
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected Obj, but got Unknown
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected Obj, but got Unknown
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Expected Obj, but got Unknown
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Expected Obj, but got Unknown
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Expected Obj, but got Unknown
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Expected Obj, but got Unknown
		BubbleSizeProperty = DependencyProperty.Register("BubbleSize", typeof(double), typeof(Tank<TData>), new PropertyMetadata((object)10.0));
		BubbleBrushProperty = DependencyProperty.Register("BubbleBrush", typeof(Brush), typeof(Tank<TData>), new PropertyMetadata((object)null));
		BubbleGrowTimeProperty = DependencyProperty.Register("BubbleGrowTime", typeof(int), typeof(Tank<TData>), new PropertyMetadata((object)500));
		BubbleRiseTimeProperty = DependencyProperty.Register("BubbleRiseTime", typeof(int), typeof(Tank<TData>), new PropertyMetadata((object)2000));
		BubbleCountProperty = DependencyProperty.Register("BubbleCount", typeof(int), typeof(Tank<TData>), new PropertyMetadata((object)0, (PropertyChangedCallback)BubbleCountChangedShim));
		BubbleVisibilityProperty = DependencyProperty.Register("BubbleVisibility", typeof(Visibility), typeof(Tank<TData>), new PropertyMetadata((object)(Visibility)0, (PropertyChangedCallback)BubbleVisibilityChangedShim));
	}

	private static void BubbleCountChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Tank<TData> tank = (Tank<TData>)(object)d;
		if (!tank._privateBackingFieldForProperty_BubbleCount_RevertingDependencyPropertyChange_SL)
		{
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsNotNegativeOrSpecialValue<int>(newValue))
			{
				tank._privateBackingFieldForProperty_BubbleCount_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)tank).SetValue(BubbleCountProperty, e.OldValue);
				tank._privateBackingFieldForProperty_BubbleCount_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'BubbleCount'.", newValue);
			}
		}
	}

	private static void BubbleVisibilityChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Tank<TData> tank = (Tank<TData>)(object)d;
		if (!tank._privateBackingFieldForProperty_BubbleVisibility_RevertingDependencyPropertyChange_SL)
		{
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsValidEnum<Visibility>(newValue))
			{
				tank._privateBackingFieldForProperty_BubbleVisibility_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)tank).SetValue(BubbleVisibilityProperty, e.OldValue);
				tank._privateBackingFieldForProperty_BubbleVisibility_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'BubbleVisibility'.", newValue);
			}
		}
	}
}
