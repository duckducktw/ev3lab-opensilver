using System.Windows;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public interface IRibbonStyleValueEditor
{
	string DataTemplateName { get; }

	object Value { get; set; }

	void Initialize(FrameworkElement f);

	void SetMixed();

	void Cleanup();
}
