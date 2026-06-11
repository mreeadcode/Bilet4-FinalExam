using Bilet4.Areas.Admin.ViewModels.Member;
using Bilet4.DAL;
using Bilet4.Models;
using Bilet4.Utilities.Enums;
using Bilet4.Utilities.Extentions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Runtime.Intrinsics.X86;
using System.Threading.Tasks;

namespace Bilet4.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class MemberController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public MemberController(AppDbContext context, IWebHostEnvironment env = null)
        {
            _context = context;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            List<Member> members = await _context.Members.ToListAsync();
            return View(members);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]

        public async Task<IActionResult> Create(CreateMemberVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            bool isExists = await _context.Members.AnyAsync(x => x.FullName == vm.FullName);

            if (isExists)
            {
                ModelState.AddModelError("FullName", "Full name is exists.");
                return View(vm);
            }

            if (!vm.Photo.CheckFileType("image/"))
            {
                ModelState.AddModelError("Photo", "Photo type is not correct.");
                return View(vm);
            }

            if (!vm.Photo.CheckFileSize(10, FileSizeType.MB))
            {
                ModelState.AddModelError("Photo", "Photo size is so large.");
                return View(vm);
            }

            Member member = new Member()
            {
                FullName = vm.FullName,
                Designation = vm.Designation,
                Image = await vm.Photo.CreateFileAsync(_env.WebRootPath, "assets", "img")
            };

            await _context.Members.AddAsync(member);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Update(int? id)
        {
            if(id is null || id < 1)
            {
                return BadRequest();
            }

            Member? member = await _context.Members.FirstOrDefaultAsync(x => x.Id == id);

            if(member is null)
            {
                return NotFound();
            }

            UpdateMemberVM vm = new UpdateMemberVM()
            {
                FullName = member.FullName,
                Designation = member.Designation,
                Image = member.Image
            };

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]

        public async Task<IActionResult> Update(int? id, UpdateMemberVM vm)
        {
            if (id is null || id < 1)
            {
                return BadRequest();
            }

            Member? member = await _context.Members.FirstOrDefaultAsync(x => x.Id == id);

            if (member is null)
            {
                return NotFound();
            }

            bool isExists = await _context.Members.AnyAsync(x => x.Id != id && x.FullName == vm.FullName);

            if (isExists)
            {
                vm.Image = member.Image;
                ModelState.AddModelError("FullName", "Full name has been used.");
                return View(vm);
            }


            if(vm.Photo is null)
            {
                if (!vm.Photo.CheckFileType("image/"))
                {
                    vm.Image = member.Image;
                    ModelState.AddModelError("Photo", "Photo type is not correct.");
                    return View(vm);
                }

                if (!vm.Photo.CheckFileSize(10, FileSizeType.MB))
                {
                    vm.Image = member.Image;
                    ModelState.AddModelError("Photo", "Photo size is so large.");
                    return View(vm);
                }

                member.Image.DeleteFile(_env.WebRootPath, "assets", "img");
                member.Image = await vm.Photo.CreateFileAsync(_env.WebRootPath, "assets", "img");
            }

            member.FullName = vm.FullName;
            member.Designation = vm.Designation;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));

        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null || id < 1)
            {
                return BadRequest();
            }

            Member? member = await _context.Members.FirstOrDefaultAsync(x => x.Id == id);

            if (member is null)
            {
                return NotFound();
            }

            _context.Members.Remove(member);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));

        }

        public async Task<IActionResult> Detail(int? id)
        {
            if (id is null || id < 1)
            {
                return BadRequest();
            }

            Member? member = await _context.Members.FirstOrDefaultAsync(x => x.Id == id);

            if (member is null)
            {
                return NotFound();
            }

            DetailMemberVM vm = new DetailMemberVM()
            {
                FullName = member.FullName,
                Designation = member.Designation,
                Image = member.Image
            };

            return View(vm);
        }
    }
}
