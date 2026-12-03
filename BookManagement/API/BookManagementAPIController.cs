using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace BookManagement.API
{
    public class BookManagementAPIController : ApiController
    {
        BookDBEntities db = new BookDBEntities();
        

        [HttpGet]
        [Route("api/BookManagementAPI/getbooks")]
        public IHttpActionResult Get()
        {
            return Ok(db.Books.ToList());
        }


        
        [HttpGet]
        [Route("api/BookManagementAPI/getbook/{id}")]
        public IHttpActionResult Get(int id)
        {
            Book book = db.Books.Find(id);

            if (book == null)
            {
                return NotFound();
            }

            return Ok(book);
        }


        

        [HttpPost]
        [Route("api/BookManagementAPI/postbook")]
        public IHttpActionResult Post([FromBody] Book book)
        {
            if (book == null)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            db.Books.Add(book);
            db.SaveChanges();

            return Ok(200);
        }


     

        [HttpDelete]
        [Route("api/BookManagementAPI/deletebook/{id}")]
        public IHttpActionResult Delete(int id)
        {
            Book book = db.Books.Find(id);

            if (book == null)
            {
                return NotFound();
            }

            db.Books.Remove(book);
            db.SaveChanges();

            return Ok(book);
        }
    }
}



