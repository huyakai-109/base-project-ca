namespace Domain.Messages;

public static class ExampleControllerMsg
{
    public struct Get
    {
        public const string NotFound = "Example.Get.NotFound";
        public const string Exception = "Example.Get.Exception";
    }

    public struct GetList
    {
        public const string InvalidSortColumn = "Example.GetList.InvalidSortColumn";
        public const string Exception = "Example.GetList.Exception";
    }

    public struct Create
    {
        public const string DuplicatedName = "Example.Create.DuplicatedName";
        public const string Exception = "Example.Create.Exception";
    }

    public struct Update
    {
        public const string NotFound = "Example.Update.NotFound";
        public const string DuplicatedName = "Example.Update.DuplicatedName";
        public const string ConcurrencyConflict = "Example.Update.ConcurrencyConflict";
        public const string Exception = "Example.Update.Exception";
    }

    public struct Delete
    {
        public const string NotFound = "Example.Delete.NotFound";
        public const string Exception = "Example.Delete.Exception";
    }

    public struct Upload
    {
        public const string NotFound = "Example.Upload.NotFound";
        public const string Failed = "Example.Upload.Failed";
        public const string Exception = "Example.Upload.Exception";
    }

    public struct Download
    {
        public const string NotFound = "Example.Download.NotFound";
        public const string Exception = "Example.Download.Exception";
    }

    public struct Export
    {
        public const string Exception = "Example.Export.Exception";
    }
}
