using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;

internal class CursorOptionsInteractor
{
	private CursorOptions _editor;

	public CursorOptionsInteractor(CursorOptions editor)
	{
		_editor = editor;
	}

	public void SetProperty(XamlElement cursorModel, PropertyIdentifier identifier, object value)
	{
		if (_editor.CursorModel != null)
		{
			cursorModel.SetValueProperty(identifier, value);
		}
	}
}
