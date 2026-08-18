using Microsoft.AspNetCore.Mvc;
using OnlineVotingSystem.Data;
using OnlineVotingSystem.Models;
using System.Linq;

namespace OnlineVotingSystem.Controllers
{
    public class StudentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StudentController(ApplicationDbContext context)
        {
            _context = context;
        }

        // =========================
        // REGISTER
        // =========================

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(Student student)
        {
            if (ModelState.IsValid)
            {
                student.HasVoted = false;

                _context.Students.Add(student);
                _context.SaveChanges();

                TempData["Success"] = "Registration Successful!";

                return RedirectToAction("Login");
            }

            return View(student);
        }


        // =========================
        // LOGIN
        // =========================

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string registerNumber, string password)
        {
            var student = _context.Students.FirstOrDefault(s =>
                s.RegisterNumber == registerNumber &&
                s.Password == password);

            if (student != null)
            {
                HttpContext.Session.SetInt32(
                    "StudentId",
                    student.StudentId
                );

                TempData["Success"] = "Login Successful!";

                return RedirectToAction("Vote");
            }

            ViewBag.Error = "Invalid Register Number or Password";

            return View();
        }


        // =========================
        // VOTE PAGE
        // =========================

        public IActionResult Vote()
        {
            var studentId =
                HttpContext.Session.GetInt32("StudentId");

            if (studentId == null)
            {
                return RedirectToAction("Login");
            }

            var student = _context.Students
                .FirstOrDefault(s => s.StudentId == studentId);

            if (student == null)
            {
                return RedirectToAction("Login");
            }

            // Get all candidates
            var candidates = _context.Candidates
                .ToList();

            // Send voting status to View
            ViewBag.HasVoted = student.HasVoted;

            return View(candidates);
        }


        // =========================
        // CAST VOTE
        // =========================

        [HttpPost]
        public IActionResult Vote(int id)
        {
            var studentId =
                HttpContext.Session.GetInt32("StudentId");

            if (studentId == null)
            {
                return RedirectToAction("Login");
            }

            var student = _context.Students
                .FirstOrDefault(s => s.StudentId == studentId);

            if (student == null)
            {
                return RedirectToAction("Login");
            }

            // Prevent multiple voting
            if (student.HasVoted)
            {
                TempData["AlreadyVoted"] =
                    "You have already voted.";

                return RedirectToAction("Vote");
            }

            // Find candidate
            var candidate = _context.Candidates
                .FirstOrDefault(c => c.CandidateId == id);

            if (candidate == null)
            {
                TempData["Error"] =
                    "Candidate not found.";

                return RedirectToAction("Vote");
            }

            // Increase vote count
            candidate.VoteCount++;

            // Mark student as voted
            student.HasVoted = true;

            // Save
            _context.SaveChanges();

            TempData["VoteSuccess"] =
                "Your vote has been submitted successfully!";

            return RedirectToAction("Vote");
        }


        // =========================
        // ELECTION RESULTS
        // =========================

        public IActionResult Results()
        {
            var candidates = _context.Candidates
                .OrderByDescending(c => c.VoteCount)
                .ToList();

            return View(candidates);
        }
    }
}