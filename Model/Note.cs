using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace ACOMOVIL.Model
{
    public class Note
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Title { get; set; }

        public string Content { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public bool IsPinned { get; set; }
    }
}
