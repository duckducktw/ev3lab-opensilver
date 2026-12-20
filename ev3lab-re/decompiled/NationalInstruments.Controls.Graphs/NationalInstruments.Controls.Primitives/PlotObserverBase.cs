using System;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

public abstract class PlotObserverBase<TPlot> : GraphComponentObserver<TPlot>, IPlotObserver, IGraphComponentObserver, IPlot, IProxy<IPlot>, IEquatable<IPlot> where TPlot : class, IPlot
{
	private readonly NotifyingCollection<IScaleObserver> _scalesCore;

	private readonly ScaleObserverCollection _scales;

	public TPlot Plot => Component;

	public ScaleObserverCollection Scales => _scales;

	protected NotifyingCollection<IScaleObserver> ScalesCore => _scalesCore;

	public int Index
	{
		get
		{
			TPlot plot = Plot;
			return plot.Index;
		}
	}

	public object Label
	{
		get
		{
			TPlot plot = Plot;
			return plot.Label;
		}
		set
		{
			TPlot plot = Plot;
			plot.Label = value;
		}
	}

	public DataTemplate LabelTemplate
	{
		get
		{
			TPlot plot = Plot;
			return plot.LabelTemplate;
		}
		set
		{
			TPlot plot = Plot;
			plot.LabelTemplate = value;
		}
	}

	public Visibility Visibility
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			TPlot plot = Plot;
			return plot.Visibility;
		}
		set
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			TPlot plot = Plot;
			plot.Visibility = value;
		}
	}

	public double DataInterval
	{
		get
		{
			TPlot plot = Plot;
			return plot.DataInterval;
		}
		set
		{
			TPlot plot = Plot;
			plot.DataInterval = value;
		}
	}

	public bool AdjustHorizontalScale
	{
		get
		{
			TPlot plot = Plot;
			return plot.AdjustHorizontalScale;
		}
	}

	public bool AdjustVerticalScale
	{
		get
		{
			TPlot plot = Plot;
			return plot.AdjustVerticalScale;
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Member not supported.")]
	bool IProxy<IPlot>.CanUpdate => false;

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Available through observer-specific Plot property.")]
	IPlot IProxy<IPlot>.Value => Plot;

	protected PlotObserverBase(IGraphBase parent, TPlot component, params string[] componentProperties)
		: base(parent, component, componentProperties)
	{
		_scalesCore = new NotifyingCollection<IScaleObserver>();
		_scales = new ScaleObserverCollection(_scalesCore);
		NotifyingCollection<IScaleObserver> scalesCore = _scalesCore;
		EventHandler<NotifyCollectionChangingEventArgs> value = (object s, NotifyCollectionChangingEventArgs e) =>
		{
			OnEvent("Scales", e);
		};
		scalesCore.CollectionChanging += value;
	}

	public bool Equals(IPlot other)
	{
		if (object.ReferenceEquals(other, null))
		{
			return false;
		}
		IPlot objB = Proxy.Unwrap(other);
		return object.ReferenceEquals(Plot, objB);
	}

	public override bool Equals(object obj)
	{
		return Equals(obj as IPlot);
	}

	public override int GetHashCode()
	{
		TPlot plot = Plot;
		return plot.GetHashCode();
	}

	protected override void OnComponentChanged(TPlot oldValue, TPlot newValue)
	{
		base.OnComponentChanged(oldValue, newValue);
		OnObserverPropertyChanged("Plot");
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Member not supported.")]
	void IProxy<IPlot>.Update(IPlot value)
	{
		throw ExceptionBuilderBase.NotSupported();
	}
}
