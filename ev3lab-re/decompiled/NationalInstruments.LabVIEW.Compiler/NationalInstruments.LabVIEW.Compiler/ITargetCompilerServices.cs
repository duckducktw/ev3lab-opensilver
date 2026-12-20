using System;
using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

namespace NationalInstruments.LabVIEW.Compiler;

public interface ITargetCompilerServices : IDisposable
{
	ICompileTarget CompileTarget { get; }

	IDeployTarget DeployTarget { get; }

	IExecutionTarget ExecutionTarget { get; }

	IDebugTarget DebugTarget { get; }
}
