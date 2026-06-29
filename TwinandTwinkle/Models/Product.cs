using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations.Schema;

namespace TwinandTwinkle.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public string? ImageUrl { get; set; }

        // Database column
        public string? GalleryImages { get; set; }

        // Helper property for views
        [NotMapped]
        public List<string> GalleryImagesList
        {
            get
            {
                return !string.IsNullOrEmpty(GalleryImages)
                    ? JsonConvert.DeserializeObject<List<string>>(GalleryImages)
                    : new List<string>();
            }
        }

    }

}


