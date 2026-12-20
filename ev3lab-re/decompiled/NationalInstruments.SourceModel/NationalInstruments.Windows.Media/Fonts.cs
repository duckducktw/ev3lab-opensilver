using System.Collections.Generic;
using System.Windows.Media;

namespace NationalInstruments.Windows.Media;

public static class Fonts
{
	public static ICollection<FontFamily> SystemFontFamilies
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected Obj, but got Unknown
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Expected Obj, but got Unknown
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Expected Obj, but got Unknown
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Expected Obj, but got Unknown
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Expected Obj, but got Unknown
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Expected Obj, but got Unknown
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Expected Obj, but got Unknown
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Expected Obj, but got Unknown
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Expected Obj, but got Unknown
			List<FontFamily> list = new List<FontFamily>();
			list.Add(new FontFamily("Arial"));
			list.Add(new FontFamily("Arial Black"));
			list.Add(new FontFamily("Century Gothic"));
			list.Add(new FontFamily("Comic Sans MS"));
			list.Add(new FontFamily("Courier New"));
			list.Add(new FontFamily("Lucinda Sans Unicode"));
			list.Add(new FontFamily("Times New Roman"));
			list.Add(new FontFamily("Trebuchet MS"));
			list.Add(new FontFamily("Verdana"));
			list.Add(new FontFamily("Portable User Interface"));
			return list;
		}
	}
}
