using System;
using System.Diagnostics.Contracts;

namespace ImageTools;

public class ImageFrame : ImageBase
{
	public ImageFrame(ImageFrame other) : base(other)
	{
		__ContractsRuntime.Requires<ArgumentNullException>(other != null, "Other image cannot be null.", "other != null");
		__ContractsRuntime.Requires<ArgumentException>(other.IsFilled, "Other image has not been loaded.", "other.IsFilled");
	}

	public ImageFrame()
	{
	}
}
