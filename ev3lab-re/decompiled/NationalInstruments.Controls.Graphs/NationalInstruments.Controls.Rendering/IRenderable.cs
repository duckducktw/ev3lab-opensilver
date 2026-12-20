using System;

namespace NationalInstruments.Controls.Rendering;

public interface IRenderable
{
	SupportedRenderModes SupportedRenderModes { get; }

	event EventHandler<RenderInvalidatedEventArgs> Invalidated;

	void Render(RenderArgs renderArgs);
}
