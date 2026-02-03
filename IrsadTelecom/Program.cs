namespace IrsadTelecom
{
    public class Program
    {
       public static void Main(string[] args)
        {
            User nijat = new("nijat");
            ProfileController profiles = new();

            Telephone iphone = new("Apple", "Iphone14Pro", 2500.99m, "356789012345670");
            Telephone xiaomi = new("Xiaomi", "S27", 350.00m, "356789012345670");
            Telephone nokia = new("Nokia", "Xperia-Z", 78.99m, "863450219876543");

            Computer asus = new("Asus", "FlexBook2", 899.99m, "00:1A:2B:3C:4D:5E");
            Computer imac = new("Imac", "Macintosh2005", 7899.99m, "A4:C3:F0:9B:12:77");
            Computer hp = new("HP", "RandomSillyModel2302", 6969.99m, "DE:AD:BE:EF:CA:FE");
            ProductController products = new();
            products.Products.AddRange(iphone, xiaomi, nokia, asus, imac, hp);

            Menu menu = new(profiles, products);
            Admin admin = new(menu);
            menu.Admin = admin;
            profiles.profiles.AddRange(admin, nijat);
            menu.Entry();

            // IMEI @"^\d{15}$" MACAddress  @"^([0-9A-Fa-f]{2}([-:])){5}[0-9A-Fa-f]{2}$"

        }
    }
}
