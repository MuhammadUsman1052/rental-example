namespace RentalSystem.Base
{
    public static class Helper
    {
        public async static Task<string> UploadImages(IFormFile file, string folderName, IWebHostEnvironment _webHostEnvironment)
        {
            string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, $"uploads/{folderName}");
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            return $"/uploads/{folderName}/" + uniqueFileName;
        }
    }
}
