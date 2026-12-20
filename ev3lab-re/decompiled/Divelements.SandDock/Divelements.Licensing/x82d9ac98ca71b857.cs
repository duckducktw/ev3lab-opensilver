using System;
using System.Globalization;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;

namespace Divelements.Licensing;

internal static class x82d9ac98ca71b857
{
	private static bool x6b820370642e2b08;

	public static bool x08d5ab2a795e82ff => x6b820370642e2b08;

	public static void x8aad3d0d5bf60719(string x8cfc47b44a0cb5e5)
	{
		if (x8cfc47b44a0cb5e5 == null)
		{
			throw new ArgumentNullException("licenseKey");
		}
		x8cfc47b44a0cb5e5 = x8cfc47b44a0cb5e5.Trim();
		string[] array = xdaad446f75692ba9(x8cfc47b44a0cb5e5);
		int x88a704a2b4c0028d = int.Parse(array[0], CultureInfo.InvariantCulture);
		Assembly assembly = typeof(x82d9ac98ca71b857).Assembly;
		string xf865335615dc = x2dc8d3cabb9ab1c3(assembly);
		Version version = xa901efc767c6d5ae(assembly);
		string text = x14c6b07ac5fcff83(xf865335615dc, array[1], version.Major, version.Minor, version.Build, x88a704a2b4c0028d);
		if (array[2] == text)
		{
			x6b820370642e2b08 = true;
			return;
		}
		throw new ArgumentException("The supplied license key is not valid. Check you are using the correct license key for the version of the software installed.", "licenseKey");
	}

	internal static Version xa901efc767c6d5ae(Assembly xd3764619ec304ff0)
	{
		string text = xd3764619ec304ff0.FullName.Split(new char[1] { ',' })[1];
		text = text.Substring(text.IndexOf('=') + 1).Trim();
		return new Version(text);
	}

	private static string[] xdaad446f75692ba9(string xe4115acdf4fbfccc)
	{
		string[] array = new string[3]
		{
			xe4115acdf4fbfccc.Substring(0, xe4115acdf4fbfccc.IndexOf('|')),
			null,
			null
		};
		xe4115acdf4fbfccc = xe4115acdf4fbfccc.Substring(xe4115acdf4fbfccc.IndexOf('|') + 1);
		array[1] = xe4115acdf4fbfccc.Substring(0, xe4115acdf4fbfccc.IndexOf('|'));
		array[2] = xe4115acdf4fbfccc.Substring(xe4115acdf4fbfccc.IndexOf('|') + 1);
		return array;
	}

	private static string x2dc8d3cabb9ab1c3(Assembly xd3764619ec304ff0)
	{
		string result = null;
		AssemblyProductAttribute[] array = (AssemblyProductAttribute[])xd3764619ec304ff0.GetCustomAttributes(typeof(AssemblyProductAttribute), inherit: false);
		if (array.Length != 0)
		{
			result = array[0].Product;
		}
		return result;
	}

	private static string x14c6b07ac5fcff83(string xf865335615dc5536, string xf3ba710f78b0ff99, int x22130e38c16fa3ed, int xee03134c4f66410f, int x00dcda5f2a0377e3, int x88a704a2b4c0028d)
	{
		string s = xf865335615dc5536 + xf3ba710f78b0ff99.ToUpper(CultureInfo.InvariantCulture) + x22130e38c16fa3ed + xee03134c4f66410f + x00dcda5f2a0377e3 + x88a704a2b4c0028d.ToString(CultureInfo.InvariantCulture);
		byte[] inArray;
		using (SHA1Managed sHA1Managed = new SHA1Managed())
		{
			inArray = sHA1Managed.ComputeHash(Encoding.UTF8.GetBytes(s));
		}
		return Convert.ToBase64String(inArray);
	}
}
