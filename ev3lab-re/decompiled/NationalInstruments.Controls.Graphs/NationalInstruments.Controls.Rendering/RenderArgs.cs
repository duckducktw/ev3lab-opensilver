using System.Diagnostics.CodeAnalysis;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Rendering;

public class RenderArgs
{
	private readonly IRenderTarget _privateBackingFieldForProperty_RenderTarget;

	private readonly RenderMode _privateBackingFieldForProperty_RenderMode;

	public IRenderTarget RenderTarget => _privateBackingFieldForProperty_RenderTarget;

	public RenderMode RenderMode => _privateBackingFieldForProperty_RenderMode;

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily")]
	public RenderArgs(IRenderTarget renderTarget)
	{
		renderTarget.GuardParam("renderTarget").NotNull().Satisfies(renderTarget is IVectorRenderTarget || renderTarget is IRasterRenderTarget, "RenderTarget must implement either IVectorRenderTarget or IRasterRenderTarget.", new object[0]);
		_privateBackingFieldForProperty_RenderTarget = renderTarget;
		_privateBackingFieldForProperty_RenderMode = ((!(renderTarget is IVectorRenderTarget)) ? RenderMode.Raster : RenderMode.Vector);
	}

	public override string ToString()
	{
		return "{0}: RenderMode={1}".FormatWithCurrentCulture(GetType().Name, RenderMode);
	}
}
