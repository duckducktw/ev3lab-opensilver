using System.Diagnostics.CodeAnalysis;
using System.Windows.Controls;

namespace NationalInstruments.Controls;

public class NIHyperlink : HyperlinkButton
{
	public NIHyperlink()
	{
		base.DefaultStyleKey = typeof(NIHyperlink);
	}

	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "LabVIEW doesn't want us to throw on navigation errors")]
	protected override void OnClick()
	{
		try
		{
			base.OnClick();
		}
		catch
		{
		}
	}
}
