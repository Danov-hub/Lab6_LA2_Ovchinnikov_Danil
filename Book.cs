namespace LB_6
{
    /// <summary>
    /// Класс, представляющий книгу.
    /// </summary>
    public class Book
    {
        /// <summary>
        /// Название книги.
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Автор книги.
        /// </summary>
        public string Author { get; set; }

        /// <summary>
        /// Год издания.
        /// </summary>
        public int Year { get; set; }

        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="Book"/>.
        /// </summary>
        public Book()
        {
            Title = string.Empty;
            Author = string.Empty;
            Year = 0;
        }
    }
}