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
using Newtonsoft.Json;
using System.Diagnostics.CodeAnalysis;

namespace BanjoBotAssets.Json
{
    [NamedItemData("Alteration")]
    public sealed class AlterationItemData : NamedItemData
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public AlterationModifer[]? Modifiers { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public Dictionary<string, int>? AdditionalRespecCost { get; set; }
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.IgnoreAndPopulate)]
        public bool Legacy { get; set; }
    }

    public sealed class AlterationModifer
    {
        [DisallowNull]
        public string? TargetAttribute { get; set; }
        [DisallowNull]
        public string? OperatorMode { get; set; }
        public float Operand { get; set; }

        [JsonIgnore]
        public string Group => $"{TargetAttribute}-{OperatorMode}-{Operand}";
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.IgnoreAndPopulate, NullValueHandling = NullValueHandling.Ignore)]
        public AlterationModifierConditions[]? conditions { get; set; }
    }

    public sealed class AlterationModifierConditions
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string[]? requiredSourceTags { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string[]? requiredEnemyTags { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string[]? excludeEnemyTags { get; set; }
    }
}