namespace Movies.Core.Exceptions
{
    public class NotFoundException : Exception
    {
        public NotFoundException(string message) : base(message) { }

        public NotFoundException(string entity, int id)
            : base($"{entity} with id {id} was not found.") { }
    }
}