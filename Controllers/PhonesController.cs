using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TestTaskApp.Data;
using TestTaskApp.Models;

namespace TestTaskApp.Controllers
{
    [Authorize]
    public class PhonesController : Controller
    {
        private readonly ApplicationDbContext _context;
        
        public PhonesController(ApplicationDbContext context)
        {
            _context = context;
        }
        
        [Authorize(Roles = "Admin")]
        public IActionResult Create(int userId)
        {
            ViewBag.UserId = userId;
            return View();
        }
        
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(Phone phone)
        {
            if (ModelState.IsValid)
            {
                _context.Phones.Add(phone);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Телефон успешно добавлен";
                return RedirectToAction("Edit", "Users", new { id = phone.UserId });
            }
            
            ViewBag.UserId = phone.UserId;
            return View(phone);
        }
        
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var phone = await _context.Phones.FindAsync(id);
            if (phone == null)
            {
                return NotFound();
            }
            
            return View(phone);
        }
        
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, Phone phone)
        {
            if (id != phone.Id)
            {
                return NotFound();
            }
            
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(phone);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Телефон успешно обновлен";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PhoneExists(phone.Id))
                    {
                        return NotFound();
                    }
                    throw;
                }
                
                return RedirectToAction("Edit", "Users", new { id = phone.UserId });
            }
            
            return View(phone);
        }
        
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var phone = await _context.Phones.FindAsync(id);
            if (phone != null)
            {
                int userId = phone.UserId;
                _context.Phones.Remove(phone);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Телефон успешно удален";
                return RedirectToAction("Edit", "Users", new { id = userId });
            }
            
            return NotFound();
        }
        
        private bool PhoneExists(int id)
        {
            return _context.Phones.Any(e => e.Id == id);
        }
    }
}