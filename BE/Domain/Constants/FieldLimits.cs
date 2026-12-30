namespace Domain.Constants;

// One place for column lengths: request validation, entity and migration all
// read these, so the layers agree (UI <= API <= database).
public static class FieldLimits
{
    public const int ObjectKey = 500;
    public const int FileName = 255;
    public const int Keyword = 100;

    public struct Example
    {
        public const int Name = 200;
        public const int Description = 2000;
    }
}
