using System;
using System.Diagnostics.Contracts;
using System.Windows.Media;
using ImageTools.Helpers;

namespace ImageTools.Filtering;

public sealed class BlendingFilter : IImageFilter
{
	private readonly ImageBase _blendedImage;

	public double? GlobalAlphaFactor { get; set; }

	public BlendingFilter(ImageBase blendedImage)
	{
		__ContractsRuntime.Requires<ArgumentException>(blendedImage != null, "Pased image is not allowed to be null!", "blendedImage != null");
		// base._002Ector(); (removed)
		_blendedImage = blendedImage;
	}

	[ContractVerification(false)]
	public void Apply(ImageBase target, ImageBase source, Rectangle rectangle)
	{
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		__ContractsRuntime.Requires<ArgumentNullException>(target != null, "Target image cannot be null.", "target != null");
		__ContractsRuntime.Requires<ArgumentNullException>(source != null, "Source image cannot be null.", "source != null");
		if (rectangle.Right > _blendedImage.PixelWidth)
		{
			rectangle.Width = _blendedImage.PixelWidth - rectangle.Left;
		}
		if (rectangle.Bottom > _blendedImage.PixelHeight)
		{
			rectangle.Height = _blendedImage.PixelHeight - rectangle.Top;
		}
		for (int i = rectangle.Y; i < rectangle.Bottom; i++)
		{
			for (int j = rectangle.X; j < rectangle.Right; j++)
			{
				Color value = source[j, i];
				Color val = _blendedImage[j, i];
				double num = (GlobalAlphaFactor.HasValue ? GlobalAlphaFactor.Value : ((double)(int)val.A / 255.0));
				double num2 = 1.0 - num;
				int value2 = (int)((double)(int)value.R * num2) + (int)((double)(int)val.R * num);
				int value3 = (int)((double)(int)value.G * num2) + (int)((double)(int)val.G * num);
				int value4 = (int)((double)(int)value.B * num2) + (int)((double)(int)val.B * num);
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
