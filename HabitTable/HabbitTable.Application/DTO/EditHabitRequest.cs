namespace HabbitTable.Application.DTO
{
    public class EditHabitRequest
    {
        public string NameForEdit { get; set; } = null!;
        public AddHabitRequest AddHabitRequest { get; set; } = null!;
    }
}
