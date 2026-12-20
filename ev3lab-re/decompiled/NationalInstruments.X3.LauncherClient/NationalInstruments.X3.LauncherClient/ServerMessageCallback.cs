using System.Diagnostics.CodeAnalysis;
using NationalInstruments.X3.ServerInterfaces;

namespace NationalInstruments.X3.LauncherClient;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT001:AllTypesAreInNationalInstrumentsNamespace", Justification = "TODO")]
public delegate void ServerMessageCallback(ServerMessage message);
