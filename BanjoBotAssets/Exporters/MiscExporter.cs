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
using System.Text;
using UE4Config.Parsing;

namespace BanjoBotAssets.Exporters
{
    internal sealed class MiscExporter(IExporterContext services) : BaseExporter(services)
    {
        protected override bool InterestedInAsset(string name) => name.EndsWith("DefaultGame.ini", StringComparison.OrdinalIgnoreCase);

        public override async Task ExportAssetsAsync(IProgress<ExportProgress> progress, IAssetOutput output, CancellationToken cancellationToken)
        {
            MiscData miscData = new()
            {
                Cosmo = new()
            };

            var instructions = new List<InstructionToken>();

            provider.DefaultGame.FindPropertyInstructions("EpicCosmoService", "Prod", instructions);
            miscData.Cosmo.BaseURL = instructions.FirstOrDefault()?.Value?[1..^1];
            instructions.Clear();

            provider.DefaultGame.FindPropertyInstructions("EpicCosmoService", "ReleaseKey", instructions);
            miscData.Cosmo.Key = instructions.FirstOrDefault()?.Value;
            instructions.Clear();

            //holy jank. there has to be a way to get the fn game version from the game files rather than the AES response... right?
            miscData.Cosmo.Version = output.GameVersion;

            output.AddMiscData(miscData);
        }
    }
}
