using System;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.BrickServerShared;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.Communication.SocketClient;
using NationalInstruments.X3.ServerInterfaces;

namespace NationalInstruments.X3.BrickServerClient;

[PartMetadata("ForRootCatalog", null)]
[SuppressMessage("Microsoft.Naming", "CA1724:TypeNamesShouldNotMatchNamespaces", Justification = "TODO")]
[Export(typeof(IBrickServerClient))]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT001:AllTypesAreInNationalInstrumentsNamespace", Justification = "TODO")]
public class BrickServerClient : SocketClientBase, IBrickServerClient, IClientBase, IPartImportsSatisfiedNotification
{
	[Import]
	public ConfigTokens ConfigTokens { get; set; }

	protected override void ProcessServerMessage(ServerMessage message)
	{
		throw new NotImplementedException("BrickServerClient should not be receiving Server Messages");
	}

	public void OnImportsSatisfied()
	{
		Initialize(BrickServerRequest.AllClasses, BrickServerResponse.AllClasses, ServerMessage.AllClasses);
	}
}
