using System;
using System.Diagnostics.Contracts;
using System.Windows.Media;

namespace ImageTools.Filtering;

public sealed class Sepia : IImageFilter
{
	[ContractVerification(false)]
	public void Apply(ImageBase target, ImageBase source, Rectangle rectangle)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		__ContractsRuntime.Requires<ArgumentNullException>(target != null, "Target image cannot be null.", "target != null");
		__ContractsRuntime.Requires<ArgumentNullException>(source != null, "Source image cannot be null.", "source != null");
		byte b = 0;
		for (int i = rectangle.Y; i < rectangle.Bottom; i++)
		{
			for (int j = rectangle.X; j < rectangle.Right; j++)
			{
				Color value = source[j, i];
				b = (byte)(0.299 * (double)(int)value.R + 0.587 * (double)(int)value.G + 0.114 * (double)(int)value.B);
				value.R = (byte)((b > 206) ? 255u : ((uint)(b + 49)));
				value.G = (byte)((b >= 14) ? ((uint)(b - 14)) : 0u);
				value.B = (byte)((b >= 56) ? ((uint)(b - 56)) : 0u);
				target[j, i] = value;
			}
		}
	}
}
