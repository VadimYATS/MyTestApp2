using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TestTaskApp.Data;
using TestTaskApp.Models;
using TestTaskApp.Services;

namespace TestTaskApp.Controllers
{
    [Authorize]
    public class UsersController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ExcelService _excelService;
        
        public UsersController(ApplicationDbContext context, ExcelService excelService)
        {
            _context = context;
            _excelService = excelService;
        }
        
        public async Task<IActionResult> Index()
        {
            var users = await _context.Users
                .Include(u => u.Phones)
                .ToListAsync();
            
            return View(users);
        }
        
        public async Task<IActionResult> Details(int id)
        {
            var user = await _context.Users
                .Include(u => u.Phones)
                .FirstOrDefaultAsync(u => u.Id == id);
            
            if (user == null)
            {
                return NotFound();
            }
            
            return View(user);
        }
        
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }
        
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(User user)
        {
            if (ModelState.IsValid)
            {
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword("Default123!");
                user.CreatedAt = DateTime.Now;
                
                _context.Users.Add(user);
                await _context.SaveChangesAsync();
                
                TempData["Success"] = "Пользователь успешно создан";
                return RedirectToAction(nameof(Index));
            }
            
            return View(user);
        }
        
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var user = await _context.Users
                .Include(u => u.Phones)
                .FirstOrDefaultAsync(u => u.Id == id);
            
            if (user == null)
            {
                return NotFound();
            }
            
            return View(user);
        }
        
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, User user)
        {
            if (id != user.Id)
            {
                return NotFound();
            }
            
            if (ModelState.IsValid)
            {
                try
                {
                    var existingUser = await _context.Users.FindAsync(id);
                    existingUser.FirstName = user.FirstName;
                    existingUser.LastName = user.LastName;
                    existingUser.Email = user.Email;
                    existingUser.Role = user.Role;
                    
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Пользователь успешно обновлен";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!UserExists(user.Id))
                    {
                        return NotFound();
                    }
                    throw;
                }
                
                return RedirectToAction(nameof(Index));
            }
            
            return View(user);
        }
        
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _context.Users
                .Include(u => u.Phones)
                .FirstOrDefaultAsync(u => u.Id == id);
            
            if (user == null)
            {
                return NotFound();
            }
            
            return View(user);
        }
        
        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Пользователь успешно удален";
            }
            
            return RedirectToAction(nameof(Index));
        }
        
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ExportExcel()
        {
            var users = await _context.Users
                .Include(u => u.Phones)
                .ToListAsync();
            
            var excelData = _excelService.ExportUsersToExcel(users);
            var fileName = $"Users_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
            
            return File(excelData, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }
        
        private bool UserExists(int id)
        {
            return _context.Users.Any(e => e.Id == id);
        }
    }
}