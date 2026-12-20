using System.Windows;

namespace NationalInstruments.SourceModel.SilverlightSupport;

public class RectHitTestParameters : HitTestParameters
{
	private Rect _rect;

	public Rect HitRect
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _rect;
		}
	}

	public RectHitTestParameters(Rect rect)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		_rect = rect;
	}
}
