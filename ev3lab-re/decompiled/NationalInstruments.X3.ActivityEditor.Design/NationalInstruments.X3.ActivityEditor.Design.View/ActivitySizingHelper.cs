using System.Windows;

namespace NationalInstruments.X3.ActivityEditor.Design.View;

public class ActivitySizingHelper
{
	public static Thickness OuterBorderThickness
	{
		get
		{
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			return new Thickness(4.0, 4.0, 4.0, 4.0);
		}
	}

	public static Thickness TemplateMargin
	{
		get
		{
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			return new Thickness(22.0, 11.0, 22.0, 22.0);
		}
	}

	public static double SimpleControlSeperatorMargins => 22.0;

	public static double TemplateTitleHeight => 23.0;

	public static double MarginBetweenTextBoxes => 16.0;

	public static double TitleAndMarginHeight => TemplateTitleHeight + MarginBetweenTextBoxes;

	public static double TemplateTitleRightMargin => 150.0;

	public static double SmallHorizontalWidth => 770.0;

	public static double SmallHorizontalHeight => 250.0;

	public static double SmallHorizontalTemplateWidth
	{
		get
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			double smallHorizontalWidth = SmallHorizontalWidth;
			Thickness templateMargin = TemplateMargin;
			double num = smallHorizontalWidth - templateMargin.Left;
			Thickness templateMargin2 = TemplateMargin;
			return num - templateMargin2.Right;
		}
	}

	public static double SmallHorizontalTemplateHeight
	{
		get
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			double smallHorizontalHeight = SmallHorizontalHeight;
			Thickness templateMargin = TemplateMargin;
			double num = smallHorizontalHeight - templateMargin.Top;
			Thickness templateMargin2 = TemplateMargin;
			return num - templateMargin2.Bottom;
		}
	}

	public static double SmallHorizontalTemplateHeightMinusTitle => SmallHorizontalTemplateHeight - TitleAndMarginHeight;

	public static double SmallHorizontalTotalWidth
	{
		get
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			double smallHorizontalWidth = SmallHorizontalWidth;
			Thickness outerBorderThickness = OuterBorderThickness;
			double num = smallHorizontalWidth + outerBorderThickness.Left;
			Thickness outerBorderThickness2 = OuterBorderThickness;
			return num + outerBorderThickness2.Right;
		}
	}

	public static double SmallHorizontalTotalHeight
	{
		get
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			double smallHorizontalHeight = SmallHorizontalHeight;
			Thickness outerBorderThickness = OuterBorderThickness;
			double num = smallHorizontalHeight + outerBorderThickness.Top;
			Thickness outerBorderThickness2 = OuterBorderThickness;
			return num + outerBorderThickness2.Bottom;
		}
	}

	public static double SmallVerticalWidth => 442.0;

	public static double SmallVerticalHeight => 398.0;

	public static double SmallVerticalTemplateWidth
	{
		get
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			double smallVerticalWidth = SmallVerticalWidth;
			Thickness templateMargin = TemplateMargin;
			double num = smallVerticalWidth - templateMargin.Left;
			Thickness templateMargin2 = TemplateMargin;
			return num - templateMargin2.Right;
		}
	}

	public static double SmallVerticalTemplateHeight
	{
		get
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			double smallVerticalHeight = SmallVerticalHeight;
			Thickness templateMargin = TemplateMargin;
			double num = smallVerticalHeight - templateMargin.Top;
			Thickness templateMargin2 = TemplateMargin;
			return num - templateMargin2.Bottom;
		}
	}

	public static double SmallVerticalTemplateHeightMinusTitle => SmallVerticalTemplateHeight - TitleAndMarginHeight;

	public static double SmallVerticalTotalWidth
	{
		get
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			double smallVerticalWidth = SmallVerticalWidth;
			Thickness outerBorderThickness = OuterBorderThickness;
			double num = smallVerticalWidth + outerBorderThickness.Left;
			Thickness outerBorderThickness2 = OuterBorderThickness;
			return num + outerBorderThickness2.Right;
		}
	}

	public static double SmallVerticalTotalHeight
	{
		get
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			double smallVerticalHeight = SmallVerticalHeight;
			Thickness outerBorderThickness = OuterBorderThickness;
			double num = smallVerticalHeight + outerBorderThickness.Top;
			Thickness outerBorderThickness2 = OuterBorderThickness;
			return num + outerBorderThickness2.Bottom;
		}
	}

	public static double LargeWidth => 770.0;

	public static double LargeHeight => 398.0;

	public static double LargeTemplateWidth
	{
		get
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			double largeWidth = LargeWidth;
			Thickness templateMargin = TemplateMargin;
			double num = largeWidth - templateMargin.Left;
			Thickness templateMargin2 = TemplateMargin;
			return num - templateMargin2.Right;
		}
	}

	public static double LargeTemplateHeight
	{
		get
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			double largeHeight = LargeHeight;
			Thickness templateMargin = TemplateMargin;
			double num = largeHeight - templateMargin.Top;
			Thickness templateMargin2 = TemplateMargin;
			return num - templateMargin2.Bottom;
		}
	}

	public static double LargeTemplateHeightMinusTitle => LargeTemplateHeight - TitleAndMarginHeight;

	public static double LargeTotalWidth
	{
		get
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			double largeWidth = LargeWidth;
			Thickness outerBorderThickness = OuterBorderThickness;
			double num = largeWidth + outerBorderThickness.Left;
			Thickness outerBorderThickness2 = OuterBorderThickness;
			return num + outerBorderThickness2.Right;
		}
	}

	public static double LargeTotalHeight
	{
		get
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			double largeHeight = LargeHeight;
			Thickness outerBorderThickness = OuterBorderThickness;
			double num = largeHeight + outerBorderThickness.Top;
			Thickness outerBorderThickness2 = OuterBorderThickness;
			return num + outerBorderThickness2.Bottom;
		}
	}

	public static double SlidePropertiesHeight => 32.64892578125;

	public static double EditModeMaxHeight => LargeTotalHeight + SlidePropertiesHeight + 2.0;
}
