using System;

namespace Microsoft.Silverlight.Testing.UnitTesting.Metadata;

public interface IExpectedException
{
	Type ExceptionType { get; }

	string Message { get; }
}
