using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Bilet4.Models;
using Bilet4.DAL;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Bilet4.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {

        List<Member> members = await _context.Members.ToListAsync();

        return View(members);
    }

    
}
