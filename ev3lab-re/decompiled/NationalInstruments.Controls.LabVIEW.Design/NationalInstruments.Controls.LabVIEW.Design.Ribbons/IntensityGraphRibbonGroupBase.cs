using System.ComponentModel;
using System.Windows;
using NationalInstruments.Controls.LabVIEW.Design.Modeling;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public class IntensityGraphRibbonGroupBase : RibbonGroup
{
	private static PropertyIdentifier _adjusterPropIdentifier = new PropertyIdentifier("Adjuster");

	private static PropertyIdentifier _colorScaleMarkersPropIdentifier = new PropertyIdentifier("Markers");

	private static PropertyIdentifier _rangePropertyIdentifier = new PropertyIdentifier("Range");

	private static PropertyIdentifier _highColorPropIdentifier = new PropertyIdentifier("HighColor");

	private static PropertyIdentifier _lowColorPropIdentifier = new PropertyIdentifier("LowColor");

	private static PropertyIdentifier _valuePropIdentifier = new PropertyIdentifier("Value");

	private static PropertyIdentifier _colorPropIdentifier = new PropertyIdentifier("Color");

	private static PropertyIdentifier _colorDataScalePropIdentifier = new PropertyIdentifier("ColorDataScale");

	private int _previousSelectedIndex;

	public static readonly DependencyProperty IntensityGraphModelProperty = DependencyProperty.Register("IntensityGraphModel", typeof(XamlElement), typeof(IntensityGraphRibbonGroupBase), new PropertyMetadata((PropertyChangedCallback)OnIntensityGraphChanged));

	public static readonly DependencyProperty ColorScaleModelProperty = DependencyProperty.Register("ColorScaleModel", typeof(IntensityGraphColorScaleViewModel), typeof(IntensityGraphRibbonGroupBase), new PropertyMetadata((PropertyChangedCallback)OnColorScaleViewModelChanged));

	public XamlElement IntensityGraphModel
	{
		get
		{
			return (XamlElement)((DependencyObject)this).GetValue(IntensityGraphModelProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IntensityGraphModelProperty, (object)value);
		}
	}

	public IntensityGraphColorScaleViewModel ColorScaleModel
	{
		get
		{
			return (IntensityGraphColorScaleViewModel)((DependencyObject)this).GetValue(ColorScaleModelProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ColorScaleModelProperty, (object)value);
		}
	}

	public IntensityGraphRibbonGroupBase()
	{
	}

	public IntensityGraphRibbonGroupBase(XamlElement graphModel, IntensityGraphColorScaleViewModel colorScaleVM)
	{
		IntensityGraphModel = graphModel;
		ColorScaleModel = colorScaleVM;
	}

	private void GraphModel_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "ColorDataScale")
		{
			OnColorDataScaleChanged();
		}
	}

	protected virtual void OnColorDataScaleChanged()
	{
		ColorScaleModelElement element = IntensityGraphModel.GetReferenceProperty(new PropertyIdentifier("ColorDataScale"), createIfNotExists: true) as ColorScaleModelElement;
		ColorScaleModel = new IntensityGraphColorScaleViewModel(element);
	}

	private static void OnIntensityGraphChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (sender is IntensityGraphRibbonGroupBase intensityGraphRibbonGroupBase)
		{
			if (e.OldValue != null)
			{
				XamlElement xamlElement = e.OldValue as XamlElement;
				xamlElement.PropertyChanged -= intensityGraphRibbonGroupBase.GraphModel_PropertyChanged;
			}
			intensityGraphRibbonGroupBase.IntensityGraphModel.PropertyChanged += intensityGraphRibbonGroupBase.GraphModel_PropertyChanged;
		}
	}

	private static void OnColorScaleViewModelChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (sender is IntensityGraphRibbonGroupBase intensityGraphRibbonGroupBase)
		{
			((FrameworkElement)intensityGraphRibbonGroupBase).DataContext = e.NewValue;
			intensityGraphRibbonGroupBase.OnColorScaleViewModelChanged((IntensityGraphColorScaleViewModel)e.OldValue, (IntensityGraphColorScaleViewModel)e.NewValue);
		}
	}

	public virtual void OnColorScaleViewModelChanged(IntensityGraphColorScaleViewModel oldModel, IntensityGraphColorScaleViewModel newModel)
	{
		if (oldModel == null)
		{
			return;
		}
		_previousSelectedIndex = oldModel.SelectedIndex;
		if (newModel != null)
		{
			if (_previousSelectedIndex < newModel.Collection.Count)
			{
				newModel.SelectedIndex = _previousSelectedIndex;
			}
			else
			{
				newModel.SelectedIndex = 0;
			}
		}
	}

	static IntensityGraphRibbonGroupBase()
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected Obj, but got Unknown
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected Obj, but got Unknown
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Expected Obj, but got Unknown
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Expected Obj, but got Unknown
	}
}
