using System;
using System.Collections.Generic;
using BugTracker.Models;

namespace BugTracker.Services
{
    public class BugService
    {
        private List<Bug> bugs = new List<Bug>();

        public void ReportBug()
        {
            Console.WriteLine("Report New Bug");

            Bug bug = new Bug();

            Console.Write("Title: ");
            bug.Title = Console.ReadLine();

            Console.Write("Description: ");
            bug.Description = Console.ReadLine();

            Console.Write("Reporter: ");
            bug.Reporter = Console.ReadLine();

            Console.Write("Assigned To: ");
            bug.AssignedTo = Console.ReadLine();

            Console.Write("Priority (Low, Medium, High, Critical): ");
            bug.Priority = Console.ReadLine();

            bug.Id = bugs.Count + 1;
            bug.Status = "Open";
            bug.DateCreated = DateTime.Now;

            bugs.Add(bug);

            Console.WriteLine("\nBug reported successfully!");
        }
        public void ViewBugs()
        {
            if (bugs.Count == 0)
            {
                Console.WriteLine("No bugs have been reported");
                return;
            }
            foreach (Bug bug in bugs)
            {
                Console.WriteLine($"ID: {bug.Id}");
                Console.WriteLine($"Title: {bug.Title}");
                Console.WriteLine($"Description: {bug.Description}");
                Console.WriteLine($"Reporter: {bug.Reporter}");
                Console.WriteLine($"Assigned To: {bug.AssignedTo}");
                Console.WriteLine($"Priority: {bug.Priority}");
                Console.WriteLine($"Status: {bug.Status}");
                Console.WriteLine($"Date Created: {bug.DateCreated}");


            }
        }
        public void SearchBug()
        {
            Console.Write("Enter Bug ID: ");

            int id = Convert.ToInt32(Console.ReadLine());

            Bug bug = bugs.Find(b => b.Id == id);

            if (bug == null)
            {
                Console.WriteLine("Bug not found.");
                return;
            }

            Console.WriteLine($"ID: {bug.Id}");
            Console.WriteLine($"Title: {bug.Title}");
            Console.WriteLine($"Description: {bug.Description}");
            Console.WriteLine($"Reporter: {bug.Reporter}");
            Console.WriteLine($"Assigned To: {bug.AssignedTo}");
            Console.WriteLine($"Priority: {bug.Priority}");
            Console.WriteLine($"Status: {bug.Status}");
            Console.WriteLine($"Created: {bug.DateCreated}");
        }
        
        public void UpdateBug()
        {
            Console.WriteLine("Enter BugID to update: ");

            int id = Convert.ToInt32(Console.ReadLine());

            Bug bug = bugs.Find(b => b.Id == id);

            if (bug == null)
            {
                Console.WriteLine("Bug not found");
                return;
            }
            Console.Write("New Title: ");
            bug.Title = Console.ReadLine();

            Console.Write("New Description: ");
            bug.Title = Console.ReadLine();

            Console.Write("Assigned To: ");
            bug.Title = Console.ReadLine();

            Console.Write("Priority (Low, Medium, High, Critical): ");
            bug.Title = Console.ReadLine();

            Console.Write("Status (Open, In Progress, Resolved, Closed): ");
            bug.Title = Console.ReadLine();

            Console.WriteLine("\nBug updated successfully!");
        }

        public void DeleteBug()
        {
            Console.Write("Enter Bug ID to delte: ");

            int id = Convert.ToInt32(Console.ReadLine());

            Bug bug = bugs.Find(b =>b.Id == id);

            if (bug == null)
            {
                Console.WriteLine("Bug not found");
                return;
            }
            bugs.Remove(bug);
            Console.WriteLine("\nBug deleted successfully");
        }















    }
}
