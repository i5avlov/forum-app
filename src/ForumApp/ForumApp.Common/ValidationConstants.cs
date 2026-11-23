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

        public static class Category 
        {
            public const int NameMinLength = 2;
            public const int NameMaxLength = 200;

            public const int DescriptionMinLength = 5; 
            public const int DescriptionMaxLength = 1000; 
        }

        public static class Country
        {
            public const int NameMinLength = 2;
            public const int NameMaxLength = 200; 
        }

        public static class ApplicationUser
        {
            public const int FirstNameMinLength = 2;
            public const int FirstNameMaxLength = 100;

            public const int LastNameMinLength = 2;
            public const int LastNameMaxLength = 150; 
        }
    }
}
