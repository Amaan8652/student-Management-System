using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StudentManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View();
        }
        public async Task<IActionResult> Students()
        {
            return View(await _context.Students.ToListAsync());
        }

        
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || id<=0)
            {
                return NotFound();
            }

            var student = await _context.Students
                .FirstOrDefaultAsync(m => m.Id == id);
            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }

        
        public IActionResult Create()
        {
            return View();
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,FullName,Grade,Department,CollegeName,City,Address,Gender,Branch,Mobile,Age")] Student student)
        {
            if (ModelState.IsValid)
            {
                _context.Add(student);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Students));
            }
            return View(student);
        }

        
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var student = await _context.Students.FindAsync(id);
            if (student == null)
            {
                return NotFound();
            }
            return View(student);
        }

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,FullName,Grade,Department,CollegeName,City,Address,Gender,Branch,Mobile,Age")] Student student)
        {
            if (id != student.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(student);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!StudentExists(student.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Students));
            }
            return View(student);
        }

        
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var student = await _context.Students
                .FirstOrDefaultAsync(m => m.Id == id);
            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }

        
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student != null)
            {
                _context.Students.Remove(student);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Students));
        }

        [HttpPost]
        public async Task<IActionResult> UploadFile(IFormFile uploadedFile)
        {
            if (uploadedFile == null || uploadedFile.Length == 0)
            {
                TempData["Message"] = "Please select a valid Excel file.";
                return RedirectToAction("Index");
            }

            var students = new List<Student>();

            using (var stream = new MemoryStream())
            {
                await uploadedFile.CopyToAsync(stream);
                
                using (var package = new OfficeOpenXml.ExcelPackage(stream))
                {
                    ExcelWorksheet worksheet = package.Workbook.Worksheets[0]; 
                    
                    int rowCount = worksheet.Dimension.Rows;

                    for (int row = 2; row <= rowCount; row++)
                    {
                        try
                        {
                            var student = new Student
                            {
                                FullName = worksheet.Cells[row, 1].Text,
                                Grade = worksheet.Cells[row, 2].Text,
                                Department = worksheet.Cells[row, 3].Text,
                                CollegeName = worksheet.Cells[row, 4].Text,
                                City = worksheet.Cells[row, 5].Text,
                                Address = worksheet.Cells[row, 6].Text,
                                Gender = worksheet.Cells[row, 7].Text,
                                Branch = worksheet.Cells[row, 8].Text,
                                Mobile = worksheet.Cells[row, 9].Text,
                                Age = int.Parse(worksheet.Cells[row, 10].Text),
                            };

                            students.Add(student);
                        }
                        catch (Exception ex)
                        {
                            
                            TempData["Message"] = $"Error in row {row}: {ex.Message}";
                            return RedirectToAction("Index");
                        }
                    }
                }
            }

           
            _context.Students.AddRange(students);
            await _context.SaveChangesAsync();

            TempData["Message"] = "Excel data imported successfully!";
            return RedirectToAction("Students", await _context.Students.ToListAsync());
        }



        private bool StudentExists(int id)
        {
            return _context.Students.Any(e => e.Id == id);
        }
    }
}
