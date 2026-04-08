using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.IO.Compression;
using HRManagerAPIwPostgerSQL.Entities.Candidate.Interface;

namespace HRManagerAPIwPostgerSQL.Entities.Candidate
{
    [Route("api/[controller]")]
    [ApiController]
    public class CandidateFilesController : ControllerBase
    {
        private readonly ICandidateService _candidateService;

        public CandidateFilesController(ICandidateService candidateService)
        {
            _candidateService = candidateService;
        }

        [HttpGet]
        public async Task<IActionResult> GetFileById(int id)
        {

            string path = await _candidateService.GetCandidateFolder(id);

            if (System.IO.File.Exists(path))
            {
                return File(System.IO.File.OpenRead(path), "application/octet-stream", Path.GetFileName(path));
            }

            return NotFound(new { Message = "Candidate does not have downloadable zip file!" });
        }

        [HttpPost, DisableRequestSizeLimit]
        public async Task<IActionResult> Upload()
        {
            var folderName = "";
            var zipPath = "";

            try
            {
                var files = Request.Form.Files;
                //var path = @"C:\Users\pst\Desktop\files\";
                //var path = @"C:\Users\bst\Desktop\files\";
                //var path = @"C:\ProgramData\docker\volumes\candidate-files\";
                var path = @"/app/filesystem/";
                var folderFileName = "";

                List<string> filetypeArrayShort = new();

                if (files.Any(x => x.Length > 0))
                {
                    foreach (var file in files)
                    {
                        folderFileName = ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName!.Trim('"');

                        string[] temp = folderFileName.Split('|');
                        string[] filetypeShort = temp[1].Split('.');

                        filetypeArrayShort.Add(filetypeShort[1]);

                        int start = 0;
                        int count = 0;
                        int at = 0;
                        int foundAt = 0;
                        int end = folderFileName.Length;

                        while (start < end && at > -1)
                        {
                            count = end - start;
                            at = folderFileName.IndexOf("|", start, count);

                            if (at == -1) { break; }

                            foundAt = at;
                            start = at + 1;
                        }

                        string _folderName = folderFileName.Substring(0, foundAt);
                        string fileName = folderFileName.Substring(foundAt + 1);
                        path += _folderName;

                        if (foundAt == 0) { return Problem("Wrong information!"); }

                        if (!Directory.Exists(path) && folderName == "")
                        {
                            Directory.CreateDirectory(path);
                        }

                        folderName = Path.Combine("filesystem", _folderName);
                        var pathToSave = Path.Combine(@"/app/", folderName);
                        var fullPath = Path.Combine(pathToSave, fileName);

                        Console.WriteLine("1");
                        using (var stream = new FileStream(fullPath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }

                        folderName = pathToSave;
                    }

                    Console.WriteLine("2");
                    zipPath = folderName + ".zip";
                    ZipFile.CreateFromDirectory(folderName, zipPath);
                    Directory.Delete(folderName, true);
                    Console.WriteLine("3");

                    return Ok(new { Filepath = folderName + ".zip", Types = filetypeArrayShort });
                }
                else { return BadRequest(); }
            }

            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}