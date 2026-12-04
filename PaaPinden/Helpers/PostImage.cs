namespace PaaPinden.Helpers
{
    public static class PostImage
    {
        public static string GetImageSource(byte[]? image)
        {
            if (image == null || image.Length < 12)
            {
                return string.Empty;
            }

            string format;
            if (image[0] == 255 && image[1] == 216 && image[2] == 255) format = "jpeg";
            else if (image[0] == 137 && image[1] == 80 && image[2] == 78 && image[3] == 71) format = "png";
            else if (image[0] == 71 && image[1] == 73 && image[2] == 70) format = "gif";
            else if (image[0] == 82 && image[1] == 73 && image[2] == 70 && image[3] == 70
                && image[8] == 87 && image[9] == 69 && image[10] == 66 && image[11] == 80) format = "webp";
            else return string.Empty;

            return $"data:image/{format};base64,{Convert.ToBase64String(image)}";
        }
    }
}
