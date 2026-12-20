using System;

namespace NationalInstruments.GuidedHelpFramework.Model.Interfaces;

public interface IClientWrapper
{
	Uri GetUriForWebServer(string path);
}
