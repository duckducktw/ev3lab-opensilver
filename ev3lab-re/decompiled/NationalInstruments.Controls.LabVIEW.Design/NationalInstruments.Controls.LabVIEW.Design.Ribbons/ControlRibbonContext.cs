using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows.Media;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public abstract class ControlRibbonContext : IContextualRibbonTabGroup
{
	public const string ControlRibbonPostfix = "SelectionContext";

	private ReadOnlyCollection<string> _tabNames = new ReadOnlyCollection<string>(new string[2] { "Configuration", "Design" });

	public double ContextWeight => RibbonContextWeight;

	public abstract string ControlPrefix { get; }

	public virtual ReadOnlyCollection<string> TabNames => _tabNames;

	public virtual double RibbonContextWeight => 0.7;

	public RibbonContextualTabGroup CreateEditingContext()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		return new RibbonContextualTabGroup(ControlPrefix + "SelectionContext", ControlPrefix + " Tools", Color.FromArgb(byte.MaxValue, byte.MaxValue, (byte)233, (byte)115));
	}

	public IEnumerable<RibbonTab> CreateTabs()
	{
		List<RibbonTab> list = new List<RibbonTab>();
		foreach (string tabName in TabNames)
		{
			RibbonTab ribbonTab = new RibbonTab();
			ribbonTab.Text = tabName;
			list.Add(ribbonTab);
		}
		return list;
	}
}
