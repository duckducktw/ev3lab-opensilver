using System.Diagnostics.CodeAnalysis;
using NationalInstruments.LabVIEW.ExecutionFramework;
using ni.auth.client;

namespace NationalInstruments.LabVIEW.CoreRuntime;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal interface INIAuthSessionOperations
{
	void ClearSession();

	LoginCompletedEventArgs Login(RunContext runContext, string username, string password, bool forceRelogin);

	LogoutCompletedEventArgs Logout(RunContext runContext);
}
