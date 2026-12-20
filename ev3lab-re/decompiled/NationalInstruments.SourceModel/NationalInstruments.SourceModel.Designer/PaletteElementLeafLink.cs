using System.ComponentModel;
using System.Windows;

namespace NationalInstruments.SourceModel.Designer;

public class PaletteElementLeafLink : PaletteElementLeaf
{
	public PaletteElementLeaf Link { get; private set; }

	public override string Display
	{
		get
		{
			return Link.Display;
		}
		set
		{
			Link.Display = value;
		}
	}

	public override string ImagePath
	{
		get
		{
			return Link.ImagePath;
		}
		set
		{
			Link.ImagePath = value;
		}
	}

	public override string ToolTip
	{
		get
		{
			return Link.ToolTip;
		}
		set
		{
			Link.ToolTip = value;
		}
	}

	public override string UniqueId
	{
		get
		{
			return Link.UniqueId;
		}
		internal set
		{
			Link.UniqueId = value;
		}
	}

	public override bool Enabled
	{
		get
		{
			return Link.Enabled;
		}
		set
		{
			Link.Enabled = value;
		}
	}

	public override bool Dirty
	{
		get
		{
			return Link.Dirty;
		}
		internal set
		{
			Link.Dirty = value;
		}
	}

	public override string Summary
	{
		get
		{
			return Link.Summary;
		}
		set
		{
			Link.Summary = value;
		}
	}

	public override UIElement StatusControl
	{
		get
		{
			return Link.StatusControl;
		}
		set
		{
			Link.StatusControl = value;
		}
	}

	public override string Target
	{
		get
		{
			return Link.Target;
		}
		set
		{
			Link.Target = value;
		}
	}

	internal PaletteElementLeafLink(PaletteElementLeaf link)
	{
		Link = link;
		link.PropertyChanged += Link_PropertyChanged;
	}

	private void Link_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		Notify(e.PropertyName);
	}
}
