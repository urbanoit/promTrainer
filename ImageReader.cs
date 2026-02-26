using System.Diagnostics;

namespace PromTrainer
{
    public partial class ImageReader
    {
        public void SearchImages(List<Person> persons, string imagePath)
        {
            if (string.IsNullOrWhiteSpace(imagePath))
                throw new ArgumentException("Image-Pfad darf nicht leer sein.", nameof(imagePath));
            if (!Directory.Exists(imagePath))
                throw new DirectoryNotFoundException($"Image-Pfad {imagePath} nicht gefunden!");

            var directories = new DirectoryInfo(imagePath).GetDirectories().ToList();
            directories.ForEach(dir => Trace.WriteLine("Found image-directory: " + dir.FullName));

            var allImgFiles = new List<ImgFile>();
            foreach (var batchDirdir in directories)
            {
                Trace.WriteLine("Img-dir: " + batchDirdir.Name);
                var files = batchDirdir.GetFiles().ToList();
                //files.ForEach(f => Trace.WriteLine($"File: {f.Name}"));
                Trace.WriteLine("Image files found: " + files.Count);

                foreach (var file in files)
                {
                    var splits = file.Name.Split(' ');
                    int id = int.Parse(splits[0].ToString());
                    if (id == 0)
                        continue;

                    allImgFiles.Add(new ImgFile(id, file));
                }
            }

            // try to get for each person an appr. image oder 2!
            foreach (var person in persons)
            {
                var promiImages = allImgFiles.Where(img => img.Id == person.Id).ToList();

                if (promiImages.Count == 0)
                {
                    person.Image1 = null;
                    person.Image2 = null;
                    Trace.WriteLine($"Id/Name (NO IMG AT ALL): {person.Id} • {person.Name}");
                }

                if (promiImages.Count == 1)
                {
                    person.Image1 = new Bitmap(promiImages[0].File.FullName);
                    //person.Image2 = Properties.Resources.img_not_found;
                    Trace.WriteLine($"Id/person (only 1 image): {person.Id} • {person.Name}");
                }

                if (promiImages.Count >= 2)
                {
                    person.Image1 = new Bitmap(promiImages[0].File.FullName);
                    person.Image2 = new Bitmap(promiImages[1].File.FullName);
                }

                if (promiImages.Count > 2)                
                    Trace.WriteLine($"Id/Name (more than 2): {person.Id} • {person.Name}");                     
            }
        }
    }
}