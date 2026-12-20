using System;
using System.Windows;

namespace Divelements.SandRibbon;

public class GroupVariant : DependencyObject
{
	private RibbonGroup xe2c9497bf778cd2b;

	private RibbonGroupVariant xfcc1227758b6239a;

	private int x32e9b596b865a6b6;

	private double xcd609721403a5fec;

	public int Priority
	{
		get
		{
			return x32e9b596b865a6b6;
		}
		set
		{
			if (value < 0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			if (value != x32e9b596b865a6b6)
			{
				x32e9b596b865a6b6 = value;
				if (Group != null)
				{
					((UIElement)Group).InvalidateMeasure();
				}
			}
		}
	}

	public RibbonGroup Group
	{
		get
		{
			return xe2c9497bf778cd2b;
		}
		internal set
		{
			xe2c9497bf778cd2b = value;
			x5fc17a0648998f52 = 0.0;
		}
	}

	public RibbonGroupVariant Variant
	{
		get
		{
			return xfcc1227758b6239a;
		}
		set
		{
			if (value == RibbonGroupVariant.Large)
			{
				throw new ArgumentException("value");
			}
			if (value != xfcc1227758b6239a)
			{
				xfcc1227758b6239a = value;
				if (Group != null)
				{
					((UIElement)Group).InvalidateMeasure();
				}
			}
		}
	}

	internal double x5fc17a0648998f52
	{
		get
		{
			return xcd609721403a5fec;
		}
		set
		{
			xcd609721403a5fec = value;
		}
	}

	static GroupVariant()
	{
	}

	public GroupVariant()
	{
	}

	public GroupVariant(RibbonGroup group, RibbonGroupVariant variant, int priority)
	{
		Group = group;
		Variant = variant;
		Priority = priority;
	}
}
