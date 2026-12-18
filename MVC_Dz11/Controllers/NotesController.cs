using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MVC_Dz11.Intefaces;
using MVC_Dz11.Models;
using MVC_Dz11.ViewModels;

namespace MVC_Dz11.Controllers
{
    [Authorize]
    public class NotesController : Controller
    {
        private readonly INotes _notes;

        public NotesController(INotes notes)
        {
            _notes = notes;
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new NoteViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(NoteViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var note = new Note
            {
                Id = Guid.NewGuid(),
                Title = model.Title!,
                Description = model.Description!
            };
            await _notes.AddNoteAsync(note);
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            var note = await _notes.GetNoteAsync(id);
            if (note == null)
            {
                return NotFound();
            }
            var model = new NoteViewModel
            {
                Id = note.Id,
                Title = note.Title,
                Description = note.Description
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(NoteViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var note = await _notes.GetNoteAsync(model.Id.ToString()!);
            if (note == null)
            {
                return NotFound();
            }
            note.Title = model.Title!;
            note.Description = model.Description!;
            await _notes.UpdateNoteAsync(note);
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            var note = await _notes.GetNoteAsync(id);
            if (note != null)
            {
                await _notes.DeleteNoteAsync(note);
            }
            return RedirectToAction("Index", "Home");
        }
    }
}
