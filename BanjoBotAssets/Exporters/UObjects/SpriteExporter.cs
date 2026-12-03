/* Copyright 2026 Tara "Dino" Cassatt
 * 
 * This file is part of BanjoBotAssets.
 * 
 * BanjoBotAssets is free software: you can redistribute it and/or modify
 * it under the terms of the GNU General Public License as published by
 * the Free Software Foundation, either version 3 of the License, or
 * (at your option) any later version.
 * 
 * BanjoBotAssets is distributed in the hope that it will be useful, but
 * WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the GNU
 * General Public License for more details.
 * 
 * You should have received a copy of the GNU General Public License
 * along with BanjoBotAssets.  If not, see <http://www.gnu.org/licenses/>.
 */

using CUE4Parse.FN.Structs.GA;
using System.Collections;
using System.Collections.Concurrent;

namespace BanjoBotAssets.Exporters.UObjects
{
    internal sealed class SpriteExporter(IExporterContext services) : UObjectExporter<UObject, SpriteItemData>(services)
    {
        protected override string Type => "ExtractableRelic";
        protected override bool RequireRarity => true;

        private ConcurrentDictionary<string, string> registryTablePaths = [];
        private Dictionary<string, Dictionary<string, FStructFallback>> registryTables = [];

        const string registryPrefix = "/DT_SpriteAssetRegistry";
        protected override bool InterestedInAsset(string name)
        {
            if (name.Contains(registryPrefix) && GenNameFromPath(name) is string genName)
                registryTablePaths.TryAdd(genName, name);

            return name.Contains("/SpriteDefinitions/", StringComparison.OrdinalIgnoreCase) &&
                name.Contains("/ESD_", StringComparison.OrdinalIgnoreCase);
        }

        public override async Task ExportAssetsAsync(IProgress<ExportProgress> progress, IAssetOutput output, CancellationToken cancellationToken)
        {
            foreach ((var season, var path) in registryTablePaths)
            {
                if ((await TryLoadTableAsync(path))?.ToDictionary() is { } dict)
                    registryTables.Add(season, dict.Values.ToDictionary(v => v.GetOrDefault<FSoftObjectPath>("Asset").AssetPathName.Text.Split('.')[^1]));
            }
            await base.ExportAssetsAsync(progress, output, cancellationToken);
        }

        static string? GenNameFromPath(string path) => path.Split('/').FirstOrDefault(p => p.StartsWith("SpriteLibrary_Ch", StringComparison.OrdinalIgnoreCase)) is string libName ? libName[14..].Replace("CH", "Ch") : null;

        protected override async Task<bool> ExportAssetAsync(UObject asset, SpriteItemData itemData, Dictionary<ImageType, string> imagePaths)
        {
            if (GenNameFromPath(asset.GetPathName()) is string genName)
            {
                itemData.Generation = genName;
                if (itemData.Name is not null && registryTables.TryGetValue(genName, out var registry) && registry.TryGetValue(itemData.Name, out var registryData))
                    itemData.MappingID = registryData.GetOrDefault<FName>("MappingID").Text;
            }

            if (asset.TryGet<FStructFallback[]>("PossibleAugments", out var augmentData))
            {
                itemData.Augments = [.. augmentData.Select(d =>
                {
                    var augmentStubName = d.Get<FPackageIndex>("Augment").Name.Split('/')[^1].Split('.')[0];
                    return augmentStubName is null ? null : $"PlayerAugment:{augmentStubName[5..].ToLower(CultureInfo.InvariantCulture)}";
                }).Where(s=>s is not null).Select(s=>s!)];
            }

            itemData.SpriteDex = asset.GetOrDefault("DexNumber", -1);

            if (asset.TryGet("ParentExtractableDefinition", out FSoftObjectPath parentSpritePath))
            {
                var parentSprite = await parentSpritePath.LoadAsync();
                itemData.Parent = $"{Type}:{parentSprite.Name.ToLower(CultureInfo.InvariantCulture)}";
                itemData.ItemDescription = parentSprite.GetOrDefault<FText>("ItemDescription")?.Text;
                itemData.SpriteDex = parentSprite.GetOrDefault("DexNumber", -1);
                itemData.HintText = parentSprite.GetOrDefault<FText>("AcquisitionHintText")?.Text;
            }

            imagePaths.Remove(ImageType.LargePreview);

            return true;
        }
    }
}
