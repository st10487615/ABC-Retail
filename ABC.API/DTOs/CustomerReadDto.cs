namespace ABC.API.Dtos
{
    public class CustomerReadDto
    {
        public string Id { get; set; } = "";        // maps from RowKey
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string Email { get; set; } = "";
    }
}
