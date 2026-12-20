using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.X3.LauncherShared;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT001:AllTypesAreInNationalInstrumentsNamespace", Justification = "TODO")]
public class X3ShortcutKey
{
	public Key Key { get; set; }

	public ModifierKeys Modifiers { get; set; }

	public X3ShortcutKey()
	{
	}

	public X3ShortcutKey(Key key)
		: this(key, ModifierKeys.None)
	{
	}

	public X3ShortcutKey(Key key, ModifierKeys modifiers)
	{
		Key = key;
		Modifiers = modifiers;
	}
}
