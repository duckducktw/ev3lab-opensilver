using System.Windows;
using System.Windows.Markup;

namespace NationalInstruments.Controls.LabVIEW.Design.Modeling;

[ContentProperty("DataTemplate")]
public abstract class DataTemplateProvider
{
	public DataTemplate DataTemplate { get; set; }
}
