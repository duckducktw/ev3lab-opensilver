using System.Windows;
using System.Windows.Media;

namespace NationalInstruments.Controls.LabVIEW.Design.ShapeBuilders;

public class FlattenedGeometry
{
	private FlattenedFigure[] _flattenedFigures;

	private PathGeometry _geom;

	public FlattenedGeometry(PathGeometry geom)
	{
		_geom = geom;
		_flattenedFigures = new FlattenedFigure[((PresentationFrameworkCollection<PathFigure>)(object)geom.Figures).Count];
		for (int i = 0; i < _flattenedFigures.Length; i++)
		{
			_flattenedFigures[i] = new FlattenedFigure(((PresentationFrameworkCollection<PathFigure>)(object)geom.Figures)[i]);
		}
	}

	public FlattenedFigure[] GetFlattenedFigures()
	{
		return _flattenedFigures;
	}

	public PathGeometry GetPathGeometry()
	{
		return _geom;
	}
}
