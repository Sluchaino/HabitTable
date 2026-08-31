using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using HabbitTable.Application.DTO;
using HabbitTable.Application.Interfaces;
namespace HabitTable.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HabbitTableController : ControllerBase
    {
        private IHabitTableService _habitTableService;
        public HabbitTableController(IHabitTableService habitTableService)
        {
            _habitTableService = habitTableService;
        }
        public IActionResult CreateHabitTabble([FromBody] CreateHabbitTableRequest createHabbitTableRequest)
        {
            return _habitTableService.CreateHabitTable(createHabbitTableRequest) == true ? Ok() : BadRequest();
        }
    }
}
