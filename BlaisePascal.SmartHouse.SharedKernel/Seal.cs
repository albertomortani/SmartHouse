using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.SmartHouse.SharedKernel
{
    public enum Seal
    {
        // Europa Occidentale e Sud
        Foca,           // Italiano / Portoghese
        Foque,          // Francese
        Foca_Spagnolo,  // Spagnolo (Foca)
        Seal,           // Inglese
        Zeehond,        // Olandese
        Seehuund,       // Tedesco
        Fóka,           // Ungherese

        // Nord Europa e Scandinavia
        Sæl,            // Danese
        Sel,            // Norvegese
        Säl,            // Svedese
        Hylje,          // Finlandese
        Látur,          // Islandese

        // Est Europa e Baltico
        Foka,           // Polacco / Croato / Albanese
        Tjuljen,        // Russo / Bulgaro (Тюлень)
        Tulonis,        // Lituano
        Ronnis,         // Lettone
        Hüljes,         // Estone
        Tuleň,          // Ceco / Slovacco

        // Asia e Medio Oriente
        Azarashi,       // Giapponese (アザラシ)
        Mulgae,         // Coreano (물개)
        Haibao,         // Cinese Mandarino (海豹)
        Phok,           // Vietnamita (Phớt)
        Phok_Thai,      // Thai (แมวน้ำ - Maew Nam, ma 'Phok' è usato in contesti scientifici)
        Fok_Turco,      // Turco (Fok)
        Kalb_Al_Bahr,   // Arabo (كلب البحر - letteralmente "Cane di mare")
        Kelev_Yam,      // Ebraico (כלב ים - letteralmente "Cane di mare")

        // Altre Lingue e Dialetti
        Muhra,          // Irlandese (Gaelico)
        Moelrhon,       // Gallese
        Arctica,        // Latino (Phoca - nome scientifico)
        Ikuma,          // Inuktitut (Eschimese)
    }
}
