using SQLite;
using Animon.Models;
namespace Animon.Data;
public class DatabaseContext {
    public SQLiteAsyncConnection Connection { get; }
    public DatabaseContext() {
        Connection = new SQLiteAsyncConnection(Path.Combine(FileSystem.AppDataDirectory, "animon.db3"));
    }
    public async Task InitializeAsync() {
        await Connection.CreateTableAsync<Species>();
        await Connection.CreateTableAsync<Sighting>();
        await Connection.CreateTableAsync<Animon.Models.Image>();
        await SeedAsync();
    }
    async Task SeedAsync() {
        if (await Connection.Table<Species>().CountAsync() > 0) return;
        var species = new List<Species> {
            new() { CommonName="European Robin", ScientificName="Erithacus rubecula", Category="bird", Rarity="uncommon", Family="Muscicapidae", Genus="Erithacus", Habitat="Woodland edges, gardens", Description="Small insectivorous passerine bird known for its distinctive orange-red breast." },
            new() { CommonName="Red Fox", ScientificName="Vulpes vulpes", Category="mammal", Rarity="common", Family="Canidae", Genus="Vulpes", Habitat="Urban areas, countryside", Description="Highly adaptable omnivore found in a wide range of habitats across the Northern Hemisphere." },
            new() { CommonName="Common Ladybird", ScientificName="Coccinella septempunctata", Category="insect", Rarity="common", Family="Coccinellidae", Habitat="Gardens, meadows", Description="Iconic red beetle with seven black spots, a beneficial predator of aphids." },
            new() { CommonName="Blue Morpho Butterfly", ScientificName="Morpho menelaus", Category="insect", Rarity="rare", Family="Nymphalidae", Habitat="Tropical rainforest", Description="Stunning iridescent blue butterfly native to the rainforests of Central and South America." },
            new() { CommonName="Great White Shark", ScientificName="Carcharodon carcharias", Category="fish", Rarity="legendary", Family="Lamnidae", Genus="Carcharodon", Habitat="Coastal and offshore ocean", Description="The largest predatory fish on Earth, an apex predator of the open ocean." },
            new() { CommonName="Common Oak", ScientificName="Quercus robur", Category="plant", Rarity="common", Family="Fagaceae", Genus="Quercus", Habitat="Temperate deciduous forest", Description="Iconic long-lived tree that supports thousands of species of wildlife." },
            new() { CommonName="White-tailed Eagle", ScientificName="Haliaeetus albicilla", Category="bird", Rarity="epic", Family="Accipitridae", Genus="Haliaeetus", Habitat="Lakes, coasts, river valleys", Description="Europe's largest eagle, with a massive wingspan up to 2.5 metres." },
            new() { CommonName="Common Toad", ScientificName="Bufo bufo", Category="amphibian", Rarity="uncommon", Family="Bufonidae", Genus="Bufo", Habitat="Ponds, gardens, woodland", Description="Warty-skinned amphibian that migrates to ponds each spring to breed." },
            new() { CommonName="Fly Agaric", ScientificName="Amanita muscaria", Category="fungi", Rarity="uncommon", Family="Amanitaceae", Habitat="Pine and birch woodland", Description="The classic red-and-white toadstool, iconic in folklore and fairy tales." },
            new() { CommonName="European Hedgehog", ScientificName="Erinaceus europaeus", Category="mammal", Rarity="common", Family="Erinaceidae", Genus="Erinaceus", Habitat="Gardens, hedgerows, parks", Description="Beloved nocturnal insectivore covered in up to 7000 spines." }
        };
        await Connection.InsertAllAsync(species);
        var saved = await Connection.Table<Species>().ToListAsync();
        var robin = saved.First(s => s.CommonName == "European Robin");
        var fox = saved.First(s => s.CommonName == "Red Fox");
        var hedgehog = saved.First(s => s.CommonName == "European Hedgehog");
        var sightings = new List<Sighting> {
            new() { SpeciesId=robin.Id, Lat=46.0569, Lng=14.5058, LocationName="Ljubljana, Slovenia", AiConfidence=0.95, SightedAt=DateTime.Now.AddDays(-3), Notes="Spotted in the city park" },
            new() { SpeciesId=fox.Id, Lat=48.8566, Lng=2.3522, LocationName="Paris, France", AiConfidence=0.88, SightedAt=DateTime.Now.AddDays(-7), Notes="Late evening sighting near the river" },
            new() { SpeciesId=hedgehog.Id, Lat=51.5074, Lng=-0.1278, LocationName="London, UK", AiConfidence=0.91, SightedAt=DateTime.Now.AddDays(-1), Notes="Found in the garden at night" }
        };
        await Connection.InsertAllAsync(sightings);
    }
}
