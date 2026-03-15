using ACOMOVIL.Model;
using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace ACOMOVIL.Services
{
    public class NoteDatabase
    {
        SQLiteAsyncConnection database;

        public async Task Init()
        {
            if (database != null)
                return;

            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "notes.db");

            database = new SQLiteAsyncConnection(dbPath);

            await database.CreateTableAsync<Note>();
        }

        public async Task<List<Note>> GetNotesAsync()
        {
            await Init();

            return await database.Table<Note>()
                .OrderByDescending(n => n.IsPinned)
                .ThenByDescending(n => n.UpdatedAt)
                .ToListAsync();
        }

        public async Task SaveNoteAsync(Note note)
        {
            await Init();

            if (note.Id != 0)
                await database.UpdateAsync(note);
            else
                await database.InsertAsync(note);
        }

        public async Task DeleteNoteAsync(Note note)
        {
            await Init();
            await database.DeleteAsync(note);
        }
    }
}
