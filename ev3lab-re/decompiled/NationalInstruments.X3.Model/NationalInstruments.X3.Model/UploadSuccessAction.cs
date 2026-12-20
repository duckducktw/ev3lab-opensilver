namespace NationalInstruments.X3.Model;

public delegate void UploadSuccessAction(bool brickSuccess, bool? fileIOSuccess, byte[] data);
