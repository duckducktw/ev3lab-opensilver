using System.Collections.Generic;
using Microsoft.Silverlight.Testing.UnitTesting.Metadata;

namespace Microsoft.Silverlight.Testing.Harness;

public interface IProvideDynamicTestMethods
{
	IEnumerable<ITestMethod> GetDynamicTestMethods();
}
