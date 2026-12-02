using Microsoft.EntityFrameworkCore;

namespace UnifyxWeb.Data;

// Adds the 8 module pages (/bn/Modules/payroll …) once. After that they are changed in Admin → Module pages;
// the marker row stops a deleted page from coming back.
public static class ModulePageSeed
{
    public static async Task RunAsync(SiteDbContext db)
    {
        const string marker = "seed.modulepages.v1";
        if (await db.SiteTexts.AnyAsync(x => x.Key == marker)) return;

        var have = await db.ModulePages.Select(x => x.Slug).ToListAsync();
        int order = 1;
        foreach (var p in Pages())
        {
            p.SortOrder = order++;
            p.IsActive = true;
            p.UpdatedAt = DateTime.Now;
            if (!have.Contains(p.Slug)) db.ModulePages.Add(p);
        }

        // Home page cards saved in Admin → Modules: link the 8 built-in ones to their pages.
        var cards = await db.ModuleItems.OrderBy(x => x.SortOrder).ThenBy(x => x.Id).ToListAsync();
        foreach (var c in cards.Where(c => string.IsNullOrWhiteSpace(c.PageSlug)))
        {
            int i = Array.IndexOf(Icons, c.Icon);
            if (i >= 0) c.PageSlug = UnifyxWeb.ModuleMenu.BuiltInSlugs[i];
        }

        db.SiteTexts.Add(new SiteText { Key = marker, TextEn = "added", TextBn = "added" });
        await db.SaveChangesAsync();
    }

    private static readonly string[] Icons = { "👥", "💰", "📦", "🛒", "🧾", "📒", "🏢", "🎫" };

    private static string J(params string[] lines) => string.Join("\n", lines);

    private static IEnumerable<ModulePage> Pages()
    {
        yield return new ModulePage
        {
            Slug = "hr", Icon = "👥", Related = "payroll, issue-tracking, accounts",
            NameEn = "HR & Attendance", NameBn = "এইচআর ও হাজিরা",
            HeadlineEn = "HR and attendance software with ZKTeco biometric sync",
            HeadlineBn = "ZKTeco বায়োমেট্রিকসহ এইচআর ও হাজিরা সফটওয়্যার",
            SeoTitleEn = "HR & Attendance Software Bangladesh — Biometric, Leave | Unifyx",
            SeoTitleBn = "এইচআর ও হাজিরা সফটওয়্যার — বায়োমেট্রিক, ছুটি | Unifyx",
            SeoDescriptionEn = "Employee records, ZKTeco biometric attendance, shifts, leave with approval, overtime and holidays — HR software made for Bangladesh. Free demo.",
            SeoDescriptionBn = "কর্মীর তথ্য, ZKTeco বায়োমেট্রিক হাজিরা, শিফট, অনুমোদনসহ ছুটি, ওভারটাইম আর ছুটির দিন — বাংলাদেশের জন্য বানানো এইচআর সফটওয়্যার। ফ্রি ডেমো।",
            IntroEn = J("Employee files in cupboards, attendance on paper and leave in a register make every month-end slow. Mistakes then go straight into salaries.",
                "",
                "Unifyx HR keeps every employee in one place, pulls attendance from your ZKTeco machines on its own, and sends leave and overtime for approval. Payroll then reads the same attendance, so nothing is typed twice."),
            IntroBn = J("আলমারিতে কর্মীর ফাইল, কাগজে হাজিরা আর খাতায় ছুটির হিসাব — প্রতি মাসের শেষে কাজ আটকে যায়। ভুলগুলো সরাসরি বেতনে গিয়ে পড়ে।",
                "",
                "Unifyx এইচআর-এ সব কর্মীর তথ্য এক জায়গায় থাকে, ZKTeco মেশিন থেকে হাজিরা নিজে থেকেই চলে আসে, আর ছুটি ও ওভারটাইম অনুমোদনের জন্য যায়। বেতন একই হাজিরা থেকে হিসাব হয়, তাই কিছুই দুবার লিখতে হয় না।"),
            FeaturesEn = J(
                "🗂️ | Employee records | Every person's details, documents and history in one file. | Departments, designations and grades; Joining, confirmation and transfer; Work locations and branches",
                "🖐️ | Biometric attendance | Attendance comes from ZKTeco machines on its own. | Several devices and branches; Late, early-out and absent marked automatically; Manual correction with a reason",
                "🕘 | Shifts, weekends and holidays | Each group works by its own roster. | Day and night shifts; Weekly off days by group; Government and company holidays",
                "🏖️ | Leave with approval | Employees apply, managers approve from their phone. | Leave types and yearly balance; Approval steps you set; Balance carried forward",
                "⏱️ | Overtime | Overtime requests and approval, ready for payroll. | Request and approve; Hours from attendance; Paid in the salary sheet",
                "✅ | Approvals and self-service | Each employee sees their own attendance, leave and payslips. | Approval workflows; Notifications; Digital signatures"),
            FeaturesBn = J(
                "🗂️ | কর্মীর তথ্য | প্রত্যেকের তথ্য, কাগজপত্র আর ইতিহাস এক ফাইলে। | বিভাগ, পদবি ও গ্রেড; যোগদান, স্থায়ীকরণ ও বদলি; কর্মস্থল ও শাখা",
                "🖐️ | বায়োমেট্রিক হাজিরা | ZKTeco মেশিন থেকে হাজিরা নিজে থেকেই আসে। | একাধিক মেশিন ও শাখা; দেরি, আগে যাওয়া, অনুপস্থিতি নিজে থেকে চিহ্নিত; কারণসহ হাতে সংশোধন",
                "🕘 | শিফট, সাপ্তাহিক ছুটি ও ছুটির দিন | প্রতিটি দল নিজের রোস্টারে কাজ করে। | দিন ও রাতের শিফট; দলভিত্তিক সাপ্তাহিক ছুটি; সরকারি ও প্রতিষ্ঠানের ছুটি",
                "🏖️ | অনুমোদনসহ ছুটি | কর্মী আবেদন করেন, ম্যানেজার ফোন থেকেই অনুমোদন দেন। | ছুটির ধরন ও বছরের ব্যালান্স; আপনার ঠিক করা অনুমোদনের ধাপ; বাকি ছুটি পরের বছরে",
                "⏱️ | ওভারটাইম | ওভারটাইমের আবেদন ও অনুমোদন, বেতনের জন্য তৈরি। | আবেদন ও অনুমোদন; হাজিরা থেকে ঘণ্টা; বেতনশিটে যোগ হয়",
                "✅ | অনুমোদন ও নিজের পাতা | প্রত্যেক কর্মী নিজের হাজিরা, ছুটি আর Payslip দেখেন। | অনুমোদনের ধাপ; নোটিফিকেশন; ডিজিটাল স্বাক্ষর"),
            AudienceEn = J("Factories and garments with shifts", "Offices, NGOs and institutes", "Companies with several branches", "Any business with 10 to 2,000 employees"),
            AudienceBn = J("শিফটে চলা কারখানা ও গার্মেন্টস", "অফিস, এনজিও ও প্রতিষ্ঠান", "একাধিক শাখার কোম্পানি", "১০ থেকে ২,০০০ কর্মীর যেকোনো প্রতিষ্ঠান"),
            FaqEn = J("Does it work with our ZKTeco machine? | Yes. Unifyx reads attendance from ZKTeco biometric devices, including several machines in different branches.",
                "Can managers approve leave from a phone? | Yes. It runs in the browser, so managers approve leave and overtime from a phone or computer.",
                "Can we take HR without payroll? | Yes. Take only HR now and add payroll later; the attendance you keep is used by payroll then."),
            FaqBn = J("আমাদের ZKTeco মেশিনের সাথে চলবে? | হ্যাঁ। Unifyx ZKTeco বায়োমেট্রিক মেশিন থেকে হাজিরা নেয়, আলাদা শাখার একাধিক মেশিন থেকেও।",
                "ম্যানেজার কি ফোন থেকে ছুটি অনুমোদন দিতে পারবেন? | হ্যাঁ। এটা ব্রাউজারে চলে, তাই ফোন বা কম্পিউটার থেকে ছুটি ও ওভারটাইম অনুমোদন দেওয়া যায়।",
                "বেতন ছাড়া শুধু এইচআর নেওয়া যাবে? | হ্যাঁ। এখন শুধু এইচআর নিন, পরে বেতন যোগ করুন; রাখা হাজিরা তখন বেতনেই কাজে লাগবে।"),
        };

        yield return new ModulePage
        {
            Slug = "payroll", Icon = "💰", Related = "hr, accounts",
            NameEn = "Payroll", NameBn = "বেতন",
            HeadlineEn = "Payroll software with Bangladesh income tax, PF and gratuity",
            HeadlineBn = "বাংলাদেশের আয়কর, PF ও গ্র্যাচুইটিসহ বেতন সফটওয়্যার",
            SeoTitleEn = "Payroll Software Bangladesh — Income Tax, PF, Payslip | Unifyx",
            SeoTitleBn = "বেতন সফটওয়্যার — আয়কর, PF, Payslip | Unifyx ERP",
            SeoDescriptionEn = "Salary sheets from attendance, Bangladesh income tax with slabs, rebate and TDS, provident fund, gratuity, bonus, loans, final settlement and payslips by email.",
            SeoDescriptionBn = "হাজিরা থেকে বেতনশিট, করের হার-রেয়াত-TDS সহ বাংলাদেশের আয়কর, প্রভিডেন্ট ফান্ড, গ্র্যাচুইটি, বোনাস, ঋণ, চূড়ান্ত নিষ্পত্তি আর ইমেইলে Payslip।",
            IntroEn = J("A salary sheet in Excel works until the tax rules change, someone takes a loan or an employee leaves. Then every month means formulas, checking and late nights.",
                "",
                "Unifyx Payroll makes the salary sheet from attendance, works out income tax by the Bangladesh rules, cuts PF and loan installments, and emails each employee a PDF payslip. The salary entries go into Accounts on their own."),
            IntroBn = J("Excel-এ বেতনশিট ঠিকঠাক চলে, যতক্ষণ না করের নিয়ম বদলায়, কেউ ঋণ নেন বা কেউ চাকরি ছাড়েন। তখন প্রতি মাসে ফর্মুলা, মিলানো আর রাত জাগা।",
                "",
                "Unifyx বেতন হাজিরা থেকে বেতনশিট বানায়, বাংলাদেশের নিয়মে আয়কর হিসাব করে, PF ও ঋণের কিস্তি কাটে, আর প্রত্যেক কর্মীকে ইমেইলে PDF Payslip পাঠায়। বেতনের এন্ট্রি নিজে থেকেই হিসাবে চলে যায়।"),
            FeaturesEn = J(
                "📄 | Salary sheet in minutes | Monthly payroll from attendance, leave and overtime. | Salary components and grades; Salary revisions with arrears; Bank and cash payment lists",
                "🧮 | Bangladesh income tax | Tax by the current slabs, rebate and minimum tax. | Exemption limits and rebate; Monthly TDS from salary; TDS deposits and returns",
                "🏦 | Provident fund and gratuity | Contributions and balances kept for every employee. | PF policy and reports; Gratuity policy and opening balance; Employee and company share",
                "🎁 | Bonus and loans | Festival bonuses and loan installments without manual work. | Bonus policies; Loan with monthly installment; Benefits enrolment",
                "👋 | Final settlement | Everything due to a leaving employee in one statement. | Pending salary and leave; PF and gratuity; Loan balance adjusted",
                "📧 | Payslips and tax certificates | Each employee gets a PDF payslip by email. | Payslip by email; Yearly tax certificate; Tax return records"),
            FeaturesBn = J(
                "📄 | মিনিটে বেতনশিট | হাজিরা, ছুটি আর ওভারটাইম থেকে মাসের বেতন। | বেতনের অংশ ও গ্রেড; বকেয়াসহ বেতন বৃদ্ধি; ব্যাংক ও নগদ পেমেন্টের তালিকা",
                "🧮 | বাংলাদেশের আয়কর | চলতি করের হার, রেয়াত আর ন্যূনতম কর মেনে হিসাব। | করমুক্ত সীমা ও রেয়াত; বেতন থেকে মাসিক TDS; TDS জমা ও রিটার্ন",
                "🏦 | প্রভিডেন্ট ফান্ড ও গ্র্যাচুইটি | প্রত্যেক কর্মীর জমা ও ব্যালান্স রাখা থাকে। | PF নীতি ও রিপোর্ট; গ্র্যাচুইটি নীতি ও শুরুর ব্যালান্স; কর্মী ও প্রতিষ্ঠানের অংশ",
                "🎁 | বোনাস ও ঋণ | উৎসব বোনাস আর ঋণের কিস্তি — হাতে হিসাব ছাড়াই। | বোনাস নীতি; মাসিক কিস্তিতে ঋণ; সুবিধায় নাম লেখানো",
                "👋 | চূড়ান্ত নিষ্পত্তি | চাকরি ছাড়া কর্মীর সব পাওনা এক হিসাবে। | বাকি বেতন ও ছুটি; PF ও গ্র্যাচুইটি; ঋণের বাকি সমন্বয়",
                "📧 | Payslip ও করের সনদ | প্রত্যেক কর্মী ইমেইলে PDF Payslip পান। | ইমেইলে Payslip; বছরের করের সনদ; রিটার্ন জমার রেকর্ড"),
            AudienceEn = J("HR and accounts teams who run salary every month", "Factories with overtime and shifts", "Companies with PF and gratuity", "Businesses that deduct tax from salary"),
            AudienceBn = J("যে এইচআর ও হিসাব বিভাগ প্রতি মাসে বেতন করে", "ওভারটাইম ও শিফটে চলা কারখানা", "PF ও গ্র্যাচুইটি আছে এমন প্রতিষ্ঠান", "বেতন থেকে কর কাটে এমন প্রতিষ্ঠান"),
            FaqEn = J("Does it follow the Bangladesh income tax rules? | Yes. Tax slabs, exemption limits, rebate and minimum tax are set in the software and can be updated when the budget changes them.",
                "Can employees get payslips by email? | Yes. Each employee receives a PDF payslip by email, and can also see it on their own page.",
                "Does payroll post to accounts? | Yes, when you also use the Accounts module: the salary, tax and PF entries are posted on their own."),
            FaqBn = J("বাংলাদেশের আয়করের নিয়ম মেনে চলে? | হ্যাঁ। করের হার, করমুক্ত সীমা, রেয়াত আর ন্যূনতম কর সফটওয়্যারে ঠিক করা থাকে, বাজেটে বদলালে আপডেট করা যায়।",
                "কর্মীরা কি ইমেইলে Payslip পাবেন? | হ্যাঁ। প্রত্যেক কর্মী ইমেইলে PDF Payslip পান, নিজের পাতাতেও দেখতে পারেন।",
                "বেতনের হিসাব কি হিসাব খাতায় যায়? | হ্যাঁ, হিসাব মডিউলও নিলে বেতন, কর আর PF-এর এন্ট্রি নিজে থেকেই হয়।"),
        };

        yield return new ModulePage
        {
            Slug = "inventory", Icon = "📦", Related = "purchase, sales, accounts",
            NameEn = "Inventory", NameBn = "স্টক ব্যবস্থাপনা",
            HeadlineEn = "Inventory software for stores, requisitions and stock counts",
            HeadlineBn = "স্টোর, Requisition আর স্টক গণনার ইনভেন্টরি সফটওয়্যার",
            SeoTitleEn = "Inventory Management Software Bangladesh — Store, Stock | Unifyx",
            SeoTitleBn = "স্টক ব্যবস্থাপনা সফটওয়্যার — স্টোর, Requisition | Unifyx",
            SeoDescriptionEn = "Stores, items, requisition and issue with approval, store transfers, reorder alerts, stock counts and stock value — inventory software for Bangladesh.",
            SeoDescriptionBn = "স্টোর, পণ্য, অনুমোদনসহ Requisition ও বিতরণ, স্টোর থেকে স্টোরে স্থানান্তর, কম স্টকের সতর্কতা, স্টক গণনা আর স্টকের মূল্য — বাংলাদেশের জন্য।",
            IntroEn = J("When nobody knows what is in the store, things run out, extra gets bought and goods go missing without a trace.",
                "",
                "Unifyx Inventory shows the stock of every item in every store at any moment. Departments ask for goods by requisition, the store issues after approval, and every movement is written in the stock ledger."),
            IntroBn = J("স্টোরে কী আছে কেউ জানে না — তখন জিনিস ফুরিয়ে যায়, বাড়তি কেনা হয়, আর মাল হারায় কোনো চিহ্ন ছাড়াই।",
                "",
                "Unifyx স্টক ব্যবস্থাপনায় যেকোনো সময় প্রতিটি স্টোরের প্রতিটি পণ্যের স্টক দেখা যায়। বিভাগগুলো Requisition দিয়ে মাল চায়, অনুমোদনের পর স্টোর দেয়, আর প্রতিটি আসা-যাওয়া স্টকের খতিয়ানে লেখা থাকে।"),
            FeaturesEn = J(
                "🏬 | Stores and items | Several stores, categories, units and prices. | Item categories and units; Barcode, variants and serial / IMEI; Item prices",
                "📝 | Requisition and issue | Departments ask, managers approve, the store issues. | Requisition → approval → issue; Stock requests; Department consumption",
                "🔁 | Store transfers | Move goods from one store or branch to another. | Transfer with receipt; In-transit tracking; Branch stores",
                "🔔 | Reorder alerts | Know before an item runs out. | Minimum stock level; Low-stock list; Dashboard alerts",
                "🔢 | Stock counts and adjustments | Count the store and correct the difference. | Physical stock count; Adjustments with reason; Approval",
                "📊 | Stock value and ledger | What you have, what it is worth, and where it went. | Stock ledger by item; Stock value; Movement reports"),
            FeaturesBn = J(
                "🏬 | স্টোর ও পণ্য | একাধিক স্টোর, ক্যাটাগরি, একক আর দাম। | পণ্যের ক্যাটাগরি ও একক; বারকোড, ভ্যারিয়েন্ট ও সিরিয়াল / IMEI; পণ্যের দাম",
                "📝 | Requisition ও বিতরণ | বিভাগ চায়, ম্যানেজার অনুমোদন দেন, স্টোর দেয়। | Requisition → অনুমোদন → বিতরণ; স্টক রিকোয়েস্ট; বিভাগের খরচ",
                "🔁 | স্টোর থেকে স্টোরে | এক স্টোর বা শাখা থেকে আরেকটিতে মাল পাঠানো। | গ্রহণসহ স্থানান্তর; পথে থাকা মালের হিসাব; শাখার স্টোর",
                "🔔 | কম স্টকের সতর্কতা | ফুরিয়ে যাওয়ার আগেই জানুন। | সর্বনিম্ন স্টক; কম স্টকের তালিকা; ড্যাশবোর্ডে সতর্কতা",
                "🔢 | স্টক গণনা ও সমন্বয় | স্টোর গুনে পার্থক্য ঠিক করুন। | বাস্তবে স্টক গণনা; কারণসহ সমন্বয়; অনুমোদন",
                "📊 | স্টকের মূল্য ও খতিয়ান | কী আছে, কত দামের, কোথায় গেল। | পণ্যভিত্তিক খতিয়ান; স্টকের মূল্য; আসা-যাওয়ার রিপোর্ট"),
            AudienceEn = J("Factories with raw-material and spare-parts stores", "Hospitals, schools and offices with central stores", "Distributors and wholesalers", "Companies with stores in several branches"),
            AudienceBn = J("কাঁচামাল ও যন্ত্রাংশের স্টোরসহ কারখানা", "কেন্দ্রীয় স্টোরসহ হাসপাতাল, স্কুল ও অফিস", "ডিস্ট্রিবিউটর ও পাইকারি ব্যবসা", "একাধিক শাখায় স্টোর আছে এমন কোম্পানি"),
            FaqEn = J("Can we keep several stores? | Yes. Keep as many stores as you need, in one or several branches, and move goods between them.",
                "Does it support barcodes? | Yes. Items can have barcodes, and you can print barcode labels.",
                "How do we start with our current stock? | Enter or import the opening stock of each store once; after that every receipt and issue updates it."),
            FaqBn = J("একাধিক স্টোর রাখা যাবে? | হ্যাঁ। যত দরকার স্টোর রাখুন, এক বা একাধিক শাখায়, আর এক স্টোর থেকে আরেকটিতে মাল পাঠান।",
                "বারকোড দিয়ে চলে? | হ্যাঁ। পণ্যে বারকোড রাখা যায়, বারকোড লেবেলও প্রিন্ট করা যায়।",
                "এখনকার স্টক দিয়ে কীভাবে শুরু করব? | প্রতিটি স্টোরের শুরুর স্টক একবার লিখুন বা ইমপোর্ট করুন; এরপর প্রতিটি আসা আর বিতরণে নিজে থেকে বদলায়।"),
        };

        yield return new ModulePage
        {
            Slug = "purchase", Icon = "🛒", Related = "inventory, accounts",
            NameEn = "Purchase", NameBn = "ক্রয়",
            HeadlineEn = "Purchase software: PO, GRN, supplier bills and payments",
            HeadlineBn = "ক্রয়ের সফটওয়্যার: PO, GRN, Supplier bill আর পেমেন্ট",
            SeoTitleEn = "Purchase Management Software Bangladesh — PO, GRN | Unifyx",
            SeoTitleBn = "ক্রয় ব্যবস্থাপনা সফটওয়্যার — PO, GRN, Supplier | Unifyx",
            SeoDescriptionEn = "Purchase orders with approval, goods receipt (GRN) with signatures, supplier bills with VDS and TDS, payments, returns and supplier dues by age.",
            SeoDescriptionBn = "অনুমোদনসহ Purchase Order, স্বাক্ষরসহ GRN, VDS ও TDS সহ Supplier bill, পেমেন্ট, ফেরত আর বয়স অনুযায়ী Supplier দেনা।",
            IntroEn = J("Orders by phone, delivery notes in a file and bills in a drawer — then nobody can say what was ordered, what came and what is still owed.",
                "",
                "Unifyx Purchase follows each purchase from the order to the payment. The PO is approved, the goods are received against it with a GRN, the supplier bill is checked against both, and the payment clears the due."),
            IntroBn = J("ফোনে অর্ডার, ফাইলে চালান, ড্রয়ারে বিল — তখন কেউ বলতে পারে না কী অর্ডার হয়েছিল, কী এসেছে আর কত বাকি।",
                "",
                "Unifyx ক্রয় প্রতিটি কেনাকাটা অর্ডার থেকে পেমেন্ট পর্যন্ত অনুসরণ করে। PO অনুমোদন হয়, তার বিপরীতে GRN দিয়ে মাল নেওয়া হয়, Supplier bill দুটোর সাথে মিলিয়ে দেখা হয়, আর পেমেন্টে দেনা শোধ হয়।"),
            FeaturesEn = J(
                "📑 | Purchase orders | Orders with approval before anything is bought. | Approval steps; Advance to supplier; PO status",
                "📥 | Goods receipt (GRN) | Receive goods against the order, with signatures. | Partial receipts; Quality check notes; Stock updated at once",
                "🧾 | Supplier bills | Bills checked against the order and the receipt. | VAT and trade charges; VDS and TDS deducted; Bill approval",
                "💳 | Supplier payments | Pay by cash, bank or cheque and clear the due. | Part payments; Payment against several bills; Posted to accounts",
                "↩️ | Purchase returns | Send back damaged or wrong goods. | Return against GRN; Stock and due adjusted; Debit note",
                "⏳ | Supplier dues by age | See who is owed how much, and for how long. | Supplier ledger; Ageing report; Purchase reports"),
            FeaturesBn = J(
                "📑 | Purchase Order | কেনার আগে অনুমোদনসহ অর্ডার। | অনুমোদনের ধাপ; Supplier-কে অগ্রিম; PO-এর অবস্থা",
                "📥 | মাল গ্রহণ (GRN) | অর্ডারের বিপরীতে মাল নেওয়া, স্বাক্ষরসহ। | আংশিক গ্রহণ; মান যাচাইয়ের নোট; সাথে সাথে স্টকে যোগ",
                "🧾 | Supplier bill | অর্ডার আর গ্রহণের সাথে মিলিয়ে বিল। | VAT ও অন্যান্য চার্জ; VDS ও TDS কাটা; বিল অনুমোদন",
                "💳 | Supplier পেমেন্ট | নগদ, ব্যাংক বা চেকে দিয়ে দেনা শোধ। | আংশিক পেমেন্ট; একসাথে কয়েকটি বিলের পেমেন্ট; হিসাবে এন্ট্রি",
                "↩️ | ক্রয় ফেরত | নষ্ট বা ভুল মাল ফেরত পাঠানো। | GRN-এর বিপরীতে ফেরত; স্টক ও দেনা সমন্বয়; ডেবিট নোট",
                "⏳ | বয়স অনুযায়ী দেনা | কার কাছে কত বাকি, কতদিন ধরে। | Supplier খতিয়ান; Ageing রিপোর্ট; ক্রয়ের রিপোর্ট"),
            AudienceEn = J("Purchase and procurement teams", "Factories buying raw materials", "Companies that must deduct VDS and TDS", "Trading businesses with many suppliers"),
            AudienceBn = J("ক্রয় ও প্রকিউরমেন্ট বিভাগ", "কাঁচামাল কেনে এমন কারখানা", "যাদের VDS ও TDS কাটতে হয়", "অনেক Supplier-এর ট্রেডিং ব্যবসা"),
            FaqEn = J("Does it deduct VDS and TDS? | Yes. VAT deducted at source and tax deducted at source are worked out on the supplier bill and kept for reports.",
                "Can we receive part of an order? | Yes. Receive goods in several GRNs; the PO shows what is still to come.",
                "Is the stock updated on receipt? | Yes, when you also use Inventory: the GRN adds the goods to the store at once."),
            FaqBn = J("VDS ও TDS কাটে? | হ্যাঁ। উৎসে VAT ও উৎসে কর Supplier bill-এ হিসাব হয় আর রিপোর্টের জন্য রাখা থাকে।",
                "অর্ডারের কিছু অংশ নেওয়া যাবে? | হ্যাঁ। কয়েকটি GRN-এ মাল নিন; PO-তে দেখা যায় আর কী বাকি।",
                "মাল নিলে কি স্টক বাড়ে? | হ্যাঁ, স্টক মডিউলও নিলে GRN-এর সাথে সাথে মাল স্টোরে যোগ হয়।"),
        };

        yield return new ModulePage
        {
            Slug = "sales", Icon = "🧾", Related = "inventory, accounts",
            NameEn = "Sales", NameBn = "বিক্রয়",
            HeadlineEn = "Sales and invoicing software with VAT (Mushak) for Bangladesh",
            HeadlineBn = "VAT (মূসক) সহ বিক্রয় ও Invoice সফটওয়্যার",
            SeoTitleEn = "Sales & Invoice Software Bangladesh — VAT, Mushak | Unifyx",
            SeoTitleBn = "বিক্রয় ও Invoice সফটওয়্যার — মূসক, VAT | Unifyx ERP",
            SeoDescriptionEn = "Customers, sales orders, invoices with VAT, collections, returns, promotions and customer dues — sales software with Mushak-ready invoices for Bangladesh.",
            SeoDescriptionBn = "Customer, Sales Order, VAT-সহ Invoice, আদায়, ফেরত, অফার আর Customer বকেয়া — মূসক-উপযোগী Invoice-সহ বাংলাদেশের বিক্রয় সফটওয়্যার।",
            IntroEn = J("When invoices are written by hand, VAT is worked out on a calculator and dues are kept in a notebook, money gets stuck with customers.",
                "",
                "Unifyx Sales takes the order, makes the invoice with VAT, takes the stock out of the store and keeps every customer's due. You see who has to pay, how much, and since when."),
            IntroBn = J("হাতে Invoice লেখা, ক্যালকুলেটরে VAT আর খাতায় বকেয়া — তখন টাকা Customer-এর কাছে আটকে থাকে।",
                "",
                "Unifyx বিক্রয় অর্ডার নেয়, VAT-সহ Invoice বানায়, স্টোর থেকে স্টক কমায় আর প্রত্যেক Customer-এর বকেয়া রাখে। কে কত দেবেন, কবে থেকে বাকি — সব দেখা যায়।"),
            FeaturesEn = J(
                "🤝 | Customers and orders | Sales orders with prices and approval. | Customer list and credit limit; Sales order approval; Delivery from store",
                "🧾 | Invoices with VAT | Mushak-ready invoices printed in one click. | VAT and supplementary duty; Tax codes; Invoice print and PDF",
                "💵 | Collections | Take payments and clear invoices. | Cash, bank and cheque; Part payments; Money receipts",
                "📉 | Customer dues | Know who owes you and for how long. | Customer ledger; Overdue list; Ageing report",
                "↩️ | Sales returns | Take goods back and adjust the due. | Return against invoice; Stock back in store; Credit note",
                "🏷️ | Promotions and POS | Offers, discounts and counter sales. | Discount offers; POS counter; Sales reports"),
            FeaturesBn = J(
                "🤝 | Customer ও অর্ডার | দাম ও অনুমোদনসহ Sales Order। | Customer তালিকা ও বাকির সীমা; Sales Order অনুমোদন; স্টোর থেকে ডেলিভারি",
                "🧾 | VAT-সহ Invoice | এক ক্লিকে মূসক-উপযোগী Invoice। | VAT ও সম্পূরক শুল্ক; ট্যাক্স কোড; Invoice প্রিন্ট ও PDF",
                "💵 | আদায় | পেমেন্ট নিয়ে Invoice শোধ। | নগদ, ব্যাংক ও চেক; আংশিক পেমেন্ট; মানি রিসিপ্ট",
                "📉 | Customer বকেয়া | কে কত দেবেন, কতদিন ধরে। | Customer খতিয়ান; মেয়াদোত্তীর্ণ তালিকা; Ageing রিপোর্ট",
                "↩️ | বিক্রয় ফেরত | মাল ফেরত নিয়ে বকেয়া সমন্বয়। | Invoice-এর বিপরীতে ফেরত; স্টক স্টোরে ফেরত; ক্রেডিট নোট",
                "🏷️ | অফার ও POS | ছাড়, অফার আর কাউন্টারে বিক্রি। | ছাড়ের অফার; POS কাউন্টার; বিক্রয়ের রিপোর্ট"),
            AudienceEn = J("Manufacturers selling to dealers", "Distributors and wholesalers", "Businesses that sell on credit", "Companies that must issue VAT invoices"),
            AudienceBn = J("ডিলারের কাছে বিক্রি করা উৎপাদক", "ডিস্ট্রিবিউটর ও পাইকারি ব্যবসা", "বাকিতে বিক্রি করে এমন ব্যবসা", "যাদের VAT Invoice দিতে হয়"),
            FaqEn = J("Are the invoices ready for VAT? | Yes. Invoices carry VAT and supplementary duty by tax code and are made in a Mushak-ready format.",
                "Can we set a credit limit for a customer? | Yes. Each customer can have a credit limit, and you see dues and overdue amounts at any time.",
                "Does a sale reduce the stock? | Yes, when you also use Inventory: delivery takes the goods out of the store."),
            FaqBn = J("Invoice কি VAT-এর জন্য তৈরি? | হ্যাঁ। ট্যাক্স কোড অনুযায়ী VAT ও সম্পূরক শুল্কসহ মূসক-উপযোগী Invoice তৈরি হয়।",
                "Customer-এর বাকির সীমা ঠিক করা যাবে? | হ্যাঁ। প্রত্যেক Customer-এর বাকির সীমা রাখা যায়, আর যেকোনো সময় বকেয়া ও মেয়াদোত্তীর্ণ টাকা দেখা যায়।",
                "বিক্রি করলে কি স্টক কমে? | হ্যাঁ, স্টক মডিউলও নিলে ডেলিভারির সাথে সাথে স্টোর থেকে মাল কমে।"),
        };

        yield return new ModulePage
        {
            Slug = "accounts", Icon = "📒", Related = "sales, purchase, payroll, asset",
            NameEn = "Accounts", NameBn = "হিসাব",
            HeadlineEn = "Accounting software with automatic posting and financial reports",
            HeadlineBn = "নিজে থেকে এন্ট্রি আর আর্থিক রিপোর্টসহ হিসাব সফটওয়্যার",
            SeoTitleEn = "Accounting Software Bangladesh — Voucher, P&L, Balance Sheet | Unifyx",
            SeoTitleBn = "হিসাব সফটওয়্যার — Voucher, লাভ-ক্ষতি, ব্যালান্স শিট | Unifyx",
            SeoDescriptionEn = "Chart of accounts, vouchers with approval, automatic posting from sales, purchase and payroll, Profit & Loss, Balance Sheet, cash flow, bank reconciliation and budgets.",
            SeoDescriptionBn = "হিসাবের খাত, অনুমোদনসহ Voucher, বিক্রয়-ক্রয়-বেতন থেকে নিজে থেকে এন্ট্রি, লাভ-ক্ষতি, ব্যালান্স শিট, ক্যাশ ফ্লো, ব্যাংক মিলকরণ আর বাজেট।",
            IntroEn = J("If the accountant has to type every sale, purchase and salary again, the books are always behind — and the owner never knows the real profit.",
                "",
                "Unifyx Accounts gets its entries from the other modules on their own. Your team checks and approves vouchers, and Profit & Loss, Balance Sheet and cash flow are ready whenever you open them."),
            IntroBn = J("প্রতিটি বিক্রি, কেনা আর বেতন যদি হিসাবরক্ষককে আবার লিখতে হয়, খাতা সবসময় পিছিয়ে থাকে — আর মালিক কখনো আসল লাভ জানতে পারেন না।",
                "",
                "Unifyx হিসাব অন্য মডিউল থেকে নিজে থেকেই এন্ট্রি পায়। আপনার লোক Voucher দেখে অনুমোদন দেন, আর লাভ-ক্ষতি, ব্যালান্স শিট ও ক্যাশ ফ্লো যখনই খোলেন তৈরি থাকে।"),
            FeaturesEn = J(
                "🗃️ | Chart of accounts | Ledger accounts set up the way your business works. | Groups and sub-ledgers; Customer and supplier ledgers; Branches",
                "✍️ | Vouchers with approval | Payment, receipt, journal and contra vouchers. | Approval steps; Attachments and narration; Voucher print",
                "⚙️ | Automatic posting | Sales, purchase, payroll and assets post on their own. | Posting rules you set; No double typing; Audit log of changes",
                "📈 | Financial reports | Profit & Loss, Balance Sheet, trial balance and cash flow. | Ledger and day book; Cash flow statement; Print and PDF",
                "🏦 | Bank reconciliation | Match the bank statement with your books. | Uncleared cheques; Reconciliation statement; Several bank accounts",
                "🎯 | Budgets and year-end | Budget vs actual and year closing. | Budget by account; Fiscal years; Year-end closing"),
            FeaturesBn = J(
                "🗃️ | হিসাবের খাত | আপনার ব্যবসার মতো করে সাজানো খাত। | গ্রুপ ও উপ-খাত; Customer ও Supplier খতিয়ান; শাখা",
                "✍️ | অনুমোদনসহ Voucher | পেমেন্ট, রিসিপ্ট, জার্নাল ও কন্ট্রা Voucher। | অনুমোদনের ধাপ; সংযুক্তি ও বিবরণ; Voucher প্রিন্ট",
                "⚙️ | নিজে থেকে এন্ট্রি | বিক্রয়, ক্রয়, বেতন আর সম্পদ থেকে এন্ট্রি নিজেই হয়। | আপনার ঠিক করা নিয়ম; দুবার লিখতে হয় না; পরিবর্তনের অডিট লগ",
                "📈 | আর্থিক রিপোর্ট | লাভ-ক্ষতি, ব্যালান্স শিট, ট্রায়াল ব্যালান্স ও ক্যাশ ফ্লো। | খতিয়ান ও দৈনিক খাতা; ক্যাশ ফ্লো স্টেটমেন্ট; প্রিন্ট ও PDF",
                "🏦 | ব্যাংক মিলকরণ | ব্যাংক স্টেটমেন্টের সাথে খাতা মেলানো। | না-ভাঙানো চেক; মিলকরণ বিবরণী; একাধিক ব্যাংক হিসাব",
                "🎯 | বাজেট ও বছর শেষ | বাজেট বনাম প্রকৃত আর বছর বন্ধ। | খাতভিত্তিক বাজেট; অর্থবছর; বছর শেষের ক্লোজিং"),
            AudienceEn = J("Accounts teams and finance managers", "Owners who want the real profit every month", "Companies with audits", "Businesses with several branches"),
            AudienceBn = J("হিসাব বিভাগ ও ফিন্যান্স ম্যানেজার", "প্রতি মাসে আসল লাভ জানতে চান এমন মালিক", "অডিট হয় এমন প্রতিষ্ঠান", "একাধিক শাখার ব্যবসা"),
            FaqEn = J("Do sales and purchases post to accounts on their own? | Yes. With posting rules set once, invoices, bills, payments, salary and depreciation create their entries automatically.",
                "Can we see Profit & Loss and Balance Sheet any time? | Yes. The reports are made from the posted entries, so they are ready whenever you open them.",
                "Can we use Accounts alone? | Yes. Use it alone with manual vouchers, and add other modules later for automatic posting."),
            FaqBn = J("বিক্রয় আর ক্রয় কি নিজে থেকে হিসাবে যায়? | হ্যাঁ। একবার নিয়ম ঠিক করলে Invoice, বিল, পেমেন্ট, বেতন আর অবচয়ের এন্ট্রি নিজে থেকেই হয়।",
                "লাভ-ক্ষতি আর ব্যালান্স শিট কি যেকোনো সময় দেখা যাবে? | হ্যাঁ। রিপোর্টগুলো এন্ট্রি থেকে তৈরি হয়, তাই যখনই খোলেন তৈরি থাকে।",
                "শুধু হিসাব মডিউল নেওয়া যাবে? | হ্যাঁ। হাতে Voucher দিয়ে একাই চালান, পরে অন্য মডিউল যোগ করলে এন্ট্রি নিজে থেকে হবে।"),
        };

        yield return new ModulePage
        {
            Slug = "asset", Icon = "🏢", Related = "accounts, inventory",
            NameEn = "Fixed Assets", NameBn = "স্থায়ী সম্পদ",
            HeadlineEn = "Fixed asset software with depreciation and barcode audit",
            HeadlineBn = "অবচয় আর বারকোড অডিটসহ স্থায়ী সম্পদের সফটওয়্যার",
            SeoTitleEn = "Fixed Asset Management Software Bangladesh — Depreciation | Unifyx",
            SeoTitleBn = "স্থায়ী সম্পদ সফটওয়্যার — অবচয়, বারকোড অডিট | Unifyx",
            SeoDescriptionEn = "Asset register, straight-line and reducing-balance depreciation, movements, barcode / QR labels, audit with a phone camera, disposal and auction, book value reports.",
            SeoDescriptionBn = "সম্পদের তালিকা, সরল ও ক্রমহ্রাসমান অবচয়, স্থানান্তর, বারকোড / QR লেবেল, ফোনের ক্যামেরায় অডিট, নিষ্পত্তি ও নিলাম আর বুক ভ্যালু রিপোর্ট।",
            IntroEn = J("Computers, furniture, vehicles and machines move between rooms and branches. After a few years nobody knows where they are or what they are worth.",
                "",
                "Unifyx Fixed Assets keeps a register of every asset with a barcode label, works out depreciation every month, and lets you audit a room by scanning labels with a phone camera."),
            IntroBn = J("কম্পিউটার, আসবাব, গাড়ি আর মেশিন এক রুম থেকে আরেক রুমে, এক শাখা থেকে আরেক শাখায় যায়। কয়েক বছর পর কেউ জানে না কোনটা কোথায় আর কত দামের।",
                "",
                "Unifyx স্থায়ী সম্পদে প্রতিটি সম্পদের বারকোড লেবেলসহ তালিকা থাকে, প্রতি মাসে অবচয় হিসাব হয়, আর ফোনের ক্যামেরায় লেবেল স্ক্যান করে একটা রুমের অডিট করা যায়।"),
            FeaturesEn = J(
                "📋 | Asset register | Every asset with its cost, place and user. | Categories and locations; Opening assets by import; Additional investment",
                "📉 | Depreciation | Monthly depreciation by the method you choose. | Straight line and reducing balance; Posted to accounts; Book value",
                "🏷️ | Barcode / QR labels | Print a label for every asset. | Label printing; Scan to open an asset; Tag history",
                "📱 | Audit with a phone camera | Scan labels room by room and see what is missing. | Found, missing and moved; Audit report; No extra device needed",
                "🚚 | Movements | Move assets between rooms, people and branches. | Transfer with approval; Who has what; Movement history",
                "🔨 | Disposal and auction | Sell, scrap or auction old assets. | Gain or loss worked out; Auction records; Asset summary reports"),
            FeaturesBn = J(
                "📋 | সম্পদের তালিকা | প্রতিটি সম্পদের দাম, জায়গা আর ব্যবহারকারী। | ক্যাটাগরি ও জায়গা; ইমপোর্ট করে শুরুর সম্পদ; বাড়তি বিনিয়োগ",
                "📉 | অবচয় | আপনার বেছে নেওয়া পদ্ধতিতে মাসিক অবচয়। | সরল ও ক্রমহ্রাসমান পদ্ধতি; হিসাবে এন্ট্রি; বুক ভ্যালু",
                "🏷️ | বারকোড / QR লেবেল | প্রতিটি সম্পদের জন্য লেবেল প্রিন্ট। | লেবেল প্রিন্ট; স্ক্যান করলেই সম্পদ খোলে; ট্যাগের ইতিহাস",
                "📱 | ফোনের ক্যামেরায় অডিট | রুমে রুমে লেবেল স্ক্যান করে কী নেই দেখুন। | পাওয়া, হারানো ও সরানো; অডিট রিপোর্ট; আলাদা যন্ত্র লাগে না",
                "🚚 | স্থানান্তর | রুম, মানুষ আর শাখার মধ্যে সম্পদ সরানো। | অনুমোদনসহ স্থানান্তর; কার কাছে কী; স্থানান্তরের ইতিহাস",
                "🔨 | নিষ্পত্তি ও নিলাম | পুরনো সম্পদ বিক্রি, বাতিল বা নিলাম। | লাভ বা ক্ষতি হিসাব; নিলামের রেকর্ড; সম্পদের সারাংশ রিপোর্ট"),
            AudienceEn = J("Offices, banks and institutes with many assets", "Factories with machines and vehicles", "NGOs and projects that report assets to donors", "Organisations with yearly asset audits"),
            AudienceBn = J("অনেক সম্পদসহ অফিস, ব্যাংক ও প্রতিষ্ঠান", "মেশিন ও গাড়িসহ কারখানা", "দাতাদের কাছে সম্পদের হিসাব দেয় এমন এনজিও ও প্রকল্প", "প্রতি বছর সম্পদ অডিট হয় এমন প্রতিষ্ঠান"),
            FaqEn = J("Which depreciation methods are supported? | Straight line and reducing balance, set by asset category, worked out every month.",
                "Do we need a scanner for the audit? | No. The audit works with the camera of any smartphone.",
                "Can we import our existing asset list? | Yes. Opening assets can be imported from Excel with their cost and depreciation so far."),
            FaqBn = J("কোন অবচয় পদ্ধতি আছে? | সরল ও ক্রমহ্রাসমান পদ্ধতি, সম্পদের ক্যাটাগরি অনুযায়ী, প্রতি মাসে হিসাব হয়।",
                "অডিটের জন্য কি স্ক্যানার লাগবে? | না। যেকোনো স্মার্টফোনের ক্যামেরা দিয়েই অডিট হয়।",
                "এখনকার সম্পদের তালিকা কি ইমপোর্ট করা যাবে? | হ্যাঁ। দাম আর এখন পর্যন্ত অবচয়সহ শুরুর সম্পদ Excel থেকে ইমপোর্ট করা যায়।"),
        };

        yield return new ModulePage
        {
            Slug = "issue-tracking", Icon = "🎫", Related = "hr, asset",
            NameEn = "Issue Tracking", NameBn = "কাজের টিকেট",
            HeadlineEn = "Issue tracking and task follow-up for teams and departments",
            HeadlineBn = "দল ও বিভাগের কাজ দেওয়া আর অনুসরণের টিকেট সিস্টেম",
            SeoTitleEn = "Issue Tracking & Ticket Software Bangladesh — Tasks | Unifyx",
            SeoTitleBn = "কাজের টিকেট সফটওয়্যার — কাজ দেওয়া ও অনুসরণ | Unifyx",
            SeoDescriptionEn = "Give work to people and departments as tickets, set priority and due date, follow progress, get automatic reminders and see ticket reports.",
            SeoDescriptionBn = "মানুষ বা বিভাগকে টিকেট দিয়ে কাজ দিন, অগ্রাধিকার ও শেষ তারিখ ঠিক করুন, অগ্রগতি দেখুন, স্বয়ংক্রিয় রিমাইন্ডার পান আর টিকেট রিপোর্ট দেখুন।",
            IntroEn = J("Work given by phone or in a meeting is easily forgotten. A week later nobody remembers who was supposed to do it.",
                "",
                "Unifyx Issue Tracking turns every job, complaint or request into a ticket with an owner, a priority and a due date. Everyone sees what is open, reminders go out on their own, and reports show where work is stuck."),
            IntroBn = J("ফোনে বা মিটিংয়ে দেওয়া কাজ সহজেই ভুলে যাওয়া হয়। এক সপ্তাহ পর কেউ মনে রাখে না কাজটা কার করার কথা ছিল।",
                "",
                "Unifyx কাজের টিকেট প্রতিটি কাজ, অভিযোগ বা অনুরোধকে একটা টিকেট বানায় — দায়িত্বপ্রাপ্ত ব্যক্তি, অগ্রাধিকার আর শেষ তারিখসহ। সবাই দেখেন কী খোলা আছে, রিমাইন্ডার নিজে থেকে যায়, আর রিপোর্টে দেখা যায় কাজ কোথায় আটকে আছে।"),
            FeaturesEn = J(
                "🎫 | Tickets | Every job or request in one list. | Ticket categories; Assign to a person or department; Comments on the ticket",
                "🚦 | Priorities and due dates | The urgent work comes first. | Priority levels; Due dates; Status from open to closed",
                "⏰ | Automatic reminders | Nobody has to chase people by phone. | Reminders before the due date; Overdue alerts; Notifications",
                "📊 | Ticket reports | See where work is stuck. | Open and overdue by person; By category and department; Time to close"),
            FeaturesBn = J(
                "🎫 | টিকেট | সব কাজ বা অনুরোধ এক তালিকায়। | টিকেটের ক্যাটাগরি; ব্যক্তি বা বিভাগকে দেওয়া; টিকেটে মন্তব্য",
                "🚦 | অগ্রাধিকার ও শেষ তারিখ | জরুরি কাজ আগে। | অগ্রাধিকারের স্তর; শেষ তারিখ; খোলা থেকে বন্ধ পর্যন্ত অবস্থা",
                "⏰ | স্বয়ংক্রিয় রিমাইন্ডার | ফোন করে কাউকে তাড়া দিতে হয় না। | শেষ তারিখের আগে রিমাইন্ডার; মেয়াদ পেরোলে সতর্কতা; নোটিফিকেশন",
                "📊 | টিকেট রিপোর্ট | কাজ কোথায় আটকে আছে দেখুন। | ব্যক্তিভিত্তিক খোলা ও দেরির কাজ; ক্যাটাগরি ও বিভাগভিত্তিক; বন্ধ হতে কত সময়"),
            AudienceEn = J("Managers who give work to several teams", "IT and maintenance departments", "Offices handling complaints and requests", "Any team that loses track of tasks"),
            AudienceBn = J("একাধিক দলকে কাজ দেন এমন ম্যানেজার", "আইটি ও রক্ষণাবেক্ষণ বিভাগ", "অভিযোগ ও অনুরোধ সামলায় এমন অফিস", "কাজের হিসাব হারিয়ে ফেলে এমন যেকোনো দল"),
            FaqEn = J("Can we give a ticket to a whole department? | Yes. A ticket can go to one person or to a department.",
                "Are reminders sent automatically? | Yes. Reminders go out before the due date and when a ticket is overdue.",
                "Can we use it without the other modules? | Yes. Issue Tracking works on its own with your employee list."),
            FaqBn = J("পুরো বিভাগকে কি টিকেট দেওয়া যাবে? | হ্যাঁ। টিকেট একজন ব্যক্তি বা একটা বিভাগকে দেওয়া যায়।",
                "রিমাইন্ডার কি নিজে থেকে যায়? | হ্যাঁ। শেষ তারিখের আগে আর মেয়াদ পেরোলে রিমাইন্ডার যায়।",
                "অন্য মডিউল ছাড়া চালানো যাবে? | হ্যাঁ। আপনার কর্মীর তালিকা দিয়েই কাজের টিকেট একা চলে।"),
        };
    }
}
