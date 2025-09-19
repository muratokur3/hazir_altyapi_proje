namespace MVC.Models
{
    public class ProductViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ShortDescription { get; set; }
        public decimal Price { get; set; }
        public List<string> Categories { get; set; }

        public string MainImageUrl { get; set; } = "https://www.greatplacetowork.com/modules/mod_raxo_related_articles/tools/noimage-medium.png";
        public List<string> GalleryImageUrls { get; set; } = new List<string>
    {
        "https://festival.sundance.org/program/images/image_placeholder.png",
        "https://www.solaredge.com/sites/master/files/styles/tiny_convert/public/Placeholders/Placeholder-4-3.jpg?itok=yIzzHEkp",
        "https://avatars.mds.yandex.net/i?id=53d5fd5e2ef68219ca7db01e6b590cbb40075978-5316879-images-thumbs&n=13"
    };
    }
}
