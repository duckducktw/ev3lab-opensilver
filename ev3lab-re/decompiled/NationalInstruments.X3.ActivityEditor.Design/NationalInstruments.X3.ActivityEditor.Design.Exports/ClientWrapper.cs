using System;
using System.ComponentModel.Composition;
using NationalInstruments.GuidedHelpFramework.Model.Interfaces;
using NationalInstruments.X3.ClientInterfaces;

namespace NationalInstruments.X3.ActivityEditor.Design.Exports;

[Export(typeof(IClientWrapper))]
public class ClientWrapper : IClientWrapper
{
	[Import(typeof(IClient))]
	public IClient Client { get; set; }

	public Uri GetUriForWebServer(string path)
	{
		return Client.GetUriForWebserver(path);
	}
}
