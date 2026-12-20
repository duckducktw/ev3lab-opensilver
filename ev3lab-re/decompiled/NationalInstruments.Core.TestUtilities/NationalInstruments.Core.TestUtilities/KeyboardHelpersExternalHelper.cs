using System.Windows.Input;
using NationalInstruments.Core.Platform.Restricted;

namespace NationalInstruments.Core.TestUtilities;

public static class KeyboardHelpersExternalHelper
{
	public static void SetKeyboardModifierKeys(ModifierKeys keys)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		KeyboardHelpers.StubModifierKeys = keys;
	}
}
