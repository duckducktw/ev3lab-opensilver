using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.Emit;

public static class OpName
{
	public const string Move = "Move";

	public const string Add = "Add";

	public const string Subtract = "Subtract";

	public const string Multiply = "Multiply";

	public const string Divide = "Divide";

	public const string Quotient = "Divide";

	public const string Modulo = "Modulo";

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sqrt", Justification = "TODO")]
	public const string Sqrt = "Sqrt";

	public const string AbsoluteValue = "AbsoluteValue";

	public const string Floor = "Floor";

	public const string Ceiling = "Ceiling";

	public const string Round = "Round";

	public const string RoundDown = "RoundDown";

	public const string RoundUp = "RoundUp";

	public const string Log = "Log";

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Ln", Justification = "TODO")]
	public const string Ln = "Ln";

	public const string Exponent = "Exponent";

	public const string Wait = "WaitMilliseconds";

	public const string And = "And";

	public const string Or = "Or";

	public const string Not = "Not";

	public const string Xor = "Xor";

	public const string Compare = "Compare";

	public const string CompareAndJump = "CompareAndJump";

	public const string TestAndJump = "TestAndJump";

	public const string Jump = "Jump";

	public const string Call = "Call";

	public const string Return = "Return";

	public const string ArrayIndex = "ArrayIndex";

	public const string ArrayInit = "ArrayInit";

	public const string ArrayBuild = "ArrayBuild";

	public const string ArraySize = "ArraySize";

	public const string ArraySubset = "ArraySubset";

	public const string ArrayResize = "ArrayResize";

	public const string ArrayReplaceSubset = "ArrayReplaceSubset";

	public const string ArrayInsertElement = "ArrayInsertElement";

	public const string ArrayConcatenate = "ArrayConcatenate";

	public const string StringSubset = "StringSubset";

	public const string StringConcatenate = "StringConcatenate";

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Num", Justification = "TODO")]
	public const string NumToString = "ToString";

	public const string StringToByteArray = "StringToByteArray";

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Num", Justification = "TODO")]
	public const string StringToNum = "StringToNum";

	public const string CodeEnd = "CodeEnd";

	public const string RxeStop = "RxeStopProgram";

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRF001:ConstFieldsShouldBePascalCased", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "RXE", Justification = "TODO")]
	public const string RXEWait = "Wait";

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Rxe", Justification = "TODO")]
	public const string RxeSysCall = "RxeSysCall";

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Rxe", Justification = "TODO")]
	public const string RxeFinishClumpImmediate = "RxeFinishClumpImmediate";

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Rxe", Justification = "TODO")]
	public const string RxeSetOut = "RxeSetOut";

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Rxe", Justification = "TODO")]
	public const string RxeGetOut = "RxeGetOut";

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Rxe", Justification = "TODO")]
	public const string RxeSetIn = "RxeSetIn";

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Rxe", Justification = "TODO")]
	public const string RxeGetIn = "RxeGetIn";

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Rxe", Justification = "TODO")]
	public const string RxeGetTick = "RxeGetTick";

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Pbr", Justification = "TODO")]
	public const string PbrInputRead = "PbrInputRead";

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Pbr", Justification = "TODO")]
	public const string PbrUIWrite = "PbrUIWrite";

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Pbr", Justification = "TODO")]
	public const string PbrUIFlush = "PbrUIFlush";

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Pbr", Justification = "TODO")]
	public const string PbrOutputPower = "PbrOutput_Power";

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Pbr", Justification = "TODO")]
	public const string PbrTimerWait = "PbrTimerWait";

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Pbr", Justification = "TODO")]
	public const string PbrTimerReady = "PbrTimerReady";

	public const string ObjectTrigger = "ObjectTrigger";

	public const string ObjectWait = "ObjectWait";

	public const string Sine = "Sine";

	public const string Cosine = "Cosine";

	public const string Tangent = "Tangent";

	public const string InverseCosine = "InverseCosine";

	public const string InverseSine = "InverseSine";

	public const string InverseTangent = "InverseTangent";
}
