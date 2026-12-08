using Animon.Data;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
namespace Animon.ViewModels;
public partial class MapViewModel : BaseViewModel {
    readonly SightingRepository _sightings;
    readonly SpeciesRepository _species;
    public MapViewModel(SightingRepository sightings, SpeciesRepository species) {
        _sightings = sightings; _species = species;
    }
    [ObservableProperty] string mapHtml = "";
    [RelayCommand] async Task Load() {
        IsBusy = true;
        try {
            var allSightings = await _sightings.GetAllAsync();
            var allSpecies = await _species.GetAllAsync();
            var dict = allSpecies.ToDictionary(sp => sp.Id);
            MapHtml = BuildMapHtml(allSightings.Select(s => (s, dict.TryGetValue(s.SpeciesId, out var sp) ? sp : null)).ToList());
        } finally { IsBusy = false; }
    }
    static string RarityColor(string? r) => r switch {
        "uncommon" => "#17874B", "rare" => "#1479C9", "epic" => "#8E44C9",
        "legendary" => "#F2B705", "extinct" => "#6B2A2A", _ => "#DC0A2D"
    };
    // safe inside both the popup HTML and the single-quoted script string
    static string Text(string value) =>
        System.Net.WebUtility.HtmlEncode(value).Replace("\\", "&#92;").ReplaceLineEndings(" ");
    string BuildMapHtml(List<(Animon.Models.Sighting s, Animon.Models.Species? sp)> pins) {
        var markers = string.Join("\n", pins.Where(p => p.s.Lat.HasValue && p.s.Lng.HasValue).Select(p => {
            var color = RarityColor(p.sp?.Rarity);
            var name = Text(p.sp?.CommonName ?? "Unknown");
            var place = Text(p.s.LocationName ?? "");
            var rarity = (p.sp?.Rarity ?? "").ToUpper();
            var lat = p.s.Lat!.Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
            var lng = p.s.Lng!.Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
            return $"pin({lat},{lng},'{color}').bindPopup('<b>{name}</b><br>{place}<br><span style=\"color:{color}\">{rarity}</span>');";
        }));
        return $$"""
            <!DOCTYPE html><html><head>
            <meta name="viewport" content="width=device-width,initial-scale=1">
            <link rel="stylesheet" href="https://unpkg.com/leaflet@1.9.4/dist/leaflet.css"/>
            <style>
              body { margin:0 }
              @font-face { font-family:PressStart; src:url('PressStart2P-Regular.ttf') }
              .place { position:absolute; transform:translate(-50%,-50%); white-space:nowrap;
                       font:7px PressStart,monospace; color:#fff;
                       text-shadow:1px 1px #1F2A33,-1px 1px #1F2A33,1px -1px #1F2A33,-1px -1px #1F2A33 }
              .city { transform:translate(-50%,14px) }
              #map { height:100vh; width:100vw; background:#3FA7E0 }
              canvas.leaflet-tile { image-rendering:pixelated }
              .leaflet-popup-content { font-family:monospace }
              .ball { width:18px; height:18px; border-radius:50%; border:3px solid #1F2A33;
                      box-shadow:0 3px 4px rgba(0,0,0,.45); position:relative }
              .ball:after { content:''; position:absolute; left:5px; top:5px; width:4px; height:4px;
                            border-radius:50%; background:#fff; border:2px solid #1F2A33 }
            </style></head><body><div id="map"></div>
            <script src="https://unpkg.com/leaflet@1.9.4/dist/leaflet.js"></script>
            <script>
            var map = L.map('map').setView([30, 10], 3);

            // Repaints OpenStreetMap tiles as 64x64 game tiles
            var WATER = 0, GRASS = 1, FOREST = 2, PATH = 3, SNOW = 4, SAND = 5;
            var PAINT = [
              [[63,167,224], [92,188,236]],
              [[122,203,79], [110,191,70]],
              [[62,155,69],  [50,135,60]],
              [[226,182,106],[214,168,92]],
              [[238,247,255],[220,236,250]],
              [[242,220,140],[232,206,122]]
            ];
            function classify(r, g, b) {
              if (b > r + 25 && g > r + 15) return WATER;
              if (g > r + 12 && g > b + 12) return FOREST;
              if (r > 205 && b > r + 8 && g > r + 8) return SNOW;
              if (r > 225 && r > b + 40) return PATH;
              if (r > 200 && g > 200 && b > 185) return GRASS;
              return -1; // text, borders and outlines are ignored
            }
            function paint(img, canvas, coords) {
              var read = document.createElement('canvas');
              read.width = read.height = 256;
              var rc = read.getContext('2d', { willReadFrequently: true });
              rc.drawImage(img, 0, 0);
              var src = rc.getImageData(0, 0, 256, 256).data;

              var kind = new Uint8Array(64 * 64);
              for (var y = 0; y < 64; y++) for (var x = 0; x < 64; x++) {
                var votes = [0, 0, 0, 0, 0];
                for (var dy = 0; dy < 4; dy++) for (var dx = 0; dx < 4; dx++) {
                  var i = ((y * 4 + dy) * 256 + x * 4 + dx) * 4;
                  var k = classify(src[i], src[i + 1], src[i + 2]);
                  if (k >= 0) votes[k]++;
                }
                var best = GRASS;
                for (var v = 0; v < 5; v++) if (votes[v] > votes[best]) best = v;
                kind[y * 64 + x] = best;
              }

              var out = canvas.getContext('2d');
              var pixels = out.createImageData(64, 64);
              for (var y = 0; y < 64; y++) for (var x = 0; x < 64; x++) {
                var n = y * 64 + x, k = kind[n];
                if (k !== WATER && ((x > 0 && kind[n - 1] === WATER) || (x < 63 && kind[n + 1] === WATER) ||
                    (y > 0 && kind[n - 64] === WATER) || (y < 63 && kind[n + 64] === WATER))) k = SAND;
                // fixed speckle pattern, so the texture never flickers
                var h = ((coords.x * 64 + x) * 73856093 ^ (coords.y * 64 + y) * 19349663) >>> 0;
                var c = PAINT[k][h % 11 === 0 ? 1 : 0];
                pixels.data[n * 4] = c[0]; pixels.data[n * 4 + 1] = c[1];
                pixels.data[n * 4 + 2] = c[2]; pixels.data[n * 4 + 3] = 255;
              }
              out.putImageData(pixels, 0, 0);
            }
            var GameTiles = L.GridLayer.extend({
              createTile: function (coords, done) {
                var canvas = document.createElement('canvas');
                canvas.width = canvas.height = 64;
                var img = new Image();
                var max = 1 << coords.z;
                var x = ((coords.x % max) + max) % max;
                img.crossOrigin = 'anonymous';
                img.onload = function () { paint(img, canvas, coords); done(null, canvas); };
                img.onerror = function () { done(new Error('tile'), canvas); };
                img.src = 'https://tile.openstreetmap.org/' + coords.z + '/' + x + '/' + coords.y + '.png';
                return canvas;
              }
            });
            new GameTiles({ maxZoom: 19, attribution: '&copy; OpenStreetMap' }).addTo(map);

            // Built-in place names: [name, lat, lng, from zoom, to zoom], most important first
            var PLACES = [
              ['EUROPE',54,22,0,4], ['AFRICA',5,20,0,4], ['ASIA',48,90,0,4], ['N. AMERICA',48,-102,0,4],
              ['S. AMERICA',-12,-60,0,4], ['OCEANIA',-22,135,0,4], ['ANTARCTICA',-80,20,0,4], ['Atlantic',28,-40,0,4],
              ['Pacific',5,-140,0,4], ['Indian Ocean',-22,80,0,4], ['United Kingdom',54,-2.5,3,7], ['France',46.5,2.5,3,7],
              ['Spain',40,-3.5,3,7], ['Germany',51,10,3,7], ['Italy',43,12,3,7], ['Poland',52,19,3,7],
              ['Ukraine',49,32,3,7], ['Sweden',62,15,3,7], ['Turkey',39,35,3,7], ['Algeria',28,2.5,3,7],
              ['Libya',27,17,3,7], ['Egypt',26.5,30,3,7], ['Mali',18,-2,3,7], ['Niger',17,9,3,7],
              ['Chad',15,19,3,7], ['Sudan',15,30,3,7], ['Nigeria',9,8,3,7], ['DR Congo',-3,23,3,7],
              ['South Africa',-30,24,3,7], ['Russia',60,60,3,7], ['Kazakhstan',48,68,3,7], ['Iran',32,54,3,7],
              ['Saudi Arabia',24,45,3,7], ['India',22,79,3,7], ['China',35,103,3,7], ['Mongolia',47,104,3,7],
              ['Indonesia',-2,118,3,7], ['Japan',37,138,3,7], ['Australia',-25,134,3,7], ['Canada',58,-100,3,7],
              ['USA',39,-98,3,7], ['Mexico',23,-102,3,7], ['Greenland',73,-40,3,7], ['Brazil',-10,-53,3,7],
              ['Argentina',-35,-65,3,7], ['Peru',-9,-75,3,7], ['Ireland',53.2,-8,4,7], ['Iceland',65,-18,4,7],
              ['Norway',61,8.5,4,7], ['Finland',63,26,4,7], ['Portugal',39.7,-8,4,7], ['Netherlands',52.2,5.5,4,7],
              ['Belgium',50.6,4.6,4,7], ['Switzerland',46.8,8.2,4,7], ['Austria',47.6,14.1,4,7], ['Czechia',49.8,15.4,4,7],
              ['Slovakia',48.7,19.5,4,7], ['Hungary',47.1,19.4,4,7], ['Romania',45.9,25,4,7], ['Bulgaria',42.7,25.3,4,7],
              ['Greece',39.3,22,4,7], ['Serbia',44,21,4,7], ['Croatia',45.4,16.3,4,7], ['Slovenia',46.1,14.8,4,7],
              ['Bosnia',44,17.8,4,7], ['Albania',41,20,4,7], ['Denmark',56,9.3,4,7], ['Estonia',58.7,25.5,4,7],
              ['Latvia',56.9,25,4,7], ['Lithuania',55.3,23.9,4,7], ['Belarus',53.5,28,4,7], ['Morocco',31.8,-7,4,7],
              ['Tunisia',34,9.5,4,7], ['Mauritania',20,-11,4,7], ['Senegal',14.5,-14.5,4,7], ['Ghana',8,-1.2,4,7],
              ['Cameroon',5.5,12.5,4,7], ['Ethiopia',9,39.5,4,7], ['Somalia',5,46,4,7], ['Kenya',0.3,38,4,7],
              ['Tanzania',-6.5,35,4,7], ['Angola',-12,17.5,4,7], ['Zambia',-13.5,28,4,7], ['Namibia',-22,17,4,7],
              ['Botswana',-22,24,4,7], ['Mozambique',-17,36,4,7], ['Madagascar',-19.5,46.5,4,7], ['Iraq',33,43.5,4,7],
              ['Syria',35,38.5,4,7], ['Israel',31.3,34.9,4,7], ['Jordan',31,36.5,4,7], ['Yemen',15.5,47.5,4,7],
              ['Oman',21,56,4,7], ['Afghanistan',34,66,4,7], ['Pakistan',30,69,4,7], ['Uzbekistan',41.5,64,4,7],
              ['Nepal',28.2,84,4,7], ['Myanmar',21,96,4,7], ['Thailand',15.5,101,4,7], ['Vietnam',16,107.5,4,7],
              ['Malaysia',4,102,4,7], ['Philippines',12.5,122.5,4,7], ['South Korea',36.4,128,4,7], ['New Zealand',-42,173,4,7],
              ['Colombia',4,-73,4,7], ['Venezuela',7,-66,4,7], ['Bolivia',-17,-64.5,4,7], ['Chile',-30,-71,4,7],
              ['Paraguay',-23.3,-58,4,7], ['Uruguay',-33,-56,4,7], ['Ecuador',-1.5,-78.5,4,7], ['Cuba',22,-79,4,7],
              ['Guatemala',15.6,-90.3,4,7], ['London',51.51,-0.13,5,19], ['Paris',48.86,2.35,5,19], ['Madrid',40.42,-3.70,5,19],
              ['Rome',41.90,12.50,5,19], ['Berlin',52.52,13.40,5,19], ['Vienna',48.21,16.37,5,19], ['Ljubljana',46.06,14.51,5,19],
              ['Warsaw',52.23,21.01,5,19], ['Kyiv',50.45,30.52,5,19], ['Moscow',55.76,37.62,5,19], ['Istanbul',41.01,28.98,5,19],
              ['Athens',37.98,23.73,5,19], ['Lisbon',38.72,-9.14,5,19], ['Dublin',53.35,-6.26,5,19], ['Stockholm',59.33,18.07,5,19],
              ['Oslo',59.91,10.75,5,19], ['Cairo',30.04,31.24,5,19], ['Lagos',6.52,3.38,5,19], ['Nairobi',-1.29,36.82,5,19],
              ['Cape Town',-33.92,18.42,5,19], ['Dubai',25.20,55.27,5,19], ['Delhi',28.61,77.21,5,19], ['Mumbai',19.08,72.88,5,19],
              ['Bangkok',13.76,100.50,5,19], ['Beijing',39.90,116.41,5,19], ['Shanghai',31.23,121.47,5,19], ['Tokyo',35.68,139.69,5,19],
              ['Sydney',-33.87,151.21,5,19], ['New York',40.71,-74.01,5,19], ['Chicago',41.88,-87.63,5,19], ['Los Angeles',34.05,-118.24,5,19],
              ['Toronto',43.65,-79.38,5,19], ['Mexico City',19.43,-99.13,5,19], ['Lima',-12.05,-77.04,5,19], ['Sao Paulo',-23.55,-46.63,5,19],
              ['Buenos Aires',-34.60,-58.38,5,19], ['Manchester',53.48,-2.24,7,19], ['Birmingham',52.48,-1.90,7,19], ['Edinburgh',55.95,-3.19,7,19],
              ['Bristol',51.45,-2.59,7,19], ['Lyon',45.76,4.84,7,19], ['Marseille',43.30,5.37,7,19], ['Bordeaux',44.84,-0.58,7,19],
              ['Nantes',47.22,-1.55,7,19], ['Toulouse',43.60,1.44,7,19], ['Lille',50.63,3.06,7,19], ['Brussels',50.85,4.35,7,19],
              ['Amsterdam',52.37,4.90,7,19], ['Munich',48.14,11.58,7,19], ['Hamburg',53.55,9.99,7,19], ['Frankfurt',50.11,8.68,7,19],
              ['Zurich',47.38,8.54,7,19], ['Milan',45.46,9.19,7,19], ['Venice',45.44,12.32,7,19], ['Trieste',45.65,13.78,7,19],
              ['Naples',40.85,14.27,7,19], ['Barcelona',41.39,2.17,7,19], ['Porto',41.15,-8.61,7,19], ['Prague',50.08,14.44,7,19],
              ['Budapest',47.50,19.04,7,19], ['Zagreb',45.81,15.98,7,19], ['Graz',47.07,15.44,7,19], ['Maribor',46.55,15.65,7,19],
              ['Celje',46.23,15.26,7,19], ['Koper',45.55,13.73,7,19], ['Kranj',46.24,14.36,7,19], ['Belgrade',44.79,20.45,7,19],
              ['Sarajevo',43.86,18.41,7,19], ['Split',43.51,16.44,7,19], ['Copenhagen',55.68,12.57,7,19]
            ];
            var names = L.layerGroup().addTo(map);
            function drawNames() {
              var zoom = map.getZoom(), taken = [];
              names.clearLayers();
              PLACES.forEach(function (p) {
                if (zoom < p[3] || zoom > p[4]) return;
                var at = map.project([p[1], p[2]], zoom), half = p[0].length * 4 + 3;
                var city = p[4] === 19, y = at.y + (city ? 18 : 0);
                var box = [at.x - half, y - 8, at.x + half, y + 8];
                if (taken.some(function (t) {
                      return box[0] < t[2] && box[2] > t[0] && box[1] < t[3] && box[3] > t[1]; })) return;
                taken.push(box);
                L.marker([p[1], p[2]], { interactive: false, keyboard: false, zIndexOffset: -1000,
                  icon: L.divIcon({ className: '', iconSize: [0, 0], html: '<span class="place' + (city ? ' city' : '') + '">' + p[0] + '</span>' })
                }).addTo(names);
              });
            }
            map.on('zoomend', drawNames);
            drawNames();

            function pin(lat, lng, color) {
              var icon = L.divIcon({
                className: '', iconSize: [24, 24], iconAnchor: [12, 12],
                html: '<div class="ball" style="background:linear-gradient(' + color + ' 0 7px,#1F2A33 7px 11px,#fff 11px)"></div>'
              });
              return L.marker([lat, lng], { icon: icon }).addTo(map);
            }
            {{markers}}
            </script></body></html>
            """;
    }
}
