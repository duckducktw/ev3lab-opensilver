using System;
using System.Diagnostics.Contracts;
using System.Windows.Media;
using ImageTools.Helpers;

namespace ImageTools.Filtering;

public sealed class Contrast : IImageFilter
{
	private int _contrast;

	public Contrast(int contrast)
	{
		__ContractsRuntime.Requires<ArgumentException>(contrast >= -255, "Brightness must be greater than -255.", "contrast >= -255");
		__ContractsRuntime.Requires<ArgumentException>(contrast <= 255, "Brightness must be less than 255.", "contrast <= 255");
		// base._002Ector(); (removed)
		_contrast = contrast;
	}

	[ContractVerification(false)]
	public void Apply(ImageBase target, ImageBase source, Rectangle rectangle)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		__ContractsRuntime.Requires<ArgumentNullException>(target != null, "Target image cannot be null.", "target != null");
		__ContractsRuntime.Requires<ArgumentNullException>(source != null, "Source image cannot be null.", "source != null");
		double num = 0.0;
		double num2 = (100.0 + (double)_contrast) / 100.0;
		for (int i = rectangle.Y; i < rectangle.Bottom; i++)
		{
			for (int j = rectangle.X; j < rectangle.Right; j++)
			{
				Color value = source[j, i];
				num = (double)(int)value.R / 255.0;
				num -= 0.5;
				num *= num2;
				num += 0.5;
				num *= 255.0;
				num = num.RemainBetween(0.0, 255.0);
				value.R = (byte)num;
				num = (double)(int)value.G / 255.0;
				num -= 0.5;
				num *= num2;
				num += 0.5;
				num *= 255.0;
				num = num.RemainBetween(0.0, 255.0);
				value.G = (byte)num;
				num = (double)(int)value.B / 255.0;
				num -= 0.5;
				num *= num2;
				num += 0.5;
				num *= 255.0;
				num = num.RemainBetween(0.0, 255.0);
				value.B = (byte)num;
				target[j, i] = value;
			}
		}
	}
}
