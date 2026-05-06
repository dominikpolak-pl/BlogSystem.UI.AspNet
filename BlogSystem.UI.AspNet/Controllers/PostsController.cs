using BlogSystem.Database;
using BlogSystem.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BlogSystem.UI.AspNet.Controllers
{
    [Authorize(Roles = "Admin,Author")]
    public class PostsController : Controller
    {
        private readonly Db _context;

        private readonly UserManager<ApplicationUser> _userManager;

        public PostsController(Db context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }
        [AllowAnonymous]
        // GET: Posts
        public async Task<IActionResult> Index()
        {
            var db = _context.Posts.Include(p => p.Author);
            return View(await db.ToListAsync());
        }

        [AllowAnonymous]
        // GET: Posts/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var post = await _context.Posts
                .Include(p => p.Author)
                .FirstOrDefaultAsync(m => m.PostId == id);
            if (post == null)
            {
                return NotFound();
            }

            return View(post);
        }

        // GET: Posts/Create
        public async Task<IActionResult> Create()
        {
            // W PostsController.cs (metoda Create GET)
            var userId = _userManager.GetUserId(User);
            var author = await _context.Authors.FirstOrDefaultAsync(a => a.ApplicationUserId == userId);
            ViewBag.CurrentAuthorId = author?.AuthorId; // To musi tu być!
            return View();
        }

        // POST: Posts/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Title,Content,AuthorId")] Post post)
        {
            var userID = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(userID)) return Unauthorized();

            var author = await _context.Authors.FirstOrDefaultAsync(a => a.ApplicationUserId == userID);

            if (author == null)
            {
                ModelState.AddModelError(
                string.Empty,
                "Zalogowany użytkownik nie jest przypisany do żadnego autora. Nie można utworzyć posta.");
                return View(post);
            }

            post.AuthorId = author.AuthorId;

            ModelState.Remove(nameof(post.AuthorId));
            ModelState.Remove(nameof(post.Author)); // Usuwamy nawigację z walidacji
            ModelState.Remove(nameof(post.FullName)); // Usuwamy FullName jeśli sprawia problemy

            // Debugowanie błędów walidacji
            var errors = ModelState.Values.SelectMany(v => v.Errors);
            foreach (var error in errors)
            {
                Console.WriteLine(error.ErrorMessage);
            }

            if (!ModelState.IsValid)
            {
                ViewBag.CurrentAuthorId = author.AuthorId;
                return View(post);
            }
            _context.Add(post);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Posts/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var post = await _context.Posts
            .Include(p => p.Author)
            .FirstOrDefaultAsync(p => p.PostId == id);
            if (post == null) return NotFound();
            if (!CanEdit(post)) return Forbid();
            return View(post);
        }

        // POST: Posts/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("PostId,FullName,Title,Content,AuthorId")] Post post)
        {
            if (id != post.PostId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(post);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PostExists(post.PostId))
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
            ViewData["AuthorId"] = new SelectList(_context.Authors, "AuthorId", "ApplicationUserId", post.AuthorId);
            if (!CanEdit(post)) return Forbid();

            return View(post);
        }

        // GET: Posts/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var post = await _context.Posts
                .Include(p => p.Author)
                .FirstOrDefaultAsync(m => m.PostId == id);
            if (post == null)
            {
                return NotFound();
            }

            return View(post);
        }

        // POST: Posts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var post = await _context.Posts.FindAsync(id);
            if (post != null)
            {
                _context.Posts.Remove(post);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PostExists(int id)
        {
            return _context.Posts.Any(e => e.PostId == id);
        }

        private bool CanEdit(Post post)
        {
            if (User.IsInRole("Admin")) return true;

            var userId = _userManager.GetUserId(User);
            return post.Author?.ApplicationUserId == userId;
        }
    }
}
