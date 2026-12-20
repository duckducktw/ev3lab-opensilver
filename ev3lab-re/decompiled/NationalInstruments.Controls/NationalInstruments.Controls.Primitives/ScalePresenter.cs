using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives.Regions;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

public class ScalePresenter : RegionPanel
{
	public const string ScaleLabel = "ScaleLabel";

	public const string MajorLabels = "MajorLabels";

	public const string MajorTicks = "MajorTicks";

	public const string MinorTicks = "MinorTicks";

	public static readonly DependencyProperty ScaleProperty;

	public static readonly DependencyProperty OwnerProperty;

	private IWeakEventListener<IScale> _privateBackingFieldForProperty_ScaleInvalidatedListener;

	public string ToolTipMaximumValueLabel { get; set; }

	public string ToolTipMinimumValueLabel { get; set; }

	public object ContextHelpIdProperty { get; set; }

	public IScale Scale
	{
		get
		{
			return (IScale)((DependencyObject)this).GetValue(ScaleProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ScaleProperty, (object)value);
		}
	}

	public Control Owner
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Control)((DependencyObject)this).GetValue(OwnerProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(OwnerProperty, (object)value);
		}
	}

	private IWeakEventListener<IScale> ScaleInvalidatedListener
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_ScaleInvalidatedListener, null))
			{
				ScaleInvalidatedListener = WeakEvent.CreateScaleInvalidatedListener(OnScaleInvalidated);
			}
			return _privateBackingFieldForProperty_ScaleInvalidatedListener;
		}
		set
		{
			if (!EqualityComparer<IWeakEventListener<IScale>>.Default.Equals(_privateBackingFieldForProperty_ScaleInvalidatedListener, value))
			{
				_privateBackingFieldForProperty_ScaleInvalidatedListener = value;
			}
		}
	}

	protected override void OnMeasure()
	{
		base.OnMeasure();
		Scale.IfNotNull((IScale s) =>
		{
			s.Present(this);
		});
	}

	private void OnScaleChanged(IScale oldScale, IScale newScale)
	{
		if (!object.ReferenceEquals(oldScale, newScale))
		{
			ScaleInvalidatedListener.Replace(oldScale, newScale);
			oldScale?.Clean(this);
			InvalidateRootMeasure();
		}
	}

	private void OnScaleInvalidated(object sender, EventArgs e)
	{
		InvalidateRootMeasure();
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static ScalePresenter()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected Obj, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected Obj, but got Unknown
		OwnerProperty = DependencyProperty.Register("Owner", typeof(Control), typeof(ScalePresenter), new PropertyMetadata((object)null));
		ScaleProperty = DependencyProperty.Register("Scale", typeof(IScale), typeof(ScalePresenter), new PropertyMetadata((object)null, (PropertyChangedCallback)ScaleChangedShim));
	}

	private static void ScaleChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ScalePresenter scalePresenter = (ScalePresenter)(object)d;
		object objA = ((DependencyObject)scalePresenter).ReadLocalValue(ScaleProperty);
		if (object.ReferenceEquals(objA, DependencyProperty.UnsetValue))
		{
			e.NewValue.SafeFreeze();
		}
		e.OldValue.SafeSubpropertyChanged(scalePresenter.ScaleSubpropertyChanged_SL, subscribe: false);
		e.NewValue.SafeSubpropertyChanged(scalePresenter.ScaleSubpropertyChanged_SL, subscribe: true);
		scalePresenter.OnScaleChanged((IScale)e.OldValue, (IScale)e.NewValue);
	}

	private void ScaleSubpropertyChanged_SL(object sender, EventArgs e)
	{
		IScale scale = Scale;
		OnScaleChanged(scale, scale);
	}
}
