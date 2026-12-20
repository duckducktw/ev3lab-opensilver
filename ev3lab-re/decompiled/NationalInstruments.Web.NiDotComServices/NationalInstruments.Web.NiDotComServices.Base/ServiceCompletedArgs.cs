using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.Web.NiDotComServices.Base;

[SuppressMessage("Microsoft.Naming", "CA1710:IdentifiersShouldHaveCorrectSuffix", Justification = "TODO")]
public class ServiceCompletedArgs<T> : AsyncCompletedEventArgs
{
	public T Result { get; internal set; }

	[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "cancelled", Justification = "TODO")]
	public ServiceCompletedArgs(T result, Exception error, bool cancelled, object userState)
		: base(error, cancelled, userState)
	{
		Result = result;
	}
}
