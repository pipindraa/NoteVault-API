namespace NoteVault.BLL.Constants
{
    public static class ValidationConstants
    {
        public static class Note
        {
            public const int MaxNameLength = 100;
            public const int MaxDescriptionLength = 1000;
        }

        public static class Tag
        {
            public const int MaxNameLength = 50;
        }

        public static class User
        {
            public const int MaxUsernameLength = 50;
            public const int MaxEmailLength = 256;
            public const int MinPasswordLength = 8;
            public const int MaxPasswordLength = 100;
        }

        public static class Pagination
        {
            public const int MinPageNumber = 1;
            public const int MinPageSize = 1;
            public const int MaxPageSize = 100;
        }
    }
}
