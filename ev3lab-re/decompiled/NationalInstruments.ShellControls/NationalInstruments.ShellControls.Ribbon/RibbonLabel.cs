using System.Windows.Controls;
using Divelements.SandRibbon;

namespace NationalInstruments.ShellControls.Ribbon;

public class RibbonLabel : RibbonControl
{
	private TextBlock TextBlock
	{
		get
		{
			object content = ((ContentControl)this).Content;
			return (TextBlock)((content is TextBlock) ? content : null);
		}
	}

	public string Text
	{
		get
		{
			return TextBlock.Text;
		}
		set
		{
			TextBlock.Text = value;
		}
	}

	public RibbonLabel()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		((ContentControl)this).Content = (object)new TextBlock();
	}
}
