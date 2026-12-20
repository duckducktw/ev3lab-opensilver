using System;
using System.Diagnostics.Contracts;
using System.Windows.Media;

namespace ImageTools.Filtering;

public sealed class Inverter : IImageFilter
{
	[ContractVerification(false)]
	public void Apply(ImageBase target, ImageBase source, Rectangle rectangle)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		__ContractsRuntime.Requires<ArgumentNullException>(target != null, "Target image cannot be null.", "target != null");
		__ContractsRuntime.Requires<ArgumentNullException>(source != null, "Source image cannot be null.", "source != null");
		for (int i = rectangle.Y; i < rectangle.Bottom; i++)
		{
			for (int j = rectangle.X; j < rectangle.Right; j++)
			{
				Color value = source[j, i];
				value.R = (byte)(255 - value.R);
				value.G = (byte)(255 - value.G);
				value.B = (byte)(255 - value.B);
				target[j, i] = value;
			}
		}
	}
}
