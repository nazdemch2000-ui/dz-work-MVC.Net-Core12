using MVC_Dz11.Models;

namespace MVC_Dz11.Intefaces
{
    public interface INotes
    {

        List<Note> GetAllNotes(); 
        Task<Note?> GetNoteAsync(string id);
        Task AddNoteAsync(Note note);
        Task UpdateNoteAsync(Note note);
        Task DeleteNoteAsync(Note note);
    }
}
