using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Internal;

internal class AngularScaleDivisionsGenerator : ScaleDivisionsGenerator<double>
{
	private const string PISymbol = "π";

	private string _decimalPlaceFormat;

	public static readonly DependencyProperty TickSymbolProperty;

	public static readonly DependencyProperty TickLabelDecimalPlacesProperty;

	[Category("Graph")]
	public string TickSymbol
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(TickSymbolProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TickSymbolProperty, (object)value);
		}
	}

	[Category("Graph")]
	public int TickLabelDecimalPlaces
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(TickLabelDecimalPlacesProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TickLabelDecimalPlacesProperty, (object)value);
		}
	}

	public AngularScaleDivisionsGenerator()
	{
		TickSymbol = string.Empty;
		_decimalPlaceFormat = "0.00";
	}

	protected override void GenerateVisuals(bool divisionsChanged)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		bool flag = ScaleDivisions is ScaleLabeledDivisions;
		Visibility tickVisibility = ScaleDivisions.TickVisibility;
		int num = (flag ? (VisualSubdivisions.Count - 1) : VisualSubdivisions.Count);
		int num2 = Math.Max(1, num - 1);
		Range<double> range = Scale.Range;
		double minimum = range.Minimum;
		double maximum = range.Maximum;
		double num3 = maximum - minimum;
		for (int i = 0; i < num; i++)
		{
			double num4 = (double)i * 1.0 / (double)num * num3 + minimum;
			string text;
			if (!TickSymbol.Equals("π"))
			{
				text = ((num4 != 0.0) ? (string.Empty + num4.ToString(_decimalPlaceFormat, CultureInfo.CurrentCulture) + TickSymbol) : ("0" + TickSymbol));
			}
			else
			{
				num4 /= Math.PI;
				if (num4 == 0.0)
				{
					text = "0";
				}
				else if (num4 == 1.0)
				{
					text = TickSymbol;
				}
				else if (num4 < 1.0)
				{
					num4 = 1.0 / num4;
					text = string.Empty + TickSymbol + '/' + num4.ToString(_decimalPlaceFormat, CultureInfo.CurrentCulture);
				}
				else
				{
					text = string.Empty + num4.ToString(_decimalPlaceFormat, CultureInfo.CurrentCulture) + TickSymbol;
				}
			}
			double value = VisualSubdivisions[i];
			double relativePosition = Scale.Map(value);
			if (i == 0)
			{
				SetMinMarkerText(text);
			}
			else if (i == num2)
			{
				SetMaxMarkerText(text);
			}
			if (flag)
			{
				TextBox tickLabel = GetTickLabel(divisionsChanged, i, relativePosition);
				tickLabel.Text = text;
				((UIElement)tickLabel).Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
				tickLabel.IsReadOnly = true;
			}
			FrameworkElement tickMark = GetTickMark(divisionsChanged, i, relativePosition);
			((UIElement)tickMark).Visibility = tickVisibility;
			ScaleDivisions.SetTickBindings((UIElement)(object)tickMark, GeneratorHost);
		}
	}

	protected override void HideNonVisibleVisuals()
	{
		if (VisualSubdivisions == null || VisualSubdivisions.IsEmpty())
		{
			return;
		}
		if (ScaleDivisions is ScaleLabeledDivisions)
		{
			for (int i = VisualSubdivisions.Count; i < MarkerList.Count; i++)
			{
				((UIElement)MarkerList[i]).Visibility = (Visibility)1;
			}
		}
		for (int j = VisualSubdivisions.Count; j < TickList.Count; j++)
		{
			TickList[j].Visibility = (Visibility)1;
		}
	}

	private void OnTickSymbolChanged()
	{
		RegenerateItems(divisionsChanged: false);
	}

	internal void SetTickSymbol(string symbol)
	{
		TickSymbol = symbol;
	}

	private void OnTickLabelDecimalPlacesChanged()
	{
		_decimalPlaceFormat = "0.";
		for (int i = 0; i < TickLabelDecimalPlaces; i++)
		{
			_decimalPlaceFormat += "0";
		}
		RegenerateItems(divisionsChanged: false);
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static AngularScaleDivisionsGenerator()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected Obj, but got Unknown
		TickSymbolProperty = DependencyProperty.Register("TickSymbol", typeof(string), typeof(AngularScaleDivisionsGenerator), new PropertyMetadata((object)null, (PropertyChangedCallback)TickSymbolChangedShim));
		TickLabelDecimalPlacesProperty = DependencyProperty.Register("TickLabelDecimalPlaces", typeof(int), typeof(AngularScaleDivisionsGenerator), new PropertyMetadata((object)2, (PropertyChangedCallback)TickLabelDecimalPlacesChangedShim));
	}

	private static void TickSymbolChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		AngularScaleDivisionsGenerator angularScaleDivisionsGenerator = (AngularScaleDivisionsGenerator)(object)d;
		angularScaleDivisionsGenerator.OnTickSymbolChanged();
	}

	private static void TickLabelDecimalPlacesChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		AngularScaleDivisionsGenerator angularScaleDivisionsGenerator = (AngularScaleDivisionsGenerator)(object)d;
		angularScaleDivisionsGenerator.OnTickLabelDecimalPlacesChanged();
	}
}
