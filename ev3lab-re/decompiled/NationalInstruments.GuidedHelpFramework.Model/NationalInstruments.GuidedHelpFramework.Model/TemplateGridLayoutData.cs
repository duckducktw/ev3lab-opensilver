using System.Collections.Generic;

namespace NationalInstruments.GuidedHelpFramework.Model;

public class TemplateGridLayoutData
{
	public List<double> RowHeights { get; private set; }

	public List<double> ColumnWidths { get; private set; }

	public List<LayoutCell> Cells { get; private set; }

	public TemplateGridLayoutData(List<double> rowHeights, List<double> columnWidths, List<LayoutCell> cells)
	{
		RowHeights = rowHeights;
		ColumnWidths = columnWidths;
		Cells = cells;
	}
}
