namespace NationalInstruments.GuidedHelpFramework.Model;

public class LayoutCell
{
	public int Row { get; private set; }

	public int Column { get; private set; }

	public int RowSpan { get; private set; }

	public int ColumnSpan { get; private set; }

	public LayoutCell(int row, int column, int rowSpan, int columnSpan)
	{
		Row = row;
		Column = column;
		RowSpan = rowSpan;
		ColumnSpan = columnSpan;
	}
}
