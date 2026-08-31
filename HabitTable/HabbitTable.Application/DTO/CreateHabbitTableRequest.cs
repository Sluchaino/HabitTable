namespace HabbitTable.Application.DTO
{
    public class CreateHabbitTableRequest
    {
        public string Month { get; set; } = null!;
        public List<AddHabitRequest> Habbits { get; set; } = null!;
    }
}
