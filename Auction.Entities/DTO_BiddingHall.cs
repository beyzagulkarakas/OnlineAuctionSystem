

namespace Auction.Entities
{
    public class DTO_BiddingHall
    {
        public class ProductViewModel
        {
            public int Id { get; set; }
            public string UrunAdi { get; set; }
            public string Aciklama { get; set; }
            public decimal BaslangicFiyati { get; set; }
            public decimal EnYuksekTeklif { get; set; }
            public string Kazanan { get; set; }
            public DateTime AcilisTarihi { get; set; }
            public DateTime BitisTarihi { get; set; }
            public string BaslangicFiyatiTL => $"{BaslangicFiyati:N2} TL"; // Örn: 1.500,00 TL
            public string EnYuksekTeklifTL => EnYuksekTeklif > 0 ? $"{EnYuksekTeklif:N2} TL" : "Teklif Yok";
        }

        public class MyBidViewModel
        {
            public int BidId { get; set; }
            public string UrunAdi { get; set; }
            public decimal Teklifim { get; set; }
            public string TeklifimTL => $"{Teklifim:N2} TL";
            public DateTime BitisTarihi { get; set; }
            public string Durum { get; set; }
        }


    }
}
