using System.Diagnostics.CodeAnalysis;
using System.Windows;
using Divelements.SandRibbon;

namespace NationalInstruments.ShellControls.Ribbon;

[SuppressMessage("Microsoft.Naming", "CA1724:TypeNamesShouldNotMatchNamespaces", Justification = "TODO")]
public class Ribbon : Divelements.SandRibbon.Ribbon
{
	public new bool IsMinimized
	{
		get
		{
			return base.IsMinimized;
		}
		set
		{
			if (IsMinimized != value)
			{
				ToggleMinimize();
			}
		}
	}

	public Ribbon()
	{
		((FrameworkElement)this).Style = ThemeHelpers.GetThemeStyle(typeof(Divelements.SandRibbon.Ribbon));
	}
}
