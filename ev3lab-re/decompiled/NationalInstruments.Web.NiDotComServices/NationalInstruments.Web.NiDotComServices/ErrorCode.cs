namespace NationalInstruments.Web.NiDotComServices;

public enum ErrorCode
{
	None,
	InternalError,
	NotAuthenticated,
	NotAuthorized,
	NoBetaAccess,
	ProjectNotFound,
	FileNotFound,
	CompilationFailed,
	DeployThinClientFailed
}
