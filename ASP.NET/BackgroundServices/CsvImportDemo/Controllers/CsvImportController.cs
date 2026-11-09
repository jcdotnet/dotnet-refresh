using CsvImportDemo.Services;
using Microsoft.AspNetCore.Mvc;

namespace CsvImportDemo.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CsvImportController(
    IWebHostEnvironment environment,
    CsvImportQueue queue) : ControllerBase
{

    [HttpPost]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        // if the required file parameter is missing, [ApiController]
        // returns 400 Bad Request with a ValidationProblemDetails response
        // if not, we validate that it is not empty and has a .csv extension
        if (file.Length == 0)
        {
            return BadRequest("The uploaded file is empty.");
        }

        var extension = Path.GetExtension(file.FileName);

        if (extension != ".csv")
        {
            return BadRequest("Only CSV files are allowed.");
        }

        var currentPath = environment.ContentRootPath; // also Directory.GetCurrentDirectory()
        var uploadsPath = Path.Combine(currentPath, "Uploads");
        
        var fileName = $"{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(uploadsPath, fileName);

        Directory.CreateDirectory(uploadsPath); // does not return error if dir already exists

        // File.WriteAllBytesAsync() is simpler, but requires loading the entire file from memory 
        await using var stream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(stream);

        await queue.EnqueueAsync(filePath);

        return Accepted(new
        {
            Message = "CSV uploaded successfully. Processing has been queued."
        });
    }
}
