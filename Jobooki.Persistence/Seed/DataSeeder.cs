using Jobooki.Domain.Entities;
using Jobooki.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Jobooki.Persistence.Seed;

public static class DataSeeder
{
    public static async Task SeedAsync(JobookiDbContext context)
    {
        await SeedProvincesAndCitiesAsync(context);
        await SeedCategoriesAsync(context);
    }

    private static async Task SeedProvincesAndCitiesAsync(JobookiDbContext context)
    {
        var data = new Dictionary<string, string[]>
        {
            ["تهران"] = ["تهران", "ری", "شهریار", "اسلام‌شهر", "ورامین", "پردیس", "ملارد", "قدس"],
            ["البرز"] = ["کرج", "فردیس", "کمال‌شهر", "نظرآباد", "هشتگرد", "ماهدشت"],
            ["اصفهان"] = ["اصفهان", "کاشان", "نجف‌آباد", "خمینی‌شهر", "شاهین‌شهر", "فلاورجان", "مبارکه"],
            ["فارس"] = ["شیراز", "مرودشت", "جهرم", "فسا", "کازرون", "لار", "زرقان"],
            ["خراسان رضوی"] = ["مشهد", "نیشابور", "سبزوار", "تربت‌حیدریه", "قوچان", "کاشمر"],
            ["آذربایجان شرقی"] = ["تبریز", "مراغه", "مرند", "اهر", "میانه", "بناب"],
            ["آذربایجان غربی"] = ["ارومیه", "خوی", "مهاباد", "میاندوآب", "سلماس", "بوکان"],
            ["خوزستان"] = ["اهواز", "آبادان", "دزفول", "بندر ماهشهر", "شوشتر", "بهبهان", "اندیمشک"],
            ["مازندران"] = ["ساری", "آمل", "بابل", "قائم‌شهر", "نوشهر", "چالوس", "بابلسر"],
            ["گیلان"] = ["رشت", "بندر انزلی", "لاهیجان", "لنگرود", "آستارا", "رودسر"],
            ["اردبیل"] = ["اردبیل", "مشگین‌شهر", "خلخال", "پارس‌آباد", "گرمی"],
            ["ایلام"] = ["ایلام", "دهلران", "ایوان", "مهران"],
            ["بوشهر"] = ["بوشهر", "بندر گناوه", "برازجان", "عسلویه", "دیر"],
            ["چهارمحال و بختیاری"] = ["شهرکرد", "بروجن", "لردگان", "فارسان"],
            ["خراسان جنوبی"] = ["بیرجند", "قائن", "فردوس", "نهبندان"],
            ["خراسان شمالی"] = ["بجنورد", "شیروان", "اسفراین", "آشخانه"],
            ["سمنان"] = ["سمنان", "شاهرود", "دامغان", "گرمسار"],
            ["سیستان و بلوچستان"] = ["زاهدان", "زابل", "ایرانشهر", "چابهار", "سراوان"],
            ["کردستان"] = ["سنندج", "سقز", "مریوان", "بیجار", "قروه"],
            ["کرمان"] = ["کرمان", "سیرجان", "رفسنجان", "بم", "جیرفت", "زرند"],
            ["کرمانشاه"] = ["کرمانشاه", "اسلام‌آباد غرب", "کنگاور", "صحنه", "هرسین"],
            ["کهگیلویه و بویراحمد"] = ["یاسوج", "گچساران", "دهدشت", "دوگنبدان"],
            ["گلستان"] = ["گرگان", "گنبد کاووس", "علی‌آباد کتول", "بندر ترکمن", "آق‌قلا"],
            ["لرستان"] = ["خرم‌آباد", "بروجرد", "دورود", "الیگودرز", "کوهدشت", "نورآباد"],
            ["مرکزی"] = ["اراک", "ساوه", "خمین", "محلات", "شازند"],
            ["هرمزگان"] = ["بندرعباس", "میناب", "قشم", "بندر لنگه", "بندر خمیر"],
            ["همدان"] = ["همدان", "ملایر", "نهاوند", "اسدآباد", "تویسرکان"],
            ["یزد"] = ["یزد", "اردکان", "میبد", "مهریز", "اشکذر"],
            ["قزوین"] = ["قزوین", "تاکستان", "آبیک", "الوند", "بوئین‌زهرا"],
            ["قم"] = ["قم", "کهک", "سلفچگان", "جعفرآباد"],
            ["زنجان"] = ["زنجان", "ابهر", "خدابنده", "ماهنشان", "خرمدره"]
        };

        var existingProvinces = await context.Provinces
            .AsNoTracking()
            .Select(p => new { p.Id, p.Name })
            .ToListAsync();

        var existingCities = await context.Cities
            .AsNoTracking()
            .Select(c => new { c.Name, c.ProvinceId })
            .ToListAsync();

        var provinceIdsByName = existingProvinces
            .GroupBy(p => p.Name)
            .ToDictionary(g => g.Key, g => g.First().Id);

        foreach (var (provinceName, cityNames) in data)
        {
            if (provinceIdsByName.TryGetValue(provinceName, out var provinceId))
            {
                var existingCityNames = existingCities
                    .Where(c => c.ProvinceId == provinceId)
                    .Select(c => c.Name)
                    .ToHashSet();

                foreach (var cityName in cityNames)
                {
                    if (!existingCityNames.Contains(cityName))
                        context.Cities.Add(new City(cityName, provinceId));
                }

                continue;
            }

            var province = new Province(provinceName);
            context.Provinces.Add(province);

            foreach (var cityName in cityNames)
                context.Cities.Add(new City(cityName, province.Id));
        }

        await context.SaveChangesAsync();
    }

    private static async Task SeedCategoriesAsync(JobookiDbContext context)
    {
        string[] names =
        [
            "برنامه‌نویسی و نرم‌افزار",
            "طراحی و گرافیک",
            "فروش و بازاریابی",
            "مالی و حسابداری",
            "منابع انسانی",
            "مهندسی و فنی",
            "پشتیبانی و خدمات",
            "آموزش و پژوهش",
            "مدیریت و سازمان",
            "پزشکی و سلامت",
            "حقوقی و قراردادها",
            "رسانه و تولید محتوا",
            "لجستیک و حمل‌ونقل",
            "غذا و رستوران",
            "خدمات مشتریان"
        ];

        var existingNames = await context.Categories
            .AsNoTracking()
            .Select(c => c.Name)
            .ToHashSetAsync();

        foreach (var name in names)
        {
            if (!existingNames.Contains(name))
                context.Categories.Add(new Category(name));
        }

        await context.SaveChangesAsync();
    }
}
