using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.Rxe;

[SuppressMessage("Microsoft.Design", "CA1027", Justification = "These are discrete values, not flags")]
public enum RxeOpCode
{
	Add,
	Subtract,
	Negate,
	Multiply,
	Divide,
	Modulo,
	And,
	Or,
	Xor,
	Not,
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Cmt", Justification = "TODO")]
	Cmt,
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Lsl", Justification = "TODO")]
	Lsl,
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Lsr", Justification = "TODO")]
	Lsr,
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Asl", Justification = "TODO")]
	Asl,
	Asr,
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Rotl", Justification = "TODO")]
	Rotl,
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Rotr", Justification = "TODO")]
	Rotr,
	Compare,
	Test,
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Cmp", Justification = "TODO")]
	CmpSet,
	TestSet,
	Index,
	Replace,
	ArraySize,
	ArrayBuild,
	ArraySubset,
	ArrayInit,
	Move,
	Set,
	Flatten,
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Unflatten", Justification = "TODO")]
	Unflatten,
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Num", Justification = "TODO")]
	NumToString,
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Num", Justification = "TODO")]
	StringToNum,
	StringCat,
	StringSubset,
	StringToByteArray,
	ByteArrayToString,
	Jump,
	BranchCompare,
	BranchTest,
	SystemCall,
	Stop,
	FinishClump,
	FinishClumpImmediate,
	Acquire,
	Release,
	SubroutineCall,
	SubroutineReturn,
	SetIn,
	SetOut,
	GetIn,
	GetOut,
	Wait,
	GetTickCount,
	SquareRoot,
	Absolute
}
