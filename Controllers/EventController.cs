using Final_Project.DTOs;
using Final_Project.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Final_Project.Controllers
{
    public class EventController : Controller
    {
        private readonly LaborShare _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public EventController(LaborShare context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // GET: Event/Index
        public async Task<IActionResult> Index()
        {
            var events = await _context.Events
                .Include(e => e.SubEvents)
                .OrderByDescending(e => e.Year)
                .ToListAsync();
            
            return View(events);
        }

        // GET: Event/Create
        public IActionResult Create()
        {
            var model = new EventDto();
            return View(model);
        }

        // POST: Event/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EventDto eventDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    ViewBag.Errors = errors;
                    return View(eventDto);
                }

                // Create Event entity
                var eventEntity = new Event
                {
                    Title = eventDto.Title,
                    Year = eventDto.Year,
                    From = eventDto.From,
                    To = eventDto.To,
                    Location = eventDto.Location,
                    Description = eventDto.Description,
                    IsCurrentPublished = eventDto.IsCurrentPublished
                };

                // Handle image upload
                if (eventDto.ImageFile != null && eventDto.ImageFile.Length > 0)
                {
                    string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", "events");
                    Directory.CreateDirectory(uploadsFolder);
                    
                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + eventDto.ImageFile.FileName;
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await eventDto.ImageFile.CopyToAsync(fileStream);
                    }

                    eventEntity.ImagePath = "/uploads/events/" + uniqueFileName;
                }

                // Add SubEvents if any
                if (eventDto.SubEvents != null && eventDto.SubEvents.Any())
                {
                    foreach (var subEventDto in eventDto.SubEvents)
                    {
                        // Skip empty SubEvents
                        if (string.IsNullOrWhiteSpace(subEventDto.Title))
                            continue;

                        var subEvent = new SubEvent
                        {
                            Title = subEventDto.Title,
                            Day = subEventDto.Day,
                            Date = subEventDto.Date,
                            Location = subEventDto.Location,
                            ExtraFields = subEventDto.ExtraFields,
                            EventId = eventEntity.Id
                        };
                        
                        eventEntity.SubEvents.Add(subEvent);
                    }
                }

                _context.Events.Add(eventEntity);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Event created successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Errors = new List<string> { "An error occurred while creating the event: " + ex.Message };
                return View(eventDto);
            }
        }

        // GET: Event/Details/5
        public async Task<IActionResult> Details(Guid id)
        {
            var eventEntity = await _context.Events
                .Include(e => e.SubEvents)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (eventEntity == null)
            {
                return NotFound();
            }

            return View(eventEntity);
        }

        // GET: Event/Delete/5
        public async Task<IActionResult> Delete(Guid id)
        {
            var eventEntity = await _context.Events
                .Include(e => e.SubEvents)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (eventEntity == null)
            {
                return NotFound();
            }

            return View(eventEntity);
        }

        // POST: Event/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var eventEntity = await _context.Events
                .Include(e => e.SubEvents)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (eventEntity != null)
            {
                // Delete image file if exists
                if (!string.IsNullOrEmpty(eventEntity.ImagePath))
                {
                    string imagePath = Path.Combine(_webHostEnvironment.WebRootPath, eventEntity.ImagePath.TrimStart('/'));
                    if (System.IO.File.Exists(imagePath))
                    {
                        System.IO.File.Delete(imagePath);
                    }
                }

                _context.Events.Remove(eventEntity);
                await _context.SaveChangesAsync();
            }

            TempData["SuccessMessage"] = "Event deleted successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}
