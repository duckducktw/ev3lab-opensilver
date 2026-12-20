using System.Windows.Controls;
using NationalInstruments.LabVIEW.VI.Design;

namespace NationalInstruments.X3.X3VI.Design;

public class X3CommentControl : CommentControl
{
	protected override bool ShowFloatingToolBar => false;

	public X3CommentControl()
	{
		base.DefaultStyleKey = typeof(X3CommentControl);
	}
}
