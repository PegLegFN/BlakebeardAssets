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
using BanjoBotAssets.UExports;
using CUE4Parse.FN.Structs.GA;
using CUE4Parse.UE4.Objects.Engine;
using System.ComponentModel;
using System.Diagnostics;

namespace BanjoBotAssets.Exporters.UObjects
{
    internal sealed class AlterationExporter(IExporterContext services) : UObjectExporter<UFortItemDefinition, AlterationItemData>(services)
    {
        protected override string Type => "Alteration";
        private string? metaPath;
        protected override bool InterestedInAsset(string name)
        {
            if(Path.GetFileName(name).Equals("MetaRecipes.uasset", StringComparison.OrdinalIgnoreCase))
            {
                metaPath = name;
            }

            return name.Contains("/AID_", StringComparison.OrdinalIgnoreCase) &&
                (
                    name.Contains("/Alteration_v2/", StringComparison.OrdinalIgnoreCase) ||
                    name.Contains("/Alterations/", StringComparison.OrdinalIgnoreCase)
                );
        }
        public override async Task ExportAssetsAsync(IProgress<ExportProgress> progress, IAssetOutput output, CancellationToken cancellationToken)
        {
            metaRecipeTable = (await TryLoadTableAsync(metaPath))?.ToDictionary<FRecipe>();

            await base.ExportAssetsAsync(progress, output, cancellationToken);
        }

        protected override async Task<bool> ExportAssetAsync(UFortItemDefinition asset, AlterationItemData itemData, Dictionary<ImageType, string> imagePaths)
        {
            itemData.ItemName = asset.ItemDescription?.Text ?? $"<Alteration:{asset.Name}>";
            itemData.ItemDescription = null;

            var extraRespecCost = asset.GetOrDefault<FFortItemQuantityPair[]>("AdditionalRespecCosts")?.ToDictionary(
                    p => $"{p.ItemPrimaryAssetId.PrimaryAssetType.Name.Text}:{p.ItemPrimaryAssetId.PrimaryAssetName.Text}",
                    p => p.Quantity,
                    StringComparer.OrdinalIgnoreCase
                );
            itemData.AdditionalRespecCost = extraRespecCost?.Count == 0 ? null : extraRespecCost;
            itemData.Legacy =
                itemData.AssetPath?.Contains("/Alteration_v2/", StringComparison.OrdinalIgnoreCase) != true &&
                itemData.AssetPath?.Contains("/Defenders/", StringComparison.OrdinalIgnoreCase) != true;

            if (asset.TryGet("AlterationAbilitySet", out FSoftObjectPath abilitySetPath))
            {
                try
                {
                    var abilitySet = abilitySetPath.Load<UObject>();
                    //get modifiers from ability
                    var geaih = abilitySet.GetOrDefault<FGameplayEffectApplicationInfoHard[]>("GrantedGameplayEffects")?.FirstOrDefault();
                    if(geaih is not null)
                    {
                        var level = geaih.Level;
                        var ge = await geaih.GameplayEffect.LoadAsync<UBlueprintGeneratedClass>();
                        var cdo = await ge.ClassDefaultObject.LoadAsync();
                        if (cdo?.Template is not null)
                        {
                            var get = await cdo.Template.LoadAsync();
                            if (get is not null)
                            {
                                var modifiers = get.GetOrDefault<FStructFallback[]>("Modifiers");
                                itemData.Modifiers = [.. modifiers.Select(mod => {
                                    var scalableFloat = mod.GetOrDefault<FStructFallback>("ModifierMagnitude")
                                        ?.GetOrDefault<FScalableFloat>("ScalableFloatMagnitude");
                                    //var curve = scalableFloat?.Curve.CurveTable?.FindCurve(scalableFloat.Curve.RowName);
                                    //var operand = curve?.Eval(level) ?? 0;
                                    var operand = scalableFloat?.GetScaledValue(time:level) ?? 0;
                                    var mode = mod.GetOrDefault<EGameplayModOp>("ModifierOp");
                                    if(mode==EGameplayModOp.Additive && operand==0)
                                        return null;
                                    if(mode==EGameplayModOp.Multiplicitive && operand==1)
                                        return null;

                                    return new AlterationModifer(){
                                        TargetAttribute = mod.GetOrDefault<FStructFallback>("Attribute")?.GetOrDefault<string>("AttributeName") ?? "???",
                                        OperatorMode = mode.GetText(),
                                        Operand = operand,
                                    };
                                }).Where(m=>m is not null).Select(m=>m!).DistinctBy(m=>m.Group)];//todo: group by, then merge all conditions
                                if (itemData.Modifiers.Length == 0)
                                    itemData.Modifiers = null;
                            }
                        }
                    }
                }
                catch { }
            }

            return true;
        }

        internal enum EGameplayModOp : byte
        {
            [Description("Multiplicitive")]
            Multiplicitive = 0, // Default
            [Description("Additive")]
            Additive = 1,
        }

    }

    internal static class GameplayModOpHelper
    {
        public static string GetText(this AlterationExporter.EGameplayModOp op) => op switch
        {
            AlterationExporter.EGameplayModOp.Multiplicitive => "Multiplicitive",
            AlterationExporter.EGameplayModOp.Additive => "Additive",
            _ => $"Unknown ({(byte)op})"
        };
    }
}
