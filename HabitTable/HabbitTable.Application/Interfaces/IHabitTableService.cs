using HabbitTable.Application.DTO;

namespace HabbitTable.Application.Interfaces
{
    public interface IHabitTableService
    {
        public bool CreateHabitTable(CreateHabbitTableRequest createHabbitTableRequest);
        public bool AddHabit(AddHabitRequest addHabitRequest);
        public bool DeleteHabit(string Name);
        public bool EditHabit(EditHabitRequest editHabitRequest);
    }
}
