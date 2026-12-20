using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Windows.Threading;
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.Web.NiDotComServices;
using NationalInstruments.Web.NiDotComServices.Links;

namespace NationalInstruments.Shell;

public class LinkServiceLinkProvider : IProvideLinks, IPartImportsSatisfiedNotification
{
	private Dictionary<string, Uri> _links;

	private LinkServiceClient _linkClient;

	[Import]
	public ICompositionHost Host { get; set; }

	[Import(AllowDefault = true)]
	public ServiceState ServiceState { get; set; }

	public bool LinksAvailable => _links != null;

	public Uri HelpLink => GetLink("uibuilder-2010-online-help");

	public event EventHandler LinksUpdated;

	public void OnImportsSatisfied()
	{
		_linkClient = new LinkServiceClient(ServiceState);
	}

	public Uri GetLink(string key)
	{
		if (_links != null && _links.ContainsKey(key))
		{
			return _links[key];
		}
		return null;
	}

	protected virtual void OnLinksUpdated(EventArgs args)
	{
		if (LinksUpdated != null)
		{
			Host.Dispatcher.BeginInvoke((Action)(() =>
			{
				LinksUpdated(this, args);
			}));
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "1#", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "1#", Justification = "TODO")]
	public void LoadLinks(Dispatcher dispatcher, Action<bool> onComplete)
	{
		_linkClient.GetLinks("links.xml", dispatcher, (Dictionary<string, Uri> result, Exception error) =>
		{
			if (error == null)
			{
				_links = result;
				OnLinksUpdated(EventArgs.Empty);
			}
			if (onComplete != null)
			{
				onComplete(error == null);
			}
		});
	}
}
