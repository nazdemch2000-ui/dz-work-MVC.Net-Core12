using MVC_Dz11.Data;
using MVC_Dz11.Intefaces;
using MVC_Dz11.Models;

namespace MVC_Dz11.Repositorys
{
    public class NoteRrpository : INotes
    {
        private readonly ApplicationContext _context;

        public NoteRrpository(ApplicationContext context)
        {
            _context = context;
        }

        public List<Note> GetAllNotes()
        {
            return _context.Notes.ToList();
        }
        public async Task<Note?> GetNoteAsync(string id)
        {
            return await _context.Notes.FindAsync(Guid.Parse(id));
        }
        public async Task AddNoteAsync(Note note)
        {
            _context.Notes.Add(note);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateNoteAsync(Note note)
        {
            _context.Notes.Update(note);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteNoteAsync(Note note)
        {
            _context.Notes.Remove(note);
            await _context.SaveChangesAsync();
        }

        
    }
}
