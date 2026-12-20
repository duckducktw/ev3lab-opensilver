using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Data.Internal;

internal static class HelperExtensions
{
	public static bool Implies(this bool condition, bool implication)
	{
		if (condition)
		{
			return implication;
		}
		return true;
	}

	public static Guard<T> IsValid<T>(this Guard<T> guard) where T : PipelinePort
	{
		T value = guard.Value;
		return guard.Satisfies(value.IsValid, "Port's step has been disposed or port is no longer associated with step.", new object[0]);
	}
}
