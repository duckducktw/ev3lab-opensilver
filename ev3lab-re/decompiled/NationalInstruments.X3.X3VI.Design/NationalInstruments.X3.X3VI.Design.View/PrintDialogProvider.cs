using System.ComponentModel.Composition;
using NationalInstruments.X3.Base.View;

namespace NationalInstruments.X3.X3VI.Design.View;

[Export]
public class PrintDialogProvider
{
	public void ShowPrintDialog()
	{
		ToolChildWindow toolChildWindow = new ToolChildWindow();
		PrintDialogChildWindow content = new PrintDialogChildWindow();
		toolChildWindow.ShowAndInitWindow(content);
	}
}
