using System;
using System.Reflection;

namespace Microsoft.Silverlight.Testing.Harness;

public class LazyAssemblyMethodInfo : LazyMethodInfo
{
	private Assembly _assembly;

	public LazyAssemblyMethodInfo(Assembly assembly, Type attributeType)
		: base(attributeType)
	{
		_assembly = assembly;
	}

	protected override void Search()
	{
		if (HasSearched || (object)_assembly == null)
		{
			return;
		}
		Type[] exportedTypes = _assembly.GetExportedTypes();
		Type[] array = exportedTypes;
		foreach (Type type in array)
		{
			MethodInfo = ReflectionUtility.GetOneMethodWithAttribute(type, AttributeType);
			if ((object)MethodInfo != null)
			{
				break;
			}
		}
		HasSearched = true;
	}
}
