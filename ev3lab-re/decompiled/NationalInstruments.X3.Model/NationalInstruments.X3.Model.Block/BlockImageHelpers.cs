using System.IO;

namespace NationalInstruments.X3.Model.Block;

public static class BlockImageHelpers
{
	public const string PolyGroupPrefix = "PolyGroup";

	public const string NamingSeparator = "_";

	public const string ModePrefix = "Mode";

	public const string CategoryPrefix = "Category";

	public const string PolyCategoryPrefix = "PolyCategory";

	public const string BlockInterfacePrefix = "BlockInterface";

	public const string BlockFamilyPrefix = "BlockFamily";

	public const string MultipleCategorySeparator = "@";

	public const string DiagramSuffix = "Diagram";

	public const string PolyDiagramSuffix = "PolyDiagram";

	public const string PaletteSuffix = "Palette";

	public const string HardwareSuffix = "Hardware";

	public const string MouseOverSuffix = "MouseOver";

	public const string HilightSuffix = "Hilight";

	public const string SelectedSuffix = "Selected";

	public const string UnselectedSuffix = "Unselected";

	public const string LargeSuffix = "2x";

	public const string Extension = ".png";

	public static string ConstructMouseOverImagePath(string normalImagePath)
	{
		return ConstructImageVariantPath(normalImagePath, "MouseOver");
	}

	public static string ConstructHilightImagePath(string normalImagePath)
	{
		return ConstructImageVariantPath(normalImagePath, "Hilight");
	}

	public static string ConstructImageVariantPath(string normalImagePath, string suffixToAdd)
	{
		if (normalImagePath == null)
		{
			return null;
		}
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(normalImagePath);
		string path = fileNameWithoutExtension + "_" + suffixToAdd + Path.GetExtension(normalImagePath);
		return Path.Combine(Path.GetDirectoryName(normalImagePath), path);
	}
}
