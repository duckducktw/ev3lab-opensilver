using System;
using System.Runtime.CompilerServices;

namespace Divelements.SandDock;

public class WindowMetaData
{
	private DateTime x36addad21d4cd225;

	private double x0c34bafa1bebd8d8 = 225.0;

	private DockSituation x2097366c1b6e436a;

	private DockSituation x86d57ad3fc8ec08d;

	private x129cb2a2bdfd0ab2 xa93c1ee3649251c3;

	private x129cb2a2bdfd0ab2 xd322344ef33dfd34;

	private xd0aa9d0e7d3446c0 x02053c1a8559b85f;

	private Guid xa637547ad85d295d;

	private DockSide xf2998bb098f0c782 = DockSide.Right;

	[CompilerGenerated]
	private xdeadcc9941b6354e[] x5fc35951f0d3c781;

	public DateTime LastFocused
	{
		get
		{
			return x36addad21d4cd225;
		}
		internal set
		{
			x36addad21d4cd225 = value;
		}
	}

	public double DockedContentSize
	{
		get
		{
			return x0c34bafa1bebd8d8;
		}
		set
		{
			x0c34bafa1bebd8d8 = value;
		}
	}

	public DockSituation LastOpenDockSituation
	{
		get
		{
			return x2097366c1b6e436a;
		}
		set
		{
			if (value == DockSituation.None)
			{
				throw new ArgumentException("value");
			}
			x2097366c1b6e436a = value;
		}
	}

	public DockSituation LastFixedDockSituation
	{
		get
		{
			return x86d57ad3fc8ec08d;
		}
		set
		{
			if (value == DockSituation.None || value == DockSituation.Floating)
			{
				throw new ArgumentException("value");
			}
			x86d57ad3fc8ec08d = value;
		}
	}

	internal xd0aa9d0e7d3446c0 xe62a3d24e0fde928 => x02053c1a8559b85f;

	internal x129cb2a2bdfd0ab2 x25e1dbd0e63329bf => xa93c1ee3649251c3;

	internal x129cb2a2bdfd0ab2 xba74b873ae2f845a => xd322344ef33dfd34;

	internal Guid xe54c39cad89808e2
	{
		get
		{
			return xa637547ad85d295d;
		}
		set
		{
			xa637547ad85d295d = value;
		}
	}

	public DockSide LastFixedDockSide
	{
		get
		{
			return xf2998bb098f0c782;
		}
		internal set
		{
			xf2998bb098f0c782 = value;
		}
	}

	internal xdeadcc9941b6354e[] x89d9f6f099893f30
	{
		[CompilerGenerated]
		get
		{
			return x5fc35951f0d3c781;
		}
		[CompilerGenerated]
		set
		{
			x5fc35951f0d3c781 = value;
		}
	}

	internal WindowMetaData()
	{
		x02053c1a8559b85f = new xd0aa9d0e7d3446c0();
		xa93c1ee3649251c3 = new x129cb2a2bdfd0ab2();
		xd322344ef33dfd34 = new x129cb2a2bdfd0ab2();
	}
}
