using System;

namespace Divelements.SandDock.Switching;

public class WindowInformation
{
	private ToolWindow x76b3d9d2638e5ecd;

	private DateTime x36addad21d4cd225;

	public ToolWindow Window => x76b3d9d2638e5ecd;

	public DateTime LastFocused => x36addad21d4cd225;

	internal WindowInformation(ToolWindow window)
	{
		x76b3d9d2638e5ecd = window;
		x36addad21d4cd225 = window.Metadata.LastFocused;
	}
}
