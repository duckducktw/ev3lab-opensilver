using System;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives.Regions;
using NationalInstruments.Controls.Rendering;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

public sealed class CartesianInputDataPlotArea : InputDataPlotArea, IRenderTargetOwner
{
	private Control _owner;

	public Control Owner => _owner;

	public CartesianInputDataPlotArea(Control owner)
	{
		owner.GuardParam<Control>("owner").NotNull();
		_owner = owner;
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "Render target is owned by the plot area.")]
	protected override IVectorRenderTarget CreateVectorRenderTarget()
	{
		VectorRenderTarget vectorRenderTarget = new VectorRenderTarget(this);
		RegionChildren.Add(vectorRenderTarget);
		return vectorRenderTarget;
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "Render target is owned by the plot area.")]
	protected override IRasterRenderTarget CreateRasterRenderTarget()
	{
		RasterRenderTarget rasterRenderTarget = new RasterRenderTarget(this);
		RegionChildren.Add(rasterRenderTarget);
		return rasterRenderTarget;
	}

	protected override void RemoveRenderTarget(IRenderTarget renderTarget)
	{
		if (renderTarget is IDeferredRenderTarget deferredRenderTarget)
		{
			deferredRenderTarget.BeginDraw();
			deferredRenderTarget.EndDraw();
		}
		RegionChildren.Remove(renderTarget.AssertType<IRegionChild>(new string[0]));
	}

	protected override void ClearRenderTargets()
	{
		while (RegionChildren.Count > 0)
		{
			RemoveRenderTarget((IRenderTarget)RegionChildren[RegionChildren.Count - 1]);
		}
	}

	protected override void SetRasterRenderTargetVisibility(IRasterRenderTarget renderTarget, Visibility visibility)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		renderTarget.AssertType<RasterRenderTarget>(new string[0]).ImageVisibility = visibility;
	}

	protected override void ClearRasterRenderTarget(IRasterRenderTarget renderTarget)
	{
		RasterRenderTarget rasterRenderTarget = renderTarget.AssertType<RasterRenderTarget>(new string[0]);
		if (!rasterRenderTarget.HasCleared)
		{
			rasterRenderTarget.Clear();
		}
	}

	public void RedrawTarget(IRenderTarget target)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < PlotRenderArgsCache.Count; i++)
		{
			if (PlotRenderArgsCache.TryGetValue(i, out var value) && object.ReferenceEquals(target, value.RenderTarget) && (int)value.Plot.Visibility == 0)
			{
				if (!(value.RenderTarget is VectorRenderTarget))
				{
					OnRedrawNeeded(EventArgs.Empty);
					break;
				}
				RenderTargetHelper.RenderInDrawCycle(value.Plot.ActualRenderer, value);
				OnDataDrawn(target.AssertType<VectorRenderTarget>(new string[0]).Size);
			}
		}
	}
}
