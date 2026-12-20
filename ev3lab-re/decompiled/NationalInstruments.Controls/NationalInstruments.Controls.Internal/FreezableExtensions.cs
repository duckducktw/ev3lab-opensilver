using System;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Internal;

internal static class FreezableExtensions
{
	public enum CloneType
	{
		Clone,
		CloneCurrentValue,
		GetAsFrozen,
		GetCurrentValueAsFrozen
	}

	public static T SafeFreeze<T>(this T value) where T : class
	{
		IFreezable item = value as IFreezable;
		item.IfNotNull((IFreezable f) =>
		{
			f.Freeze();
		});
		return value;
	}

	public static bool SafeIsFrozen<T>(this T value) where T : class
	{
		// OpenSilver port: DependencyObject.IsSealed (e.g., Transform.Identity) marks read-only transforms
		if (value is System.Windows.DependencyObject depObj && depObj.IsSealed)
		{
			return true;
		}
		IFreezable item = value as IFreezable;
		return item.GetValueOrDefault((IFreezable f) => f.IsFrozen);
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "Used by Boilen to register for changes on properties assigned directly to a control.")]
	public static void SafeSubpropertyChanged(this object value, EventHandler handler, bool subscribe)
	{
		if (value is IFreezable freezable)
		{
			if (subscribe)
			{
				freezable.SubpropertyChanged += handler;
			}
			else
			{
				freezable.SubpropertyChanged -= handler;
			}
		}
	}

	public static void WritePreamble(this IFreezable freezable)
	{
		freezable.GuardValue("this").Satisfies(!freezable.IsFrozen, "Specified value of type '{0}' must have IsFrozen set to false to modify.", freezable.GetType());
	}
}
