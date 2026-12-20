using System;

namespace NationalInstruments.Controls.Rendering;

[Flags]
public enum SupportedRenderModes
{
	None = 0,
	Raster = 1,
	Vector = 2,
	VectorAndRaster = Raster | Vector
}
