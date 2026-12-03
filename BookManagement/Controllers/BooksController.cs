using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Mvc;

namespace BookManagement.Controllers
{
    public class BooksController : Controller
    {

       

        public ActionResult Index()
        {
            IEnumerable<Book> books = null;

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("http://localhost:63914/api/BookManagementAPI/");

                var responseTask = client.GetAsync("getbooks");

                responseTask.Wait();

                var result = responseTask.Result;

                if (result.IsSuccessStatusCode)
                {
                    var readTask =
                        result.Content.ReadAsAsync<IList<Book>>();

                    readTask.Wait();

                    books = readTask.Result;
                }
                else
                {
                    books = Enumerable.Empty<Book>();
                }
            }

            return View(books);
        }


    

        public ActionResult Create()
        {
            return View();
        }


        

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(
            [Bind(Include = "BookName,Author,Price,Publisher")]
            Book book)
        {
            if (ModelState.IsValid)
            {
                using (var client = new HttpClient())
                {
                    client.BaseAddress = new Uri("http://localhost:63914/api/BookManagementAPI/");

                    var postTask =
                        client.PostAsJsonAsync<Book>("postbook", book);

                    postTask.Wait();

                    var result = postTask.Result;

                    if (result.IsSuccessStatusCode)
                    {
                        return RedirectToAction("Index");
                    }
                }

                ModelState.AddModelError(string.Empty, "Server Error. Please contact administrator.");
            }

            return View(book);
        }


       

        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(
                    HttpStatusCode.BadRequest);
            }

            Book book = null;

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("http://localhost:63914/api/BookManagementAPI/");

                var responseTask =
                    client.GetAsync($"getbook/{id}");

                responseTask.Wait();

                var result = responseTask.Result;

                if (result.IsSuccessStatusCode)
                {
                    var readTask =
                        result.Content.ReadAsAsync<Book>();

                    readTask.Wait();

                    book = readTask.Result;
                }
                else
                {
                    return HttpNotFound();
                }
            }

            return View(book);
        }


        

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("http://localhost:63914/api/BookManagementAPI/");

                var deleteTask =
                    client.DeleteAsync($"deletebook/{id}");

                deleteTask.Wait();

                var result = deleteTask.Result;

                if (result.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
            }

            return RedirectToAction("Delete", new { id = id });
        }
    }
}