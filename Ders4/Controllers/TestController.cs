using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ders4.Controllers
{
    [Route("api/ogrenciler")]
    [ApiController]
    public class TestController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TestController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult HealthCheck()
        {

            var ogrenciList = _context.Ogrenciler.ToList();
            return Ok(ogrenciList);
        }

        [HttpPost]
        public IActionResult Save(string ad, string soyad)
        {
            _context.Ogrenciler.Add(new Models.Ogrenci { Ad = ad, Soyad = soyad });
            _context.SaveChanges();
            return Ok("Kayıt Başarılı");
        }


    }
}
