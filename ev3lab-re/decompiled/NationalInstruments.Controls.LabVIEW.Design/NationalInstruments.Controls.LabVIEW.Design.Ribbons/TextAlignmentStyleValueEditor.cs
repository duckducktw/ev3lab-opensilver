using System.Collections.Generic;
using System.Windows;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public class TextAlignmentStyleValueEditor : EnumRibbonStyleValueEditor
{
	private static readonly string[] _fieldNames = new string[3] { "Center", "Left", "Right" };

	public TextAlignmentStyleValueEditor(StyleRibbonGroup owner)
		: base(owner, typeof(TextAlignment))
	{
	}

	protected override IEnumerable<string> GetFieldNames()
	{
		return _fieldNames;
	}
}
