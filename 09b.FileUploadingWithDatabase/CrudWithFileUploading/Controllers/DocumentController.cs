using CrudWithFileUploading.Data;
using CrudWithFileUploading.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CrudWithFileUploading.Controllers
{
    public class DocumentController : Controller
    {
        private readonly ApplicationDbContext context;
        private readonly IWebHostEnvironment environment;

        public DocumentController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            this.context = context;
            this.environment = environment;
        }
        public async Task<IActionResult> Index()
        {
            var documents = await context.Documents.ToListAsync();
            return View(documents);
        }

        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(Document document, IFormFile file)
        {
            if (ModelState.IsValid)
            {
                if (file != null && file.Length > 0) {
                    string uploadsFolder = Path.Combine(environment.WebRootPath, "uploads");
                    Directory.CreateDirectory(uploadsFolder);
                    //string fileName = file.FileName;
                    string fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
                    string filePath = Path.Combine(uploadsFolder, fileName);
                    
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }

                    document.FilePath = "/uploads/" + fileName;
                }

                context.Add(document);
                await context.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            return View(document);
        }

        public IActionResult Edit()
        {
            return View();
        }

        public IActionResult Delete()
        {
            return View();
        }
    }
}
