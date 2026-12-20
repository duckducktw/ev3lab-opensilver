using System;
using System.Windows.Documents;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.Localization;

namespace NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;

public static class X3SelectionToolExtensions
{
	public static bool X3Insert(this TextSelection selection, TextElement element)
	{
		try
		{
			selection.Insert(element);
		}
		catch (InvalidOperationException)
		{
			MessageDialog.ShowError(MessagesWarningsErrors.RichTextInvalidInsertionError);
			return false;
		}
		return true;
	}
}
