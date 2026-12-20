namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public class GridViewModelWrapper
{
	public RowDefinitionsPropertyViewModel RowDefinitions { get; private set; }

	public ColumnDefinitionsPropertyViewModel ColumnDefinitions { get; private set; }

	public GridViewModelWrapper(RowDefinitionsPropertyViewModel rd, ColumnDefinitionsPropertyViewModel cd)
	{
		RowDefinitions = rd;
		ColumnDefinitions = cd;
	}
}
