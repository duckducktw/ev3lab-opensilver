using System;
using System.ComponentModel;
using System.Windows;
using NationalInstruments.Controls.Converters;
using NationalInstruments.Controls.Primitives;

namespace NationalInstruments.Controls;

[TypeConverter(typeof(EnumObjectConverter<BoundsAlignment>))]
public abstract class BoundsAlignment : EnumObject
{
	private sealed class BottomCenterImpl : BoundsAlignment
	{
		public static readonly BottomCenterImpl Instance = new BottomCenterImpl();

		public override string Name => "BottomCenter";

		private BottomCenterImpl()
		{
		}

		public override Point AdjustPosition(AlignmentArgs args)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			Rect contextBounds = args.ContextBounds;
			double left = contextBounds.Left;
			Rect contextBounds2 = args.ContextBounds;
			double num = left + contextBounds2.Width / 2.0;
			Size itemSize = args.ItemSize;
			double num2 = num - itemSize.Width / 2.0;
			Rect contextBounds3 = args.ContextBounds;
			double top = contextBounds3.Top;
			Rect contextBounds4 = args.ContextBounds;
			double num3 = top + contextBounds4.Height;
			Size itemSize2 = args.ItemSize;
			double num4 = num3 - itemSize2.Height;
			return new Point(num2 + args.XOffset, num4 + args.YOffset);
		}

		public override string ToString()
		{
			return base.ToString();
		}
	}

	private sealed class BottomLeftImpl : BoundsAlignment
	{
		public static readonly BottomLeftImpl Instance = new BottomLeftImpl();

		public override string Name => "BottomLeft";

		private BottomLeftImpl()
		{
		}

		public override Point AdjustPosition(AlignmentArgs args)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			Rect contextBounds = args.ContextBounds;
			double left = contextBounds.Left;
			Rect contextBounds2 = args.ContextBounds;
			double bottom = contextBounds2.Bottom;
			Size itemSize = args.ItemSize;
			double num = bottom - itemSize.Height;
			return new Point(left + args.XOffset, num + args.YOffset);
		}

		public override string ToString()
		{
			return base.ToString();
		}
	}

	private sealed class BottomRightImpl : BoundsAlignment
	{
		public static readonly BottomRightImpl Instance = new BottomRightImpl();

		public override string Name => "BottomRight";

		private BottomRightImpl()
		{
		}

		public override Point AdjustPosition(AlignmentArgs args)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			Rect contextBounds = args.ContextBounds;
			double right = contextBounds.Right;
			Size itemSize = args.ItemSize;
			double num = right - itemSize.Width;
			Rect contextBounds2 = args.ContextBounds;
			double bottom = contextBounds2.Bottom;
			Size itemSize2 = args.ItemSize;
			double num2 = bottom - itemSize2.Height;
			return new Point(num + args.XOffset, num2 + args.YOffset);
		}

		public override string ToString()
		{
			return base.ToString();
		}
	}

	private sealed class MiddleCenterImpl : BoundsAlignment
	{
		public static readonly MiddleCenterImpl Instance = new MiddleCenterImpl();

		public override string Name => "MiddleCenter";

		private MiddleCenterImpl()
		{
		}

		public override Point AdjustPosition(AlignmentArgs args)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			Rect contextBounds = args.ContextBounds;
			double left = contextBounds.Left;
			Rect contextBounds2 = args.ContextBounds;
			double num = left + contextBounds2.Width / 2.0;
			Size itemSize = args.ItemSize;
			double num2 = num - itemSize.Width / 2.0;
			Rect contextBounds3 = args.ContextBounds;
			double top = contextBounds3.Top;
			Rect contextBounds4 = args.ContextBounds;
			double num3 = top + contextBounds4.Height / 2.0;
			Size itemSize2 = args.ItemSize;
			double num4 = num3 - itemSize2.Height / 2.0;
			return new Point(num2 + args.XOffset, num4 + args.YOffset);
		}

		public override string ToString()
		{
			return base.ToString();
		}
	}

	private sealed class MiddleLeftImpl : BoundsAlignment
	{
		public static readonly MiddleLeftImpl Instance = new MiddleLeftImpl();

		public override string Name => "MiddleLeft";

		private MiddleLeftImpl()
		{
		}

		public override Point AdjustPosition(AlignmentArgs args)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			Rect contextBounds = args.ContextBounds;
			double left = contextBounds.Left;
			Rect contextBounds2 = args.ContextBounds;
			double top = contextBounds2.Top;
			Rect contextBounds3 = args.ContextBounds;
			double num = top + contextBounds3.Height / 2.0;
			Size itemSize = args.ItemSize;
			double num2 = num - itemSize.Height / 2.0;
			return new Point(left + args.XOffset, num2 + args.YOffset);
		}

		public override string ToString()
		{
			return base.ToString();
		}
	}

	private sealed class MiddleRightImpl : BoundsAlignment
	{
		public static readonly MiddleRightImpl Instance = new MiddleRightImpl();

		public override string Name => "MiddleRight";

		private MiddleRightImpl()
		{
		}

		public override Point AdjustPosition(AlignmentArgs args)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			Rect contextBounds = args.ContextBounds;
			double width = contextBounds.Width;
			Size itemSize = args.ItemSize;
			double num = width - itemSize.Width;
			Rect contextBounds2 = args.ContextBounds;
			double top = contextBounds2.Top;
			Rect contextBounds3 = args.ContextBounds;
			double num2 = top + contextBounds3.Height / 2.0;
			Size itemSize2 = args.ItemSize;
			double num3 = num2 - itemSize2.Height / 2.0;
			return new Point(num + args.XOffset, num3 + args.YOffset);
		}

		public override string ToString()
		{
			return base.ToString();
		}
	}

	private sealed class TopCenterImpl : BoundsAlignment
	{
		public static readonly TopCenterImpl Instance = new TopCenterImpl();

		public override string Name => "TopCenter";

		private TopCenterImpl()
		{
		}

		public override Point AdjustPosition(AlignmentArgs args)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			Rect contextBounds = args.ContextBounds;
			double left = contextBounds.Left;
			Rect contextBounds2 = args.ContextBounds;
			double num = left + contextBounds2.Width / 2.0;
			Size itemSize = args.ItemSize;
			double num2 = num - itemSize.Width / 2.0;
			Rect contextBounds3 = args.ContextBounds;
			double top = contextBounds3.Top;
			return new Point(num2 + args.XOffset, top + args.YOffset);
		}

		public override string ToString()
		{
			return base.ToString();
		}
	}

	private sealed class TopLeftImpl : BoundsAlignment
	{
		public static readonly TopLeftImpl Instance = new TopLeftImpl();

		public override string Name => "TopLeft";

		private TopLeftImpl()
		{
		}

		public override Point AdjustPosition(AlignmentArgs args)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			Rect contextBounds = args.ContextBounds;
			double num = contextBounds.Left + args.XOffset;
			Rect contextBounds2 = args.ContextBounds;
			return new Point(num, contextBounds2.Top + args.YOffset);
		}

		public override string ToString()
		{
			return base.ToString();
		}
	}

	private sealed class TopRightImpl : BoundsAlignment
	{
		public static readonly TopRightImpl Instance = new TopRightImpl();

		public override string Name => "TopRight";

		private TopRightImpl()
		{
		}

		public override Point AdjustPosition(AlignmentArgs args)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			Rect contextBounds = args.ContextBounds;
			double right = contextBounds.Right;
			Size itemSize = args.ItemSize;
			double num = right - itemSize.Width;
			Rect contextBounds2 = args.ContextBounds;
			double top = contextBounds2.Top;
			return new Point(num + args.XOffset, top + args.YOffset);
		}

		public override string ToString()
		{
			return base.ToString();
		}
	}

	private sealed class NoneImpl : BoundsAlignment
	{
		public static readonly NoneImpl Instance = new NoneImpl();

		public override string Name => "None";

		private NoneImpl()
		{
		}

		public override Point AdjustPosition(AlignmentArgs args)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			Point referencePoint = args.ReferencePoint;
			double num = referencePoint.X + args.XOffset;
			Point referencePoint2 = args.ReferencePoint;
			return new Point(num, referencePoint2.Y + args.YOffset);
		}

		public override string ToString()
		{
			return base.ToString();
		}
	}

	public static BoundsAlignment BottomCenter => BottomCenterImpl.Instance;

	public static BoundsAlignment BottomLeft => BottomLeftImpl.Instance;

	public static BoundsAlignment BottomRight => BottomRightImpl.Instance;

	public static BoundsAlignment MiddleCenter => MiddleCenterImpl.Instance;

	public static BoundsAlignment MiddleLeft => MiddleLeftImpl.Instance;

	public static BoundsAlignment MiddleRight => MiddleRightImpl.Instance;

	public static BoundsAlignment TopCenter => TopCenterImpl.Instance;

	public static BoundsAlignment TopLeft => TopLeftImpl.Instance;

	public static BoundsAlignment TopRight => TopRightImpl.Instance;

	public static BoundsAlignment None => NoneImpl.Instance;

	public sealed override Type UnderlyingType => typeof(BoundsAlignment);

	public abstract Point AdjustPosition(AlignmentArgs args);
}
