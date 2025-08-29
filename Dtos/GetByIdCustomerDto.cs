namespace NetCoreAI_Project_02_ApiConsumeUI.Dtos
{
    public class GetByIdCustomerDto
    {
        public string? Id { get; set; }   // POST'ta Id göndermeyeceğin için ? yap

        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;

    }
}
