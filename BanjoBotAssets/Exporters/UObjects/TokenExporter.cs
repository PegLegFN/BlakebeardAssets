/* Copyright 2023 Tara "Dino" Cassatt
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

namespace BanjoBotAssets.Exporters.UObjects
{
    internal sealed class TokenExporter(IExporterContext services) : UObjectExporter<UObject, TokenItemData>(services)
    {
        protected override string Type => "Token";

        protected override bool InterestedInAsset(string name) => 
            name.Contains("/Items/Tokens/", StringComparison.OrdinalIgnoreCase) ||
            name.Contains("/STWAccolades/", StringComparison.OrdinalIgnoreCase);

        static readonly string[] permittedTokenImages =
        [
            "receivemtxcurrency",
            "athena_unrevealedsummerquest",
            "accountinventorybonus"
        ];

        protected override Task<bool> ExportAssetAsync(UObject asset, TokenItemData itemData, Dictionary<ImageType, string> imagePaths)
        {
            if (asset.TryGet("SoftWeeklyXPCap", out int xpCap))
                itemData.SoftWeeklyXPCap = xpCap;
            if (asset.TryGet("SoftCapMultiplier", out int capMult))
                itemData.SoftCapMultiplier = capMult;
            if (asset.TryGet("WeeklyResetOffsetHours", out int offset))
                itemData.WeeklyResetOffsetHours = offset;

            //might go back on this later, but in most cases, token images are completely unneeded
            if (!permittedTokenImages.Any(n => n.Equals(itemData.Name, StringComparison.OrdinalIgnoreCase)))
                imagePaths.Clear();

            return Task.FromResult(true);
        }
    }
}
