using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.PBrick;

[SuppressMessage("Microsoft.Design", "CA1027:MarkEnumsWithFlags", Justification = "Not flags")]
public enum FileCommand
{
	Invalid = 0,
	OpenRead = 1,
	OpenWrite = 2,
	ReadValue = 3,
	WriteValue = 4,
	ReadText = 5,
	WriteText = 6,
	Close = 7,
	LoadImage = 8,
	SaveImage = 9,
	LoadPicture = 10,
	GetPool = 11,
	SetLogSyncTime = 12,
	GetFolders = 13,
	GetLogSyncTime = 14,
	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "SubFolder", Justification = "TODO")]
	GetSubFolderName = 15,
	WriteLog = 16,
	GetImage = 18,
	GetItem = 19,
	GetCacheFiles = 20,
	PutCacheFile = 21,
	GetCacheFile = 22,
	DelCacheFile = 23,
	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "SubFolder", Justification = "TODO")]
	DelSubFolder = 24,
	LoadSound = 25,
	GetCacheName = 26,
	ReadBytes = 28,
	WriteBytes = 29,
	Remove = 30,
	Move = 31
}
