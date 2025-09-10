using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecondTask.Data;
using SecondTask.Models;
using SecondTask.Services;
using ClosedXML.Excel;

namespace OSVWebApp.Controllers
{
    public class FilesController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ExcelParserService _parser;

        public FilesController(AppDbContext context)
        {
            _context = context;
            _parser = new ExcelParserService();
        }

        // GET: /Files
        public async Task<IActionResult> Index()
        {
            var files = await _context.UploadedFiles.ToListAsync();
            return View(files);
        }

        // GET: /Files/Upload
        public IActionResult Upload() => View();

        // POST: /Files/Upload
        [HttpPost]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return Content("Файл не выбран");

            // Ограничиваем расширения
            var allowedExtensions = new[] { ".xlsx", ".xlsm", ".xltx", ".xltm" };
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(extension))
                return Content("Неподдерживаемый формат файла. Используйте только .xlsx, .xlsm, .xltx или .xltm");

            var uploadDir = Path.Combine(Directory.GetCurrentDirectory(), "Uploads");
            if (!Directory.Exists(uploadDir)) Directory.CreateDirectory(uploadDir);

            var filePath = Path.Combine(uploadDir, file.FileName);
            using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            var uploadedFile = new UploadedFile
            {
                FileName = file.FileName,
                UploadedAt = DateTime.UtcNow
            };

            _context.UploadedFiles.Add(uploadedFile);
            await _context.SaveChangesAsync();

            var accounts = _parser.ParseAccounts(filePath, uploadedFile.Id);
            _context.AccountRecords.AddRange(accounts);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: /Files/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var file = await _context.UploadedFiles
                .Include(f => f.Accounts)
                .FirstOrDefaultAsync(f => f.Id == id);
            if (file == null) return NotFound();
            return View(file);
        }

        // GET: /Files/Export/5
        public async Task<IActionResult> Export(int id)
        {
            var file = await _context.UploadedFiles
                .Include(f => f.Accounts)
                .FirstOrDefaultAsync(f => f.Id == id);
            if (file == null) return NotFound();

            using var workbook = new XLWorkbook();
            var ws = workbook.AddWorksheet("Accounts");

            ws.Cell(1, 1).Value = "Б/сч";
            ws.Cell(1, 2).Value = "Входящее сальдо Актив";
            ws.Cell(1, 3).Value = "Входящее сальдо Пассив";
            ws.Cell(1, 4).Value = "Обороты Дебет";
            ws.Cell(1, 5).Value = "Обороты Кредит";
            ws.Cell(1, 6).Value = "Исходящее сальдо Актив";
            ws.Cell(1, 7).Value = "Исходящее сальдо Пассив";

            int row = 2;
            foreach (var acc in file.Accounts)
            {
                ws.Cell(row, 1).Value = acc.AccountNumber;
                ws.Cell(row, 2).Value = acc.IncomingActive;
                ws.Cell(row, 3).Value = acc.IncomingPassive;
                ws.Cell(row, 4).Value = acc.TurnoverDebit;
                ws.Cell(row, 5).Value = acc.TurnoverCredit;
                ws.Cell(row, 6).Value = acc.OutgoingActive;
                ws.Cell(row, 7).Value = acc.OutgoingPassive;
                row++;
            }

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            stream.Position = 0;
            return File(stream.ToArray(), 
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", 
                        $"{file.FileName}");
        }
    }
}
