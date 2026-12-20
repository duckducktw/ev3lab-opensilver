using System;
using System.Windows;
using NationalInstruments.ContextHelp.HelpDataSource;

namespace NationalInstruments.ContextHelp.HelpBroker;

public interface IHelpBroker : IDisposable
{
	HelpSourceInfo SourceInfo { get; set; }

	void GetHelpContentAsync(object elementReference, Point position);

	bool IsNewHelpNeeded(Point oldMousePosition, Point newMousePosition);
}
