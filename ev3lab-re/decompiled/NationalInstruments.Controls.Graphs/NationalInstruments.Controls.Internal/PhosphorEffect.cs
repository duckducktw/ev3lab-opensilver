using System;
using System.Windows.Media;
using NationalInstruments.Controls.Rendering;

namespace NationalInstruments.Controls.Internal;

internal class PhosphorEffect
{
	private const uint PersistantDataStateColor = 30146560u;

	private const uint PersistantDataStateMask = 4294901760u;

	private const uint FirstFrameStateColor = 4177526784u;

	private const uint FirstFrameStateMask = 4278190080u;

	private const uint ColorRampIndexMask = 255u;

	private const int ColorRampLength = 256;

	internal static readonly Color ImmediateColor = ConstructColor(30146560u);

	internal static readonly Color FirstFrameColor = ConstructColor(4177526784u);

	private readonly ColorRamp _phosphorRamp;

	private readonly int[] _colorRamp;

	private DateTime _prevPhosphorUpdate;

	private double _cumulativePhosphorTruncationError;

	private static Range<double> _updateAmountRange = new Range<double>(0.0, 256.0);

	public PhosphorEffect(ColorRamp phosphorRamp)
	{
		_phosphorRamp = phosphorRamp;
		_colorRamp = new int[256];
		_phosphorRamp.GetColorData(_colorRamp);
		PremultiplyColors(_colorRamp);
		_prevPhosphorUpdate = DateTime.Now;
	}

	private static Color ConstructColor(uint colorData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		Color result = default;
		result.A = (byte)((colorData & 0xFF000000u) >> 24);
		result.R = (byte)((colorData & 0xFF0000) >> 16);
		result.G = (byte)((colorData & 0xFF00) >> 8);
		result.B = (byte)(colorData & 0xFF);
		return result;
	}

	internal static Color ConvertToFirstFrameColor(Color color)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		color.A = 249;
		return color;
	}

	private static void PremultiplyColors(int[] colorRamp)
	{
		for (int i = 0; i < colorRamp.Length; i++)
		{
			int num = colorRamp[i];
			int num2 = (int)((num & 0xFF000000u) >> 24);
			int num3 = (num & 0xFF0000) >> 16;
			int num4 = (num & 0xFF00) >> 8;
			int num5 = num & 0xFF;
			colorRamp[i] = (int)(num & 0xFF000000u) + (num3 * num2 / 255 << 16) + (num4 * num2 / 255 << 8) + num5 * num2 / 255;
		}
	}

	public bool ApplyPhosphorToPixels(int[] statePixels, int[] renderBuffer)
	{
		int num = 0;
		if (_phosphorRamp.Duration == 0)
		{
			num = 256;
		}
		else if (_phosphorRamp.DurationKind == DurationKind.Time)
		{
			double totalMilliseconds = (DateTime.Now - _prevPhosphorUpdate).TotalMilliseconds;
			double num2 = _updateAmountRange.Clip(totalMilliseconds / (double)_phosphorRamp.Duration * 256.0 + _cumulativePhosphorTruncationError);
			num = (int)num2;
			_cumulativePhosphorTruncationError = num2 - (double)num;
			_prevPhosphorUpdate = DateTime.Now;
		}
		else if (_phosphorRamp.DurationKind == DurationKind.Frames)
		{
			double num3 = _updateAmountRange.Clip(256.0 / (double)_phosphorRamp.Duration + _cumulativePhosphorTruncationError);
			num = (int)num3;
			_cumulativePhosphorTruncationError = num3 - (double)num;
		}
		return ApplyPhosphorToPixels(statePixels, renderBuffer, _colorRamp, num);
	}

	private static bool ApplyPhosphorToPixels(int[] statePixels, int[] renderBuffer, int[] phosphorRamp, int updateAmount)
	{
		bool result = false;
		int num = statePixels.Length;
		Array.Copy(statePixels, 0, renderBuffer, 0, num);
		for (int i = 0; i < num; i++)
		{
			int num2 = statePixels[i];
			if ((num2 & 0xFFFF0000u) == 30146560)
			{
				result = true;
				renderBuffer[i] = phosphorRamp[(ulong)num2 & 0xFFuL];
				if ((long)((ulong)num2 & 0xFFuL) + (long)updateAmount < 255)
				{
					statePixels[i] = num2 + updateAmount;
				}
				else if (((ulong)num2 & 0xFFuL) == 255)
				{
					statePixels[i] = 0;
				}
				else
				{
					statePixels[i] = 255;
				}
			}
			else if ((num2 & 0xFF000000u) == 4177526784u)
			{
				result = true;
				renderBuffer[i] = num2 | -16777216;
				statePixels[i] = 30146560;
			}
			else if (num2 != 0)
			{
				result = true;
				statePixels[i] = 0;
			}
		}
		return result;
	}

	static PhosphorEffect()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
	}
}
