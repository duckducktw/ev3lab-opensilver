using System.Windows;
using System.Windows.Controls;

namespace NationalInstruments.SourceModel.Modeling;

public interface ITextEditable
{
	bool CanEditText(FrameworkElement source);

	FrameworkElement EditText(FrameworkElement source);

	void CustomizeTextBox(TextBox box);

	string GetText(FrameworkElement source);

	void SetText(FrameworkElement source, string value);

	FrameworkElement EditText(FrameworkElement source, TextEditorNavigation navigate);

	void FinishEdit(FrameworkElement source);
}
