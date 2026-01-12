using BugTracker.Models;
using BugTracker.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace BugTracker.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BugsController : ControllerBase
    {
        private readonly IBugsService _bugsService;

        public BugsController(IBugsService bugsService)
        {
            _bugsService = bugsService;
        }

        
        [HttpGet("search")]
        public async Task<IActionResult> GetAllBugsByDateOfDiscovery([FromQuery] DateTime date)
        {
            var bugs = await _bugsService.GetBugsByDateAsync(date);
            return Ok(bugs);
        }

        
        [HttpPost]
        public async Task<IActionResult> AddBug([FromBody] Bug bug)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            if (bug.DateOfDiscovery == default) 
                bug.DateOfDiscovery = DateTime.Now;

            await _bugsService.AddBugAsync(bug);
            return Ok(new { message = "Bug added successfully" });
        }

        
        [HttpPatch("{bugID}")]
        public async Task<IActionResult> UpdateBug(int bugID, [FromBody] string newStatus)
        {
            await _bugsService.UpdateBugStatusAsync(bugID, newStatus);
            return Ok(new { message = "Status updated" });
        }

        
        [HttpDelete]
        public async Task<IActionResult> DeleteBug([FromQuery] int bugID)
        {
            await _bugsService.DeleteBugAsync(bugID);
            return Ok(new { message = "Bug deleted" });
        }

                [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _bugsService.GetAllBugsAsync());
        }
    }
}