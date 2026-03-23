using System.Collections.Generic;

namespace FinalProject.Models
{
    public  class ProductCatalog
    {
        public static List<ProductProperties> All = new()
        {
            // T-SHIRTS
            new ProductProperties{ Id=1, Category="TShirt", Name="White T-Shirt — Cat Print", ImageFile="Image (21).jpg", Price=13, HasSizes=true },
            new ProductProperties{ Id=2, Category="TShirt", Name="White T-Shirt — Cute Print", ImageFile="Image (22).jpg", Price=13, HasSizes=true },
            new ProductProperties{ Id=3, Category="TShirt", Name="Kids T-Shirt — Dinosaur Print", ImageFile="Image (23).jpg", Price=7, HasSizes=true },
            new ProductProperties{ Id=4, Category="TShirt", Name="Women T-Shirt — Rabbit Print", ImageFile="Image (24).jpg", Price=13, HasSizes=true },
            new ProductProperties{ Id=5, Category="TShirt", Name="Kids T-Shirt — Dog Print", ImageFile="Image (25).jpg", Price=7, HasSizes=true },
            new ProductProperties{ Id=6, Category="TShirt", Name="Kids T-Shirt — Chameleon Print", ImageFile="Image (26).jpg", Price=7, HasSizes=true },
            new ProductProperties{ Id=7, Category="TShirt", Name="Women T-Shirt — Cherry Print", ImageFile="Image (27).jpg", Price=13, HasSizes=true },
            new ProductProperties{ Id=8, Category="TShirt", Name="Kids T-Shirt — Octopus Print", ImageFile="Image (28).jpg", Price=7, HasSizes=true },

            // TOTE BAGS
            new ProductProperties{ Id=101, Category="Tote", Name="Cute Tote Bag — Cherry Print", ImageFile="Image (29).jpg", Price=6 },
            new ProductProperties{ Id=102, Category="Tote", Name="Cute Black Tote Bag — Chameleon Print", ImageFile="Image (30).jpg", Price=6 },
            new ProductProperties{ Id=103, Category="Tote", Name="Cute Black Tote Bag — Rabbit Print", ImageFile="Image (31).jpg", Price=6 },
            new ProductProperties{ Id=104, Category="Tote", Name="Cute Tote Bag — Rabbit Print", ImageFile="Image (32).jpg", Price=6 },
            new ProductProperties{ Id=105, Category="Tote", Name="Beach Tote — Blue Seashell Print", ImageFile="Image (33).jpg", Price=6 },
            new ProductProperties{ Id=106, Category="Tote", Name="Cute Tote Bag — Gray Whale Print", ImageFile="Image (34).jpg", Price=6 },
            new ProductProperties{ Id=107, Category="Tote", Name="Cute Tote Bag — Small Dog Print", ImageFile="Image (35).jpg", Price=6 },
            new ProductProperties{ Id=108, Category="Tote", Name="Beach Tote — Crab Print", ImageFile="Image (36).jpg", Price=6 },
            new ProductProperties{ Id=109, Category="Tote", Name="Cute Tote Bag — Pink Cute Dragon Print", ImageFile="Image (37).jpg", Price=6 },
            new ProductProperties{ Id=110, Category="Tote", Name="Cute Tote Bag — Gray Cat Print", ImageFile="Image (38).jpg", Price=6 },
            new ProductProperties{ Id=111, Category="Tote", Name="Beach Tote — Crab Print", ImageFile="Image (39).jpg", Price=6 },
            new ProductProperties{ Id=112, Category="Tote", Name="Cute Tote — Pink Octopus Print", ImageFile="Image (40).jpg", Price=6 },
            new ProductProperties{ Id=113, Category="Tote", Name="Black Beach Tote — Starfish Print", ImageFile="Image (53).jpg", Price=6 },

            // STICKERS
            new ProductProperties{ Id=201, Category="Sticker", Name="Sticker", ImageFile="Image (41).jpg", Price=0.10m },
            new ProductProperties{ Id=202, Category="Sticker", Name="Sticker", ImageFile="Image (42).jpg", Price=0.10m },
            new ProductProperties{ Id=203, Category="Sticker", Name="Sticker", ImageFile="Image (43).jpg", Price=0.10m },
            new ProductProperties{ Id=204, Category="Sticker", Name="Sticker", ImageFile="Image (44).jpg", Price=0.10m },
            new ProductProperties{ Id=205, Category="Sticker", Name="Sticker", ImageFile="Image (45).jpg", Price=0.10m },
            new ProductProperties{ Id=206, Category="Sticker", Name="Sticker", ImageFile="Image (46).jpg", Price=0.10m },
            new ProductProperties{ Id=207, Category="Sticker", Name="Sticker", ImageFile="Image (47).jpg", Price=0.10m },
            new ProductProperties{ Id=208, Category="Sticker", Name="Sticker", ImageFile="Image (48).jpg", Price=0.10m },
            new ProductProperties{ Id=209, Category="Sticker", Name="Sticker", ImageFile="Image (49).jpg", Price=0.10m },
            new ProductProperties{ Id=210, Category="Sticker", Name="Sticker", ImageFile="Image (50).jpg", Price=0.10m },
            new ProductProperties{ Id=211, Category="Sticker", Name="Sticker", ImageFile="Image (51).jpg", Price=0.10m },
            new ProductProperties{ Id=212, Category="Sticker", Name="Sticker", ImageFile="Image (52).jpg", Price=0.10m },

            // INSTANT DELIVERY
            new ProductProperties{ Id=301, Category="Instant", Name="Vase with Pink Flowers", ImageFile="Image (54).jpg", Price=25 },
            new ProductProperties{ Id=302, Category="Instant", Name="Beautiful Girl — Pencil Drawing", ImageFile="Image (55).jpg", Price=20 },
            new ProductProperties{ Id=303, Category="Instant", Name="Young Woman — Pencil Drawing", ImageFile="Image (56).jpg", Price=20 },
        };
    }
}
