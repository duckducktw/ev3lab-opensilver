using System;
using System.Runtime.InteropServices;

namespace Divelements.SandRibbon.Primitives;

internal static class x7d7b3b95228ef6b5
{
	[StructLayout(LayoutKind.Explicit)]
	private struct x0f8af8c08f1e6875
	{
		[FieldOffset(0)]
		internal double x06ee4abd0734eec8;

		[FieldOffset(0)]
		internal ulong x757168ee509d642f;
	}

	public static bool x5ab3b42bd288ad29(this double xbcea506a33cf9111)
	{
		return Math.Abs(xbcea506a33cf9111) < 2.220446049250313E-15;
	}

	public static bool xd2427e1f92046039(this double xbcea506a33cf9111)
	{
		x0f8af8c08f1e6875 x0f8af8c08f1e6876 = new x0f8af8c08f1e6875
		{
			x06ee4abd0734eec8 = xbcea506a33cf9111
		};
		ulong num = x0f8af8c08f1e6876.x757168ee509d642f & 0xFFF0000000000000uL;
		if (num != 9218868437227405312L && num != 18442240474082181120uL)
		{
			return false;
		}
		ulong num2 = x0f8af8c08f1e6876.x757168ee509d642f & 0xFFFFFFFFFFFFFL;
		return num2 != 0;
	}

	public static bool xb2a8ceba4be84fff(double xa447fc54e41dfe06, double xfc2074a859a5db8c)
	{
		if (xa447fc54e41dfe06 > xfc2074a859a5db8c)
		{
			return !x2004000300741cff(xa447fc54e41dfe06, xfc2074a859a5db8c);
		}
		return false;
	}

	public static bool x1811f785cc3930ff(double xa447fc54e41dfe06, double xfc2074a859a5db8c)
	{
		if (!(xa447fc54e41dfe06 < xfc2074a859a5db8c))
		{
			return x2004000300741cff(xa447fc54e41dfe06, xfc2074a859a5db8c);
		}
		return true;
	}

	public static bool x2004000300741cff(double xa447fc54e41dfe06, double xfc2074a859a5db8c)
	{
		if (xa447fc54e41dfe06 == xfc2074a859a5db8c)
		{
			return true;
		}
		double num = (Math.Abs(xa447fc54e41dfe06) + Math.Abs(xfc2074a859a5db8c) + 10.0) * 2.220446049250313E-16;
		double num2 = xa447fc54e41dfe06 - xfc2074a859a5db8c;
		if (0.0 - num < num2)
		{
			return num > num2;
		}
		return false;
	}
}
