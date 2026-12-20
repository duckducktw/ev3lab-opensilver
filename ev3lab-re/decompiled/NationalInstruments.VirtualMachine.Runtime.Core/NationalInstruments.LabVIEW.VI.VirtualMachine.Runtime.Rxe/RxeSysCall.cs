using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.Rxe;

public enum RxeSysCall
{
	FileOpenRead,
	FileOpenWrite,
	FileOpenAppend,
	FileRead,
	FileWrite,
	FileClose,
	FileResolveHandle,
	FileRename,
	FileDelete,
	SoundPlayFile,
	SoundPlayTone,
	SoundGetState,
	SoundSetState,
	DrawText,
	DrawPoint,
	DrawLine,
	DrawCircle,
	DrawRect,
	DrawPicture,
	SetScreenMode,
	ReadButton,
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Comm", Justification = "TODO")]
	CommLSWrite,
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Comm", Justification = "TODO")]
	CommLSRead,
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Comm", Justification = "TODO")]
	CommLSCheckStatus,
	RandomNumber,
	GetStartTick,
	MessageWrite,
	MessageRead,
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Comm", Justification = "TODO")]
	CommBTCheckStatus,
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Comm", Justification = "TODO")]
	CommBTWrite,
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Comm", Justification = "TODO")]
	CommBTRead,
	KeepAlive,
	IOMapRead,
	IOMapWrite,
	ColorSensorRead,
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Comm", Justification = "TODO")]
	CommBTOnOff,
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Comm", Justification = "TODO")]
	CommBTConnection,
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Comm", Justification = "TODO")]
	CommHSWrite,
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Comm", Justification = "TODO")]
	CommHSRead,
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Comm", Justification = "TODO")]
	CommHSCheckStatus,
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sem", Justification = "TODO")]
	ReadSemData,
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sem", Justification = "TODO")]
	WriteSemData,
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Calib", Justification = "TODO")]
	ComputeCalibValue,
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Calib", Justification = "TODO")]
	UpdateCalibCacheInfo,
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Datalog", Justification = "TODO")]
	DatalogWrite,
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Datalog", Justification = "TODO")]
	DatalogGetTimes,
	SetSleepTimeout,
	ListFiles
}
