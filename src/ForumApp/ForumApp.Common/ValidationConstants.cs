namespace ForumApp.Common
{
    public static class ValidationConstants 
    {
        public static class Discussion
        {
            public const int TitleMinLength = 2;
            public const int TitleMaxLength = 200;

            public const int DescriptionMinLength = 2;
            public const int DescriptionMaxLength = 2000; 
        }

        public static class Comment
        { 
            public const int TextMinLength = 2;
            public const int TextMaxLength = 2000; 
        }
    }
}
