namespace NationalInstruments.Data;

public delegate bool TryTransform<TData, TResult>(TData value, out TResult result);
