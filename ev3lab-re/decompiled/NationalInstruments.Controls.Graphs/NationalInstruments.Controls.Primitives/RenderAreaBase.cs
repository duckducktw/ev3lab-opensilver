using NationalInstruments.Controls.Primitives.Regions;

namespace NationalInstruments.Controls.Primitives;

public abstract class RenderAreaBase : RegionPanel
{
	private RenderMode _renderMode;

	public RenderMode RenderMode
	{
		get
		{
			return _renderMode;
		}
		set
		{
			if (value != _renderMode)
			{
				RenderMode renderMode = _renderMode;
				_renderMode = value;
				RenderModeChanged(renderMode, value);
			}
		}
	}

	protected RenderAreaBase()
	{
		_renderMode = RenderMode.Vector;
	}

	protected abstract void RenderModeChanged(RenderMode oldMode, RenderMode newMode);
}
