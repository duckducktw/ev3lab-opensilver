using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Controls.Primitives.Regions;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Data;

public sealed class ColorDataScale : Axis<double>, INotifyPropertyChanged
{
	private const string ScaleColorRamp = "ScaleColorRamp";

	public const string LowColorPropertyName = "LowColor";

	public const string HighColorPropertyName = "HighColor";

	private ColorScaleMarkerCollection _markers;

	private bool _interpolated;

	private LinearGradientBrush _rampBrush;

	private Color _privateBackingFieldForProperty_LowColor;

	private Color _privateBackingFieldForProperty_HighColor;

	private static readonly DependencyProperty PresentVisualsProperty;

	private PropertyChangedEventHandler _privateBackingFieldForEvent_PropertyChanged;

	public ColorScaleMarkerCollection Markers => _markers;

	public bool Interpolated
	{
		get
		{
			return _interpolated;
		}
		set
		{
			_interpolated = value;
		}
	}

	public LinearGradientBrush RampBrush => _rampBrush;

	public Color LowColor
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _privateBackingFieldForProperty_LowColor;
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			if (!EqualityComparer<Color>.Default.Equals(_privateBackingFieldForProperty_LowColor, value))
			{
				Color privateBackingFieldForProperty_LowColor = _privateBackingFieldForProperty_LowColor;
				_privateBackingFieldForProperty_LowColor = value;
				LowColorChanged(privateBackingFieldForProperty_LowColor);
				OnPropertyChanged("LowColor");
			}
		}
	}

	public Color HighColor
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _privateBackingFieldForProperty_HighColor;
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			if (!EqualityComparer<Color>.Default.Equals(_privateBackingFieldForProperty_HighColor, value))
			{
				Color privateBackingFieldForProperty_HighColor = _privateBackingFieldForProperty_HighColor;
				_privateBackingFieldForProperty_HighColor = value;
				HighColorChanged(privateBackingFieldForProperty_HighColor);
				OnPropertyChanged("HighColor");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged
	{
		add
		{
			_privateBackingFieldForEvent_PropertyChanged = (PropertyChangedEventHandler)Delegate.Combine(_privateBackingFieldForEvent_PropertyChanged, value);
		}
		remove
		{
			_privateBackingFieldForEvent_PropertyChanged = (PropertyChangedEventHandler)Delegate.Remove(_privateBackingFieldForEvent_PropertyChanged, value);
		}
	}

	public ColorDataScale()
		: this(null, (Orientation)0)
	{
	}

	protected override bool IsVisible(ScalePresenter presenter)
	{
		if (!base.IsVisible(presenter))
		{
			return false;
		}
		RelativeLocation targetLocation = Graph.GetTargetLocation(presenter);
		RelativeLocation location = Location;
		return location.HasFlag(targetLocation);
	}

	protected override void Present(ScalePresenter presenter)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		base.Present(presenter);
		Tuple<EdgeDefinition, IRegionChild[]> presentVisuals = GetPresentVisuals(presenter);
		if (presentVisuals == null)
		{
			IRegionChild[] array = new IRegionChild[3];
			EdgeDefinition edgeDefinition = new EdgeDefinition();
			((FrameworkElement)edgeDefinition).Name = "ScaleColorRamp";
			edgeDefinition.From = new Point(0.0, 0.0);
			edgeDefinition.To = new Point(1.0, 0.0);
			EdgeDefinition edgeDefinition2 = edgeDefinition;
			presentVisuals = Tuple.Create(edgeDefinition2, array);
			UIElement element = CreateColorBox(isHighBox: true);
			UIElement element2 = CreateColorBox(isHighBox: false);
			RegionFigure regionFigure = new RegionFigure();
			regionFigure.StrokeThickness = 0.0;
			regionFigure.Region = "ScaleColorRamp";
			RegionFigure regionFigure2 = regionFigure;
			((FrameworkElement)regionFigure2).SetBinding(RegionShape.FillProperty, this.CreateBinding("RampBrush"));
			((FrameworkElement)presenter).Margin = new Thickness(5.0, 0.0, 5.0, 10.0);
			presenter.LayoutDefinitions.Add(edgeDefinition2);
			presenter.RegionChildren.Add(regionFigure2);
			array[0] = regionFigure2;
			array[1] = presenter.RegionChildren.AddElement(element);
			array[2] = presenter.RegionChildren.AddElement(element2);
			SetPresentVisuals(presenter, presentVisuals);
		}
	}

	protected override void Clean(ScalePresenter presenter)
	{
		base.Clean(presenter);
		Tuple<EdgeDefinition, IRegionChild[]> presentVisuals = GetPresentVisuals(presenter);
		if (presentVisuals != null)
		{
			EdgeDefinition item = presentVisuals.Item1;
			IRegionChild[] item2 = presentVisuals.Item2;
			presenter.LayoutDefinitions.Remove(item);
			item2.ForEach((IRegionChild c) =>
			{
				presenter.RegionChildren.Remove(c);
			});
			((DependencyObject)presenter).ClearValue(PresentVisualsProperty);
			((DependencyObject)presenter).ClearValue(FrameworkElement.MarginProperty);
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Partial method definitions are not required to use method parameters.")]
	private void HighColorChanged(Color oldValue)
	{
		OnInvalidated(EventArgs.Empty);
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Partial method definitions are not required to use method parameters.")]
	private void LowColorChanged(Color oldValue)
	{
		OnInvalidated(EventArgs.Empty);
	}

	public Color CalculateColorFromRelativeValue(double relativeValue)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		ColorScaleMarker colorScaleMarker = null;
		double domainValue = 0.0;
		if (relativeValue > 1.0)
		{
			return HighColor;
		}
		if (relativeValue < 0.0)
		{
			return LowColor;
		}
		if (Markers.Count > 0)
		{
			domainValue = Markers.First().Value + relativeValue * (Markers.Last().Value - Markers.First().Value);
			colorScaleMarker = Markers.FirstOrDefault((ColorScaleMarker p) => p.Value == domainValue);
			if (double.IsNaN(domainValue))
			{
				return Colors.Transparent;
			}
		}
		if (colorScaleMarker != null)
		{
			return colorScaleMarker.Color;
		}
		if (Markers.Count > 1)
		{
			int num = 0;
			_ = Markers.Last().Value;
			_ = Markers.First().Value;
			for (; num < Markers.Count - 1 && (!(domainValue > Markers[num].Value) || !(domainValue < Markers[num + 1].Value)); num++)
			{
			}
			Color color = Markers[num].Color;
			Color color2 = Markers[num + 1].Color;
			double num2 = (domainValue - Markers[num].Value) / (Markers[num + 1].Value - Markers[num].Value);
			int num3 = (int)(num2 * (double)(color2.A - color.A)) + color.A;
			int num4 = (int)(num2 * (double)(color2.R - color.R)) + color.R;
			int num5 = (int)(num2 * (double)(color2.G - color.G)) + color.G;
			int num6 = (int)(num2 * (double)(color2.B - color.B)) + color.B;
			return Color.FromArgb((byte)num3, (byte)num4, (byte)num5, (byte)num6);
		}
		return LowColor;
	}

	private void InitializeInstance()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		LinearGradientBrush val = new LinearGradientBrush();
		val.StartPoint = new Point(0.0, 0.0);
		val.EndPoint = new Point(1.0, 0.0);
		_rampBrush = val;
		_markers = new ColorScaleMarkerCollection();
		Adjuster = RangeAdjuster.None;
		BaselineStrokeThickness = 0.0;
		MajorGridLines = null;
		Markers.CollectionChanging += OnMarkersCollectionChanging;
	}

	private UIElement CreateColorBox(bool isHighBox)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected Obj, but got Unknown
		RelativeAlignment value = ((!isHighBox) ? RelativeAlignment.Far : RelativeAlignment.Near);
		double value2 = (isHighBox ? 1.0 : 0.0);
		string propertyName = (isHighBox ? "HighColor" : "LowColor");
		SolidColorBrush val = new SolidColorBrush();
		BindingOperations.SetBinding((DependencyObject)(object)val, SolidColorBrush.ColorProperty, (BindingBase)(object)this.CreateBinding(propertyName));
		Rectangle val2 = new Rectangle();
		((FrameworkElement)val2).Width = 5.0;
		((FrameworkElement)val2).Height = 20.0;
		((Shape)val2).Fill = (Brush)(object)val;
		((Shape)val2).Stroke = (Brush)(object)Brushes.Black;
		((Shape)val2).StrokeThickness = 1.0;
		Rectangle val3 = val2;
		RegionPanel.SetRegion((UIElement)(object)val3, "ScaleColorRamp");
		RegionPanel.SetRelativeHorizontalPosition((UIElement)(object)val3, value2);
		RegionPanel.SetRelativeHorizontalAlignment((UIElement)(object)val3, value);
		RegionPanel.SetRelativeOrientation((UIElement)(object)val3, RelativeOrientation.Perpendicular);
		return (UIElement)(object)val3;
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "TODO (jmeyer): review when graph is refactored")]
	private void ColorDataScaleDataMapperChanged(object sender, DataMapperChangedEventArgs e)
	{
		Markers.ForEach((ColorScaleMarker p) =>
		{
			p.PropertyChanged -= ColorScaleMarker_PropertyChanged;
		});
		if (Markers.Count == 0)
		{
			return;
		}
		double num = Markers.Min((ColorScaleMarker marker) => marker.Value);
		double num2 = Markers.Max((ColorScaleMarker marker) => marker.Value);
		int num3 = 1;
		int num4 = Markers.Count - 1;
		bool flag = num != Range.Minimum;
		bool flag2 = num2 != Range.Maximum;
		if (flag)
		{
			num3 = 0;
		}
		if (flag2)
		{
			num4++;
		}
		if (Markers.Count > 1)
		{
			for (int num5 = num3; num5 < num4; num5++)
			{
				double num6 = (Markers[num5].Value - num) / (num2 - num);
				Markers[num5].Value = Range.Minimum + num6 * (Range.Maximum - Range.Minimum);
			}
		}
		SyncVisualsWithMarkers();
		Markers.ForEach((ColorScaleMarker p) =>
		{
			p.PropertyChanged += ColorScaleMarker_PropertyChanged;
		});
		OnPropertyChanged("Markers");
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "TODO (jmeyer): review when graph is refactored")]
	private void OnMarkersCollectionChanging(object sender, NotifyCollectionChangingEventArgs e)
	{
		e.OldItems.ForEach((ColorScaleMarker marker) =>
		{
			marker.PropertyChanged -= ColorScaleMarker_PropertyChanged;
		});
		e.NewItems.ForEach((ColorScaleMarker marker) =>
		{
			marker.PropertyChanged += ColorScaleMarker_PropertyChanged;
		});
		e.AddChangeCompleteCallback(SyncVisualsWithMarkers);
	}

	private void SyncVisualsWithMarkers()
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected Obj, but got Unknown
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected Obj, but got Unknown
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		if (Markers.Count > 1)
		{
			double minimum = Markers.Min((ColorScaleMarker p) => p.Value);
			double maximum = Markers.Max((ColorScaleMarker p) => p.Value);
			GetDataMapper(this).DataMapperChanged -= ColorDataScaleDataMapperChanged;
			Range = new Range<double>(minimum, maximum);
			GetDataMapper(this).DataMapperChanged += ColorDataScaleDataMapperChanged;
		}
		IDataMapper<double> dataMapper = GetDataMapper().AssertType<IDataMapper<double>>(new string[0]);
		GradientStopCollection val = new GradientStopCollection();
		foreach (ColorScaleMarker marker in Markers)
		{
			GradientStop val2 = new GradientStop();
			val2.Color = marker.Color;
			val2.Offset = dataMapper.Map(marker.Value);
			((PresentationFrameworkCollection<GradientStop>)(object)val).Add(val2);
		}
		((GradientBrush)_rampBrush).GradientStops = val;
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "TODO (jmeyer): review when graph is refactored")]
	private void ColorScaleMarker_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		GetDataMapper(this).DataMapperChanged -= ColorDataScaleDataMapperChanged;
		if (e.PropertyName == "Value")
		{
			FixMarkerOrder();
		}
		SyncVisualsWithMarkers();
		OnPropertyChanged("Markers");
		GetDataMapper(this).DataMapperChanged += ColorDataScaleDataMapperChanged;
	}

	private void FixMarkerOrder()
	{
		IOrderedEnumerable<ColorScaleMarker> orderedEnumerable = Markers.OrderBy((ColorScaleMarker marker) => marker.Value);
		ColorScaleMarkerCollection colorScaleMarkerCollection = new ColorScaleMarkerCollection();
		foreach (ColorScaleMarker item in orderedEnumerable)
		{
			colorScaleMarkerCollection.Add(item);
		}
		_markers.Clear();
		foreach (ColorScaleMarker item2 in colorScaleMarkerCollection)
		{
			_markers.Add(item2);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static ColorDataScale()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		PresentVisualsProperty = DependencyProperty.RegisterAttached("PresentVisuals", typeof(Tuple<EdgeDefinition, IRegionChild[]>), typeof(ColorDataScale), new PropertyMetadata((object)null));
	}

	public ColorDataScale(object label, Orientation orientation)
		: base(label, orientation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		_privateBackingFieldForProperty_LowColor = Colors.Black;
		_privateBackingFieldForProperty_HighColor = Colors.White;
		InitializeInstance();
	}

	private static Tuple<EdgeDefinition, IRegionChild[]> GetPresentVisuals(ScalePresenter element)
	{
		element.GuardParam("element").NotNull();
		return (Tuple<EdgeDefinition, IRegionChild[]>)((DependencyObject)element).GetValue(PresentVisualsProperty);
	}

	private static void SetPresentVisuals(ScalePresenter element, Tuple<EdgeDefinition, IRegionChild[]> value)
	{
		element.GuardParam("element").NotNull();
		((DependencyObject)element).SetValue(PresentVisualsProperty, (object)value);
	}

	private void OnPropertyChanged(PropertyChangedEventArgs e)
	{
		e.GuardParam("e").NotNull();
		PropertyChangedEventHandler propertyChangedEventHandler = Interlocked.CompareExchange(ref _privateBackingFieldForEvent_PropertyChanged, null, null);
		if (!object.ReferenceEquals(propertyChangedEventHandler, null))
		{
			propertyChangedEventHandler(this, e);
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1030:UseEventsWhereAppropriate", Justification = "Supports the PropertyChanged event.")]
	private void OnPropertyChanged(string propertyName)
	{
		PropertyChangedEventArgs e = new PropertyChangedEventArgs(propertyName);
		OnPropertyChanged(e);
	}

	protected override void FreezeProperties()
	{
		base.FreezeProperties();
	}
}
