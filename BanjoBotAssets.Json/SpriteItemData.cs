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
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace BanjoBotAssets.Json
{
    [NamedItemData("ExtractableRelic")]
    public sealed class SpriteItemData : NamedItemData
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string? HintText { get; set; }
        [DisallowNull]
        public string? MappingID { get; set; }
        [DisallowNull]
        public string[]? Augments { get; set; }
        [DefaultValue(-1)]
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.IgnoreAndPopulate)]
        public int SpriteDex { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string? Parent { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string? Generation { get; set; } //Ch7S3, Ch7S4, etc
    }
}
