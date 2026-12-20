// removed
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;

namespace System.Diagnostics.Contracts;

[CompilerGenerated]
internal static class __ContractsRuntime
{
	[ThreadStatic]
	internal static int insideContractEvaluation;

	[DebuggerNonUserCode]
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
	internal static void Requires<TException>(bool condition, string msg, string conditionTxt) where TException : Exception
	{
		if (condition)
		{
			return;
		}
		string text = ContractHelper.RaiseContractFailedEvent(ContractFailureKind.Precondition, msg, conditionTxt, (Exception)null);
		Exception ex = null;
		ConstructorInfo constructor = typeof(TException).GetConstructor(new Type[2]
		{
			typeof(string),
			typeof(string)
		});
		if ((object)constructor != null)
		{
			ex = ((!(constructor.GetParameters()[0].Name == "paramName")) ? (constructor.Invoke(new object[2] { text, msg }) as Exception) : (constructor.Invoke(new object[2] { msg, text }) as Exception));
		}
		else
		{
			constructor = typeof(TException).GetConstructor(new Type[1] { typeof(string) });
			if ((object)constructor != null)
			{
				ex = constructor.Invoke(new object[1] { text }) as Exception;
			}
		}
		if (ex == null)
		{
			throw new ArgumentException(text, msg);
		}
		throw ex;
	}
}
