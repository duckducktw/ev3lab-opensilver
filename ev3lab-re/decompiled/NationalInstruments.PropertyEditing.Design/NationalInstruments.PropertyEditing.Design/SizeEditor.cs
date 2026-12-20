using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Controls;

namespace NationalInstruments.PropertyEditing.Design;

public partial class SizeEditor : UserControl
{
	private EventHandler _sizeChanged;

	public static readonly DependencyProperty SizeValueProperty = DependencyProperty.Register("SizeValue", typeof(Size), typeof(SizeEditor), new PropertyMetadata((PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		if (sender is SizeEditor sizeEditor)
		{
			sizeEditor.OnSizeValueChanged();
		}
	})));





	public Size SizeValue
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Size)((DependencyObject)this).GetValue(SizeValueProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(SizeValueProperty, (object)value);
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event EventHandler SizeChanged
	{
		add
		{
			_sizeChanged = (EventHandler)Delegate.Combine(_sizeChanged, value);
		}
		remove
		{
			_sizeChanged = (EventHandler)Delegate.Remove(_sizeChanged, value);
		}
	}

	public SizeEditor()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		InitializeComponent();
		DoubleNumericTextBox sizeW = _SizeW;
		Size sizeValue = SizeValue;
		sizeW.Value = sizeValue.Width;
		_SizeW.ValueChanged += WidthTextChangedHandler;
		DoubleNumericTextBox sizeH = _SizeH;
		Size sizeValue2 = SizeValue;
		sizeH.Value = sizeValue2.Height;
		_SizeH.ValueChanged += HeightTextChangedHandler;
	}

	private void OnSizeValueChanged()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		_ = SizeValue;
		if (_SizeW != null)
		{
			DoubleNumericTextBox sizeW = _SizeW;
			Size sizeValue = SizeValue;
			sizeW.Value = sizeValue.Width;
		}
		if (_SizeH != null)
		{
			DoubleNumericTextBox sizeH = _SizeH;
			Size sizeValue2 = SizeValue;
			sizeH.Value = sizeValue2.Height;
		}
		if (_sizeChanged != null)
		{
			_sizeChanged(this, new EventArgs());
		}
	}

	private void WidthTextChangedHandler(object sender, EventArgs e)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		double num = _SizeW.Value;
		Size sizeValue = SizeValue;
		SizeValue = new Size(num, sizeValue.Height);
	}

	private void HeightTextChangedHandler(object sender, EventArgs e)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		Size sizeValue = SizeValue;
		SizeValue = new Size(sizeValue.Width, _SizeH.Value);
	}

	[DebuggerNonUserCode]
	static SizeEditor()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
	}
}
