using CentrumRehabilitacjiFULL.Models;
using System.Text.Json;

namespace CentrumRehabilitacjiFULL.Services
{
    // serwis od danych na jsonie bez sql
    public class FizjoService
    {
        public List<Pacjent> pacjenci = new List<Pacjent>();
        public List<Fizjoterapeuta> fizjoterapeuci = new List<Fizjoterapeuta>();
        public List<Wizyta> wizyty = new List<Wizyta>();

        public FizjoService()
        {
            WczytajDane();
        }

        // odpala sie na starcie i czyta z plikow
        public void WczytajDane()
        {
            try
            {
                if (File.Exists("pacjenci.json"))
                {
                    string txt = File.ReadAllText("pacjenci.json");
                    var lista = JsonSerializer.Deserialize<List<Pacjent>>(txt);
                    if (lista != null)
                        pacjenci = lista;
                }

                // jak plik pusty to wrzucam jednego zeby cos bylo na stronce
                if (pacjenci.Count == 0)
                {
                    Pacjent p = new Pacjent();
                    p.Id = 1;
                    p.Imie = "testpacjent";
                    p.Nazwisko = "testpacjent";
                    p.Telefon = "123123133";
                    p.Email = "testmail@com.pl";
                    p.Notatki = "no boli go cos";
                    pacjenci.Add(p);
                    ZapiszPacjentow();
                }

                if (File.Exists("fizjoterapeuci.json"))
                {
                    string txt = File.ReadAllText("fizjoterapeuci.json");
                    var listaF = JsonSerializer.Deserialize<List<Fizjoterapeuta>>(txt);
                    if (listaF != null)
                        fizjoterapeuci = listaF;
                }

                if (fizjoterapeuci.Count == 0)
                {
                    Fizjoterapeuta f = new Fizjoterapeuta();
                    f.Id = 1;
                    f.Imie = "testfizjo";
                    f.Nazwisko = "testfizjo";
                    f.Specjalizacja = "jakaspecjalizacja";
                    f.Telefon = "123123131";
                    f.Email = "testmaila@com.pl";
                    fizjoterapeuci.Add(f);
                    ZapiszFizjo();
                }

                if (File.Exists("wizyty.json"))
                {
                    string txt = File.ReadAllText("wizyty.json");
                    var listaW = JsonSerializer.Deserialize<List<Wizyta>>(txt);
                    if (listaW != null)
                        wizyty = listaW;
                }
            }
            catch (Exception e)
            {
                // bledy jak sie cos wywali
                Console.WriteLine("blad: " + e.Message);
            }
        }

        void ZapiszPacjentow()
        {
            var opt = new JsonSerializerOptions();
            opt.WriteIndented = true; // atrybut do wyswietlania ladnie w jsonie
            string json = JsonSerializer.Serialize(pacjenci, opt);
            File.WriteAllText("pacjenci.json", json);
        }

        void ZapiszFizjo()
        {
            var opt = new JsonSerializerOptions();
            opt.WriteIndented = true;
            string json = JsonSerializer.Serialize(fizjoterapeuci, opt);
            File.WriteAllText("fizjoterapeuci.json", json);
        }

        void ZapiszWizyty()
        {
            try
            {
                var opt = new JsonSerializerOptions();
                opt.WriteIndented = true;
                string json = JsonSerializer.Serialize(wizyty, opt);
                File.WriteAllText("wizyty.json", json);
            }
            catch (Exception ex)
            {
                Console.WriteLine("blad zapisu wizyt: " + ex.Message);
            }
        }

        public List<Pacjent> PobierzPacjentow()
        {
            return pacjenci;
        }

        public void DodajPacjenta(Pacjent nowy)
        {
            // szukam najwiekszego id w petli zeby dac nastepne
            int max = 0;
            for (int i = 0; i < pacjenci.Count; i++)
            {
                if (pacjenci[i].Id > max)
                    max = pacjenci[i].Id;
            }
            nowy.Id = max + 1;
            pacjenci.Add(nowy);
            ZapiszPacjentow();
        }

        public void AktualizujPacjenta(Pacjent p2)
        {
            foreach (Pacjent p in pacjenci)
            {
                if (p.Id == p2.Id)
                {
                    p.Imie = p2.Imie;
                    p.Nazwisko = p2.Nazwisko;
                    p.Telefon = p2.Telefon;
                    p.Email = p2.Email;
                    p.Notatki = p2.Notatki;
                    break;
                }
            }
            ZapiszPacjentow();
        }

        public void UsunPacjenta(int id)
        {
            Pacjent tmp = null;
            foreach (var p in pacjenci)
            {
                if (p.Id == id)
                {
                    tmp = p;
                    break;
                }
            }

            if (tmp != null)
            {
                pacjenci.Remove(tmp);
                ZapiszPacjentow();

                // lecimy od konca zeby nie wywalilo bledu przy usuwaniu z listy w petli
                for (int i = wizyty.Count - 1; i >= 0; i--)
                {
                    if (wizyty[i].PacjentId == id)
                        wizyty.RemoveAt(i);
                }
                ZapiszWizyty();
            }
        }

        // szukanie po imieniu nazwisku albo telefonie
        public List<Pacjent> WyszukajPacjentow(string fraza)
        {
            if (string.IsNullOrWhiteSpace(fraza))
                return pacjenci;

            string f = fraza.ToLower().Trim();
            List<Pacjent> wynik = new List<Pacjent>();
            foreach (var p in pacjenci)
            {
                if (p.Imie.ToLower().Contains(f) || p.Nazwisko.ToLower().Contains(f) || p.Telefon.Contains(f))
                {
                    wynik.Add(p);
                }
            }
            return wynik;
        }

        public List<Fizjoterapeuta> PobierzFizjoterapeutow()
        {
            return fizjoterapeuci;
        }

        public void DodajFizjoterapeute(Fizjoterapeuta nowy)
        {
            int max = 0;
            foreach (var f in fizjoterapeuci)
            {
                if (f.Id > max)
                    max = f.Id;
            }
            nowy.Id = max + 1;
            fizjoterapeuci.Add(nowy);
            ZapiszFizjo();
        }

        public void AktualizujFizjoterapeute(Fizjoterapeuta zmieniony)
        {
            for (int i = 0; i < fizjoterapeuci.Count; i++)
            {
                if (fizjoterapeuci[i].Id == zmieniony.Id)
                {
                    fizjoterapeuci[i].Imie = zmieniony.Imie;
                    fizjoterapeuci[i].Nazwisko = zmieniony.Nazwisko;
                    fizjoterapeuci[i].Specjalizacja = zmieniony.Specjalizacja;
                    fizjoterapeuci[i].Telefon = zmieniony.Telefon;
                    fizjoterapeuci[i].Email = zmieniony.Email;
                    break;
                }
            }
            ZapiszFizjo();
        }

        public void UsunFizjoterapeute(int id)
        {
            Fizjoterapeuta doUsuniecia = null;
            foreach (Fizjoterapeuta f in fizjoterapeuci)
            {
                if (f.Id == id)
                {
                    doUsuniecia = f;
                    break;
                }
            }

            if (doUsuniecia != null)
            {
                fizjoterapeuci.Remove(doUsuniecia);
                ZapiszFizjo();

                // jak usuwamy fizjo to jego wizyty tez do kosza
                for (int i = wizyty.Count - 1; i >= 0; i--)
                {
                    if (wizyty[i].FizjoterapeutaId == id)
                        wizyty.RemoveAt(i);
                }
                ZapiszWizyty();
            }
        }

        public List<Fizjoterapeuta> WyszukajFizjoterapeutow(string fraza)
        {
            if (string.IsNullOrWhiteSpace(fraza))
                return fizjoterapeuci;

            string szuk = fraza.ToLower().Trim();
            List<Fizjoterapeuta> wynik = new List<Fizjoterapeuta>();
            foreach (var f in fizjoterapeuci)
            {
                if (f.Imie.ToLower().Contains(szuk) || f.Nazwisko.ToLower().Contains(szuk) || f.Specjalizacja.ToLower().Contains(szuk))
                {
                    wynik.Add(f);
                }
            }
            return wynik;
        }

        public List<Wizyta> PobierzWizyty()
        {
            // sortowanie babelkowe po dacie 
            List<Wizyta> lista = new List<Wizyta>(wizyty);
            for (int i = 0; i < lista.Count - 1; i++)
            {
                for (int j = 0; j < lista.Count - i - 1; j++)
                {
                    if (lista[j].DataWizyty > lista[j + 1].DataWizyty)
                    {
                        Wizyta temp = lista[j];
                        lista[j] = lista[j + 1];
                        lista[j + 1] = temp;
                    }
                }
            }
            return lista;
        }

        // sprawdzamy czy fizjoterapeuta nie ma juz kogos o tej samej godzinie
        public bool CzyTerminZajety(int fizjoId, DateTime data, int? ignorujId = null)
        {
            foreach (var w in wizyty)
            {
                // odwolana nas nie obchodzi bo termin wolny
                if (w.Status == "Odwołana")
                    continue;

                if (w.FizjoterapeutaId == fizjoId && w.DataWizyty == data)
                {
                    // przy edycji pomijamy aktualnie edytowana wizyte
                    if (ignorujId != null && w.Id == ignorujId)
                        continue;

                    return true;
                }
            }
            return false;
        }

        public void DodajWizyte(Wizyta nowa)
        {
            int max = 0;
            foreach (var w in wizyty)
            {
                if (w.Id > max)
                    max = w.Id;
            }
            nowa.Id = max + 1;
            wizyty.Add(nowa);
            ZapiszWizyty();
        }

        public void AktualizujWizyte(Wizyta w2)
        {
            foreach (var w in wizyty)
            {
                if (w.Id == w2.Id)
                {
                    w.DataWizyty = w2.DataWizyty;
                    w.OpisZabiegu = w2.OpisZabiegu;
                    w.PacjentId = w2.PacjentId;
                    w.FizjoterapeutaId = w2.FizjoterapeutaId;
                    w.Cena = w2.Cena;
                    w.Status = w2.Status;
                    break;
                }
            }
            ZapiszWizyty();
        }

        public void ZmienStatusWizyty(int id, string status)
        {
            foreach (var w in wizyty)
            {
                if (w.Id == id)
                {
                    w.Status = status;
                    break;
                }
            }
            ZapiszWizyty();
        }

        public void UsunWizyte(int id)
        {
            Wizyta tmp = null;
            foreach (var w in wizyty)
            {
                if (w.Id == id)
                {
                    tmp = w;
                    break;
                }
            }
            if (tmp != null)
            {
                wizyty.Remove(tmp);
                ZapiszWizyty();
            }
        }

        // zeby w tabelce pokazac imie i nazwisko zamiast samego id
        public string PobierzNazwePacjenta(int id)
        {
            foreach (var p in pacjenci)
            {
                if (p.Id == id)
                    return p.Imie + " " + p.Nazwisko;
            }
            return "Brak danych";
        }

        public string PobierzNazweFizjo(int id)
        {
            foreach (var f in fizjoterapeuci)
            {
                if (f.Id == id)
                    return f.Imie + " " + f.Nazwisko;
            }
            return "Brak danych";
        }

        // liczymy ile wizyt ma pacjent
        public int PobierzLiczbeWizytPacjenta(int pacjentId)
        {
            int ile = 0;
            foreach (var w in wizyty)
            {
                if (w.PacjentId == pacjentId)
                    ile++;
            }
            return ile;
        }
    }
}
