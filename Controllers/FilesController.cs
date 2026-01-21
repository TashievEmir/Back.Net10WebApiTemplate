using BackTemplate.Net10.Data;
using BackTemplate.Net10.Services;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace BackTemplate.Net10.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class FilesController : BaseController
    {
        private readonly DataContext _context;
        private readonly FileService _fileService;
        public FilesController(DataContext context, FileService fileService)
        {
            _context = context;
            _fileService = fileService;
        }
        [HttpPost("/api/v1/uploadfile")]
        public async Task<ActionResult> PostMultipleFile([FromForm] List<IFormFile> files, [Required] string filepath, string compresstype = "FilesWithoutCompressing")
        {
            if (files == null)
            {
                return BadRequest();
            }
            var result = await _fileService.SaveMultipleFile(files, filepath, compresstype);
            return Ok(result);
        }
        [HttpGet("/api/v1/GetFile")]
        public async Task<IActionResult> GetFile(string filename, string compresstype = "FilesWithoutCompressing")
        {
            var res = await _fileService.GetFile(filename, compresstype);
            return Ok(res);
        }
    }
}
