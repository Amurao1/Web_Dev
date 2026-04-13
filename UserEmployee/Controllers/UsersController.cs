using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserEmployee.Data;
using UserEmployee.Models;
using UserEmployee.DTOs;

namespace UserEmployee.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UsersController(AppDbContext context)
        {
            _context = context;
        }
        // get:/Read /pagination
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserReadDto>>> GetUsers(int pageNumber = 1, int pageSize = 10)
        {
            if ( pageNumber <1) pageNumber = 1;
            if (pageSize < 1) pageSize = 10;
            if (pageSize >50) pageSize = 50;

            var users = await _context.Users
                .OrderBy(u => u.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var userDtos = users.Select(u => new UserReadDto 
            {
                Id = u.Id,
                Name = u.Name,
                Email = u.Email,
                Phone = u.Phone,
                CreatedAt= u.CreatedAt,
            });

            return Ok(userDtos);
        }
        //get specific ID
        [HttpGet("{id}")]
        public async Task<ActionResult<UserReadDto>> GetUser(int id) 
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null) 
            { 
                return NotFound(); 
            }

            var userDto = new UserReadDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Phone = user.Phone,
                CreatedAt = user.CreatedAt,
            };

            return Ok(userDto);

        }

        // post
        [HttpPost]
        public async Task<ActionResult<UserReadDto>> PostUser(UserCreateDto userDto) 
        {
            var user = new User
            {
                Name = userDto.Name,
                Email = userDto.Email,
                Phone = userDto.Phone,
                Salary = userDto.Salary,
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var responseDto = new UserReadDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Phone = user.Phone,
                CreatedAt = user.CreatedAt
            };

            return CreatedAtAction(nameof(GetUser), new {id =  user.Id}, responseDto);
            
        }
        // Put/update
        [HttpPut("{id}")]
        public async Task<IActionResult> PutUser(int id, UserUpdateDto userDto)
        {
            var userInDB = await _context.Users.FindAsync(id);

            if (userInDB == null) 
            {
                return NotFound();
            }

            userInDB.Name = userDto.Name;
            userInDB.Email = userDto.Email;
            userInDB.Phone = userDto.Phone;
            userInDB.Salary = userDto.Salary;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException) 
            {
                if (!UserExists(id)) return NotFound();
                else throw;
            }

            return NoContent();
        }
        //Delete
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool UserExists(int id)
        {
            return _context.Users.Any(e => e.Id == id);
        }
    }
}
