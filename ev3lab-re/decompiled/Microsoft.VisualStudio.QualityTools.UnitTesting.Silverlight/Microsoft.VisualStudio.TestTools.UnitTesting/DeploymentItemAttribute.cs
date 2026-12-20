using System;

namespace Microsoft.VisualStudio.TestTools.UnitTesting;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public sealed class DeploymentItemAttribute : Attribute
{
	public DeploymentItemAttribute(string path)
	{
		throw new NotSupportedException("Not currently supported by the Silverlight test framework, please make sure any deployment assets live alongside the test binary.  Contact JWilcox if you have any questions.");
	}

	public DeploymentItemAttribute(string path, string outputDirectory)
	{
		throw new NotSupportedException("Not currently supported by the Silverlight test framework, please make sure any deployment assets live alongside the test binary.  Contact JWilcox if you have any questions.");
	}
}
