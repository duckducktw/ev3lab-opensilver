using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using NationalInstruments.Controls.Converters;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Rendering;

[TypeConverter(typeof(EnumObjectConverter<LineStep>))]
public abstract class LineStep : EnumObject
{
	private sealed class NoneStepImpl : LineStep
	{
		public static readonly NoneStepImpl Instance = new NoneStepImpl();

		public override string Name => "None";

		private NoneStepImpl()
		{
		}

		public override void Render(IRenderTarget target, RelativeDataCollection data, RenderTargetOptions options)
		{
			target.DrawLines(options, data[0], data[1]);
		}
	}

	private sealed class CenteredHorizontalStepImpl : LineStep
	{
		public static readonly CenteredHorizontalStepImpl Instance = new CenteredHorizontalStepImpl();

		public override string Name => "CenteredHorizontalStep";

		private CenteredHorizontalStepImpl()
		{
		}

		public override void Render(IRenderTarget target, RelativeDataCollection data, RenderTargetOptions options)
		{
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			data.GuardValue("data").Satisfies(data.Count > 1, "Data must contain at least two dimensions.", new object[0]);
			List<double> list = new List<double>(data.Size);
			List<double> list2 = new List<double>(data.Size);
			for (int i = 1; i < data.Size; i++)
			{
				double num = data[0][i - 1];
				double num2 = data[1][i - 1];
				double num3 = data[0][i];
				double num4 = data[1][i];
				Point val = new Point((num + num3) / 2.0, num2);
				Point val2 = new Point((num + num3) / 2.0, num4);
				list.Add(num);
				list2.Add(num2);
				list.Add(val.X);
				list2.Add(val.Y);
				list.Add(val2.X);
				list2.Add(val2.Y);
				list.Add(num3);
				list2.Add(num4);
			}
			target.DrawLines(options, list.ToBuffer(), list2.ToBuffer());
		}
	}

	private sealed class CenteredVerticalStepImpl : LineStep
	{
		public static readonly CenteredVerticalStepImpl Instance = new CenteredVerticalStepImpl();

		public override string Name => "CenteredVerticalStep";

		private CenteredVerticalStepImpl()
		{
		}

		public override void Render(IRenderTarget target, RelativeDataCollection data, RenderTargetOptions options)
		{
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			data.GuardValue("data").Satisfies(data.Count > 1, "Data must contain at least two dimensions.", new object[0]);
			List<double> list = new List<double>(data.Size);
			List<double> list2 = new List<double>(data.Size);
			for (int i = 1; i < data.Size; i++)
			{
				double num = data[0][i - 1];
				double num2 = data[1][i - 1];
				double num3 = data[0][i];
				double num4 = data[1][i];
				Point val = new Point(num, (num2 + num4) / 2.0);
				Point val2 = new Point(num3, (num2 + num4) / 2.0);
				list.Add(num);
				list2.Add(num2);
				list.Add(val.X);
				list2.Add(val.Y);
				list.Add(val2.X);
				list2.Add(val2.Y);
				list.Add(num3);
				list2.Add(num4);
			}
			target.DrawLines(options, list.ToBuffer(), list2.ToBuffer());
		}
	}

	private sealed class HorizontalStepImpl : LineStep
	{
		public static readonly HorizontalStepImpl Instance = new HorizontalStepImpl();

		public override string Name => "HorizontalStep";

		private HorizontalStepImpl()
		{
		}

		public override void Render(IRenderTarget target, RelativeDataCollection data, RenderTargetOptions options)
		{
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			data.GuardValue("data").Satisfies(data.Count > 1, "Data must contain at least two dimensions.", new object[0]);
			List<double> list = new List<double>(data.Size);
			List<double> list2 = new List<double>(data.Size);
			for (int i = 1; i < data.Size; i++)
			{
				double item = data[0][i - 1];
				double num = data[1][i - 1];
				double num2 = data[0][i];
				double item2 = data[1][i];
				Point val = new Point(num2, num);
				list.Add(item);
				list2.Add(num);
				list.Add(val.X);
				list2.Add(val.Y);
				list.Add(num2);
				list2.Add(item2);
			}
			target.DrawLines(options, list.ToBuffer(), list2.ToBuffer());
		}
	}

	private sealed class VerticalStepImpl : LineStep
	{
		public static readonly VerticalStepImpl Instance = new VerticalStepImpl();

		public override string Name => "VerticalStep";

		private VerticalStepImpl()
		{
		}

		public override void Render(IRenderTarget target, RelativeDataCollection data, RenderTargetOptions options)
		{
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			data.GuardValue("data").Satisfies(data.Count > 1, "Data must contain at least two dimensions.", new object[0]);
			List<double> list = new List<double>(data.Size);
			List<double> list2 = new List<double>(data.Size);
			for (int i = 1; i < data.Size; i++)
			{
				double num = data[0][i - 1];
				double item = data[1][i - 1];
				double item2 = data[0][i];
				double num2 = data[1][i];
				Point val = new Point(num, num2);
				list.Add(num);
				list2.Add(item);
				list.Add(val.X);
				list2.Add(val.Y);
				list.Add(item2);
				list2.Add(num2);
			}
			target.DrawLines(options, list.ToBuffer(), list2.ToBuffer());
		}
	}

	public static LineStep None => NoneStepImpl.Instance;

	public static LineStep CenteredHorizontalStep => CenteredHorizontalStepImpl.Instance;

	public static LineStep CenteredVerticalStep => CenteredVerticalStepImpl.Instance;

	public static LineStep HorizontalStep => HorizontalStepImpl.Instance;

	public static LineStep VerticalStep => VerticalStepImpl.Instance;

	public sealed override Type UnderlyingType => typeof(LineStep);

	public abstract void Render(IRenderTarget target, RelativeDataCollection data, RenderTargetOptions options);
}
