using BSSLTaskManagement.ServicesInterfaces.TaskAssigmentServices;
using Microsoft.AspNetCore.Mvc;
using static BSSLTaskManagement.ViewModels.SystemViewModels;
using static BSSLTaskManagement.ViewModels.TaskAssignmentViewModels;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace BSSLTaskManagement.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskAssigned(IAssignTaskServices _task) : ControllerBase
    {
        // GET: api/<TaskAssigned>
        
        // POST api/<TaskAssigned>
        [HttpPost("SaveTaskAssigned")]
        public async Task<ResponseVM> SaveTaskAssigned([FromBody] TaskDetailsVM task)
        {
            return await _task.SaveAssignedTaskAsync(task);
        }
    }
}
