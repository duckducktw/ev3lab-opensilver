using System.Windows.Controls;

namespace Divelements.SandRibbon.Primitives;

internal struct x8920576b27083918
{
	private Orientation _xf65758d54b79fc7a;

	private double _xdcde4add35c2ac43;

	private double _xec7ede9560a5a782;

	public Orientation x2c5926113e101674
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _xf65758d54b79fc7a;
		}
	}

	public double x2db15ca75eb96b9d
	{
		get
		{
			return _xdcde4add35c2ac43;
		}
		set
		{
			_xdcde4add35c2ac43 = value;
		}
	}

	public double xe64f195a74f84154
	{
		get
		{
			return _xec7ede9560a5a782;
		}
		set
		{
			_xec7ede9560a5a782 = value;
		}
	}

	public double xdc1bf80853046136
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Invalid comparison between Unknown and I4
			if ((int)x2c5926113e101674 != 1)
			{
				return xe64f195a74f84154;
			}
			return x2db15ca75eb96b9d;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Invalid comparison between Unknown and I4
			if ((int)x2c5926113e101674 == 1)
			{
				x2db15ca75eb96b9d = value;
			}
			else
			{
				xe64f195a74f84154 = value;
			}
		}
	}

	public double xb0f146032f47c24e
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Invalid comparison between Unknown and I4
			if ((int)x2c5926113e101674 == 1)
			{
				return xe64f195a74f84154;
			}
			return x2db15ca75eb96b9d;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Invalid comparison between Unknown and I4
			if ((int)x2c5926113e101674 != 1)
			{
				x2db15ca75eb96b9d = value;
			}
			else
			{
				xe64f195a74f84154 = value;
			}
		}
	}

	public x8920576b27083918(Orientation orientation)
		: this(orientation, 0.0, 0.0)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
	}

	public x8920576b27083918(Orientation orientation, double width, double height)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		_xf65758d54b79fc7a = orientation;
		_xdcde4add35c2ac43 = 0.0;
		_xec7ede9560a5a782 = 0.0;
		xdc1bf80853046136 = width;
		xb0f146032f47c24e = height;
	}
}
