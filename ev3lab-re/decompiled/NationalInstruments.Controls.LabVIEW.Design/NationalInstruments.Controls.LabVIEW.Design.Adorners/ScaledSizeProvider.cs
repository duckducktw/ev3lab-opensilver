using System.Windows;
using System.Windows.Data;

namespace NationalInstruments.Controls.LabVIEW.Design.Adorners;

public class ScaledSizeProvider : DependencyObject
{
	private static readonly DependencyProperty _scaledSizeProperty = DependencyProperty.Register("ScaledSize", typeof(double), typeof(ScaledSizeProvider), (PropertyMetadata)null);

	public static readonly DependencyProperty UnscaledSizeProperty = DependencyProperty.Register("UnscaledSize", typeof(double), typeof(ScaledSizeProvider), new PropertyMetadata((object)0.0, (PropertyChangedCallback)OnScaledSizeParameterChanged));

	public static readonly DependencyProperty ScaleFactorProperty = DependencyProperty.Register("ScaleFactor", typeof(double), typeof(ScaledSizeProvider), new PropertyMetadata((object)1.0, (PropertyChangedCallback)OnScaledSizeParameterChanged));

	public double ScaledSize
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(_scaledSizeProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(_scaledSizeProperty, (object)value);
		}
	}

	public double UnscaledSize
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(UnscaledSizeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(UnscaledSizeProperty, (object)value);
		}
	}

	public double ScaleFactor
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(ScaleFactorProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ScaleFactorProperty, (object)value);
		}
	}

	public ScaledSizeProvider(DefinitionSelectorListbox scaleProvider, RowDefinitionViewModel row)
	{
		CreateUnscaledSizeBinding(row, "ActualHeight");
		CreateScaleFactorBinding(scaleProvider);
	}

	public ScaledSizeProvider(DefinitionSelectorListbox scaleProvider, ColumnDefinitionViewModel column)
	{
		CreateUnscaledSizeBinding(column, "ActualWidth");
		CreateScaleFactorBinding(scaleProvider);
	}

	private void CreateUnscaledSizeBinding(object source, string propertyName)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		Binding val = new Binding(propertyName);
		val.Source = source;
		BindingOperations.SetBinding((DependencyObject)(object)this, UnscaledSizeProperty, (BindingBase)(object)val);
	}

	private void CreateScaleFactorBinding(DefinitionSelectorListbox scaleProvider)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		Binding val = new Binding("ScaleFactor");
		val.Source = scaleProvider;
		BindingOperations.SetBinding((DependencyObject)(object)this, ScaleFactorProperty, (BindingBase)(object)val);
	}

	private static void OnScaledSizeParameterChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
	{
		if (sender is ScaledSizeProvider scaledSizeProvider)
		{
			scaledSizeProvider.ScaledSize = scaledSizeProvider.UnscaledSize * scaledSizeProvider.ScaleFactor;
		}
	}

	static ScaledSizeProvider()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected Obj, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected Obj, but got Unknown
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected Obj, but got Unknown
	}
}
