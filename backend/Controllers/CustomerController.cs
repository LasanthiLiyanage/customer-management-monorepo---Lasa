using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase {
    private readonly ICustomerService _service;

    public CustomersController(ICustomerService service) {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() {
        var result = await _service.GetAllAsync();
        return Ok(result.Data);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id) {
        var result = await _service.GetByIdAsync(id);
        if (!result.Success) {
            return ToErrorResult(result.Error!);
        }
        return Ok(result.Data);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Customer customer) {
        var result = await _service.CreateAsync(customer);
        if (!result.Success) {
            return ToErrorResult(result.Error!);
        }
        return CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result.Data);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] Customer customer) {
        var result = await _service.UpdateAsync(id, customer);
        if (!result.Success) {
            return ToErrorResult(result.Error!);
        }
        return Ok(result.Data);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id) {
        var result = await _service.DeleteAsync(id);
        if (!result.Success) {
            return ToErrorResult(result.Error!);
        }
        return NoContent();
    }

    private static ObjectResult ToErrorResult(CustomerError error) {
        var statusCode = error.Type switch {
            CustomerErrorType.ValidationFailed => StatusCodes.Status400BadRequest,
            CustomerErrorType.NotFound => StatusCodes.Status404NotFound,
            CustomerErrorType.DuplicateEmail => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError,
        };
        return new ObjectResult(new { error = error.Type.ToString(), message = error.Message }) {
            StatusCode = statusCode,
        };
    }
}
