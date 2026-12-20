namespace NationalInstruments.LabVIEW.CoreRuntime;

public enum RuntimeErrorCode
{
	NoError = 0,
	ArgumentError = 1,
	FormatInvalidSpecifier = -81,
	FormatTypeMismatch = 81,
	FormatUnknownConversion = 82,
	FormatTooFewSpecifiers = 83,
	FormatTooManySpecifiers = 84,
	FormatScanError = 85,
	BadClassCast = 1448
}
