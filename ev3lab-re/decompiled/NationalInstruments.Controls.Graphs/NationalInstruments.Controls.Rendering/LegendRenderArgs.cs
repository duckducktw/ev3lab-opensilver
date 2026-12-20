using System.Windows;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Rendering;

public class LegendRenderArgs : RenderArgs
{
	private readonly Size _privateBackingFieldForProperty_GlyphSize;

	public Size GlyphSize
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _privateBackingFieldForProperty_GlyphSize;
		}
	}

	public override string ToString()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		return "{0}, GlyphSize={1}".FormatWithCurrentCulture(base.ToString(), GlyphSize);
	}

	public LegendRenderArgs(IRenderTarget renderTarget, Size glyphSize)
		: base(renderTarget)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		glyphSize.GuardParam<Size>("glyphSize").Satisfies(!glyphSize.IsEmpty && glyphSize != default(Size), "Size cannot be empty.", new object[0]);
		_privateBackingFieldForProperty_GlyphSize = glyphSize;
	}
}
