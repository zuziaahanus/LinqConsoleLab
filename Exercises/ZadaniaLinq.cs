
using LinqConsoleLab.PL.Data;

namespace LinqConsoleLab.PL.Exercises;

public sealed class ZadaniaLinq
{
    /// <summary>
    /// Znajdź studentów mieszkających w Warsaw.
    /// </summary>
    public IEnumerable<string> Zadanie01_StudenciZWarszawy()
    {
        return DaneUczelni.Studenci
            .Where(s => s.Miasto == "Warsaw")
            .Select(s => $"{s.NumerIndeksu} | {s.Imie} {s.Nazwisko} | {s.Miasto}");
    }

    /// <summary>
    /// Pobierz adresy e-mail wszystkich studentów.
    /// </summary>
    public IEnumerable<string> Zadanie02_AdresyEmailStudentow()
    {
        return DaneUczelni.Studenci
            .Select(s => s.Email);
    }

    /// <summary>
    /// Posortuj studentów po nazwisku, a następnie po imieniu.
    /// </summary>
    public IEnumerable<string> Zadanie03_StudenciPosortowani()
    {
        return DaneUczelni.Studenci
            .OrderBy(s => s.Nazwisko)
            .ThenBy(s => s.Imie)
            .Select(s => $"{s.NumerIndeksu} | {s.Imie} {s.Nazwisko}");
    }

    /// <summary>
    /// Znajdź pierwszy przedmiot z kategorii Analytics.
    /// </summary>
    public IEnumerable<string> Zadanie04_PierwszyPrzedmiotAnalityczny()
    {
        var przedmiot = DaneUczelni.Przedmioty
            .FirstOrDefault(p => p.Kategoria == "Analytics");

        if (przedmiot == null)
            return new[] { "Nie znaleziono przedmiotu z kategorii Analytics." };

        return new[]
        {
            $"{przedmiot.Nazwa} | start: {przedmiot.DataStartu:yyyy-MM-dd}"
        };
    }

    /// <summary>
    /// Sprawdź, czy istnieje przynajmniej jeden nieaktywny zapis.
    /// </summary>
    public IEnumerable<string> Zadanie05_CzyIstniejeNieaktywneZapisanie()
    {
        bool istnieje = DaneUczelni.Zapisy
            .Any(z => !z.CzyAktywny);

        return new[] { $"Czy istnieje nieaktywny zapis? {istnieje}" };
    }

    /// <summary>
    /// Sprawdź, czy każdy prowadzący ma przypisaną katedrę.
    /// </summary>
    public IEnumerable<string> Zadanie06_CzyWszyscyProwadzacyMajaKatedre()
    {
        bool wszyscyMajaKatedre = DaneUczelni.Prowadzacy
            .All(p => !string.IsNullOrWhiteSpace(p.Katedra));

        return new[] { $"Czy wszyscy prowadzący mają katedrę? {wszyscyMajaKatedre}" };
    }

    /// <summary>
    /// Policz aktywne zapisy.
    /// </summary>
    public IEnumerable<string> Zadanie07_LiczbaAktywnychZapisow()
    {
        int liczba = DaneUczelni.Zapisy
            .Count(z => z.CzyAktywny);

        return new[] { $"Liczba aktywnych zapisów: {liczba}" };
    }

    /// <summary>
    /// Pobierz unikalne miasta studentów i posortuj je rosnąco.
    /// </summary>
    public IEnumerable<string> Zadanie08_UnikalneMiastaStudentow()
    {
        return DaneUczelni.Studenci
            .Select(s => s.Miasto)
            .Distinct()
            .OrderBy(miasto => miasto);
    }

    /// <summary>
    /// Zwróć trzy najnowsze zapisy.
    /// </summary>
    public IEnumerable<string> Zadanie09_TrzyNajnowszeZapisy()
    {
        return DaneUczelni.Zapisy
            .OrderByDescending(z => z.DataZapisu)
            .Take(3)
            .Select(z => $"{z.DataZapisu:yyyy-MM-dd} | StudentId: {z.StudentId} | PrzedmiotId: {z.PrzedmiotId}");
    }

    /// <summary>
    /// Zwróć drugą stronę przedmiotów. Rozmiar strony wynosi 2.
    /// </summary>
    public IEnumerable<string> Zadanie10_DrugaStronaPrzedmiotow()
    {
        return DaneUczelni.Przedmioty
            .OrderBy(p => p.Nazwa)
            .Skip(2)
            .Take(2)
            .Select(p => $"{p.Nazwa} | {p.Kategoria}");
    }

    /// <summary>
    /// Połącz studentów z zapisami.
    /// </summary>
    public IEnumerable<string> Zadanie11_PolaczStudentowIZapisy()
    {
        return DaneUczelni.Studenci
            .Join(
                DaneUczelni.Zapisy,
                s => s.Id,
                z => z.StudentId,
                (s, z) => $"{s.Imie} {s.Nazwisko} | {z.DataZapisu:yyyy-MM-dd}"
            );
    }

    /// <summary>
    /// Przygotuj pary student-przedmiot.
    /// </summary>
    public IEnumerable<string> Zadanie12_ParyStudentPrzedmiot()
    {
        return DaneUczelni.Studenci
            .SelectMany(
                s => DaneUczelni.Zapisy
                    .Where(z => z.StudentId == s.Id),
                (s, z) => new { Student = s, Zapis = z }
            )
            .Join(
                DaneUczelni.Przedmioty,
                x => x.Zapis.PrzedmiotId,
                p => p.Id,
                (x, p) => $"{x.Student.Imie} {x.Student.Nazwisko} | {p.Nazwa}"
            );
    }

    /// <summary>
    /// Pogrupuj zapisy według przedmiotu.
    /// </summary>
    public IEnumerable<string> Zadanie13_GrupowanieZapisowWedlugPrzedmiotu()
    {
        return DaneUczelni.Zapisy
            .GroupBy(z => z.PrzedmiotId)
            .Join(
                DaneUczelni.Przedmioty,
                grupa => grupa.Key,
                p => p.Id,
                (grupa, p) => $"{p.Nazwa} | Liczba zapisów: {grupa.Count()}"
            );
    }

    /// <summary>
    /// Oblicz średnią ocenę końcową dla każdego przedmiotu.
    /// </summary>
    public IEnumerable<string> Zadanie14_SredniaOcenaNaPrzedmiot()
    {
        return DaneUczelni.Zapisy
            .Where(z => z.OcenaKoncowa.HasValue)
            .GroupBy(z => z.PrzedmiotId)
            .Join(
                DaneUczelni.Przedmioty,
                grupa => grupa.Key,
                p => p.Id,
                (grupa, p) => $"{p.Nazwa} | Średnia ocena: {grupa.Average(z => z.OcenaKoncowa!.Value):0.##}"
            );
    }

    /// <summary>
    /// Dla każdego prowadzącego policz liczbę przedmiotów.
    /// </summary>
    public IEnumerable<string> Zadanie15_ProwadzacyILiczbaPrzedmiotow()
    {
        return DaneUczelni.Prowadzacy
            .GroupJoin(
                DaneUczelni.Przedmioty,
                pr => pr.Id,
                p => p.ProwadzacyId,
                (pr, przedmioty) => $"{pr.Imie} {pr.Nazwisko} | Liczba przedmiotów: {przedmioty.Count()}"
            );
    }

    /// <summary>
    /// Znajdź najwyższą ocenę każdego studenta.
    /// </summary>
    public IEnumerable<string> Zadanie16_NajwyzszaOcenaKazdegoStudenta()
    {
        return DaneUczelni.Zapisy
            .Where(z => z.OcenaKoncowa.HasValue)
            .GroupBy(z => z.StudentId)
            .Join(
                DaneUczelni.Studenci,
                grupa => grupa.Key,
                s => s.Id,
                (grupa, s) => $"{s.Imie} {s.Nazwisko} | Najwyższa ocena: {grupa.Max(z => z.OcenaKoncowa!.Value):0.##}"
            );
    }

    /// <summary>
    /// Znajdź studentów z więcej niż jednym aktywnym zapisem.
    /// </summary>
    public IEnumerable<string> Wyzwanie01_StudenciZWiecejNizJednymAktywnymPrzedmiotem()
    {
        return DaneUczelni.Zapisy
            .Where(z => z.CzyAktywny)
            .GroupBy(z => z.StudentId)
            .Where(grupa => grupa.Count() > 1)
            .Join(
                DaneUczelni.Studenci,
                grupa => grupa.Key,
                s => s.Id,
                (grupa, s) => $"{s.Imie} {s.Nazwisko} | Liczba aktywnych przedmiotów: {grupa.Count()}"
            );
    }

    /// <summary>
    /// Znajdź przedmioty startujące w kwietniu 2026 bez ocen końcowych.
    /// </summary>
    public IEnumerable<string> Wyzwanie02_PrzedmiotyStartujaceWKwietniuBezOcenKoncowych()
    {
        return DaneUczelni.Przedmioty
            .Where(p => p.DataStartu.Month == 4 && p.DataStartu.Year == 2026)
            .Where(p => DaneUczelni.Zapisy.Any(z => z.PrzedmiotId == p.Id))
            .Where(p => !DaneUczelni.Zapisy
                .Any(z => z.PrzedmiotId == p.Id && z.OcenaKoncowa.HasValue))
            .Select(p => p.Nazwa);
    }

    /// <summary>
    /// Oblicz średnią ocen dla każdego prowadzącego.
    /// Pozostaw prowadzących bez ocen w wyniku.
    /// </summary>
    public IEnumerable<string> Wyzwanie03_ProwadzacyISredniaOcenNaIchPrzedmiotach()
    {
        return DaneUczelni.Prowadzacy
            .Select(pr =>
            {
                var oceny = DaneUczelni.Przedmioty
                    .Where(p => p.ProwadzacyId == pr.Id)
                    .SelectMany(p => DaneUczelni.Zapisy
                        .Where(z => z.PrzedmiotId == p.Id && z.OcenaKoncowa.HasValue))
                    .Select(z => z.OcenaKoncowa!.Value)
                    .ToList();

                string srednia = oceny.Any()
                    ? oceny.Average().ToString("0.##")
                    : "Brak ocen";

                return $"{pr.Imie} {pr.Nazwisko} | Średnia ocen: {srednia}";
            });
    }

    /// <summary>
    /// Pokaż miasta i liczbę aktywnych zapisów.
    /// </summary>
    public IEnumerable<string> Wyzwanie04_MiastaILiczbaAktywnychZapisow()
    {
        return DaneUczelni.Zapisy
            .Where(z => z.CzyAktywny)
            .Join(
                DaneUczelni.Studenci,
                z => z.StudentId,
                s => s.Id,
                (z, s) => s.Miasto
            )
            .GroupBy(miasto => miasto)
            .OrderByDescending(grupa => grupa.Count())
            .Select(grupa => $"{grupa.Key} | Liczba aktywnych zapisów: {grupa.Count()}");
    }
}
