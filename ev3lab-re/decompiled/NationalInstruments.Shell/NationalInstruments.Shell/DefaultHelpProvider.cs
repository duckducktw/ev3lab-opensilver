using System.Windows;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Shell;

public class DefaultHelpProvider : IProvideHelp
{
	public virtual bool IsHelpAvailable => false;

	public virtual string TOCFolder => string.Empty;

	public virtual string TOCFile => string.Empty;

	public virtual string IndexFolder => string.Empty;

	public virtual void ShowTOC(DependencyObject owner)
	{
		_ = IsHelpAvailable;
	}

	public virtual void ShowTopic(DependencyObject owner, string topic)
	{
		_ = IsHelpAvailable;
	}
}
