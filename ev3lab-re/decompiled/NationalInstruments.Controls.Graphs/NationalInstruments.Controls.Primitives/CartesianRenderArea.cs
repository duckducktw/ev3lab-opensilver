using System.Windows.Controls;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Rendering;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

public sealed class CartesianRenderArea : RenderArea, IRenderTargetOwner
{
	private Control _owner;

	public Control Owner => _owner;

	public CartesianRenderArea(Control owner)
	{
		owner.GuardParam<Control>("owner").NotNull();
		_owner = owner;
	}

	public override IRasterRenderTarget CreateRasterRenderTargetArea()
	{
		return new RasterRenderTarget(this);
	}

	public override IVectorRenderTarget CreateVectorRenderTargetArea()
	{
		return new VectorRenderTarget(this);
	}

	public void RedrawTarget(IRenderTarget target)
	{
		int num = RegionChildren.IndexOf(target);
		if (num >= 0)
		{
			RendererCollection[num].AssertType<IRenderable>(new string[0]);
			Redraw(num);
		}
	}
}
