using System;
using System.Numerics;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics;

public static class SpecialFunctions
{
	private const int Gamma_n = 10;

	private const double Gamma_r = 10.900511;

	private const int FactorialMaxArgument = 170;

	private static readonly double[] Gamma_dk;

	private static double[] factorialCache;

	public static double Erf(double x)
	{
		if (x == 0.0)
		{
			return 0.0;
		}
		if (double.IsPositiveInfinity(x))
		{
			return 1.0;
		}
		if (double.IsNegativeInfinity(x))
		{
			return -1.0;
		}
		if (double.IsNaN(x))
		{
			return double.NaN;
		}
		return ErfImp(x, invert: false);
	}

	public static double Erfc(double x)
	{
		if (x == 0.0)
		{
			return 1.0;
		}
		if (double.IsPositiveInfinity(x))
		{
			return 0.0;
		}
		if (double.IsNegativeInfinity(x))
		{
			return 2.0;
		}
		if (double.IsNaN(x))
		{
			return double.NaN;
		}
		return ErfImp(x, invert: true);
	}

	public static double ErfInv(double z)
	{
		if (z == 0.0)
		{
			return 0.0;
		}
		if (z >= 1.0)
		{
			return double.PositiveInfinity;
		}
		if (z <= -1.0)
		{
			return double.NegativeInfinity;
		}
		double num;
		double q;
		double s;
		if (z < 0.0)
		{
			num = 0.0 - z;
			q = 1.0 - num;
			s = -1.0;
		}
		else
		{
			num = z;
			q = 1.0 - z;
			s = 1.0;
		}
		return ErfInvImpl(num, q, s);
	}

	private static double ErfImp(double z, bool invert)
	{
		if (z < 0.0)
		{
			if (!invert)
			{
				return 0.0 - ErfImp(0.0 - z, invert);
			}
			if (z < -0.5)
			{
				return 2.0 - ErfImp(0.0 - z, invert);
			}
			return 1.0 + ErfImp(0.0 - z, invert: false);
		}
		double num;
		if (z < 0.5)
		{
			if (z < 1E-10)
			{
				num = z * 1.125 + z * 0.0033791670955125737;
			}
			else
			{
				double[] poly = new double[8] { 0.0033791670955125737, -0.0007369565304816795, -0.3747323373929196, 0.08174424487335873, -0.04210893199365486, 0.007016570951209575, -0.004950912559824351, 0.0008716465990379225 };
				double[] poly2 = new double[8] { 1.0, -0.21808821808792464, 0.4125429727254421, -0.08418911478731067, 0.06553388564002416, -0.012001960445494177, 0.00408165558926174, -0.0006159007215577697 };
				num = z * 1.125 + z * EvaluatePolynomial(poly, z) / EvaluatePolynomial(poly2, z);
			}
		}
		else if (z < 110.0 || (z < 110.0 && invert))
		{
			invert = !invert;
			double num2;
			double num3;
			if (z < 0.75)
			{
				double[] poly3 = new double[6] { -0.03617903907182625, 0.2922518834448827, 0.2814470417976045, 0.12561020886276694, 0.027413502826893053, 0.0025083967216806575 };
				double[] poly4 = new double[6] { 1.0, 1.8545005897903486, 1.4357580303783142, 0.5828276587530365, 0.12481047693294975, 0.011372417654635328 };
				num2 = EvaluatePolynomial(poly3, z - 0.5) / EvaluatePolynomial(poly4, z - 0.5);
				num3 = 0.3440242111682892;
			}
			else if (z < 1.25)
			{
				double[] poly5 = new double[7] { -0.03978768926111369, 0.1531652124678783, 0.19126029560093624, 0.10276327061989304, 0.029637090615738836, 0.004609348678027549, 0.0003076078203486802 };
				double[] poly6 = new double[7] { 1.0, 1.955200729876277, 1.6476231719938486, 0.7682386070221262, 0.20979318593650978, 0.031956931689991336, 0.0021336316089578537 };
				num2 = EvaluatePolynomial(poly5, z - 0.75) / EvaluatePolynomial(poly6, z - 0.75);
				num3 = 0.4199909269809723;
			}
			else if (z < 2.25)
			{
				double[] poly7 = new double[7] { -0.030083856055794972, 0.05385788298444545, 0.07262115416519142, 0.036762846988804936, 0.009646290155725275, 0.0013345348007529107, 7.780875997825043E-05 };
				double[] poly8 = new double[8] { 1.0, 1.7596709814716753, 1.3288357143796112, 0.5525285965087576, 0.13379305694133287, 0.017950964517628076, 0.0010471244001993736, -1.0664038182035734E-08 };
				num2 = EvaluatePolynomial(poly7, z - 1.25) / EvaluatePolynomial(poly8, z - 1.25);
				num3 = 0.48986250162124634;
			}
			else if (z < 3.5)
			{
				double[] poly9 = new double[7] { -0.011790757013722784, 0.01426213209053881, 0.020223443590296084, 0.009306682999904321, 0.00213357802422066, 0.00025022987386460105, 1.2053491221958819E-05 };
				double[] poly10 = new double[7] { 1.0, 1.5037622520362048, 0.9653977862044629, 0.3392652304767967, 0.06897406495415698, 0.007710602624917683, 0.0003714211015310693 };
				num2 = EvaluatePolynomial(poly9, z - 2.25) / EvaluatePolynomial(poly10, z - 2.25);
				num3 = 0.5317370891571045;
			}
			else if (z < 5.25)
			{
				double[] poly11 = new double[7] { -0.005469547955387293, 0.004041902787317071, 0.005496336955316117, 0.002126164726039454, 0.0003949840144950839, 3.655654770644424E-05, 1.3548589710993232E-06 };
				double[] poly12 = new double[8] { 1.0, 1.2101969777363077, 0.6209146682211439, 0.17303843066114277, 0.027655081377343203, 0.0024062597442430973, 8.918118172513365E-05, -4.655288362833827E-12 };
				num2 = EvaluatePolynomial(poly11, z - 3.5) / EvaluatePolynomial(poly12, z - 3.5);
				num3 = 0.5489973425865173;
			}
			else if (z < 8.0)
			{
				double[] poly13 = new double[6] { -0.0027072253590577837, 0.00131875634250294, 0.0011992593326100233, 0.00027849619811344664, 2.6782298821833186E-05, 9.230436723150282E-07 };
				double[] poly14 = new double[7] { 1.0, 0.8146328085431416, 0.26890166585629954, 0.044987721610304114, 0.0038175966332024847, 0.00013157189788859692, 4.048153596757641E-12 };
				num2 = EvaluatePolynomial(poly13, z - 5.25) / EvaluatePolynomial(poly14, z - 5.25);
				num3 = 0.5571740865707397;
			}
			else if (z < 11.5)
			{
				double[] poly15 = new double[6] { -0.001099467206917422, 0.00040642544275042267, 0.0002744994894169007, 4.652937706466594E-05, 3.2095542539576746E-06, 7.782860181450209E-08 };
				double[] poly16 = new double[6] { 1.0, 0.5881737106118461, 0.13936333128940975, 0.016632934041708368, 0.0010002392131023491, 2.4254837521587224E-05 };
				num2 = EvaluatePolynomial(poly15, z - 8.0) / EvaluatePolynomial(poly16, z - 8.0);
				num3 = 0.5609807968139648;
			}
			else if (z < 17.0)
			{
				double[] poly17 = new double[5] { -0.0005690799360109496, 0.00016949854037376225, 5.184723545811009E-05, 3.8281931223192885E-06, 8.249899312818944E-08 };
				double[] poly18 = new double[6] { 1.0, 0.33963725005113937, 0.04347264787031066, 0.002485493352246371, 5.356333053371529E-05, -1.1749094440545958E-13 };
				num2 = EvaluatePolynomial(poly17, z - 11.5) / EvaluatePolynomial(poly18, z - 11.5);
				num3 = 0.5626493692398071;
			}
			else if (z < 24.0)
			{
				double[] poly19 = new double[5] { -0.00024131359948399134, 5.742249752025015E-05, 1.1599896292738377E-05, 5.817621344025938E-07, 8.539715550856736E-09 };
				double[] poly20 = new double[5] { 1.0, 0.23304413829968784, 0.02041869405464403, 0.0007971856475643983, 1.1701928167017232E-05 };
				num2 = EvaluatePolynomial(poly19, z - 17.0) / EvaluatePolynomial(poly20, z - 17.0);
				num3 = 0.5634598135948181;
			}
			else if (z < 38.0)
			{
				double[] poly21 = new double[5] { -0.00014667469927776036, 1.6266655211228053E-05, 2.6911624850916523E-06, 9.79584479468092E-08, 1.0199464762572346E-09 };
				double[] poly22 = new double[5] { 1.0, 0.16590781294484722, 0.010336171619150588, 0.0002865930263738684, 2.9840157084090034E-06 };
				num2 = EvaluatePolynomial(poly21, z - 24.0) / EvaluatePolynomial(poly22, z - 24.0);
				num3 = 0.5638477802276611;
			}
			else if (z < 60.0)
			{
				double[] poly23 = new double[5] { -5.839057976297718E-05, 4.125103251054962E-06, 4.3179092242025094E-07, 9.933651555900132E-09, 6.534805100201047E-11 };
				double[] poly24 = new double[5] { 1.0, 0.10507708607203992, 0.004142784286754756, 7.263387546445238E-05, 4.778184710473988E-07 };
				num2 = EvaluatePolynomial(poly23, z - 38.0) / EvaluatePolynomial(poly24, z - 38.0);
				num3 = 0.5640528202056885;
			}
			else if (z < 85.0)
			{
				double[] poly25 = new double[4] { -1.9645779760922958E-05, 1.572438876668007E-06, 5.439025111927009E-08, 3.174724923691177E-10 };
				double[] poly26 = new double[5] { 1.0, 0.05280398924095763, 0.0009268760691517533, 5.410117232266303E-06, 5.350938458036424E-16 };
				num2 = EvaluatePolynomial(poly25, z - 60.0) / EvaluatePolynomial(poly26, z - 60.0);
				num3 = 0.5641309022903442;
			}
			else
			{
				double[] poly27 = new double[4] { -7.892247039787227E-06, 6.22088451660987E-07, 1.457284456768824E-08, 6.037155055427153E-11 };
				double[] poly28 = new double[4] { 1.0, 0.03753288463562937, 0.0004679195359746253, 1.9384703927584565E-06 };
				num2 = EvaluatePolynomial(poly27, z - 85.0) / EvaluatePolynomial(poly28, z - 85.0);
				num3 = 0.5641584396362305;
			}
			double num4 = Math.Exp((0.0 - z) * z) / z;
			num = num4 * num3 + num4 * num2;
		}
		else
		{
			num = 0.0;
			invert = !invert;
		}
		if (invert)
		{
			num = 1.0 - num;
		}
		return num;
	}

	public static double ErfcInv(double z)
	{
		if (z <= 0.0)
		{
			return double.PositiveInfinity;
		}
		if (z >= 2.0)
		{
			return double.NegativeInfinity;
		}
		double num;
		double p;
		double s;
		if (z > 1.0)
		{
			num = 2.0 - z;
			p = 1.0 - num;
			s = -1.0;
		}
		else
		{
			p = 1.0 - z;
			num = z;
			s = 1.0;
		}
		return ErfInvImpl(p, num, s);
	}

	private static double ErfInvImpl(double p, double q, double s)
	{
		double num4;
		if (p <= 0.5)
		{
			float num = 0.089131474f;
			double[] poly = new double[8] { -0.0005087819496582806, -0.008368748197417368, 0.03348066254097446, -0.012692614766297404, -0.03656379714117627, 0.02198786811111689, 0.008226878746769157, -0.005387729650712429 };
			double[] poly2 = new double[10] { 1.0, -0.9700050433032906, -1.5657455823417585, 1.5622155839842302, 0.662328840472003, -0.7122890234154284, -0.05273963823400997, 0.07952836873415717, -0.0023339375937419, 0.0008862163904564247 };
			double num2 = p * (p + 10.0);
			double num3 = EvaluatePolynomial(poly, p) / EvaluatePolynomial(poly2, p);
			num4 = num2 * (double)num + num2 * num3;
		}
		else if (q >= 0.25)
		{
			float num5 = 2.2494812f;
			double[] poly3 = new double[9] { -0.20243350835593876, 0.10526468069939171, 8.3705032834312, 17.644729840837403, -18.851064805871424, -44.6382324441787, 17.445385985570866, 21.12946554483405, -3.6719225470772936 };
			double[] poly4 = new double[9] { 1.0, 6.242641248542475, 3.971343795334387, -28.66081804998, -20.14326346804852, 48.560921310873994, 10.826866735546016, -22.643693341313973, 1.7211476576120028 };
			double num6 = Math.Sqrt(-2.0 * Math.Log(q));
			double z = q - 0.25;
			double num7 = EvaluatePolynomial(poly3, z) / EvaluatePolynomial(poly4, z);
			num4 = num6 / ((double)num5 + num7);
		}
		else
		{
			double num8 = Math.Sqrt(0.0 - Math.Log(q));
			if (num8 < 3.0)
			{
				float num9 = 0.80722046f;
				double[] poly5 = new double[11]
				{
					-0.1311027816799519, -0.16379404719331705, 0.11703015634199525, 0.38707973897260434, 0.3377855389120359, 0.14286953440815717, 0.029015791000532906, 0.0021455899538880526, -6.794655751811263E-07, 2.8522533178221704E-08,
					-6.81149956853777E-10
				};
				double[] poly6 = new double[8] { 1.0, 3.4662540724256723, 5.381683457070069, 4.778465929458438, 2.5930192162362027, 0.848854343457902, 0.15226433829533179, 0.011059242293464892 };
				double z2 = num8 - 1.125;
				double num10 = EvaluatePolynomial(poly5, z2) / EvaluatePolynomial(poly6, z2);
				num4 = (double)num9 * num8 + num10 * num8;
			}
			else if (num8 < 6.0)
			{
				float num11 = 0.9399557f;
				double[] poly7 = new double[9] { -0.0350353787183178, -0.0022242652921344794, 0.018557330651423107, 0.009508047013259196, 0.0018712349281955923, 0.00015754461742496055, 4.60469890584318E-06, -2.304047769118826E-10, 2.6633922742578204E-12 };
				double[] poly8 = new double[7] { 1.0, 1.3653349817554064, 0.7620591645536234, 0.22009110576413124, 0.03415891436709477, 0.00263861676657016, 7.646752923027944E-05 };
				double z3 = num8 - 3.0;
				double num12 = EvaluatePolynomial(poly7, z3) / EvaluatePolynomial(poly8, z3);
				num4 = (double)num11 * num8 + num12 * num8;
			}
			else if (num8 < 18.0)
			{
				float num13 = 0.9836283f;
				double[] poly9 = new double[9] { -0.016743100507663373, -0.0011295143874558028, 0.001056288621524929, 0.00020938631748758808, 1.4962478375834237E-05, 4.4969678992770644E-07, 4.625961635228786E-09, -2.811287356288318E-14, 9.905570997331033E-17 };
				double[] poly10 = new double[7] { 1.0, 0.5914293448864175, 0.1381518657490833, 0.016074608709367652, 0.0009640118070051656, 2.7533547476472603E-05, 2.82243172016108E-07 };
				double z4 = num8 - 6.0;
				double num14 = EvaluatePolynomial(poly9, z4) / EvaluatePolynomial(poly10, z4);
				num4 = (double)num13 * num8 + num14 * num8;
			}
			else if (num8 < 44.0)
			{
				float num15 = 0.99714565f;
				double[] poly11 = new double[8] { -0.002497821279189813, -7.79190719229054E-06, 2.5472303741302746E-05, 1.6239777734251093E-06, 3.963410113048012E-08, 4.116328311909442E-10, 1.4559628671867504E-12, -1.1676501239718427E-18 };
				double[] poly12 = new double[7] { 1.0, 0.2071231122144225, 0.01694108381209759, 0.0006905382656226846, 1.4500735981823264E-05, 1.4443775662814415E-07, 5.097612765997785E-10 };
				double z5 = num8 - 18.0;
				double num16 = EvaluatePolynomial(poly11, z5) / EvaluatePolynomial(poly12, z5);
				num4 = (double)num15 * num8 + num16 * num8;
			}
			else
			{
				float num17 = 0.9994135f;
				double[] poly13 = new double[8] { -0.0005390429110190785, -2.8398759004727723E-07, 8.994651148922914E-07, 2.2934585926592085E-08, 2.2556144486350015E-10, 9.478466275030226E-13, 1.3588013010892486E-15, -3.4889039339994887E-22 };
				double[] poly14 = new double[7] { 1.0, 0.08457462340018994, 0.002820929847262647, 4.682929219408942E-05, 3.999688121938621E-07, 1.6180929088790448E-09, 2.315586083102596E-12 };
				double z6 = num8 - 44.0;
				double num18 = EvaluatePolynomial(poly13, z6) / EvaluatePolynomial(poly14, z6);
				num4 = (double)num17 * num8 + num18 * num8;
			}
		}
		return s * num4;
	}

	private static double EvaluatePolynomial(double[] poly, double z)
	{
		int num = poly.Length;
		double num2 = poly[num - 1];
		for (int num3 = num - 2; num3 >= 0; num3--)
		{
			num2 *= z;
			num2 += poly[num3];
		}
		return num2;
	}

	public static double BetaLn(double z, double w)
	{
		if (z <= 0.0)
		{
			throw new ArgumentException(Resources.ArgumentMustBePositive, "z");
		}
		if (w <= 0.0)
		{
			throw new ArgumentException(Resources.ArgumentMustBePositive, "w");
		}
		return GammaLn(z) + GammaLn(w) - GammaLn(z + w);
	}

	public static double Beta(double z, double w)
	{
		return Math.Exp(BetaLn(z, w));
	}

	public static double BetaIncomplete(double a, double b, double x)
	{
		return BetaRegularized(a, b, x) * Beta(a, b);
	}

	public static double BetaRegularized(double a, double b, double x)
	{
		if (a < 0.0)
		{
			throw new ArgumentOutOfRangeException("a", Resources.ArgumentNotNegative);
		}
		if (b < 0.0)
		{
			throw new ArgumentOutOfRangeException("b", Resources.ArgumentNotNegative);
		}
		if (x < 0.0 || x > 1.0)
		{
			throw new ArgumentOutOfRangeException("x", Resources.ArgumentInIntervalXYInclusive);
		}
		double num = ((x == 0.0 || x == 1.0) ? 0.0 : Math.Exp(GammaLn(a + b) - GammaLn(a) - GammaLn(b) + a * Math.Log(x) + b * Math.Log(1.0 - x)));
		bool flag = x >= (a + 1.0) / (a + b + 2.0);
		double doubleMachinePrecision = Precision.DoubleMachinePrecision;
		double num2 = 0.0.Increment() / doubleMachinePrecision;
		if (flag)
		{
			x = 1.0 - x;
			double num3 = a;
			a = b;
			b = num3;
		}
		double num4 = a + b;
		double num5 = a + 1.0;
		double num6 = a - 1.0;
		double num7 = 1.0;
		double num8 = 1.0 - num4 * x / num5;
		if (Math.Abs(num8) < num2)
		{
			num8 = num2;
		}
		num8 = 1.0 / num8;
		double num9 = num8;
		int num10 = 1;
		int num11 = 2;
		while (num10 <= 100)
		{
			double num12 = (double)num10 * (b - (double)num10) * x / ((num6 + (double)num11) * (a + (double)num11));
			num8 = 1.0 + num12 * num8;
			if (Math.Abs(num8) < num2)
			{
				num8 = num2;
			}
			num7 = 1.0 + num12 / num7;
			if (Math.Abs(num7) < num2)
			{
				num7 = num2;
			}
			num8 = 1.0 / num8;
			num9 *= num8 * num7;
			num12 = (0.0 - (a + (double)num10)) * (num4 + (double)num10) * x / ((a + (double)num11) * (num5 + (double)num11));
			num8 = 1.0 + num12 * num8;
			if (Math.Abs(num8) < num2)
			{
				num8 = num2;
			}
			num7 = 1.0 + num12 / num7;
			if (Math.Abs(num7) < num2)
			{
				num7 = num2;
			}
			num8 = 1.0 / num8;
			double num13 = num8 * num7;
			num9 *= num13;
			if (Math.Abs(num13 - 1.0) <= doubleMachinePrecision)
			{
				if (flag)
				{
					return 1.0 - num * num9 / a;
				}
				return num * num9 / a;
			}
			num10++;
			num11 += 2;
		}
		throw new ArgumentException(Resources.ArgumentTooLargeForIterationLimit);
	}

	public static double GammaLn(double z)
	{
		if (z < 0.5)
		{
			double num = Gamma_dk[0];
			for (int i = 1; i <= 10; i++)
			{
				num += Gamma_dk[i] / ((double)i - z);
			}
			return 1.1447298858494002 - Math.Log(Math.Sin(Math.PI * z)) - Math.Log(num) - 0.6207822376352452 - (0.5 - z) * Math.Log((0.5 - z + 10.900511) / Math.E);
		}
		double num2 = Gamma_dk[0];
		for (int j = 1; j <= 10; j++)
		{
			num2 += Gamma_dk[j] / (z + (double)j - 1.0);
		}
		return Math.Log(num2) + 0.6207822376352452 + (z - 0.5) * Math.Log((z - 0.5 + 10.900511) / Math.E);
	}

	public static double Gamma(double z)
	{
		if (z < 0.5)
		{
			double num = Gamma_dk[0];
			for (int i = 1; i <= 10; i++)
			{
				num += Gamma_dk[i] / ((double)i - z);
			}
			return Math.PI / (Math.Sin(Math.PI * z) * num * 1.8603827342052657 * Math.Pow((0.5 - z + 10.900511) / Math.E, 0.5 - z));
		}
		double num2 = Gamma_dk[0];
		for (int j = 1; j <= 10; j++)
		{
			num2 += Gamma_dk[j] / (z + (double)j - 1.0);
		}
		return num2 * 1.8603827342052657 * Math.Pow((z - 0.5 + 10.900511) / Math.E, z - 0.5);
	}

	public static double GammaUpperRegularized(double a, double x)
	{
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		double num5 = 0.0;
		double num6 = 0.0;
		double num7 = 0.0;
		double num8 = 0.0;
		double num9 = 0.0;
		double num10 = 0.0;
		double num11 = 0.0;
		double num12 = 0.0;
		double num13 = 0.0;
		double num14 = 0.0;
		double num15 = 0.0;
		double num16 = 0.0;
		double num17 = 0.0;
		double num18 = 0.0;
		num2 = 1E-15;
		num3 = 4503599627370496.0;
		num4 = 2.220446049250313E-16;
		if ((x <= 0.0) | (a <= 0.0))
		{
			return 1.0;
		}
		if ((x < 1.0) | (x < a))
		{
			return 1.0 - GammaLowerRegularized(a, x);
		}
		num6 = a * Math.Log(x) - x - GammaLn(a);
		if (num6 < -709.782712893384)
		{
			return 0.0;
		}
		num6 = Math.Exp(num6);
		num11 = 1.0 - a;
		num12 = x + num11 + 1.0;
		num7 = 0.0;
		num15 = 1.0;
		num18 = x;
		num14 = x + 1.0;
		num17 = num12 * x;
		num5 = num14 / num17;
		do
		{
			num7++;
			num11++;
			num12 += 2.0;
			num8 = num11 * num7;
			num13 = num14 * num12 - num15 * num8;
			num16 = num17 * num12 - num18 * num8;
			if (num16 != 0.0)
			{
				num9 = num13 / num16;
				num10 = Math.Abs((num5 - num9) / num9);
				num5 = num9;
			}
			else
			{
				num10 = 1.0;
			}
			num15 = num14;
			num14 = num13;
			num18 = num17;
			num17 = num16;
			if (Math.Abs(num13) > num3)
			{
				num15 *= num4;
				num14 *= num4;
				num18 *= num4;
				num17 *= num4;
			}
		}
		while (num10 > num2);
		return num5 * num6;
	}

	public static double GammaUpperIncomplete(double a, double x)
	{
		return GammaUpperRegularized(a, x) * Gamma(a);
	}

	public static double GammaLowerIncomplete(double a, double x)
	{
		return GammaLowerRegularized(a, x) * Gamma(a);
	}

	public static double GammaLowerRegularized(double a, double x)
	{
		if (a < 0.0 || x < 0.0)
		{
			throw new ArgumentOutOfRangeException("a,x", Resources.ArgumentNotNegative);
		}
		if (a.AlmostEqual(0.0))
		{
			if (x.AlmostEqual(0.0))
			{
				return double.NaN;
			}
			return 1.0;
		}
		if (x.AlmostEqual(0.0))
		{
			return 0.0;
		}
		double num = a * Math.Log(x) - x - GammaLn(a);
		if (num < -709.782712893384)
		{
			return 1.0;
		}
		if (x <= 1.0 || x <= a)
		{
			double num2 = a;
			double num3 = 1.0;
			double num4 = 1.0;
			do
			{
				num2++;
				num3 = num3 * x / num2;
				num4 += num3;
			}
			while (num3 / num4 > 1E-15);
			return Math.Exp(num) * num4 / a;
		}
		int num5 = 0;
		double num6 = 1.0 - a;
		double num7 = x + num6 + 1.0;
		double num8 = 1.0;
		double num9 = x;
		double num10 = x + 1.0;
		double num11 = num7 * x;
		double num12 = num10 / num11;
		double num13 = 0.0;
		do
		{
			num5++;
			num6++;
			num7 += 2.0;
			double num14 = num6 * (double)num5;
			double num15 = num10 * num7 - num8 * num14;
			double num16 = num11 * num7 - num9 * num14;
			if (num16 != 0.0)
			{
				double num17 = num15 / num16;
				num13 = Math.Abs((num12 - num17) / num17);
				num12 = num17;
			}
			else
			{
				num13 = 1.0;
			}
			num8 = num10;
			num10 = num15;
			num9 = num11;
			num11 = num16;
			if (Math.Abs(num15) > 4503599627370496.0)
			{
				num8 *= 2.220446049250313E-16;
				num10 *= 2.220446049250313E-16;
				num9 *= 2.220446049250313E-16;
				num11 *= 2.220446049250313E-16;
			}
		}
		while (num13 > 1E-15);
		return 1.0 - Math.Exp(num) * num12;
	}

	private static void InitializeFactorial()
	{
		factorialCache = new double[171];
		factorialCache[0] = 1.0;
		for (int i = 1; i < factorialCache.Length; i++)
		{
			factorialCache[i] = factorialCache[i - 1] * (double)i;
		}
	}

	public static double Factorial(int x)
	{
		if (x < 0)
		{
			throw new ArgumentOutOfRangeException("x", Resources.ArgumentPositive);
		}
		if (x < factorialCache.Length)
		{
			return factorialCache[x];
		}
		return double.PositiveInfinity;
	}

	public static double FactorialLn(int x)
	{
		if (x < 0)
		{
			throw new ArgumentOutOfRangeException("x", Resources.ArgumentPositive);
		}
		if (x <= 1)
		{
			return 0.0;
		}
		if (x < factorialCache.Length)
		{
			return Math.Log(factorialCache[x]);
		}
		return GammaLn((double)x + 1.0);
	}

	public static double Binomial(int n, int k)
	{
		if (k < 0 || n < 0 || k > n)
		{
			return 0.0;
		}
		return Math.Floor(0.5 + Math.Exp(FactorialLn(n) - FactorialLn(k) - FactorialLn(n - k)));
	}

	public static double BinomialLn(int n, int k)
	{
		if (k < 0 || n < 0 || k > n)
		{
			return double.NegativeInfinity;
		}
		return FactorialLn(n) - FactorialLn(k) - FactorialLn(n - k);
	}

	public static double Multinomial(int n, int[] ni)
	{
		if (n < 0)
		{
			throw new ArgumentException(Resources.ArgumentMustBePositive, "n");
		}
		if (ni == null)
		{
			throw new ArgumentNullException("ni");
		}
		int num = 0;
		double num2 = FactorialLn(n);
		for (int i = 0; i < ni.Length; i++)
		{
			if (ni[i] < 0)
			{
				throw new ArgumentException(Resources.ArgumentMustBePositive, "ni[" + i + "]");
			}
			num2 -= FactorialLn(ni[i]);
			num += ni[i];
		}
		if (num != n)
		{
			throw new ArgumentException(Resources.ArgumentParameterSetInvalid, "ni");
		}
		return Math.Floor(0.5 + Math.Exp(num2));
	}

	public static double ExponentialMinusOne(double power)
	{
		double num = Math.Abs(power);
		if (num > 0.1)
		{
			return Math.Exp(power) - 1.0;
		}
		if (num < num.PositiveEpsilonOf())
		{
			return num;
		}
		int k = 0;
		double term = 1.0;
		return Series(() =>
		{
			k++;
			term *= power;
			term /= k;
			return term;
		});
	}

	public static Complex Hypotenuse(Complex a, Complex b)
	{
		if (a.Magnitude > b.Magnitude)
		{
			double num = b.Magnitude / a.Magnitude;
			return a.Magnitude * Math.Sqrt(1.0 + num * num);
		}
		if (b != 0.0)
		{
			double num2 = a.Magnitude / b.Magnitude;
			return b.Magnitude * Math.Sqrt(1.0 + num2 * num2);
		}
		return 0.0;
	}

	public static Complex32 Hypotenuse(Complex32 a, Complex32 b)
	{
		if (a.Magnitude > b.Magnitude)
		{
			float num = b.Magnitude / a.Magnitude;
			return a.Magnitude * (float)Math.Sqrt(1f + num * num);
		}
		if (b != 0f)
		{
			float num2 = a.Magnitude / b.Magnitude;
			return b.Magnitude * (float)Math.Sqrt(1f + num2 * num2);
		}
		return 0f;
	}

	public static double Hypotenuse(double a, double b)
	{
		if (Math.Abs(a) > Math.Abs(b))
		{
			double num = b / a;
			return Math.Abs(a) * Math.Sqrt(1.0 + num * num);
		}
		if (b != 0.0)
		{
			double num2 = a / b;
			return Math.Abs(b) * Math.Sqrt(1.0 + num2 * num2);
		}
		return 0.0;
	}

	public static float Hypotenuse(float a, float b)
	{
		if (Math.Abs(a) > Math.Abs(b))
		{
			float num = b / a;
			return Math.Abs(a) * (float)Math.Sqrt(1f + num * num);
		}
		if ((double)b != 0.0)
		{
			float num2 = a / b;
			return Math.Abs(b) * (float)Math.Sqrt(1f + num2 * num2);
		}
		return 0f;
	}

	private static double Series(Func<double> nextSummand)
	{
		double num = 0.0;
		double num2 = 65536.0;
		double num3 = nextSummand();
		double num4;
		do
		{
			num4 = nextSummand();
			double num5 = num4 - num;
			double num6 = num3 + num5;
			num = num6 - num3;
			num -= num5;
			num3 = num6;
		}
		while (Math.Abs(num3) < Math.Abs(num2 * num4));
		return num3;
	}

	static SpecialFunctions()
	{
		Gamma_dk = new double[11]
		{
			2.4857408913875355E-05, 1.0514237858172197, -3.4568709722201625, 4.512277094668948, -2.9828522532357664, 1.056397115771267, -0.19542877319164587, 0.01709705434044412, -0.0005719261174043057, 4.633994733599057E-06,
			-2.7199490848860772E-09
		};
		InitializeFactorial();
	}

	public static double Harmonic(int t)
	{
		return 0.5772156649015329 + DiGamma((double)t + 1.0);
	}

	public static double GeneralHarmonic(int n, double m)
	{
		double num = 0.0;
		for (int i = 0; i < n; i++)
		{
			num += Math.Pow(i + 1, 0.0 - m);
		}
		return num;
	}

	public static double DiGamma(double x)
	{
		if (double.IsNegativeInfinity(x) || double.IsNaN(x))
		{
			return double.NaN;
		}
		if (x <= 0.0 && Math.Floor(x) == x)
		{
			return double.NegativeInfinity;
		}
		if (x < 0.0)
		{
			return DiGamma(1.0 - x) + Math.PI / Math.Tan(-Math.PI * x);
		}
		if (x <= 1E-06)
		{
			return -0.5772156649015329 - 1.0 / x + 1.6449340668482264 * x;
		}
		double num = 0.0;
		while (x < 12.0)
		{
			num -= 1.0 / x;
			x++;
		}
		if (x >= 12.0)
		{
			double num2 = 1.0 / x;
			num += Math.Log(x) - 0.5 * num2;
			num2 *= num2;
			num -= num2 * (1.0 / 12.0 - num2 * (1.0 / 120.0 - num2 * (1.0 / 252.0 - num2 * (1.0 / 240.0 - num2 * (1.0 / 132.0)))));
		}
		return num;
	}

	public static double DiGammaInv(double p)
	{
		if (double.IsNaN(p))
		{
			return double.NaN;
		}
		if (double.IsNegativeInfinity(p))
		{
			return 0.0;
		}
		if (double.IsPositiveInfinity(p))
		{
			return double.PositiveInfinity;
		}
		double num = Math.Exp(p);
		for (double num2 = 1.0; num2 > 1E-15; num2 /= 2.0)
		{
			num += num2 * (double)Math.Sign(p - DiGamma(num));
		}
		return num;
	}

	public static double Logit(double p)
	{
		if (p < 0.0 || p > 1.0)
		{
			throw new ArgumentOutOfRangeException(Resources.ArgumentBetween0And1);
		}
		return Math.Log(p / (1.0 - p));
	}

	public static double Logistic(double p)
	{
		return 1.0 / (Math.Exp(0.0 - p) + 1.0);
	}
}
