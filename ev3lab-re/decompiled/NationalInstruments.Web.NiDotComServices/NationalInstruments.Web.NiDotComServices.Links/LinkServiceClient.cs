using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Windows.Threading;
using NationalInstruments.Web.NiDotComServices.Base;
using NationalInstruments.Web.NiDotComServices.Endpoints;

namespace NationalInstruments.Web.NiDotComServices.Links;

public class LinkServiceClient
{
	private ILinkService _linkService;

	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private ServiceState _serviceState;

	public LinkServiceClient(ServiceState serviceState)
		: this(serviceState, null, null)
	{
	}

	public LinkServiceClient(ServiceState serviceState, ILinkService linkService, IEndpointService endpointService)
	{
		endpointService = endpointService ?? new HttpEndpointService(serviceState);
		_linkService = linkService ?? new HttpLinkService(serviceState, endpointService);
		_serviceState = serviceState;
	}

	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	public void GetLinks(string feedName, Dispatcher dispatcher, ServiceComplete<Dictionary<string, Uri>> onComplete)
	{
		_linkService.GetLinks(feedName, (ServiceCompletedArgs<FeedXml> args) =>
		{
			Dictionary<string, Uri> dictionary = null;
			if (args.Error == null)
			{
				dictionary = new Dictionary<string, Uri>();
				FeedXml result = args.Result;
				FeedEntryXml[] entries = result.Entries;
				foreach (FeedEntryXml feedEntryXml in entries)
				{
					if (feedEntryXml.Link != null && !string.IsNullOrEmpty(feedEntryXml.Link.Href))
					{
						try
						{
							dictionary.Add(feedEntryXml.Id, new Uri(feedEntryXml.Link.Href, UriKind.Absolute));
						}
						catch (UriFormatException)
						{
						}
					}
				}
			}
			if (onComplete != null)
			{
				if (dispatcher != null)
				{
					dispatcher.BeginInvoke((Delegate)onComplete, new object[2] { dictionary, args.Error });
				}
				else
				{
					onComplete(dictionary, args.Error);
				}
			}
		});
	}
}
