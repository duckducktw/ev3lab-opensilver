using System;
using System.Windows.Input;

namespace NationalInstruments.X3.Plugins.ImageEditor;

public static class ModifierKeysExtensions
{
	public static bool HasAllFlags(this ModifierKeys thisMod, ModifierKeys othermods)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		Array values = Enum.GetValues(typeof(ModifierKeys));
		foreach (object item in values)
		{
			if ((((Enum)thisMod).HasFlag((Enum)(object)(ModifierKeys)item) && !((Enum)othermods).HasFlag((Enum)(object)(ModifierKeys)item)) || (((Enum)othermods).HasFlag((Enum)(object)(ModifierKeys)item) && !((Enum)thisMod).HasFlag((Enum)(object)(ModifierKeys)item)))
			{
				return false;
			}
		}
		return true;
	}
}
