using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives.Regions;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

public sealed class NumericPointerViewModel : DependencyObject
{
	private class LinearNumericPointerViewModel<TValue, TOffset, TControl> where TControl : LinearNumericPointer<TValue, TOffset>
	{
		private readonly NumericPointerViewModel _host;

		private readonly TControl _control;

		private List<DependencyPropertyListener> _listeners = new List<DependencyPropertyListener>();

		public LinearNumericPointerViewModel(NumericPointerViewModel host, TControl control)
		{
			_host = host;
			_control = control;
			BindingOperations.SetBinding((DependencyObject)(object)_host, SourceOrientationProperty, (BindingBase)(object)_control.CreateBinding("Orientation"));
			BindingOperations.SetBinding((DependencyObject)(object)_host, SourceIsInvertedProperty, (BindingBase)(object)_control.CreateBinding("IsInverted"));
			BindingOperations.SetBinding((DependencyObject)(object)_host, SourceRelativeValueProperty, (BindingBase)(object)_control.CreateBinding("RelativeValue"));
			_host.UpdateRegionPanelPadding();
			_host.UpdateLayoutMode();
			_host.UpdateCornerRadius();
			_host.UpdateRelativeValue();
		}
	}

	private class RadialNumericPointerViewModel<TValue, TOffset, TControl> where TControl : RadialNumericPointer<TValue, TOffset>
	{
		private readonly NumericPointerViewModel _host;

		private readonly TControl _control;

		private List<DependencyPropertyListener> _listeners = new List<DependencyPropertyListener>();

		public RadialNumericPointerViewModel(NumericPointerViewModel host, TControl control)
		{
			_host = host;
			_control = control;
			BindingOperations.SetBinding((DependencyObject)(object)_host, SourceScaleArcProperty, (BindingBase)(object)_control.CreateBinding("ScaleArc"));
			BindingOperations.SetBinding((DependencyObject)(object)_host, SourceRelativeValueProperty, (BindingBase)(object)_control.CreateBinding("RelativeValue"));
			_host.UpdateRadialRelativePositions();
			_host.UpdateRelativeValue();
		}
	}

	public static readonly DependencyProperty SourceProperty;

	private static readonly DependencyProperty SourceIsInvertedProperty;

	private static readonly DependencyProperty SourceOrientationProperty;

	private static readonly DependencyProperty SourceRelativeValueProperty;

	private static readonly DependencyProperty SourceScaleArcProperty;

	private static readonly DependencyProperty RelativeValuePropertyKey;

	internal static readonly DependencyProperty RelativeValueProperty;

	private static readonly DependencyProperty LayoutModePropertyKey;

	internal static readonly DependencyProperty LayoutModeProperty;

	private static readonly DependencyProperty BorderCornerRadiusPropertyKey;

	internal static readonly DependencyProperty BorderCornerRadiusProperty;

	private static readonly DependencyProperty RegionPanelPaddingPropertyKey;

	internal static readonly DependencyProperty RegionPanelPaddingProperty;

	private static readonly DependencyProperty RelativeOffsetPropertyKey;

	internal static readonly DependencyProperty RelativeOffsetProperty;

	private static readonly DependencyProperty RelativeLengthPropertyKey;

	internal static readonly DependencyProperty RelativeLengthProperty;

	private static readonly IGenericMaker<Func<NumericPointerViewModel, Control, object>> _viewModelMaker;

	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private object _numericPointerCreator;

	public double RelativeValue
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(RelativeValueProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(RelativeValuePropertyKey, (object)value);
		}
	}

	public CartesianLayoutMode LayoutMode
	{
		get
		{
			return (CartesianLayoutMode)((DependencyObject)this).GetValue(LayoutModeProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(LayoutModePropertyKey, (object)value);
		}
	}

	public CornerRadius BorderCornerRadius
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (CornerRadius)((DependencyObject)this).GetValue(BorderCornerRadiusProperty);
		}
		private set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(BorderCornerRadiusPropertyKey, (object)value);
		}
	}

	public Thickness RegionPanelPadding
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Thickness)((DependencyObject)this).GetValue(RegionPanelPaddingProperty);
		}
		private set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(RegionPanelPaddingPropertyKey, (object)value);
		}
	}

	public double RelativeOffset
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(RelativeOffsetProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(RelativeOffsetPropertyKey, (object)value);
		}
	}

	public double RelativeLength
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(RelativeLengthProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(RelativeLengthPropertyKey, (object)value);
		}
	}

	private bool SourceIsInverted
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(SourceIsInvertedProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(SourceIsInvertedProperty, (object)value);
		}
	}

	private Orientation SourceOrientation
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Orientation)((DependencyObject)this).GetValue(SourceOrientationProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(SourceOrientationProperty, (object)value);
		}
	}

	private double SourceRelativeValue
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(SourceRelativeValueProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(SourceRelativeValueProperty, (object)value);
		}
	}

	private ArcSweep SourceScaleArc
	{
		get
		{
			return (ArcSweep)((DependencyObject)this).GetValue(SourceScaleArcProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(SourceScaleArcProperty, (object)value);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static NumericPointerViewModel()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected Obj, but got Unknown
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected Obj, but got Unknown
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected Obj, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected Obj, but got Unknown
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected Obj, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected Obj, but got Unknown
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Expected Obj, but got Unknown
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Expected Obj, but got Unknown
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected Obj, but got Unknown
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Expected Obj, but got Unknown
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Expected Obj, but got Unknown
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Expected Obj, but got Unknown
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Expected Obj, but got Unknown
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Expected Obj, but got Unknown
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Expected Obj, but got Unknown
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Expected Obj, but got Unknown
		_viewModelMaker = GenericMemberUtility.CreateTypeMaker<NumericPointerViewModel, Control, object>(new Type[2]
		{
			typeof(LinearNumericPointerViewModel<, , >),
			typeof(RadialNumericPointerViewModel<, , >)
		});
		SourceProperty = DependencyProperty.RegisterAttached("Source", typeof(Control), typeof(NumericPointerViewModel), new PropertyMetadata((object)null, (PropertyChangedCallback)SourceChanged));
		SourceIsInvertedProperty = DependencyProperty.Register("SourceIsInverted", typeof(bool), typeof(NumericPointerViewModel), new PropertyMetadata((object)false, (PropertyChangedCallback)OnSourceIsInvertedChanged));
		SourceOrientationProperty = DependencyProperty.Register("SourceOrientation", typeof(Orientation), typeof(NumericPointerViewModel), new PropertyMetadata((object)(Orientation)0, (PropertyChangedCallback)OnSourceOrientationChanged));
		SourceRelativeValueProperty = DependencyProperty.Register("SourceRelativeValue", typeof(double), typeof(NumericPointerViewModel), new PropertyMetadata((object)0.0, (PropertyChangedCallback)OnSourceRelativeValueChanged));
		SourceScaleArcProperty = DependencyProperty.Register("SourceScaleArc", typeof(ArcSweep), typeof(NumericPointerViewModel), new PropertyMetadata((object)null, (PropertyChangedCallback)OnSourceScaleArcChanged));
		RelativeValuePropertyKey = DependencyProperty.Register("RelativeValue", typeof(double), typeof(NumericPointerViewModel), new PropertyMetadata((object)0.0));
		RelativeValueProperty = RelativeValuePropertyKey;
		LayoutModePropertyKey = DependencyProperty.Register("LayoutMode", typeof(CartesianLayoutMode), typeof(NumericPointerViewModel), new PropertyMetadata((object)CartesianLayoutMode.Normal));
		LayoutModeProperty = LayoutModePropertyKey;
		BorderCornerRadiusPropertyKey = DependencyProperty.Register("BorderCornerRadius", typeof(CornerRadius), typeof(NumericPointerViewModel), new PropertyMetadata((object)default(CornerRadius)));
		BorderCornerRadiusProperty = BorderCornerRadiusPropertyKey;
		RegionPanelPaddingPropertyKey = DependencyProperty.Register("RegionPanelPadding", typeof(Thickness), typeof(NumericPointerViewModel), new PropertyMetadata((object)default(Thickness)));
		RegionPanelPaddingProperty = RegionPanelPaddingPropertyKey;
		RelativeOffsetPropertyKey = DependencyProperty.Register("RelativeOffset", typeof(double), typeof(NumericPointerViewModel), new PropertyMetadata((object)0.0));
		RelativeOffsetProperty = RelativeOffsetPropertyKey;
		RelativeLengthPropertyKey = DependencyProperty.Register("RelativeLength", typeof(double), typeof(NumericPointerViewModel), new PropertyMetadata((object)0.0));
		RelativeLengthProperty = RelativeLengthPropertyKey;
	}

	public static Control GetSource(UIElement element)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		element.GuardParam<UIElement>("element").NotNull();
		return (Control)((DependencyObject)element).GetValue(SourceProperty);
	}

	public static void SetSource(UIElement element, Control value)
	{
		element.GuardParam<UIElement>("element").NotNull();
		((DependencyObject)element).SetValue(SourceProperty, (object)value);
	}

	private static void SourceChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		FrameworkElement val = (FrameworkElement)(object)((sender is FrameworkElement) ? sender : null);
		if (val != null)
		{
			object newValue = args.NewValue;
			Control val2 = (Control)((newValue is Control) ? newValue : null);
			if (val2 != null)
			{
				NumericPointerViewModel dataContext = new NumericPointerViewModel(val2);
				val.DataContext = dataContext;
			}
		}
	}

	private static void OnSourceIsInvertedChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		((NumericPointerViewModel)(object)sender).UpdateLayoutMode();
	}

	private static void OnSourceOrientationChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		NumericPointerViewModel numericPointerViewModel = (NumericPointerViewModel)(object)sender;
		numericPointerViewModel.UpdateLayoutMode();
		numericPointerViewModel.UpdateCornerRadius();
		numericPointerViewModel.UpdateRegionPanelPadding();
	}

	private void UpdateRegionPanelPadding()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		RegionPanelPadding = (((int)SourceOrientation == 1) ? new Thickness(6.0, 10.0, 6.0, 85.0) : new Thickness(20.0, 6.0, 10.0, 6.0));
	}

	private static void OnSourceRelativeValueChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		NumericPointerViewModel numericPointerViewModel = (NumericPointerViewModel)(object)sender;
		numericPointerViewModel.UpdateRelativeValue();
	}

	private static void OnSourceScaleArcChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		NumericPointerViewModel numericPointerViewModel = (NumericPointerViewModel)(object)sender;
		numericPointerViewModel.UpdateRadialRelativePositions();
	}

	private NumericPointerViewModel(Control parent)
	{
		Type type = ((object)parent).GetType();
		TypeArgumentAssignments typeArgumentAssignments = GenericMemberUtility.GetAssignedTypeArguments(typeof(NumericControl<, >), type).FirstOrDefault();
		if (typeArgumentAssignments != null)
		{
			Type type2 = typeArgumentAssignments.Assignments[0];
			Type type3 = typeArgumentAssignments.Assignments[1];
			Func<NumericPointerViewModel, Control, object> func = _viewModelMaker.Make(type2, type3, type);
			_numericPointerCreator = func(this, parent);
		}
	}

	private void UpdateLayoutMode()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		if (SourceIsInverted)
		{
			LayoutMode |= CartesianLayoutMode.InvertPositions;
		}
		else
		{
			LayoutMode &= CartesianLayoutMode.InvertOrientation;
		}
		if ((int)SourceOrientation == 1)
		{
			LayoutMode &= CartesianLayoutMode.InvertPositions;
		}
		else
		{
			LayoutMode |= CartesianLayoutMode.InvertOrientation;
		}
	}

	private void UpdateRelativeValue()
	{
		RelativeValue = SourceRelativeValue;
	}

	private void UpdateRadialRelativePositions()
	{
		RelativeOffset = SourceScaleArc.StartAngle / 360.0;
		RelativeLength = SourceScaleArc.SweepAngle / 360.0;
	}

	private void UpdateCornerRadius()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if ((int)SourceOrientation == 1)
		{
			BorderCornerRadius = new CornerRadius(0.0, 0.0, 10.0, 0.0);
		}
		else
		{
			BorderCornerRadius = new CornerRadius(0.0, 0.0, 0.0, 10.0);
		}
	}
}
