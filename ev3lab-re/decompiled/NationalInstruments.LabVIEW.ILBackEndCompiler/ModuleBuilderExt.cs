using System.Reflection.Emit;

namespace System.Reflection.Emit;

internal static class ModuleBuilderExt
{
	public static bool IsTransient(this ModuleBuilder builder)
	{
		return false;
	}
}
