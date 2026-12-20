using System;
using System.Windows.Threading;

namespace NationalInstruments.SourceModel.Shell;

public interface IProvideLinks
{
	bool LinksAvailable { get; }

	Uri HelpLink { get; }

	event EventHandler LinksUpdated;

	void LoadLinks(Dispatcher dispatcher, Action<bool> loadComplete);

	Uri GetLink(string key);
}
