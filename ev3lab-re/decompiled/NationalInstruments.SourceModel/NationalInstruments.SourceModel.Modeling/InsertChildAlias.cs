namespace NationalInstruments.SourceModel.Modeling;

public delegate void InsertChildAlias<T>(int childIndex, T child) where T : Element;
