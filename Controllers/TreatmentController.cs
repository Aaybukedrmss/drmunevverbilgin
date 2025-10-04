using Microsoft.AspNetCore.Mvc;

namespace DoctorPresentation.Controllers
{
    public class TreatmentController : Controller
    {
        private record TreatmentContent(string Title, string ImageUrl, string Html);

        // Statik içerik (ileride DB'den okunacak)
        private static readonly Dictionary<string, TreatmentContent> SlugToContent = new()
        {
            {
                "migren",
                new TreatmentContent(
                    "Migren Nedir",
                    "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcRM8t35qu2MtGErsx_ntC04Az1EzBnOJpq2jq93b0wMk5o7o_JKu_7QWJKMoD5qowCZK_g&usqp=CAU",
                    @"<div class='prose'>
                        <h3>Migren Nedir</h3>
                        <p>Çeken bilir, insanın hayatını en çok etkileyen hastalıklardan biri migren ağrılarıdır. Şaşırtıcı bir şekilde yaygın olan bu problem, yaşamlarının bir döneminde kadınların % 25 – 30’unu, erkeklerin ise % 15 – 20’sini etkiler.</p>
                        <p>Migren problemi yaşayan hastaların çoğu, migren atağı başlamadan önce ağrının başlamak üzere olduğunu hisseder. Aura dönemi denen bu sürecin sonrasında da migren ağrısı kapıyı çalar. Genellikle başın tek tarafını tutan bu şiddetli ağrıya, sıklıkla mide bulantısı ile birlikte ışığa, sese ve kokulara karşı aşırı bir hassasiyet eşlik eder. Kadın hastaların bir kısmında adet dönemi ile ilişkili olan atakları, açlık, stres uykusuzluk gibi faktörlerin tetiklediği biliniyor. Ayrıca çikolata, peynir, mayalı içkiler gibi migren ataklarıyla ilişkili olduğu düşünülen bazı besinler var.</p>
                        <h3>Gizemli bir Hastalık: Migren</h3>
                        <p>Aslında migrenin gizemli bir sağlık sorunu olduğu söylenebilir. Neden? Çünkü söz konusu atakların nedeni hiçbir zaman tam olarak açıklanamamıştır. Migren problemi yaşayan hastalardan elde edilmiş pek çok patolojik bulgu vardır, fakat bu patolojilerin nasıl ve neden meydana geldiğini tam olarak açıklayamıyoruz. Migren hastalarında, kanın pıhtılaşma hücreleri plateletler ve şakak bölgesindeki büyük damarlarda genişleme, kılcal damarlarda daralma gibi damar düzensizlikleri, düşük serotonin değerleri gibi sık rastlanan ortak özellikler söz konusudur. Evet, elimizde bazı klinik bulgular var ama daha önce de belirttiğim gibi, bu anormalliklerin nedenini bilmiyoruz.</p>
                        <p>Migren hastalığının, ilaçlarla tedavisi de başlı başına ayrı bir problem. Tabii buna tedavi demek doğru değil, çünkü nedeni bilinmeyen bir hastalığı ilaçlarla tedavi etmek zaten mümkün değil. Olsa olsa en fazla semptomlar baskılanabilir. O da geçici bir süre için. Migren ataklarında genelde Ergotamin ve Sumatriptan grubu ağrı kesici ilaçlar kullanılmaktadır.</p>
                        <p>Araştırmalar, kronik baş ağrısı çeken hastaların %70'inin kullandıkları ilaçlar yüzünden ağrı çektiklerini gösteriyor. Yani, baş ağrınız geçsin diye bir ilaç alıyorsunuz, ilaç başınızı daha da ağrıtıyor.</p>
                        <p>Ama tabii bunu farkına varmadığınız için bir ilaç daha yutuyorsunuz. Ağrıyı kesmek için kullanılan ilaçlara tepki -tıpta buna ‘rebound’ deniyor- ancak ağrı kesicilerin bırakılması ile son buluyor. Hatta sadece bu kısır döngüden çıkmanın bile şikâyetin ortadan kalktığını gösteren klinik çalışmalar var.</p>
                        <p>Size çarpıcı bir çalışmadan bahsetmek istiyorum. Bu çalışma, ayda otuz taneden fazla ağrı kesici ilaç kullanan hastaların, nadiren ağrı kesici kullananlardan iki kat daha fazla migren atağı yaşadığını gösteriyor ( H. Isler, “Migraine Treatment as a Cause of Chronic Migraine” in F.C. Rose, ed. Advances in Mıgraine Reserch and Therapy, New York, Raven Press, 1982). Yani, migren hastalarının yanlarından ayırmadıkları adeta şeker gibi yuttukları ağrı kesicilerin bizzat kendileri ağrıya yol açıyor. Birçok hastamda da gözlemliyorum. Bu ilaçları kestikten bir süre sonra ağrı ataklarının hem şiddetinin hem de sıklığını azaldığını fark ediyorlar. Tabii, migren ağrısının tedavisinde kullanılan ilaçların yan etkileri de ayrı bir problem. Ülser gibi mide sorunları, uyku hali, kilo alma, bulantı, kusma, ağız kuruluğu, anksiyete, depresyon ve böyle şikayetlerle devam eden upuzun bir liste…</p>
                    </div>"
                )
            },
            { "prp", new TreatmentContent("PRP Tedavisi", string.Empty, "") },
            { "mezoterapi", new TreatmentContent("Mezoterapi", string.Empty, "") },
            { "akupunktur", new TreatmentContent("Akupunktur Tedavisi", string.Empty, "") },
            { "hacamat", new TreatmentContent("Hacamat Tedavisi", string.Empty, "") }
        };

        [HttpGet("treatments/{slug}")]
        public IActionResult Details(string slug)
        {
            if (!SlugToContent.TryGetValue(slug ?? string.Empty, out var content))
            {
                return NotFound();
            }

            ViewData["Title"] = content.Title;
            ViewBag.TreatmentName = content.Title;
            ViewBag.Slug = slug;
            ViewBag.ImageUrl = content.ImageUrl;
            ViewBag.ContentHtml = content.Html;
            return View();
        }
    }
}

