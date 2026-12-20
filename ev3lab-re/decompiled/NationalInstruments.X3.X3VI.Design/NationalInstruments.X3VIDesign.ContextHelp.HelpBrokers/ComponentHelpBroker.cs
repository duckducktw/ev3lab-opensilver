using System.ComponentModel.Composition;
using System.Windows;
using NationalInstruments.ContextHelp.HelpBroker;
using NationalInstruments.ContextHelp.HelpContent;
using NationalInstruments.ContextHelp.HelpDataSource;

namespace NationalInstruments.X3VIDesign.ContextHelp.HelpBrokers;

[ConfigurationItems("*.Component")]
[Export(typeof(IHelpBroker))]
[Name("ComponentHelpBroker")]
[DomainId("")]
public class ComponentHelpBroker : DefaultHelpBroker
{
	private string _subHelpId = string.Empty;

	private Point _oldPoint;

	public override void ProcessElement(Point mousePositionWIthinElement)
	{
		_subHelpId = ((object)mousePositionWIthinElement/*cast due to constrained. prefix*/).ToString();
	}

	public override IHelpContent GetAndProcessHelp()
	{
		IHelpDataSource dataSource = GetDataSource(SourceInfo);
		IHelpContent helpContent = dataSource.RetrieveHelpContent(SourceInfo, _subHelpId);
		helpContent.HelpContent = string.Concat(helpContent.HelpContent, " Old point was ", ((object)_oldPoint/*cast due to constrained. prefix*/).ToString());
		return helpContent;
	}

	public override bool IsNewHelpNeeded(Point oldMousePosition, Point newMousePosition)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		if (!oldMousePosition.Equals(newMousePosition))
		{
			_oldPoint = oldMousePosition;
			return true;
		}
		return false;
	}
}
