using BackTemplate.Net10.Data;
using BackTemplate.Net10.Entities;
using BackTemplate.Net10.Interfaces;
using RestSharp;

namespace BackTemplate.Net10.Services
{
    public class FileService : IFileService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IConfiguration Configuration;
        private readonly DataContext _context;
        public FileService(IHttpContextAccessor httpContextAccessor, IConfiguration configuration, DataContext context)
        {
            _httpContextAccessor = httpContextAccessor;
            Configuration = configuration;
            _context = context;
        }
        public async Task<string> PostMultipleFile(List<IFormFile> files, string filepath, string compresstype = "FilesWithoutCompressing")
        {
            if (files == null)
            {
                return "file is null";
            }
            if (string.IsNullOrEmpty(filepath))
            {
                return "filepath is null";
            }
            var baseUrl = Configuration.GetConnectionString("fileservice");
            var options = new RestClientOptions(baseUrl)
            {
                MaxTimeout = -1,
            };
            var client = new RestClient(options);
            var request = new RestRequest($"/api/{compresstype}/PostMultipleFile?filepath={filepath}", Method.Post);
            var token = _httpContextAccessor.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            request.AddHeader("Authorization", $"Bearer {token}");
            request.AlwaysMultipartFormData = true;
            foreach (var f in files)
            {
                string timeStamp = DateTime.Now.ToString("ddHHmmssfffffff");
                string filename = timeStamp + f.FileName;
                request.AddFile("file", f.OpenReadStream, filename);
            }
            RestResponse response = await client.ExecuteAsync(request);
            var res = response.Content;
            return res;
        }
        public async Task<byte[]> GetFile(string filename, string compresstype = "FilesWithoutCompressing")
        {
            var baseUrl = Configuration.GetConnectionString("fileservice");
            var options = new RestClientOptions(baseUrl)
            {
                MaxTimeout = -1,
            };
            var client = new RestClient(options);
            var request = new RestRequest($"/api/{compresstype}/GetFile?filename={filename}", Method.Get);
            var token = _httpContextAccessor.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            request.AddHeader("Authorization", $"Bearer {token}");
            RestResponse response = await client.ExecuteAsync(request);
            var res = response.RawBytes;
            return res;
        }

        public async Task<byte[]> GetFile2(string folder, string filename)
        {
            string fullpath = $"wwwroot/{folder}/{filename}.jpg";
            var bytes = await GetFile(fullpath);
            return bytes;
        }
        public async Task<string> SaveMultipleFile(List<IFormFile> files, string filepath, string compresstype = "FilesWithoutCompressing")
        {
            var account = (Account)_httpContextAccessor.HttpContext.Items["Account"];
            if (files == null)
            {
                return "file is null";
            }
            if (string.IsNullOrEmpty(filepath))
            {
                return "filepath is null";
            }
            var baseUrl = Configuration.GetConnectionString("fileservice");
            var options = new RestClientOptions(baseUrl)
            {
                MaxTimeout = -1,
            };
            var client = new RestClient(options);
            var request = new RestRequest($"/api/{compresstype}/PostMultipleFile?filepath={filepath}", Method.Post);
            var token = _httpContextAccessor.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            request.AddHeader("Authorization", $"Bearer {token}");
            request.AlwaysMultipartFormData = true;
            foreach (var f in files)
            {
                string timeStamp = DateTime.Now.ToString("ddHHmmssfffffff");
                string filename = timeStamp + f.FileName;
                request.AddFile("file", f.OpenReadStream, filename);
                Entities.AppFile entity = new Entities.AppFile
                {
                    CreatedAt = DateTime.Now,
                    CreatedById = account.Id,
                    FileName = $"wwwroot/{filepath}{filename}",
                    BaseUrl = baseUrl,
                    CompressType = compresstype,
                };
                _context.Files.Add(entity);
            }
            RestResponse response = await client.ExecuteAsync(request);
            if (response.IsSuccessful)
            {
                _context.SaveChanges();
            }
            var res = response.Content;
            return res;
        }
        public string ExcelParsing()
        {
            //string fontFamilyName = "DejaVu Sans";
            ////foreach (var fontFamily in SixLabors.Fonts.SystemFonts.Collection.Families)
            ////{
            ////    fontFamilyName = fontFamily.Name;
            ////}
            //LoadOptions.DefaultGraphicEngine = new DefaultGraphicEngine(fontFamilyName);
            //using var workbook = new XLWorkbook("extract_20230509_EOD.xlsx");
            //var ws1 = workbook.Worksheet(1);
            //var rowmax = ws1.RowsUsed().Count();
            //var airtravels = new List<Airtravel>();
            //for (int i = 2; i <= rowmax; i++)
            //{
            //    var airtravel = new Airtravel
            //    {
            //        InternalId = ws1.Cell(i, 1).GetValue<string>(),
            //        Surname = ws1.Cell(i, 2).GetValue<string>(),
            //        Givennames = ws1.Cell(i, 3).GetValue<string>(),
            //        Transportmode = ws1.Cell(i, 4).GetValue<string>(),
            //        Datadomain = ws1.Cell(i, 5).GetValue<string>(),
            //        Nationality = ws1.Cell(i, 6).GetValue<string>(),
            //        Dateofbirth = ws1.Cell(i, 7).GetValue<string>(),
            //        Gender = ws1.Cell(i, 8).GetValue<string>(),
            //        Carrier = ws1.Cell(i, 9).GetValue<string>(),
            //        Service = ws1.Cell(i, 10).GetValue<string>(),
            //        Departureairport = ws1.Cell(i, 11).GetValue<string>(),
            //        Departuredate = ws1.Cell(i, 12).GetValue<DateTime?>(),
            //        Departuretime = ws1.Cell(i, 13).GetValue<DateTime?>(),
            //        Arrivalairport = ws1.Cell(i, 14).GetValue<string>(),
            //        Arrivaldate = ws1.Cell(i, 15).GetValue<DateTime?>(),
            //        Arrivaltime = ws1.Cell(i, 16).GetValue<DateTime?>(),
            //        Documenttype = ws1.Cell(i, 17).GetValue<string>(),
            //        Documentnumber = ws1.Cell(i, 18).GetValue<string>(),
            //        Seatnumber = ws1.Cell(i, 19).GetValue<string>(),
            //        PNRLocator = ws1.Cell(i, 20).GetValue<string>(),
            //    };
            //    airtravels.Add(airtravel);
            //}
            //_context.Airtravels.AddRange(airtravels);
            //_context.SaveChanges();
            return "";
        }
    }
}
