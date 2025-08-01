using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using layout.Models;

namespace layout.Controllers;

public class HomeController : Controller
{
	public IActionResult Index()
	{
		return View();
	}

	public IActionResult Privacy()
	{
		return View();
	}

	[HttpPost]
	public async Task<IActionResult> UploadVideo(IFormFile video_file)
	{
		if (video_file != null && video_file.Length > 0)
		{
			var file_path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads", video_file.FileName);

			using (var stream = new FileStream(file_path, FileMode.Create))
			{
				await video_file.CopyToAsync(stream);
			}

			ViewBag.Message = "Video yukleme basarili.";
		}
		else
		{
			ViewBag.Message = "Video yukleme basarisiz.";
		}

		return Redirect("UploadImages");
	}

	public IActionResult UploadVideo()
	{
		return View();
	}

	[HttpPost]
	public async Task<IActionResult> UploadImages(List<IFormFile> image_files)
	{
		if (image_files != null && image_files.Count > 0)
		{
			foreach (var file in image_files)
			{
				if (file.Length > 0)
				{
					// Dosyayı kaydetme işlemi
					var fileName = Path.GetFileName(file.FileName);
					var filePath = Path.Combine("wwwroot/uploads", fileName);

					using (var stream = new FileStream(filePath, FileMode.Create))
					{
						await file.CopyToAsync(stream);
					}
				}
			}

			return RedirectToAction("Output");
		}

		ModelState.AddModelError("", "Lütfen en az bir dosya seçin.");
		return View();
	}

	public IActionResult UploadImages()
	{
		return View();
	}

	public IActionResult CVideo()
	{
		return View();
	}

	[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
	public IActionResult Error()
	{
		return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
	}
}
