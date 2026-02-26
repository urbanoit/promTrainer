namespace PromTrainer
{
    public class ImgFile
    {
        public ImgFile(int id, FileInfo info)
        {
            Id = id;
            File = info;
        }

        public int Id {  get; private set; }
        public FileInfo File { get; private set; }
    }
}