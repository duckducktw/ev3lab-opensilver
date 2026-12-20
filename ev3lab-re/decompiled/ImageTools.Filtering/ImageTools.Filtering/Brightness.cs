using System;
using System.Diagnostics.Contracts;
using System.Windows.Media;
using ImageTools.Helpers;

namespace ImageTools.Filtering;

public sealed class Brightness : IImageFilter
{
	private int _brightness;

	public Brightness(int brightness)
	{
		__ContractsRuntime.Requires<ArgumentException>(brightness >= -255, "Brightness must be greater than -255.", "brightness >=-255");
		__ContractsRuntime.Requires<ArgumentException>(brightness <= 255, "Brightness must be less than 255.", "brightness <= 255");
		// base._002Ector(); (removed)
		_brightness = brightness;
	}

	[ContractVerification(false)]
	public void Apply(ImageBase target, ImageBase source, Rectangle rectangle)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		__ContractsRuntime.Requires<ArgumentNullException>(target != null, "Target image cannot be null.", "target != null");
		__ContractsRuntime.Requires<ArgumentNullException>(source != null, "Source image cannot be null.", "source != null");
		for (int i = rectangle.Y; i < rectangle.Bottom; i++)
		{
			for (int j = rectangle.X; j < rectangle.Right; j++)
			{
				Color value = source[j, i];
				int value2 = value.R + _brightness;
				int value3 = value.G + _brightness;
				int value4 = value.B + _brightness;
				value2 = value2.RemainBetween(0, 255);
				value3 = value3.RemainBetween(0, 255);
				value4 = value4.RemainBetween(0, 255);
				value.R = (byte)value2;
				value.G = (byte)value3;
				value.B = (byte)value4;
				target[j, i] = value;
			}
		}
	}
}
