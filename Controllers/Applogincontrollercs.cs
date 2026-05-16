using Microsoft.AspNetCore.Mvc;
using login.Model;

namespace login.Controllers
{
    [Route("api/[Controller]")]
    [ApiController]
    public class Applogincontrollers:ControllerBase
    {
        private readonly ApploginContext _context;
        public Applogincontrollers(ApploginContext context)
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult Getlogin()
        {
            var login = _context.login.ToList();
            return Ok(login);
        }
        [HttpPost]
        public IActionResult Addlogin(loginfo login)
        {
            if(login==null)
            {
                return BadRequest("login data is not found");

            }
            _context.login.Add(login);
                _context.SaveChanges();
            return Ok(login);

        }
        [HttpPut("{id}")]
        public IActionResult Updatelogin(int id,loginfo login)
        {
            var exisitinglogin = _context.login.Find(id);
                if(exisitinglogin==null)
            {
                return NotFound("loginDataNotFound");
            }
            exisitinglogin.email = login.email;
            exisitinglogin.password = login.password;
            _context.SaveChanges();
            return Ok(login);
        }
        [HttpDelete]
        public IActionResult Deletelogin(int id)
        {
            var login= _context.login.Find(id);
            
           
            _context.SaveChanges();
            return Ok(login);
        }
        [HttpGet]
        public IActionResult GetByIdlogin(int id)
        {
            var login = _context.login.Find(id);
            if(login==null)
            {
                return NotFound("loginData not found");

            }
            _context.SaveChanges();
            return Ok(login);

        }
        
    
    }
}
