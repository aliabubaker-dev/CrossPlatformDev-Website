using PersonalInformation.Models;

namespace PersonalInformation.Services;

public sealed class LocationService
{
    private readonly IReadOnlyList<LocationInfo> _all;
    private readonly Dictionary<string, LocationInfo> _bySlug;

    public LocationService()
    {
        var handwritten = BuildLocations();
        _all = [.. handwritten, .. BuildCanadianCities(handwritten)];
        _bySlug = _all.ToDictionary(l => l.Slug, StringComparer.OrdinalIgnoreCase);
    }

    public IReadOnlyList<LocationInfo> All => _all;

    public LocationInfo? GetBySlug(string? slug) =>
        slug is not null && _bySlug.TryGetValue(slug, out var l) ? l : null;

    public IEnumerable<LocationInfo> ByCountry(string countryCode) =>
        _all.Where(l => l.CountryCode == countryCode);

    public IEnumerable<LocationInfo> GetRelated(LocationInfo location) =>
        location.RelatedSlugs.Select(GetBySlug).OfType<LocationInfo>();

    private static IReadOnlyList<LocationInfo> BuildLocations() =>
    [
        // ===================== KURDISTAN REGION / IRAQ =====================
        new LocationInfo
        {
            Slug = "erbil",
            City = "Erbil",
            Region = "Kurdistan Region",
            Country = "Iraq",
            CountryCode = "IQ",
            Tagline = "Websites, mobile apps and POS systems for Erbil businesses.",
            Intro = "Erbil is the capital of the Kurdistan Region and one of its busiest commercial cities. Shops, restaurants, clinics and service companies here are moving online fast, and customers now search Google and Facebook before they visit or call.",
            LocalAngle = "I work with Erbil businesses online by video call and chat, so you deal directly with the developer who builds your project and stays available after launch.",
            LocalNeeds =
            [
                "Supermarkets and retail shops that need POS and stock tracking",
                "Restaurants, clinics and companies that need a website customers can find on Google",
                "Businesses that want a mobile app for orders or bookings",
                "Owners with several branches who want one dashboard for sales and staff"
            ],
            RelatedSlugs = ["sulaymaniyah", "duhok", "kirkuk"],
            LocalFaq = new("Can you build a POS system for a supermarket or shop in Erbil?",
                "Yes. I build point-of-sale and inventory systems covering products, stock levels, sales, staff roles and daily reports. My Zema Supermarket project is an example you can see in the portfolio.")
        },
        new LocationInfo
        {
            Slug = "sulaymaniyah",
            City = "Sulaymaniyah",
            Region = "Kurdistan Region",
            Country = "Iraq",
            CountryCode = "IQ",
            Tagline = "Custom websites, apps and business software in Sulaymaniyah.",
            Intro = "Sulaymaniyah is one of the largest cities in the Kurdistan Region and is known for its universities, cafes and creative community. That makes it a good place for studios, institutes, shops and start-ups that want a strong online presence.",
            LocalAngle = "Projects are handled online, with regular updates by chat and video, so you can follow progress without leaving your business.",
            LocalNeeds =
            [
                "Creative studios and freelancers who need a portfolio website",
                "Schools, institutes and clinics that need booking and management software",
                "Online shops that want a storefront and order management",
                "Start-ups planning a first mobile app"
            ],
            RelatedSlugs = ["erbil", "kirkuk", "duhok"],
            LocalFaq = new("Can my website work in Kurdish, Arabic and English?",
                "Yes. I can build multi-language websites with right-to-left layout support, so visitors can switch between languages.")
        },
        new LocationInfo
        {
            Slug = "duhok",
            City = "Duhok",
            Region = "Kurdistan Region",
            Country = "Iraq",
            CountryCode = "IQ",
            Tagline = "Websites and business systems for Duhok hotels, shops and companies.",
            Intro = "Duhok is in the north of the Kurdistan Region, close to the Turkish border, and is a centre for trade, tourism and hospitality. Hotels, restaurants, travel services and importers all benefit from being easy to find online.",
            LocalAngle = "I build sites that load quickly on mobile, since most customers browse on their phones, and that are set up so Google can understand your business and location.",
            LocalNeeds =
            [
                "Hotels, restaurants and tour services that want online enquiries or bookings",
                "Trading and import companies that need inventory and invoicing software",
                "Shops that want a POS system and sales reports",
                "Local brands that want a professional website and Google Business Profile"
            ],
            RelatedSlugs = ["erbil", "sulaymaniyah", "kirkuk"],
            LocalFaq = new("Can you help my Duhok business show up on Google?",
                "I build fast, search-friendly websites and can guide you through setting up your Google Business Profile so your business appears when people search for your services and city.")
        },
        new LocationInfo
        {
            Slug = "kirkuk",
            City = "Kirkuk",
            Region = "Kirkuk Governorate",
            Country = "Iraq",
            CountryCode = "IQ",
            Tagline = "Software and websites for businesses in Kirkuk.",
            Intro = "Kirkuk is a major city in northern Iraq with a long history as a trading and energy centre. Local shops, contractors and service companies increasingly need reliable software and a website that earns customers' trust.",
            LocalAngle = "Everything from the first call to launch and support can be done remotely, so distance is not a barrier to working together.",
            LocalNeeds =
            [
                "Retail and wholesale businesses that need inventory and POS",
                "Contractors and service companies that need staff scheduling and reports",
                "Companies that need their first professional website",
                "Businesses that want a simple mobile app for customers or staff"
            ],
            RelatedSlugs = ["erbil", "sulaymaniyah", "baghdad"],
            LocalFaq = new("How do we work together if I am not in the same city?",
                "We start with a discovery call by video or phone, then I share designs and working builds online for your feedback. Deployment, team training and support are all done remotely.")
        },
        new LocationInfo
        {
            Slug = "baghdad",
            City = "Baghdad",
            Region = "Baghdad Governorate",
            Country = "Iraq",
            CountryCode = "IQ",
            Tagline = "Business systems, apps and websites for Baghdad companies.",
            Intro = "Baghdad is Iraq's capital and largest city, home to everything from large retail chains to small professional offices. Businesses here often need software that can handle many products, many staff and sometimes several branches.",
            LocalAngle = "I design systems around how your business already works, then keep improving them after launch based on what your team actually uses.",
            LocalNeeds =
            [
                "Retail chains that need one system for several branches",
                "Wholesalers and distributors that need inventory and invoicing",
                "Companies that want dashboards and reporting for management",
                "Online stores and service businesses that need a modern website"
            ],
            RelatedSlugs = ["kirkuk", "erbil", "sulaymaniyah"],
            LocalFaq = new("Can one system manage several branches?",
                "Yes. A business system can track stock, sales and staff across branches, with permissions per role and combined reports for the owner.")
        },

        // ===================== CANADA =====================
        new LocationInfo
        {
            Slug = "toronto",
            City = "Toronto",
            Region = "Ontario",
            Country = "Canada",
            CountryCode = "CA",
            Tagline = "Custom websites, apps and POS software for Toronto businesses.",
            Intro = "Toronto is Canada's largest city and a very competitive market, where small businesses compete for attention online with many agencies and larger brands. A fast, well-built website and the right software can help you stand out.",
            LocalAngle = "As one developer rather than a large agency, I keep projects personal, communicate directly, and give you a clear quote after a free discovery call.",
            LocalNeeds =
            [
                "Restaurants, retail shops and service businesses that need a website and POS",
                "Small and mid-sized companies that need internal tools and dashboards",
                "Start-ups that need a mobile app or web app MVP",
                "Businesses that want to rank for local searches on Google"
            ],
            RelatedSlugs = ["ottawa", "vancouver", "calgary"],
            LocalFaq = new("How much does a website cost for a Toronto business?",
                "It depends on the number of pages, features and integrations. My guide to website costs in Canada explains typical ranges, and after a free discovery call I give you a clear quote.")
        },
        new LocationInfo
        {
            Slug = "vancouver",
            City = "Vancouver",
            Region = "British Columbia",
            Country = "Canada",
            CountryCode = "CA",
            Tagline = "Websites, mobile apps and online stores for Vancouver businesses.",
            Intro = "Vancouver combines a strong tech and start-up scene with tourism, hospitality and a growing e-commerce sector. Businesses here need websites and apps that look polished and work well on every device.",
            LocalAngle = "I build for performance and mobile first, which matters for customers who browse and book on their phones.",
            LocalNeeds =
            [
                "Start-ups that need a mobile app or web platform",
                "Hospitality and tourism businesses that need online booking or enquiries",
                "E-commerce brands that need a custom storefront",
                "Service companies that want a fast, search-friendly website"
            ],
            RelatedSlugs = ["calgary", "edmonton", "toronto"],
            LocalFaq = new("Can you build an Android and iOS app for my Vancouver start-up?",
                "Yes. I build cross-platform and native Android apps, and can take you from wireframes to a published app on the store.")
        },
        new LocationInfo
        {
            Slug = "calgary",
            City = "Calgary",
            Region = "Alberta",
            Country = "Canada",
            CountryCode = "CA",
            Tagline = "Internal tools, websites and apps for Calgary companies.",
            Intro = "Calgary's economy spans energy, construction, professional services and a growing tech community. Many of these businesses run on spreadsheets and email where a custom tool would save hours every week.",
            LocalAngle = "I like replacing repetitive manual work with simple, reliable software that your team will actually use.",
            LocalNeeds =
            [
                "Contractors and field-service companies that need scheduling and job tracking",
                "Companies that need dashboards and automated reports",
                "Businesses that need an internal tool to replace spreadsheets",
                "Local firms that need a professional website"
            ],
            RelatedSlugs = ["edmonton", "vancouver", "toronto"],
            LocalFaq = new("Can you build an internal tool for my Calgary company?",
                "Yes. I build custom internal tools such as inventory, scheduling, approval and reporting systems, tailored to your workflow. My portfolio includes internal tools I have built.")
        },
        new LocationInfo
        {
            Slug = "edmonton",
            City = "Edmonton",
            Region = "Alberta",
            Country = "Canada",
            CountryCode = "CA",
            Tagline = "Websites, POS and business software for Edmonton businesses.",
            Intro = "Edmonton is Alberta's capital, with strong construction, education, government services and retail sectors. Local businesses need dependable software and a website that brings in new customers.",
            LocalAngle = "After launch I stay available for fixes and improvements, so your software keeps up as your business grows.",
            LocalNeeds =
            [
                "Retail and food businesses that need POS and inventory",
                "Trades and construction companies that need a website and quote forms",
                "Clinics, schools and studios that need booking systems",
                "Companies that need ongoing IT and software support"
            ],
            RelatedSlugs = ["calgary", "vancouver", "ottawa"],
            LocalFaq = new("Do you provide support after the website or app is launched?",
                "Yes. I offer maintenance, bug fixes, feature updates and IT support after launch, so you are not left on your own.")
        },
        new LocationInfo
        {
            Slug = "ottawa",
            City = "Ottawa",
            Region = "Ontario",
            Country = "Canada",
            CountryCode = "CA",
            Tagline = "Accessible, bilingual-ready websites and apps for Ottawa organizations.",
            Intro = "Ottawa is Canada's capital, with many professional firms, non-profits and small businesses serving both English and French speakers. Clear, accessible and fast websites matter here.",
            LocalAngle = "I can build websites that support more than one language and follow good accessibility practice, so every visitor can use them.",
            LocalNeeds =
            [
                "Professional services firms that need a credible website",
                "Non-profits and associations that need a simple site and forms",
                "Small businesses that need online booking or e-commerce",
                "Organizations that need English and French content"
            ],
            RelatedSlugs = ["toronto", "edmonton", "calgary"],
            LocalFaq = new("Can my Ottawa website be in English and French?",
                "Yes. I can build multi-language websites with language switching, so visitors can read your content in English or French.")
        }
    ];

    // slug, city, province, one-line description of the city
    private static readonly (string Slug, string City, string Province, string About)[] CanadianCities =
    [
        // Ontario
        ("mississauga", "Mississauga", "Ontario", "a large city west of Toronto with a busy mix of retail, logistics and professional services"),
        ("brampton", "Brampton", "Ontario", "one of Canada's fastest-growing cities, with a large and diverse small business community"),
        ("hamilton", "Hamilton", "Ontario", "a port city with a steel heritage, universities and a growing tech and arts scene"),
        ("london-ontario", "London", "Ontario", "a southwestern Ontario city known for its universities, hospitals and strong small-business base"),
        ("markham", "Markham", "Ontario", "a York Region city with a well-known concentration of technology companies"),
        ("vaughan", "Vaughan", "Ontario", "a York Region city north of Toronto with large retail and logistics sectors"),
        ("kitchener", "Kitchener", "Ontario", "part of the Waterloo Region tech corridor, with many start-ups and manufacturers"),
        ("windsor", "Windsor", "Ontario", "a border city across from Detroit with strong automotive and cross-border trade"),
        ("niagara-falls", "Niagara Falls", "Ontario", "a major tourism destination with hotels, restaurants and attractions"),
        ("st-catharines", "St. Catharines", "Ontario", "a Niagara Region city with wineries, manufacturing and a university"),
        // Quebec
        ("montreal", "Montreal", "Quebec", "Quebec's largest city, a bilingual hub for tech, design, culture and universities"),
        ("quebec-city", "Quebec City", "Quebec", "the provincial capital, known for its historic centre, tourism and government services"),
        ("laval", "Laval", "Quebec", "a large city just north of Montreal with a busy retail and services sector"),
        ("gatineau", "Gatineau", "Quebec", "a city across the river from Ottawa with a mix of government and small business"),
        // British Columbia
        ("victoria", "Victoria", "British Columbia", "the provincial capital on Vancouver Island, with tourism, government and a growing tech scene"),
        ("surrey", "Surrey", "British Columbia", "one of British Columbia's largest and fastest-growing cities"),
        ("burnaby", "Burnaby", "British Columbia", "a major city next to Vancouver with a strong technology and retail presence"),
        ("kelowna", "Kelowna", "British Columbia", "a growing Okanagan city known for tourism, wineries and a rising tech sector"),
        // Alberta
        ("red-deer", "Red Deer", "Alberta", "a central Alberta city that serves as a hub for the surrounding communities"),
        ("lethbridge", "Lethbridge", "Alberta", "a southern Alberta city with a university and a strong agriculture sector"),
        // Saskatchewan
        ("saskatoon", "Saskatoon", "Saskatchewan", "Saskatchewan's largest city, with strong agriculture, mining and university sectors"),
        ("regina", "Regina", "Saskatchewan", "the provincial capital, with a large government and services sector"),
        // Manitoba
        ("winnipeg", "Winnipeg", "Manitoba", "Manitoba's capital and largest city, with a diverse economy spanning manufacturing, transport and services"),
        ("brandon", "Brandon", "Manitoba", "Manitoba's second-largest city and a regional hub for agriculture and services"),
        // Atlantic Canada
        ("halifax", "Halifax", "Nova Scotia", "Nova Scotia's capital, a port city with universities, healthcare and a growing tech sector"),
        ("moncton", "Moncton", "New Brunswick", "a bilingual hub for retail, transport and services in New Brunswick"),
        ("fredericton", "Fredericton", "New Brunswick", "New Brunswick's capital, home to government offices and a university"),
        ("saint-john", "Saint John", "New Brunswick", "a historic port city on the Bay of Fundy"),
        ("st-johns", "St. John's", "Newfoundland and Labrador", "the capital of Newfoundland and Labrador, with oil and gas, ocean technology and tourism"),
        ("charlottetown", "Charlottetown", "Prince Edward Island", "the capital of Prince Edward Island, with strong tourism and a growing small business community"),
        // Territories
        ("whitehorse", "Whitehorse", "Yukon", "the capital of Yukon, serving mining, tourism and government"),
        ("yellowknife", "Yellowknife", "Northwest Territories", "the capital of the Northwest Territories, a hub for government, mining and services"),
        ("iqaluit", "Iqaluit", "Nunavut", "the capital of Nunavut, serving government and local services")
    ];

    private static List<LocationInfo> BuildCanadianCities(IReadOnlyList<LocationInfo> existing)
    {
        var taken = existing.Select(e => e.Slug).ToHashSet(StringComparer.OrdinalIgnoreCase);

        var provinceBySlug = existing
            .Where(e => e.CountryCode == "CA")
            .Select(e => (Slug: e.Slug, Region: e.Region))
            .Concat(CanadianCities.Select(c => (Slug: c.Slug, Region: c.Province)))
            .ToList();

        var result = new List<LocationInfo>();

        foreach (var c in CanadianCities)
        {
            if (!taken.Add(c.Slug)) continue;

            var related = provinceBySlug
                .Where(p => p.Region == c.Province && p.Slug != c.Slug)
                .Select(p => p.Slug)
                .Concat(new[] { "toronto", "vancouver", "calgary", "montreal" }.Where(s => s != c.Slug))
                .Distinct()
                .Take(3)
                .ToArray();

            result.Add(new LocationInfo
            {
                Slug = c.Slug,
                City = c.City,
                Region = c.Province,
                Country = "Canada",
                CountryCode = "CA",
                Tagline = $"Websites, apps and business software for {c.City} businesses.",
                Intro = $"{c.City} is {c.About}. Local businesses here need a fast website, dependable software and a way to be found by customers searching online.",
                LocalAngle = $"I work with {c.City} businesses online by video call and chat, so you deal directly with the developer who builds your project and stays available after launch.",
                LocalNeeds =
                [
                    $"Small businesses in {c.City} that need a website customers can find on Google",
                    "Shops and restaurants that need POS and inventory software",
                    "Companies that want internal tools or dashboards to replace spreadsheets",
                    "Start-ups and owners planning a mobile app"
                ],
                RelatedSlugs = related,
                LocalFaq = new($"How much does a website or app cost for a {c.City} business?",
                    "It depends on the number of pages, features and integrations. After a free discovery call I send a clear quote, and my guide to website costs in Canada explains typical ranges.")
            });
        }

        return result;
    }
}