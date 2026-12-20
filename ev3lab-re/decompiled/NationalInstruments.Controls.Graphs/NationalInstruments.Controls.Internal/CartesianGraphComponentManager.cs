using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Internal;

internal class CartesianGraphComponentManager : GraphComponentManager<Plot, ICartesianAxis>
{
	[Flags]
	private enum UsageOrientation
	{
		None = 0,
		Horizontal = 1,
		Vertical = 2,
		HorizontalAndVertical = Horizontal | Vertical
	}

	private const string ActualOrientationName = "ActualOrientation";

	private const string OrientationName = "Orientation";

	private const string HorizontalScaleName = "HorizontalScale";

	private const string VerticalScaleName = "VerticalScale";

	public PlotCollection CartesianPlots => Plots.AssertType<PlotCollection>(new string[0]);

	public AxisCollection CartesianAxes => Axes.AssertType<AxisCollection>(new string[0]);

	public CartesianGraphComponentManager(IGraphComponentManagerTarget parent)
		: this(parent, new PlotCollection(), new AxisCollection())
	{
	}

	public CartesianGraphComponentManager(IGraphComponentManagerTarget parent, PlotCollection plots, AxisCollection axes, bool registerAxes = true)
		: base(parent, (NotifyingCollection<Plot>)plots, (NotifyingCollection<ICartesianAxis>)axes, registerAxes)
	{
		plots.CollectionChanging += OnPlotsCollectionChanging;
	}

	protected override Plot CreatePlot(int plotIndex, string label)
	{
		return new Plot(label);
	}

	protected override ICartesianAxis CreateAxis(Orientation orientation)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		string label = string.Concat(orientation, " Axis");
		Axis<double> axis = new Axis<double>(label, orientation);
		axis.LabelVisibility = (Visibility)1;
		return axis;
	}

	protected override Orientation? GetScaleOrientation(IScaleObserver scaleObserver)
	{
		CartesianScaleObserver cartesianScaleObserver = scaleObserver.AssertType<CartesianScaleObserver>(new string[0]);
		return cartesianScaleObserver.ActualOrientation;
	}

	protected override PlotObserverBase<Plot> CreateDefaultPlotObserver(PlotObserverCollection allPlots)
	{
		return new RenderablePlotObserver<Plot>(Parent, allPlots, CartesianPlotObserver.DefaultPlotProperties);
	}

	protected override void UpdatePlotObserver(Plot plot, ref PlotObserverBase<Plot> plotObserver)
	{
		if (plotObserver == null)
		{
			plotObserver = new CartesianPlotObserver(Parent, plot);
		}
		else
		{
			plotObserver.AssertType<CartesianPlotObserver>(new string[0]).UpdatePlot(plot);
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	protected override void UpdateScaleObserver(IScale scale, ref IScaleObserver scaleObserver, out IScale oldScale)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		CartesianScaleObserver cartesianScaleObserver = scaleObserver.AssertTypeOrNull<CartesianScaleObserver>(new string[0]);
		if (cartesianScaleObserver == null)
		{
			oldScale = null;
			cartesianScaleObserver = new CartesianScaleObserver(Parent, scale);
		}
		else
		{
			oldScale = cartesianScaleObserver.Scale;
			cartesianScaleObserver.AssertType<CartesianScaleObserver>(new string[0]).UpdateScale(scale);
		}
		if (scale is ICartesianAxis scale2)
		{
			cartesianScaleObserver.ActualOrientation = CalculateActualOrientation(scale2);
		}
		scaleObserver = cartesianScaleObserver;
	}

	protected override void UpdatePlotScales(PlotObserverBase<Plot> plotObserver, IScaleObserver[] scaleObservers)
	{
		plotObserver.AssertType<CartesianPlotObserver>(new string[0]).UpdateScales(scaleObservers);
	}

	protected override IEnumerable<IScale> GetReferencedScales(PlotObserverBase<Plot> plotObserver)
	{
		Plot plot = plotObserver.Plot;
		ICartesianAxis horizontalScale = plot.HorizontalScale;
		if (horizontalScale != null)
		{
			yield return horizontalScale;
		}
		ICartesianAxis verticalScale = plot.VerticalScale;
		if (verticalScale != null)
		{
			yield return verticalScale;
		}
	}

	protected override ChangeKind GetPlotChangeKind(PlotObserverBase<Plot> plotObserver, ObservedChangeEventArgs e)
	{
		ChangeKind result;
		if (e.Source == ObservedChangeSource.ComponentProperty && ("HorizontalScale".OrdinalEqual(e.MemberName) || "VerticalScale".OrdinalEqual(e.MemberName)))
		{
			result = ChangeKind.Data;
			RecalculateActualOrientation();
		}
		else
		{
			result = base.GetPlotChangeKind(plotObserver, e);
		}
		return result;
	}

	protected override ChangeKind GetScaleChangeKind(IScaleObserver scaleObserver, ObservedChangeEventArgs e)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		ChangeKind result;
		if (e.Source != ObservedChangeSource.ComponentProperty || !"Orientation".OrdinalEqual(e.MemberName))
		{
			result = ((e.Source != ObservedChangeSource.ObserverProperty || !"ActualOrientation".OrdinalEqual(e.MemberName)) ? base.GetScaleChangeKind(scaleObserver, e) : ChangeKind.VisualAndData);
		}
		else
		{
			result = ChangeKind.None;
			CartesianScaleObserver cartesianScaleObserver = scaleObserver.AssertType<CartesianScaleObserver>(new string[0]);
			ICartesianAxis scale = cartesianScaleObserver.Scale.AssertType<ICartesianAxis>(new string[0]);
			Orientation value = CalculateActualOrientation(scale);
			cartesianScaleObserver.ActualOrientation = value;
		}
		return result;
	}

	private void OnPlotsCollectionChanging(object sender, NotifyCollectionChangingEventArgs e)
	{
		e.AddChangeCompleteCallback(RecalculateActualOrientation);
	}

	private void RecalculateActualOrientation()
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<CartesianScaleObserver, UsageOrientation> dictionary = new Dictionary<CartesianScaleObserver, UsageOrientation>();
		foreach (CartesianScaleObserver allScale in AllScales)
		{
			if (Proxy.TryUnwrapTo<ICartesianAxis>(allScale, out var result))
			{
				UsageOrientation value = CalculateUsageOrientation(result);
				dictionary.Add(allScale, value);
			}
		}
		foreach (KeyValuePair<CartesianScaleObserver, UsageOrientation> item in dictionary)
		{
			CartesianScaleObserver key = item.Key;
			ICartesianAxis scale = key.Scale.AssertType<ICartesianAxis>(new string[0]);
			Orientation actualOrientation = GetActualOrientation(scale, item.Value);
			key.ActualOrientation = actualOrientation;
		}
	}

	private UsageOrientation CalculateUsageOrientation(ICartesianAxis scale)
	{
		PlotCollection cartesianPlots = CartesianPlots;
		UsageOrientation usageOrientation = UsageOrientation.None;
		int num = 0;
		while (usageOrientation != UsageOrientation.HorizontalAndVertical && num < cartesianPlots.Count)
		{
			Plot plot = cartesianPlots[num];
			if (object.ReferenceEquals(plot.HorizontalScale, scale))
			{
				usageOrientation |= UsageOrientation.Horizontal;
			}
			if (object.ReferenceEquals(plot.VerticalScale, scale))
			{
				usageOrientation |= UsageOrientation.Vertical;
			}
			num++;
		}
		return usageOrientation;
	}

	private static Orientation GetActualOrientation(ICartesianAxis scale, UsageOrientation usageOrientation)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		return usageOrientation switch
		{
			UsageOrientation.Horizontal => (Orientation)1, 
			UsageOrientation.Vertical => (Orientation)0, 
			_ => scale.Orientation, 
		};
	}

	private Orientation CalculateActualOrientation(ICartesianAxis scale)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UsageOrientation usageOrientation = CalculateUsageOrientation(scale);
		return GetActualOrientation(scale, usageOrientation);
	}
}
