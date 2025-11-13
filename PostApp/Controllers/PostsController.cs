using Microsoft.AspNetCore.Mvc;
using PostApp.Data;
using PostApp.Models;
using System.Linq;

namespace PostApp.Controllers
{
    public class PostsController : Controller
    {
        // LIST + SEARCH + SORT
        public IActionResult Index(string search, string sort)
        {
            var posts = Database.Load();

            // Search
            if (!string.IsNullOrEmpty(search))
            {
                posts = posts
                    .Where(p => p.Name.ToLower().Contains(search.ToLower()))
                    .ToList();
            }

            // Sort
            if (sort == "asc")
                posts = posts.OrderBy(p => p.Name).ToList();
            else if (sort == "desc")
                posts = posts.OrderByDescending(p => p.Name).ToList();

            ViewBag.Search = search;
            ViewBag.Sort = sort;

            return View(posts);
        }

        // CREATE GET
        public IActionResult Create()
        {
            return View(new Post());
        }

        // CREATE POST
        [HttpPost]
        public IActionResult Create(Post post)
        {
            if (!ModelState.IsValid || string.IsNullOrEmpty(post.Name) || string.IsNullOrEmpty(post.Description))
            {
                ViewBag.Error = "Name và Description là bắt buộc!";
                return View(post);
            }

            var posts = Database.Load();
            posts.Add(post);
            Database.Save(posts);

            return RedirectToAction("Index");
        }

        // EDIT GET
        public IActionResult Edit(string id)
        {
            var posts = Database.Load();
            var post = posts.FirstOrDefault(p => p.Id == id);

            if (post == null)
                return NotFound();

            return View(post);
        }

        // EDIT POST
        [HttpPost]
        public IActionResult Edit(Post updated)
        {
            var posts = Database.Load();
            var post = posts.FirstOrDefault(p => p.Id == updated.Id);

            if (post == null)
                return NotFound();

            post.Name = updated.Name;
            post.Description = updated.Description;
            post.ImageUrl = updated.ImageUrl;

            Database.Save(posts);
            return RedirectToAction("Index");
        }

        // DELETE POST
        [HttpPost]
        public IActionResult Delete(string id)
        {
            var posts = Database.Load();
            posts = posts.Where(p => p.Id != id).ToList();

            Database.Save(posts);
            return RedirectToAction("Index");
        }
    }
}
