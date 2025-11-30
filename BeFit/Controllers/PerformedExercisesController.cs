using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using BeFit.Data;
using BeFit.Models;

namespace BeFit.Controllers
{
    [Authorize] // tylko zalogowani
    public class PerformedExercisesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PerformedExercisesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: PerformedExercises
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var query = _context.PerformedExercises
                .Include(p => p.ExerciseType)
                .Include(p => p.TrainingSession)
                .Where(p => p.TrainingSession.UserId == userId);

            return View(await query.ToListAsync());
        }

        // GET: PerformedExercises/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var performedExercise = await _context.PerformedExercises
                .Include(p => p.ExerciseType)
                .Include(p => p.TrainingSession)
                .FirstOrDefaultAsync(m => m.Id == id && m.TrainingSession.UserId == userId);

            if (performedExercise == null)
            {
                return NotFound();
            }

            return View(performedExercise);
        }

        // GET: PerformedExercises/Create
        public IActionResult Create()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var userSessions = _context.TrainingSessions
                .Where(s => s.UserId == userId)
                .ToList();

            ViewData["ExerciseTypeId"] = new SelectList(_context.ExerciseTypes.ToList(), "Id", "Name");
            ViewData["TrainingSessionId"] = new SelectList(userSessions, "Id", "StartTime");

            return View();
        }

        // POST: PerformedExercises/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,ExerciseTypeId,TrainingSessionId,Weight,Sets,Reps")] PerformedExercise performedExercise)
        {
            // na wszelki wypadek ignorujemy walidację nawigacji
            ModelState.Remove("ExerciseType");
            ModelState.Remove("TrainingSession");

            if (ModelState.IsValid)
            {
                _context.Add(performedExercise);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userSessions = _context.TrainingSessions
                .Where(s => s.UserId == userId)
                .ToList();

            ViewData["ExerciseTypeId"] = new SelectList(_context.ExerciseTypes.ToList(), "Id", "Name", performedExercise.ExerciseTypeId);
            ViewData["TrainingSessionId"] = new SelectList(userSessions, "Id", "StartTime", performedExercise.TrainingSessionId);

            return View(performedExercise);
        }

        // GET: PerformedExercises/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var performedExercise = await _context.PerformedExercises
                .Include(p => p.TrainingSession)
                .FirstOrDefaultAsync(p => p.Id == id && p.TrainingSession.UserId == userId);

            if (performedExercise == null)
            {
                return NotFound();
            }

            var userSessions = _context.TrainingSessions
                .Where(s => s.UserId == userId)
                .ToList();

            ViewData["ExerciseTypeId"] = new SelectList(_context.ExerciseTypes.ToList(), "Id", "Name", performedExercise.ExerciseTypeId);
            ViewData["TrainingSessionId"] = new SelectList(userSessions, "Id", "StartTime", performedExercise.TrainingSessionId);

            return View(performedExercise);
        }

        // POST: PerformedExercises/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,ExerciseTypeId,TrainingSessionId,Weight,Sets,Reps")] PerformedExercise performedExercise)
        {
            if (id != performedExercise.Id)
            {
                return NotFound();
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var original = await _context.PerformedExercises
                .Include(p => p.TrainingSession)
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id && p.TrainingSession.UserId == userId);

            if (original == null)
            {
                return NotFound();
            }

            ModelState.Remove("ExerciseType");
            ModelState.Remove("TrainingSession");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(performedExercise);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PerformedExerciseExists(performedExercise.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            var userSessions = _context.TrainingSessions
                .Where(s => s.UserId == userId)
                .ToList();

            ViewData["ExerciseTypeId"] = new SelectList(_context.ExerciseTypes.ToList(), "Id", "Name", performedExercise.ExerciseTypeId);
            ViewData["TrainingSessionId"] = new SelectList(userSessions, "Id", "StartTime", performedExercise.TrainingSessionId);

            return View(performedExercise);
        }

        // GET: PerformedExercises/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var performedExercise = await _context.PerformedExercises
                .Include(p => p.ExerciseType)
                .Include(p => p.TrainingSession)
                .FirstOrDefaultAsync(m => m.Id == id && m.TrainingSession.UserId == userId);

            if (performedExercise == null)
            {
                return NotFound();
            }

            return View(performedExercise);
        }

        // POST: PerformedExercises/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var performedExercise = await _context.PerformedExercises
                .Include(p => p.TrainingSession)
                .FirstOrDefaultAsync(p => p.Id == id && p.TrainingSession.UserId == userId);

            if (performedExercise == null)
            {
                return NotFound();
            }

            _context.PerformedExercises.Remove(performedExercise);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PerformedExerciseExists(int id)
        {
            return _context.PerformedExercises.Any(e => e.Id == id);
        }
    }
}