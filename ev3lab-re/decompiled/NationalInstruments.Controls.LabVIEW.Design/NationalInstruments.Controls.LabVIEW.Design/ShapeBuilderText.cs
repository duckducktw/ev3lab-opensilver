using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace NationalInstruments.Controls.LabVIEW.Design;

[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
[CompilerGenerated]
[DebuggerNonUserCode]
internal class ShapeBuilderText
{
	private static ResourceManager resourceMan;

	private static CultureInfo resourceCulture;

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static ResourceManager ResourceManager
	{
		get
		{
			if (object.ReferenceEquals(resourceMan, null))
			{
				ResourceManager resourceManager = new ResourceManager("NationalInstruments.Controls.LabVIEW.Design.ShapeBuilderText", typeof(ShapeBuilderText).Assembly);
				resourceMan = resourceManager;
			}
			return resourceMan;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static CultureInfo Culture
	{
		get
		{
			return resourceCulture;
		}
		set
		{
			resourceCulture = value;
		}
	}

	internal static string ArcHelperText => ResourceManager.GetString("ArcHelperText", resourceCulture);

	internal static string BezierHelperText => ResourceManager.GetString("BezierHelperText", resourceCulture);

	internal static string PolyCurveHelperText => ResourceManager.GetString("PolyCurveHelperText", resourceCulture);

	internal static string PolygonHelperText => ResourceManager.GetString("PolygonHelperText", resourceCulture);

	internal static string PolylineHelperText => ResourceManager.GetString("PolylineHelperText", resourceCulture);

	internal ShapeBuilderText()
	{
	}
}
