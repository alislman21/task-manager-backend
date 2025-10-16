using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManager.DTOs.RequestDTO;
using TaskManager.Services;

namespace TaskManager.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class StepController : ControllerBase
    {
        private readonly StepServices _stepServices;

        public StepController(StepServices stepServices)
        {
            _stepServices = stepServices;
        }

        [HttpPut("toggle/{stepId}")]
        public async Task<IActionResult> UpdateStepStatus(int stepId, [FromBody] int taskId)
        {
            var response = await _stepServices.ToggleStatusAsync(stepId, taskId);
            if (response == null)
            {
                return NotFound(new { message = "Step not found" });
            }

            return Ok(response);
        }

        [HttpPut("update/{stepId}")]
        public async Task<IActionResult> UpdateStepTitle(int stepId, [FromBody] ReqStepDto dto)
        {
            try
            {
                var response = await _stepServices.UpdateStepTitleAsync(stepId, dto);
                if (response != null)
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest(new { message = "Update failed" });
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateStep(ReqStepDto dto)
        {
            try
            {
                var response = await _stepServices.CreateStepAsync(dto);
                if (response != null)
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest(new { message = "Create failed" });
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("delete/{stepId}")]
        public async Task<IActionResult> DeleteStep(int stepId)
        {
            try
            {
                var response = await _stepServices.DeleteStepAsync(stepId);
                if (response)
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest(new { message = "Delete failed" });
                }
            }
            catch (Exception ex)
            {
                return BadRequest($"{ex.Message}");
            }
        }
    }
}
