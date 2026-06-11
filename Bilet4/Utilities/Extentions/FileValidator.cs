using Bilet4.Utilities.Enums;
using System.Threading.Tasks;

namespace Bilet4.Utilities.Extentions
{
    public static class FileValidator
    {
        public static bool CheckFileType( this IFormFile file, string fileType)
        {
            if (file.ContentType.Contains(fileType))
            {
                return true;
            }
            return false;
        }
        
        
        
        public static bool CheckFileSize( this IFormFile file, decimal size, FileSizeType sizeType)
        {
            switch (sizeType)
            {
                case FileSizeType.KB:
                    return file.Length <= size * 1024;
                case FileSizeType.MB:
                    return file.Length <= size * 1024 * 1024;
                case FileSizeType.GB:
                    return file.Length <= size * 1024 * 1024 * 1024;
                
            }
            return false;
        }

        public static async Task<string> CreateFileAsync( this IFormFile file, params string[] roots )
        {
            string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);

            string filePath = string.Empty;

            foreach (var item in roots)
            {
                filePath = Path.Combine(filePath, item);
            }
            filePath = Path.Combine(filePath, fileName);

            using(FileStream fs = new(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fs);
            }

            return fileName;
        }

        public static void DeleteFile( this string fileName, params string[] roots )
        {
            string filePath = string.Empty;

            foreach (var item in roots)
            {
                filePath = Path.Combine(filePath, item);
            }
            filePath = Path.Combine(filePath, fileName);

            File.Delete(filePath);
        }

        
    }
}
