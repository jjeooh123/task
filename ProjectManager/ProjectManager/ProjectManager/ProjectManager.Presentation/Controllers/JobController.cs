using Microsoft.AspNetCore.Mvc;
using ProjectManager.ProjectManager.Application.Core.Services.Interfaces;
using ProjectManager.ProjectManager.Presentation.Controllers.Contracts;
using ProjectManager.ProjectManager.Presentation.Controllers.Contracts.JobDTOs;
using ProjectManager.ProjectManager.Presentation.Mappers;

namespace ProjectManager.ProjectManager.Presentation.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class JobController : ControllerBase
    {
        private readonly IJobService _jobService;
        public JobController(IJobService jobService)
        {
            _jobService = jobService;
        }

        [HttpGet]
        public async Task<ActionResult<List<ResponseJobDTO>>> GetJobs()
        {
            var jobs = await _jobService.GetAllJobsAsync();
            var response = jobs.Select(x => DTOJobMapper.ToResponseDTO(x)).ToList();
            return Ok(response);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ResponseJobDTO>> GetJob(int id)
        {
            var job = await _jobService.GetJobById(id);
            var response = DTOJobMapper.ToResponseDTO(job);
            return Ok(response);
        }

        [HttpPost]
        public async Task<ActionResult<int>> CreateJob([FromBody] CreateJobDTO request)
        {
            var job = DTOJobMapper.ToDomain(request);
            var response = await _jobService.CreateJobAsync(job);
            return Ok(response);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateJob(int id, [FromBody] CreateJobDTO request)
        {
            var job = DTOJobMapper.ToDomain(request, id);
            await _jobService.UpdateJob(job);
            return Ok();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteJob(int id)
        {
            await _jobService.DeleteJob(id);
            return Ok();
        }
    }
}
