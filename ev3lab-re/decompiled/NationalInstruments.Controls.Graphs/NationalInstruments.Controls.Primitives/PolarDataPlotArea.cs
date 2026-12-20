using System;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives.Regions;
using NationalInstruments.Controls.Rendering;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

public sealed class PolarDataPlotArea : DataPlotArea, IRenderTargetOwner
{
	private Control _owner;

	public Control Owner => _owner;

	public PolarDataPlotArea(Control owner)
	{
		owner.GuardParam<Control>("owner").NotNull();
		_owner = owner;
	}

	protected override IVectorRenderTarget CreateVectorRenderTarget()
	{
		PolarRenderTarget polarRenderTarget = new PolarRenderTarget(this);
		RegionChildren.Add(polarRenderTarget);
		return polarRenderTarget;
	}

	protected override IRasterRenderTarget CreateRasterRenderTarget()
	{
		throw ExceptionBuilderBase.NotSupported("Raster rendering is not supported by PolarDataPlotArea.");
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

	protected override void ClearRasterRenderTarget(IRasterRenderTarget renderTarget)
	{
		throw ExceptionBuilderBase.NotSupported("Raster rendering is not supported by PolarDataPlotArea.");
	}

	protected override void SetRasterRenderTargetVisibility(IRasterRenderTarget renderTarget, Visibility visibility)
	{
		throw ExceptionBuilderBase.NotSupported("Raster rendering is not supported by PolarDataPlotArea.");
	}

	void IRenderTargetOwner.RedrawTarget(IRenderTarget target)
	{
		for (int i = 0; i < PlotRenderArgsCache.Count; i++)
		{
			if (PlotRenderArgsCache.TryGetValue(i, out var value) && object.ReferenceEquals(target, value.RenderTarget))
			{
				if (!(value.RenderTarget is PolarRenderTarget))
				{
					OnRedrawNeeded(EventArgs.Empty);
					break;
				}
				value.Plot.ActualRenderer.Render(value);
			}
		}
	}
}
