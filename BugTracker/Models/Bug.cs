using System;
using System.Collections.Generic;
using System.Text;

namespace BugTracker.Models
{
    public class Bug
    {
        public int Id { get; set;  }

        public string Title { get; set; }

        public string Description { get; set; }

        public string Reporter { get; set; }

        public string AssignedTo { get; set; }

        public string Priority { get; set; }

        public string Status { get; set; }

        public DateTime DateCreated { get; set; }

    }
}
