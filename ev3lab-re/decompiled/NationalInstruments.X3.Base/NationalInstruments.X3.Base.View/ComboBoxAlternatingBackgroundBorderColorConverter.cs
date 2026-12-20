using System.Windows.Controls;
using System.Windows.Media;

namespace NationalInstruments.X3.Base.View;

public class ComboBoxAlternatingBackgroundBorderColorConverter : IndexBasedValueConverter<ComboBox, Border, Brush>
{
	public Brush Alternating { get; set; }

	protected override void SetValue(Border border, int index, int collectionSize)
	{
		border.Background = ((index % 2 == 0) ? Default : Alternating);
	}
}
