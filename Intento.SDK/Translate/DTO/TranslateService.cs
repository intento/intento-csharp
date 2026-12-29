using System.Collections.Generic;
using Intento.SDK.Translate.Converters;
using Intento.SDK.Translate.Options;
using Newtonsoft.Json;

namespace Intento.SDK.Translate.DTO
{
    public class TranslateService
    {
        [JsonProperty("provider")]
        public string Provider { get; set; }

        [JsonProperty("auth")]
        [JsonConverter(typeof(AuthProviderInfoConverter))]
        public AuthProviderInfo[] Auth { get; set; }

        [JsonProperty("async")]
        public bool Async { get; set; }

        [JsonProperty("routing")]
        public string Routing { get; set; }

        [JsonProperty("processing")]
        public TranslateProcessing Processing { get; set; }

        /// <summary>
        /// Null means "not set": the field is left out of the request and the API applies its own default
        /// </summary>
        [JsonProperty("failover", NullValueHandling = NullValueHandling.Ignore)]
        public bool? Failover { get; set; }

        [JsonProperty("failover_list")]
        public string[] FailoverList { get; set; }
        
        [JsonProperty("cache")]
        public CacheSettings Cache { get; set; }
        
        [JsonProperty("storage")]
        public StorageSettings Storage { get; set; }
    }
}