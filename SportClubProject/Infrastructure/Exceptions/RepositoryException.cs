namespace SportClubProject.Infrastructure.Exceptions
{
    public class RepositoryException : Exception
    {
        public RepositoryException() { }
        public RepositoryException(string message) : base(message) { }

    }
}
