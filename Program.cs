/*
 EUGDP
 
 Az adatok.txt fájlban az EU tagállamainak GDP növekedési adatai vannak. 
 Az első sorban a fejléc, a további sorokban pedig az ország neve és a 
 GDP növekedés százalékban, tabulátorral elválasztva, az alábbi formában:
 Ország	GDP_növekedés_(%)
 Belgium	1,0
 Készítsen egy C# konzolalkalmazást EUGDP projektnéven, amely beolvassa 
 a fenti txt fájlt. Töltse be az első oszlop tartalmát egy string tömbbe 
 és a második oszlop tartalmát  egy double típusú elemekből álló tömbbe. 
 Számítsa ki a beolvasott adatok átlagát, minimum és maximum értékét, 
 és írja ki ezeket a konzolra. A minimum és maximum értékek esetében az 
 országnevet is írja ki. Minden részfeladathoz külön metódust készítsen. 
 Ha több ország is ugyanavval a minimum vagy maximum értékkel rendelkezik, 
 akkor mindegyik érintett ország nevét írassa ki.
 A program kimenete az alábbi mintát kövesse.

 Átlag: 2.22%
 Minimum: -0.6%
   - Finnország
 Maximum: 10.9%
   - Írország
 */

namespace EUGDP
{
    /// <summary>
    /// Fő program osztály az EU országok GDP növekedési adatainak feldolgozásához
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// A program belépési pontja
        /// </summary>
        /// <param name="args">Parancssori argumentumok</param>
        static void Main(string[] args)
        {
            // Üdvözlő üzenet kiírása a konzolra
            Console.WriteLine("Hello, World!");
            
            // String tömb deklarálása az országnevek tárolására
            string[] országok;
            
            // Double tömb deklarálása a GDP növekedési értékek tárolására
            double[] GDPnövekedés;
            
            // Az adatok.txt fájl beolvasása és a két tömb feltöltése
            // A fájl elérési útvonala relatív: 3 szinttel feljebb a projekt mappájában
            Beolvas("..\\..\\..\\adatok.txt", out országok, out GDPnövekedés);
        }

        /// <summary>
        /// Beolvassa a GDP adatokat tartalmazó fájlt és feltölti a megadott tömböket
        /// </summary>
        /// <param name="v">A beolvasandó fájl elérési útvonala</param>
        /// <param name="országok">Kimeneti paraméter: az országnevek tömbje</param>
        /// <param name="GDPnövekedés">Kimeneti paraméter: a GDP növekedési értékek tömbje</param>
        private static void Beolvas(string v, out string[] országok, out double[] GDPnövekedés)
        {
            // A fájl összes sorának beolvasása egy string tömbbe
            string[] sorok = File.ReadAllLines(v);
            
            // Az országok tömb inicializálása (a sorok száma mínusz 1, mert az első sor fejléc)
            országok = new string[sorok.Length - 1];
            
            // A GDP növekedés tömb inicializálása ugyanazzal a mérettel
            GDPnövekedés = new double[sorok.Length - 1];
            
            // Végigiterálunk a sorokon, az első (0. indexű) sort kihagyva, mert az a fejléc
            for (int i = 1; i < sorok.Length; i++)
            {
                // Az aktuális sor tárolása egy változóban
                string sor = sorok[i];
                
                // A sor felbontása tabulátor karakter mentén
                // A részek[0] az országnevet, a részek[1] a GDP értéket tartalmazza
                string[] részek = sor.Split('\t');
                
                // Az országnév tárolása a tömbben (i-1 index, mert a ciklus 1-től indul)
                országok[i - 1] = részek[0];
                
                // A GDP érték konvertálása string-ből double-re és tárolása a tömbben
                GDPnövekedés[i - 1] = double.Parse(részek[1]);
            }
        }
    }
}
